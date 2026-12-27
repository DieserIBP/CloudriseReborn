namespace CloudriseReborn;

/// <summary>
/// Effects that last for a while, on players and enemies. Which skill gives which one, how long and what it changes comes from the client's
/// tables. Most of the special ones run in scripts of the original server. Those are only shown so far.
/// </summary>
sealed class Buffs(Action<long, object?[]> toOwnersMap)
{
    /// <summary>Client messages: a buff begins or changes (same uid), a buff ends.</summary>
    public const int Begin = 567, End = 612;
    // Properties a buff can change, the ones the server calculates with
    public const string Guard = "prop_num_result_skill_def", Armor = "prop_num_result_npc_def_reduce", LessHealing = "prop_num_result_be_heal_reduce",
        MoreHealing = "prop_num_eadd_be_heal", CriticalBonus = "prop_num_eadd_cri_mul", CriticalLevel = "prop_num_erat_pcri_lv";
    static readonly string[] Speed = ["prop_num_erat_speed", "prop_num_eadd_speed"], Slower = ["prop_num_erat_speed_slow", "prop_num_eadd_speed_slow"], Attack = ["prop_num_rat_pd", "prop_num_erat_pd", "prop_num_erat_md", "prop_num_erat_main"];
    // Kinds of control as bits, from the client's combat_crowd_control
    const int Slowed = 1 | 32, Helpless = 2 | 64 | 4 | 512 | 1024 | 2048 | 4096, Rooted = 8 | 128;

    // Values are what the client's script of the buff wants to know.
    sealed record Active(long Uid, int Tid, int Stack, long From, long Ends, int Time, LuaTable? Values)
    {
        public double Shield;
        public long[] Next = []; // when each of its beats comes, 0 for never again
    }
    static Combat.Buff? KindOf(int tid) => Mounts.BuffOf(tid) ?? Gestures.BuffOf(tid) ?? Combat.BuffOf(tid);
    readonly Dictionary<long, List<Active>> _all = [];
    long _lastUid;
    static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    /// <summary>Gives the buff, or renews the one that is there.</summary>
    public void Give(long owner, int tid, int stack, int time, long from, LuaTable? values = null)
    {
        if (KindOf(tid) is not { } kind) return;
        if (!_all.TryGetValue(owner, out var list)) _all[owner] = list = [];
        if (time <= 0) time = kind.Time;
        int at = list.FindIndex(b => b.Tid == tid && b.From == from);
        var old = at < 0 ? null : list[at];
        var now = new Active(old?.Uid ?? ++_lastUid, tid, Math.Clamp((old?.Stack ?? 0) + Math.Max(1, stack), 1, Math.Max(1, kind.Stacks)), from, time > 0 ? Now + time : 0, Math.Max(0, time), values);
        now.Shield = old?.Shield ?? 0;
        now.Next = old?.Next ?? [.. (kind.Beats ?? []).Select(b => Now + b.First)];
        if (at < 0) list.Add(now); else list[at] = now;
        if (kind.Shown) toOwnersMap(owner, Message(owner, now));
    }

    // Without a time a buff stays until it is taken away.
    // The seventh value makes the client run the buff's own script. Flying, for one, happens only there.
    static object?[] Message(long owner, Active b) =>
        [Begin, owner, new LuaTable(), b.Values ?? new LuaTable(), b.Time, b.Ends, KindOf(b.Tid)!.Script, 0, b.From, b.Stack, b.Tid, b.Uid];

    /// <summary>What a player who arrives has to know about this actor.</summary>
    public object?[][] Of(long owner) => [.. _all.GetValueOrDefault(owner, []).Where(b => KindOf(b.Tid)!.Shown).Select(b => Message(owner, b))];

    /// <summary>The beats that have come since the last call: whose buff, who gave it, which one.</summary>
    public List<(long Owner, long From, int Tid, Combat.Beat Beat)> Due()
    {
        long now = Now;
        var due = new List<(long, long, int, Combat.Beat)>();
        foreach (var (owner, list) in _all)
            foreach (var b in list)
                for (int i = 0; i < b.Next.Length; i++)
                    while (b.Next[i] > 0 && b.Next[i] <= now && (b.Time == 0 || b.Next[i] <= b.Ends))
                    {
                        var beat = KindOf(b.Tid)!.Beats![i];
                        due.Add((owner, b.From, b.Tid, beat));
                        b.Next[i] = beat.Every > 0 ? b.Next[i] + Math.Max(100, beat.Every) : 0;
                    }
        return due;
    }

    /// <summary>A shield is carried by a buff. All of one owner together are worth at most as much as its health.</summary>
    public void Protect(long owner, int tid, double amount, double most, long from)
    {
        amount = Math.Min(Math.Round(amount), Math.Floor(most) - ShieldOf(owner));
        if (amount < 1) return;
        Give(owner, tid, 1, 0, from);
        if (_all.GetValueOrDefault(owner, []).Find(b => b.Tid == tid && b.From == from) is { } b) b.Shield += amount;
    }

    public double ShieldOf(long owner) => _all.GetValueOrDefault(owner, []).Sum(b => b.Shield);

    /// <summary>The shields take the damage, the oldest first, and end when they are used up. Returns what each has taken.</summary>
    public (int Tid, long From, double Amount)[] Absorb(long owner, double damage)
    {
        if (!_all.TryGetValue(owner, out var list)) return [];
        var taken = new List<(int, long, double)>();
        foreach (var b in list.Where(b => b.Shield > 0).ToArray())
        {
            double part = Math.Min(b.Shield, damage);
            if (part <= 0) break;
            b.Shield -= part;
            damage -= part;
            taken.Add((b.Tid, b.From, part));
            if (b.Shield <= 0) Take(owner, list, x => x == b);
        }
        return [.. taken];
    }

    /// <summary>Ends what is over. Returns whose buffs have changed.</summary>
    public long[] Expire()
    {
        long now = Now;
        var changed = new List<long>();
        foreach (var (owner, list) in _all.ToArray())
            if (Take(owner, list, b => b.Time > 0 && b.Ends <= now)) changed.Add(owner);
        return [.. changed];
    }

    public void Clear(long owner) { if (_all.TryGetValue(owner, out var list)) Take(owner, list, _ => true); }

    public void Remove(long owner, int tid) { if (_all.TryGetValue(owner, out var list)) Take(owner, list, b => b.Tid == tid); }
    /// <summary>Which buff has this uid, 0 for none.</summary>
    public int TidOf(long owner, long uid) => _all.GetValueOrDefault(owner, []).Find(b => b.Uid == uid)?.Tid ?? 0;

    bool Take(long owner, List<Active> list, Func<Active, bool> which)
    {
        var gone = list.Where(which).ToArray();
        foreach (var b in gone)
        {
            list.Remove(b);
            if (KindOf(b.Tid)!.Shown) toOwnersMap(owner, [End, owner, b.Uid]);
        }
        if (list.Count == 0) _all.Remove(owner);
        return gone.Length > 0;
    }

    public bool Has(long owner, int tid) => _all.TryGetValue(owner, out var list) && list.Any(b => b.Tid == tid && (b.Time == 0 || b.Ends > Now));

    /// <summary>The condition of an effect: nobody who has the buff, below 0 only those who have it.</summary>
    public bool Allows(long owner, int unless) => unless == 0 || Has(owner, Math.Abs(unless)) == unless < 0;

    /// <summary>What passives change, for as long as the player is in the world.</summary>
    public readonly Dictionary<long, Combat.Change[]> Always = [];

    IEnumerable<double> Values(long owner, string prop) => Always.GetValueOrDefault(owner, []).Where(c => c.Prop == prop).Select(c => c.Value).Concat(Lasting(owner, prop));
    IEnumerable<double> Lasting(long owner, string prop) => _all.GetValueOrDefault(owner, []).SelectMany(b => KindOf(b.Tid)!.Changes.Where(c => c.Prop == prop)
        .Select(c => c.Value * (c.Steps.Length == 0 ? b.Stack : c.Steps[Math.Min(b.Stack, c.Steps.Length) - 1])));
    public double Sum(long owner, string prop) => Values(owner, prop).Sum();
    /// <summary>What is left of a damage: several guards each take their share of the rest.</summary>
    public double Through(long owner) => Values(owner, Guard).Aggregate(1.0, (left, v) => left * (1 - Math.Clamp(v, 0, 1)));
    public double SpeedOf(long owner) => Math.Clamp(1 + Speed.Sum(p => Sum(owner, p)) - Slower.Sum(p => Sum(owner, p)), 0.1, 3);
    public double AttackOf(long owner) => Math.Max(0.1, 1 + Attack.Sum(p => Sum(owner, p)));

    bool Under(long owner, int control) => _all.TryGetValue(owner, out var list) && list.Any(b => (KindOf(b.Tid)!.Control & control) != 0);
    public bool IsHelpless(long owner) => Under(owner, Helpless);
    public bool IsRooted(long owner) => Under(owner, Rooted);
    public bool IsSlowed(long owner) => Under(owner, Slowed);
}
