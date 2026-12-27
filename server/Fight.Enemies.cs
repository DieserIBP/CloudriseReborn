namespace CloudriseReborn;

/// <summary>
/// How enemies fight. Which skills one has comes from the client's data (see <see cref="Content"/>), like the area, the time and the buffs of each
/// hit. Where a hit lands is decided when it lands: whoever has left the area by then is not hit. How often each kind comes is our own choice.
/// </summary>
sealed partial class Fight
{
    /// <summary>How long an enemy waits before it uses an attack of this kind again, in milliseconds. Its usual attack does not rest.</summary>
    static readonly Dictionary<string, int> Rests = new() { ["heavy"] = 8000, ["area"] = 11000, ["combo"] = 14000, ["ranged"] = 5000, ["basic"] = 0 };
    // For bodies without moves of their own: the basic attack most monsters share.
    static readonly Combat.Attack Plain = new(2154, "basic", 0, 1500, Reach, 1);
    static readonly Combat.Hit[] PlainHits = [new(13860663, 300, 1, 0, 0, 1, 1)];
    // Bosses: the time between two skills, and the share of health from which on they hurry.
    const int Pause = 3500;
    const double Rage = 0.3;
    const double Body = 60; // half the width of someone, guessed
    const double Follow = 250; // how much further away a target may be when a hit meant for it alone lands

    void Act(Enemy e, long now)
    {
        var target = e.Attackers.Select(pid => (Pid: pid, At: where(pid))).Where(t => t.At?.Scene == e.Scene)
            .Select(t => (t.Pid, At: t.At!, Way: Way(e.Npc, t.At!.X, t.At.Y))).OrderByDescending(t => e.Npc.Boss ? e.Threat.GetValueOrDefault(t.Pid) * (t.Pid == e.Aim ? 1.1 : 1) : 0).ThenBy(t => t.Way).FirstOrDefault();
        if (target.At is null || Way(e.Home, target.At.X, target.At.Y) > Leash) // nobody left to fight: home, healed
        {
            e.Calm();
            Buffs.Clear(e.Npc.Uid);
            TurnTo(e, 0);
            e.Hp = e.MaxHp;
            Walk(e, e.Home.X, e.Home.Y, e.Home.Z, double.MaxValue);
            frameToViewers(e.Scene, e.Npc.Uid, World.SyncUpdate, World.Health(e.Npc.Uid, 1, false));
            return;
        }
        TurnTo(e, target.Pid);
        var attacks = Combat.AttacksOf(e.Npc.Tid) is { Length: > 0 } own ? own : [Plain];
        if (Choose(e, attacks, target.Way, now) is not { } attack)
        {
            if (Buffs.IsRooted(e.Npc.Uid)) return;
            double part = (target.Way - attacks[0].Reach * 0.6) / target.Way;
            Walk(e, e.Npc.X + (target.At.X - e.Npc.X) * part, e.Npc.Y + (target.At.Y - e.Npc.Y) * part, target.At.Z, Speed * ActEvery / 1000 * (Buffs.IsSlowed(e.Npc.Uid) ? Slow : 1));
            return;
        }
        if (attack.Whom == 1)
        {
            var all = Fighters(e);
            if (all.Length > 0 && all[Random.Shared.Next(all.Length)] is var any && where(any) is { } there) target = (any, there, Way(e.Npc, there.X, there.Y));
        }
        e.Npc = e.Npc with { Face = (float)(Math.Atan2(target.At.Y - e.Npc.Y, target.At.X - e.Npc.X) * 180 / Math.PI) };
        var at = new Place(e.Map, e.Npc.X, e.Npc.Y, e.Npc.Z, e.Npc.Face);
        frameToViewers(e.Scene, target.Pid, World.MoveCombat, World.Casting(e.Npc.Uid, at, attack.Skill, target.Pid, target.At));
        e.NextAct = now + Math.Max(ActEvery, attack.Lasts + 200); // it stands still until the move is over
        long life = e.Life;
        var gives = Combat.GivesOf(attack.Skill).ToList();
        foreach (var hit in attack == Plain ? PlainHits : Combat.HitsOf(attack.Skill)?.Hits ?? (attack.Strength > 0 ? PlainHits : []))
        {
            var with = gives.Find(g => g.Id == hit.Id && g.Time == hit.Time);
            if (with is not null) gives.Remove(with);
            _ = Later(attack.Sing + Math.Clamp(hit.Time, 0, 10000), () => Land(e, life, target.Pid, at, target.At, attack, hit, with));
        }
        foreach (var give in gives) _ = Later(attack.Sing + Math.Clamp(give.Time, 0, 10000), () => Land(e, life, target.Pid, at, target.At, attack, null, give));
    }

    /// <summary>The next attack: a special one if it has rested and reaches the target, otherwise the usual one. None if the target is too far away.</summary>
    static Combat.Attack? Choose(Enemy e, Combat.Attack[] attacks, double way, long now)
    {
        if (e.Npc.Boss) return Skill(e, attacks, way, now);
        foreach (var a in attacks[1..])
        {
            // At the beginning of a fight none is ready.
            if (!e.Rested.TryGetValue(a.Skill, out long ready)) e.Rested[a.Skill] = ready = now + Rests[a.Kind] / 2;
            if (ready > now || way > a.Reach) continue;
            e.Rested[a.Skill] = now + Rests[a.Kind];
            return a;
        }
        return way <= attacks[0].Reach ? attacks[0] : null;
    }

    /// <summary>A boss: of the skills of this difficulty and phase the one that has waited longest. With little health left they come faster.</summary>
    public static Combat.Attack? Skill(Enemy e, Combat.Attack[] attacks, double way, long now)
    {
        double part = e.Hp / e.MaxHp, haste = part < Rage ? 0.7 : 1;
        if (now >= e.NextSpecial)
        {
            Combat.Attack? next = null;
            long since = long.MaxValue;
            foreach (var a in attacks[1..])
            {
                if (part > a.Below || e.Npc.Mode != 0 && a.Modes is { Length: > 0 } && !a.Modes.Contains(e.Npc.Mode)) continue;
                // In the order of the book. What a new phase brings comes soon.
                if (!e.Rested.TryGetValue(a.Skill, out long ready)) e.Rested[a.Skill] = ready = a.Below < 1 ? now - 1 : now + Pause + e.Rested.Count * 500;
                if (ready <= now && ready < since && way <= a.Reach) (next, since) = (a, ready);
            }
            if (next is not null)
            {
                e.Rested[next.Skill] = now + (long)((next.Rest > 0 ? next.Rest : Rests[next.Kind]) * haste);
                e.NextSpecial = now + next.Lasts + (long)(Pause * haste);
                return next;
            }
        }
        return way <= attacks[0].Reach ? attacks[0] : null;
    }

    /// <summary>Everybody the enemy fights.</summary>
    long[] Fighters(Enemy e) => [.. e.Attackers.Where(pid => !_fallen.ContainsKey(pid) && where(pid) is { } p && p.Scene == e.Scene && Way(e.Home, p.X, p.Y) <= Leash)];

    /// <summary>The players see whom an enemy goes for.</summary>
    void TurnTo(Enemy e, long pid)
    {
        if (e.Aim == pid) return;
        e.Aim = pid;
        frameToViewers(e.Scene, e.Npc.Uid, World.SyncUpdate, World.Aim(e.Npc.Uid, pid));
    }

    /// <summary>One hit of an attack lands, or its buffs come. Areas hit everybody who fights, attacks from afar around the place the target had at the start.</summary>
    void Land(Enemy e, long life, long target, Place at, Place aim, Combat.Attack attack, Combat.Hit? hit, Combat.Give? give)
    {
        var fell = new List<(long, long)>();
        lock (_lock)
        {
            if (e.Dead || e.Life != life || Buffs.IsHelpless(e.Npc.Uid)) return;
            if (hit is null && give!.Self) { Bless(e.Npc.Uid, e.Npc.Uid, give.Buffs); return; }
            if (hit is null && !give!.Enemies) return; // helping other enemies is not built yet
            var (shape, a, b, most) = hit is null ? (give!.Shape, give.A, give.B, give.Max) : (hit.Shape, hit.A, hit.B, hit.Max);
            var struck = attack.Whom == 2 && shape is not (2 or 3 or 4 or 6) ? Fighters(e) : Struck(e, target, attack.Kind == "ranged" && shape == 2 ? aim : at, attack.Reach, shape, a, b, most);
            double each = attack.Shared ? 1.0 / Math.Max(1, struck.Length) : 1;
            foreach (long pid in struck)
            {
                if (hit is not null && Buffs.Allows(pid, hit.Unless)) Hurt(pid, e.Npc.Uid, Stats.EnemyBlow(e.Npc.Level) * e.Npc.Power * each * Buffs.AttackOf(e.Npc.Uid) * attack.Strength * hit.Ratio, hit.Pure, attack.Skill, hit.Id, false, fell);
                if (give is { Enemies: true } && !_fallen.ContainsKey(pid) && Buffs.Allows(pid, give.Unless)) Bless(pid, e.Npc.Uid, give.Buffs);
            }
        }
        foreach (var (pid, death) in fell) playerDied(pid, death, true);
    }

    long[] Struck(Enemy e, long target, Place at, double reach, int shape, double a, double b, int most)
    {
        if (shape is not (2 or 3 or 4 or 6))
            return e.Attackers.Contains(target) && !_fallen.ContainsKey(target) && where(target) is { } there && there.Scene == e.Scene && Way(e.Npc, there.X, there.Y) <= reach + Follow ? [target] : [];
        return [.. playersOn(e.Scene).Where(pid => !_fallen.ContainsKey(pid) && (e.Attackers.Contains(pid) || _players.ContainsKey(pid)) && where(pid) is { } p && p.Scene == e.Scene && Covers(at, p.X, p.Y, p.Z, shape, a, b))
            .OrderByDescending(pid => pid == target).Take(Math.Clamp(most, 1, 100))];
    }

    /// <summary>Whether someone stands in the area of a hit: 2 a circle, 3 a sector (radius, angle), 4 or 6 a box in front (length, width).</summary>
    public static bool Covers(Place at, double x, double y, double z, int shape, double a, double b)
    {
        double face = at.Face * Math.PI / 180, dx = x - at.X, dy = y - at.Y, way = Math.Sqrt(dx * dx + dy * dy);
        if (Math.Abs(z - at.Z) > 500) return false;
        double front = dx * Math.Cos(face) + dy * Math.Sin(face), side = Math.Abs(-dx * Math.Sin(face) + dy * Math.Cos(face));
        return shape is 4 or 6 ? front >= -Body && front <= a + Body && side <= b / 2 + Body
            : way <= a + Body && (shape == 2 || way < Body || b >= 360 || Math.Acos(Math.Clamp(front / way, -1, 1)) * 180 / Math.PI <= b / 2 + 10);
    }

    /// <summary>A player loses health: first the armour, then the shields take their part. Called with the lock held, the caller reports the fallen after it.</summary>
    void Hurt(long pid, long from, double mean, bool pure, int source, int effect, bool buff, List<(long Pid, long Death)> fell)
    {
        if (_fallen.ContainsKey(pid) || where(pid) is not { } at) return;
        var stats = statsOf(pid);
        Halt(pid);
        var (damage, critical) = Damage(mean * (pure ? 1 : 1 - stats.Reduction) * Buffs.Through(pid), EnemyCritical);
        var p = Fighting(pid, Environment.TickCount64);
        var absorbed = Buffs.Absorb(pid, damage);
        damage = Math.Min(damage - absorbed.Sum(s => s.Amount), Math.Ceiling(p.Part * stats.Health));
        p.Part = Math.Max(0, p.Part - damage / stats.Health);
        messageToViewers(at.Scene, pid, World.HitMessage(from, pid, damage, source, effect, critical, buff, absorbed));
        if (p.Part <= 0) { fell.Add((pid, MarkFallen(pid, at.Scene, true))); return; }
        frameToViewers(at.Scene, pid, World.SyncUpdate, World.Health(pid, p.Part, true));
        if (absorbed.Length > 0) Pace(pid);
    }

    /// <summary>Gives buffs to a player or an enemy.</summary>
    void Bless(long owner, long from, Combat.Given[] buffs)
    {
        // Nobody holds a boss.
        bool firm = _enemies.TryGetValue(owner, out var e) && e.Npc.Boss && from != owner;
        foreach (var b in buffs) if (!firm || Combat.BuffOf(b.Buff) is not { Control: not 0 }) Buffs.Give(owner, b.Buff, b.Stack, b.Lasts, from);
        if (!_enemies.ContainsKey(owner)) Pace(owner);
    }

    /// <summary>A buff does what it does again and again: damage, healing, qi or more buffs.</summary>
    void Pulse(long owner, long from, int tid, Combat.Beat beat, List<(Enemy, long[])> died, List<(long, long)> fell)
    {
        var enemy = _enemies.GetValueOrDefault(owner);
        if (enemy is { Dead: true } || _fallen.ContainsKey(owner)) return;
        if (beat.Gives.Length > 0) Bless(owner, from, beat.Gives);
        if (beat.Resource < 0) return;
        var giver = _enemies.GetValueOrDefault(from);
        if (giver is null && where(from) is null) return; // whoever gave it has left the game
        var stats = giver is null ? statsOf(from) : null;
        double attack = giver is null ? stats!.Attack * stats.Power : Stats.EnemyBlow(giver.Npc.Level) * giver.Npc.Power;
        if (beat.Resource == 0)
        {
            double mean = beat.Amount + attack * Buffs.AttackOf(from) * beat.Ratio;
            if (enemy is null) Hurt(owner, from, mean, beat.Pure, tid, beat.Id, true, fell);
            else if (giver is null) Wound(enemy, from, stats!, mean, beat.Pure, tid, beat.Id, true, died);
            return;
        }
        if (enemy is not null) return;
        if (beat.Resource == 1)
            Heal(owner, (int)Math.Round(beat.Amount + Of(beat.Property, stats, owner) * beat.Ratio), from, tid, beat.Id, true);
        else if (resourcesOf(owner) is { } r)
        {
            r.Gain(beat.Resource == 5, beat.Amount, beat.Property is 13 or 14 or 305 or 1011 ? beat.Ratio : 0);
            frameToPlayer(owner, World.SyncUpdate, World.Resource(owner, r));
        }
    }

    /// <summary>What a share is taken of: 11 the health of the one who helps, 1001 of the one who is helped, 95 the healing value, taken as strong as the attack.</summary>
    double Of(int property, Stats? from, long whom) => property switch { 11 => from?.Health ?? 0, 1001 => statsOf(whom).Health, 95 => from?.Attack ?? 0, _ => 0 };

    /// <summary>An enemy loses health. Called with the lock held, the caller passes the dead to <see cref="Bury"/> after it.</summary>
    void Wound(Enemy e, long pid, Stats stats, double mean, bool pure, int source, int effect, bool buff, List<(Enemy, long[])> died)
    {
        // The order of the client's combat/compute_result_system: amount plus share of the attack, then the defence, then a critical hit.
        mean *= Buffs.Through(e.Npc.Uid) * (pure ? 1 : 1 - Math.Max(0, Stats.EnemyDefence(e.Npc.Level) - Buffs.Sum(e.Npc.Uid, Buffs.Armor)));
        double chance = Stats.BaseCritical + (stats.Critical - Stats.BaseCritical) * (1 + Buffs.Sum(pid, Buffs.CriticalLevel));
        var (damage, critical) = Damage(mean, chance, Buffs.Sum(pid, Buffs.CriticalBonus));
        damage = Math.Min(damage, e.Hp);
        e.Hp -= damage;
        e.Threat[pid] = e.Threat.GetValueOrDefault(pid) + damage;
        messageToViewers(e.Scene, pid, World.HitMessage(pid, e.Npc.Uid, damage, source, effect, critical, buff));
        frameToViewers(e.Scene, e.Npc.Uid, World.SyncUpdate, World.Health(e.Npc.Uid, e.Hp / e.MaxHp, !e.Dead));
        if (!e.Dead) return;
        died.Add((e, [.. e.Attackers]));
        e.Life++;
        e.Calm();
        TurnTo(e, 0);
        Buffs.Clear(e.Npc.Uid);
    }

    void Bury(List<(Enemy Enemy, long[] By)> died)
    {
        foreach (var (e, by) in died)
        {
            killed(e, by);
            _ = Later(CorpseTime, () => frameToViewers(e.Scene, e.Npc.Uid, World.SyncLeave, World.Leave([e.Npc.Uid])));
            if (e.Returns) _ = Later(e.Npc.Boss ? Config.Now.Bosses.ReturnMinutes * 60_000 : ReturnTime, () => { lock (_lock) { e.Hp = e.MaxHp; e.Npc = e.Home; } Returned?.Invoke(e); });
        }
    }

    readonly Dictionary<long, double> _shields = []; // what the clients know
    /// <summary>Tells everybody when the shields of a player have changed.</summary>
    void Cover(long pid)
    {
        double left = Buffs.ShieldOf(pid);
        if (left == _shields.GetValueOrDefault(pid)) return;
        if (left == 0) _shields.Remove(pid); else _shields[pid] = left;
        if (where(pid) is { } at) frameToViewers(at.Scene, pid, World.SyncUpdate, World.Shield(pid, left));
    }
}
