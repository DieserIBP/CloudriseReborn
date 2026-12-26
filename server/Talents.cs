namespace CloudriseReborn;

/// <summary>
/// The talents of the skill book: in each row the player picks one of two or three passives or skills, for each way of fighting (mastery) and each of
/// its five configurations. The rows, the levels and what a passive changes come from the client's tables. What passives do in scripts is not built.
/// </summary>
static class Talents
{
    /// <summary>Client: choose (row, option, mastery, configuration), look at another player's. Server: chosen, another player's, passive added, removed, all of them.</summary>
    public const int Choose = 35, Look = 436, Chosen = 326, Theirs = 526, Add = 448, Remove = 72, All = 310;
    /// <summary>prop_combat_skills, and what is chosen: [mastery][configuration][row] = option. The latter is also the key in the saved preferences.</summary>
    public const int Skills = 490, Property = 494;
    public const int Masteries = 2, Configurations = 5;
    const int Active = 1; // changing the way of fighting is not built yet

    /// <summary>What a new character has, and everything that is saved, in the form the client expects.</summary>
    public static LuaTable Of(LuaTable? actor)
    {
        var saved = (actor?[IStorage.PreferenceKey] as LuaTable)?[(long)Property] as LuaTable;
        return new([.. Enumerable.Range(0, Masteries).Select(m => (object?)new LuaTable([.. Enumerable.Range(0, Configurations).Select(c =>
        {
            var chosen = new LuaTable();
            if (saved?.Array.ElementAtOrDefault(m) is LuaTable way && way.Array.ElementAtOrDefault(c) is LuaTable rows)
                foreach (var (row, option) in rows.Hash) if (row is long && option is long) chosen.Set(row, option);
            return (object?)chosen;
        })]))]);
    }

    public static LuaTable With(LuaTable talents, int mastery, int configuration, long row, long option)
    {
        var next = new LuaTable([.. talents.Array.Select(m => (object?)new LuaTable([.. ((LuaTable)m!).Array]))]);
        var way = (LuaTable)next.Array[mastery - 1]!;
        way.Array[configuration - 1] = PlayerPreferences.With((LuaTable)way.Array[configuration - 1]!, row, option);
        return next;
    }

    public static bool IsActive(int mastery, int configuration) => mastery == Active && configuration == 1;

    /// <summary>The options that count at the moment.</summary>
    public static IEnumerable<Combat.Option> Picked(int vocation, LuaTable talents)
    {
        foreach (var (row, option) in ((LuaTable)((LuaTable)talents.Array[Active - 1]!).Array[0]!).Hash)
            if (row is long id && option is long n && Combat.TalentOf((int)id) is { } t && t.Vocation == vocation && n >= 1 && n <= t.Options.Length) yield return t.Options[n - 1];
    }

    /// <summary>The skills a character can use, with those from its talents.</summary>
    public static LuaTable Known(int vocation, LuaTable talents)
    {
        var known = Combat.Learned(vocation, false);
        foreach (var o in Picked(vocation, talents)) if (!o.Passive) known.Set(o.Id, 1);
        return known;
    }

    public static int[] Passives(int vocation, LuaTable talents) => [.. Combat.PassivesOf(vocation).Concat(Picked(vocation, talents).Where(o => o.Passive).Select(o => o.Id)).Distinct()];

    /// <summary>Message 310 for the own player: all of its passives.</summary>
    public static LuaTable List(int[] passives) => new([.. passives.Select(id => (object?)new LuaTable().Set("passive_skill_id", id).Set("lv", 1))]);
}

/// <summary>What the passives of a character change in its skills.</summary>
sealed class Perks(int[] passives)
{
    readonly Combat.Mod[] _mods = [.. passives.SelectMany(p => Combat.PassiveOf(p)?.Mods ?? [])];
    public readonly Combat.Change[] Changes = [.. passives.SelectMany(p => Combat.PassiveOf(p)?.Changes ?? [])];
    public static readonly Perks None = new([]);

    double Of(bool effect, int id, string prop, double value)
    {
        foreach (var m in _mods)
            if (m.Effect == effect && m.Id == id && m.Prop == prop) value = m.How switch { "abs" => value + m.Value, "per" => value * (1 + m.Value), "overwrite" => m.Value, _ => value };
        return Math.Max(0, value);
    }

    public int Cooldown(int skill) => (int)Of(false, skill, "cd", Combat.CooldownOf(skill));
    public Combat.Charge? Charge(int skill) => Combat.ChargeOf(skill) is { } c ? c with { Time = Math.Max(1000, (int)Of(false, skill, "charging_time", c.Time)) } : null;
    public Combat.Cost[] Costs(int skill) => _mods.Length == 0 ? Combat.CostsOf(skill) : [.. Combat.CostsOf(skill).Select(c => c with { Value = Of(false, skill, "cost_point_value", c.Value) })];
    public Combat.Hit Hit(int skill, Combat.Hit h) => _mods.Length == 0 ? h : h with
    {
        Ratio = Of(true, h.Id, "ratio1", h.Ratio) * Of(false, skill, "damage_ratio", 1), Amount = Of(true, h.Id, "basic_value", h.Amount) * Of(false, skill, "damage_ratio", 1),
        A = Of(true, h.Id, "range_param1", h.A), Max = (int)Of(true, h.Id, "max_effected", h.Max),
    };
    public Combat.Gain Gain(Combat.Gain g) => _mods.Length == 0 ? g : g with { Ratio = Of(true, g.Id, "ratio1", g.Ratio), Amount = Of(true, g.Id, "basic_value", g.Amount), Max = (int)Of(true, g.Id, "max_effected", g.Max) };
}
