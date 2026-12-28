namespace CloudriseReborn;

/// <summary>
/// The Astral Essence, which the client's scripts call "galaxy": star maps on which a character spends its Astral Points. Each way of fighting has one, and each of
/// its five configurations can light other stars. The stars, what they cost and what they give come from the client's table "galaxy". What some of them do is in no
/// table (prop_num_galaxy_1 to _69): a program of the game does it, so these only count while the programs run, see <see cref="Fight"/>.
/// </summary>
static class Astral
{
    /// <summary>From the client: light a star, look at the star maps of somebody else.</summary>
    public const int Light = 408, Look = 270;
    /// <summary>To the client: all star maps, the stars that are lit now, the star maps of somebody else.</summary>
    public const int All = 369, Lit = 564, Theirs = 505;
    /// <summary>prop_sys_galaxy_point_total and _used, and prop_base_lv_galaxy, the level of the Astral Essence.</summary>
    public const int Total = 452, Used = 453, Level = 345;
    /// <summary>prop_switch_paragon: without it the menu does not show the star map, and its key does nothing.</summary>
    public const int Switch = 1023;
    /// <summary>Where the settings of the character keep its stars, the number is that of the message.</summary>
    public const long Key = All;
    /// <summary>prop_num_galaxy_1 is property 695 and so on.</summary>
    public const int FirstSpecial = 695, LastSpecial = 763;
    const string Special = "prop_num_galaxy_";

    /// <summary>One star. For each of its levels: the points it costs, the level the character needs, and what it gives in all.</summary>
    public sealed record Star(int Id, int[] Parents, int[] Costs, int[] Levels, Dictionary<string, double>[] Gains);
    /// <summary>
    /// Maps by class and way of fighting (1 or 2). Programs: the passives that do what a special property says. Renown and Record: the highest rank in dungeons and
    /// in duels that a star asks for. Nobody can gain these ranks here, so everybody has them: the client would keep such a star dark.
    /// </summary>
    public sealed record File(Dictionary<int, Dictionary<int, Star[]>> Maps, Dictionary<string, int[]> Programs, int Renown = 1, int Record = 1);

    public const string FileName = "astral.json";
    static readonly Lazy<File> _file = new(() => Content.Bytes(FileName) is null ? new([], []) : Content.Load<File>(FileName));
    static File? _other;
    static File Data => _other ?? _file.Value;
    /// <summary>Only for the self test, which has no tables of the client.</summary>
    internal static void Replace(File? file) => _other = file;

    /// <summary>prop_base_lv_pve and prop_base_lv_pvp of the own character.</summary>
    public static (int Renown, int Record) Ranks => (Math.Max(1, Data.Renown), Math.Max(1, Data.Record));

    public static IReadOnlyList<Star> MapOf(int vocation, int mastery) => Data.Maps.GetValueOrDefault(vocation)?.GetValueOrDefault(mastery) ?? [];
    static Star? Of(int vocation, int mastery, int id) => MapOf(vocation, mastery).FirstOrDefault(s => s.Id == id);

    // ---- Points ----

    /// <summary>
    /// The points a level has brought up to now. In the original there were 5 on the first 36 levels, 18 on the next 36 and one for the level after that.
    /// On which levels exactly is our own: from level 13 on, where the client's quests open the star map, and then on every second one.
    /// </summary>
    public static int PointsAt(int level)
    {
        int shown = level - Levels.First + 1;
        return new[] { 13, 19, 25, 31, 36 }.Count(l => shown >= l) + Math.Clamp((shown - 36) / 2, 0, 18) + (shown >= 73 ? 1 : 0);
    }

    /// <summary>
    /// The level of the Astral Essence: each one is a point. The client knows 74. In the original they came with experience from changing goals, which is not in the client.
    /// Our own rule: one for the first victory over every boss of a dungeon.
    /// </summary>
    const int MostFromBosses = 74;
    public static int BossPoints(LuaTable? preferences) => preferences?[Key] is LuaTable own && own["points"] is long n ? (int)Math.Clamp(n, 0, 10_000) : 0;
    public static int PointsOf(LuaTable? preferences, int level) => PointsAt(level) + BossPoints(preferences);

    /// <summary>The settings with the point for a boss, null if there is none for it any more. Stop: which boss of the dungeon.</summary>
    public static LuaTable? Won(LuaTable? preferences, int map, int stop)
    {
        var own = preferences?[Key] as LuaTable;
        var won = own?["won"] as LuaTable;
        long id = map * 100L + stop;
        if (won?[id] is not null || BossPoints(preferences) >= MostFromBosses) return null;
        return PlayerPreferences.With(PlayerPreferences.With(own, "won", PlayerPreferences.With(won, id, 1L)), "points", BossPoints(preferences) + 1L);
    }

    public static LuaTable WithBossPoints(LuaTable? preferences, int points) => PlayerPreferences.With(preferences?[Key] as LuaTable, "points", (long)points);

    /// <summary>For the client: how many points somebody has at each level.</summary>
    static LuaTable LevelPoints()
    {
        var t = new LuaTable();
        for (int level = 1; level <= Levels.Last; level++) t.Set((long)level, (long)PointsAt(level));
        return t;
    }

    // ---- Stars ----

    static LuaTable? Saved(LuaTable? preferences, int mastery, int configuration) => ((preferences?[Key] as LuaTable)?[(long)mastery] as LuaTable)?[(long)configuration] as LuaTable;

    /// <summary>The stars that are lit, with their levels. Only what is on the map counts.</summary>
    public static Dictionary<int, int> LitOn(int vocation, LuaTable? preferences, int mastery, int configuration)
    {
        var lit = new Dictionary<int, int>();
        foreach (var (id, level) in Saved(preferences, mastery, configuration)?.Hash ?? [])
            if (id is long star && level is long n and > 0 && Of(vocation, mastery, (int)star) is { } s) lit[s.Id] = (int)Math.Min(n, s.Costs.Length);
        return lit;
    }

    /// <summary>Those that count now: of the way of fighting and its configuration in use.</summary>
    public static Dictionary<int, int> LitNow(int vocation, LuaTable? preferences) =>
        (int)Combat.MasteryOf(preferences) + 1 is var mastery ? LitOn(vocation, preferences, mastery, Combat.ConfigurationOf(preferences, mastery)) : [];

    public static int Spent(int vocation, int mastery, Dictionary<int, int> lit) => lit.Sum(l => Of(vocation, mastery, l.Key)!.Costs.Take(l.Value).Sum());
    public static int SpentNow(int vocation, LuaTable? preferences) => Spent(vocation, (int)Combat.MasteryOf(preferences) + 1, LitNow(vocation, preferences));

    /// <summary>
    /// A click on a star lights the way to it: the client shows it from the last lit star on, always along the first star in front of each.
    /// Null if the points or the level are not enough. Otherwise what is new.
    /// </summary>
    public static List<(int Id, int Level)>? Way(int vocation, int mastery, Dictionary<int, int> lit, int star, int points, int level)
    {
        if (Of(vocation, mastery, star) is not { } goal) return null;
        var way = new List<(int Id, int Level)>();
        int cost = 0;
        for (var s = goal; s is not null;)
        {
            int next = lit.GetValueOrDefault(s.Id) + 1;
            if (way.Count > 200 || way.Any(w => w.Id == s.Id) || next > s.Costs.Length || s.Levels.ElementAtOrDefault(next - 1) > level) return null;
            cost += s.Costs[next - 1];
            way.Insert(0, (s.Id, next));
            // One lit star in front is enough, whichever it is
            s = s.Parents.Length == 0 || lit.ContainsKey(s.Id) || s.Parents.Any(lit.ContainsKey) ? null : Of(vocation, mastery, s.Parents[0]);
        }
        return cost <= points - Spent(vocation, mastery, lit) ? way : null;
    }

    /// <summary>The settings with these stars of one configuration, null for none.</summary>
    public static LuaTable With(LuaTable? preferences, int mastery, int configuration, Dictionary<int, int>? lit)
    {
        var own = preferences?[Key] as LuaTable;
        LuaTable? stars = null;
        if (lit is { Count: > 0 }) { stars = new(); foreach (var (id, level) in lit) stars.Set((long)id, (long)level); }
        return PlayerPreferences.With(own, (long)mastery, PlayerPreferences.With(own?[(long)mastery] as LuaTable, (long)configuration, stars));
    }

    /// <summary>What the lit stars give together, by the name of the property.</summary>
    public static Dictionary<string, double> Gains(int vocation, LuaTable? preferences)
    {
        var sum = new Dictionary<string, double>();
        int mastery = (int)Combat.MasteryOf(preferences) + 1;
        foreach (var (id, level) in LitNow(vocation, preferences))
            foreach (var (prop, value) in Of(vocation, mastery, id)!.Gains.ElementAtOrDefault(level - 1) ?? []) sum[prop] = sum.GetValueOrDefault(prop) + value;
        return sum;
    }

    /// <summary>The number of a special property and the passives whose programs do what it says.</summary>
    public static IEnumerable<(int Property, double Value, int[] Passives)> Specials(Dictionary<string, double> gains) =>
        from g in gains
        where g.Key.StartsWith(Special, StringComparison.Ordinal) && int.TryParse(g.Key[Special.Length..], out int n) && n >= 1 && n <= LastSpecial - FirstSpecial + 1
        select (FirstSpecial - 1 + int.Parse(g.Key[Special.Length..]), g.Value, Data.Programs.GetValueOrDefault(g.Key) ?? []);

    // ---- For the client ----

    static LuaTable Distribution(int vocation, LuaTable? preferences, int mastery, int configuration)
    {
        var stars = new LuaTable();
        foreach (var (id, level) in LitOn(vocation, preferences, mastery, configuration)) stars.Set((long)id, (long)level);
        return new LuaTable().Set("lv", 0L).Set("exp", 0L).Set("distribution", stars);
    }

    /// <summary>The star maps by way of fighting and configuration, as messages 369 and 505 have them. Every star counts as unlocked.</summary>
    public static LuaTable Whole(int vocation, LuaTable? preferences)
    {
        var all = new LuaTable();
        var open = new LuaTable();
        for (int mastery = 1; mastery <= 2; mastery++)
        {
            var configurations = new LuaTable();
            for (int k = 1; k <= Combat.Configurations; k++) configurations.Set((long)k, Distribution(vocation, preferences, mastery, k));
            all.Set((long)mastery, configurations);
            var stars = new LuaTable();
            foreach (var s in MapOf(vocation, mastery)) stars.Set((long)s.Id, (1L << s.Costs.Length) - 1);
            open.Set((long)mastery, stars);
        }
        return all.Set("unlocks", open).Set("level_points", LevelPoints());
    }
}
