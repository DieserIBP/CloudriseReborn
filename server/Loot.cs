using System.Text.Json;
using System.Text.RegularExpressions;

namespace CloudriseReborn;

/// <summary>
/// How often enemies drop what. Which items the enemies of the client's list can drop stands in its tables (<see cref="Items.LootOf"/>).
/// How often, how many, and what every other enemy drops ran on the server of the original game: these are our own rules,
/// and the owner of the server changes them in data/loot.json.
/// </summary>
sealed class Loot
{
    public const string FileName = "loot.json";

    /// <summary>Chance in percent, and how many of the item.</summary>
    public sealed record Rule
    {
        public double Chance { get; init; }
        public int Min { get; init; } = 1;
        public int Max { get; init; } = 1;
    }

    /// <summary>One line of an own list.</summary>
    public sealed record Entry
    {
        public int Item { get; init; }
        public double Chance { get; init; }
        public int Min { get; init; } = 1;
        public int Max { get; init; } = 1;
    }

    /// <summary>Enemies for which the client lists loot: one item of the list.</summary>
    public Rule Listed { get; init; } = new() { Chance = 30 };
    /// <summary>The bosses of dungeons and their chests: one item of the list. A file from before this rule has it too.</summary>
    public Rule Boss { get; init; } = new() { Chance = 100 };
    // Estimates, per eligible player. Completion rewards have a separate roll.
    public Rule Gear { get; init; } = new() { Chance = 50 };
    public Rule Completion { get; init; } = new() { Chance = 100 };
    public Rule Extra { get; init; } = new() { Chance = 5 };
    /// <summary>All other enemies: a healing potion that fits their level.</summary>
    public Rule Common { get; init; } = new() { Chance = 10 };
    /// <summary>Own lists by enemy number. They replace all rules above, every line is rolled by itself.</summary>
    public Dictionary<int, Entry[]> Enemies { get; init; } = [];

    /// <summary>How long a group has for a roll, and its leader for assigning a find.</summary>
    public int RollSeconds { get; init; } = 60;
    public int AssignSeconds { get; init; } = 120;

    /// <summary>What the running server uses.</summary>
    public static Loot Now { get; set; } = new();

    static bool Happens(double percent, double factor) => Random.Shared.NextDouble() * 100 < percent * factor;
    static int Many(int min, int max) => Random.Shared.Next(min, max + 1);

    /// <summary>
    /// What one defeated enemy leaves. Only items that somebody can use (<paramref name="usable"/>).
    /// The factor is the rate of the server, and the bonus of a group.
    /// </summary>
    public List<(int Tid, int Count)> Roll(int map, int enemy, int level, Func<int, bool> usable, double factor, int difficulty = 0, bool boss = false)
    {
        List<(int, int)> result = [];
        if (Enemies.TryGetValue(enemy, out var own))
        {
            foreach (var e in own)
                if (usable(e.Item) && Happens(e.Chance, factor)) result.Add((e.Item, Many(e.Min, e.Max)));
            return result;
        }
        var listed = Items.LootOf(boss ? Items.LootMap(map, enemy) : map, enemy, difficulty);
        var (rule, pool) = listed.Length > 0 ? (boss ? Boss : Listed, listed) : (Common, Items.CommonLoot(level));
        int[] can = [.. pool.Where(usable)];
        if (can.Length > 0 && Happens(rule.Chance, factor)) result.Add((can[Random.Shared.Next(can.Length)], Many(rule.Min, rule.Max)));
        return result;
    }

    // Server local time, like guild resets. The period is the day on which the current window began.
    internal static long Period(int refresh, DateTime local)
    {
        if (refresh is not (1 or 2 or 3)) return 0;
        var day = DateOnly.FromDateTime(local.AddHours(-6));
        int start = refresh == 2 ? (int)DayOfWeek.Thursday : (int)DayOfWeek.Sunday;
        return day.DayNumber - (refresh == 1 ? 0 : ((int)day.DayOfWeek - start + 7) % 7);
    }

    // One personal draw. The book supplies the source and item_source the candidates.
    // Keep equipment, upgrade materials and optional finds independent.
    public List<(int Tid, int Count)> Personal(int map, int mode, int source, int vocation, double factor)
    {
        var dungeon = Dungeons.All[map];
        var rules = dungeon.Modes[mode];
        if (Enemies.ContainsKey(source)) return Roll(map, source, rules.Level, id => Items.For(id, vocation), factor, mode, true);
        bool completion = dungeon.Rewards.Any(c => c.Tid == source);
        var pool = Items.ExactLoot(map, source, mode).Where(id => Items.For(id, vocation)).ToArray();
        List<(int Tid, int Count)> result = [];
        void Add(int id, Rule rule)
        {
            if (id > 0 && Happens(rule.Chance, factor)) result.Add((id, Many(rule.Min, rule.Max)));
        }
        static int Pick(int[] ids) => ids.Length == 0 ? 0 : ids[Random.Shared.Next(ids.Length)];
        static bool Material(int id) => id is >= 67109129 and <= 67109134 or >= 67116965 and <= 67116968
            or 16780285 or 16780288 or 16780289 or 16780292 or 16788387 or 16789719;
        static bool Progression(int id) => Items.IsEquip(id) || Items.UseOf(id)?.Gear > 0 || id is 16789551 or 16789552;
        if (rules.Token > 0 && !completion) Add(rules.Token, Boss);
        else if (!rules.Practice) Add(Pick([.. pool.Where(Material)]), Boss);
        if (rules.Gear > 0)
        {
            int award = Pick([.. pool.Where(id => Items.UseOf(id)?.Gear == rules.Gear || id is 16789551 or 16789552)]);
            if (award == 0) award = Equips.FromPool(pool.Where(Items.IsEquip), vocation, rules.Gear);
            Add(award, completion ? Completion : Gear);
        }
        // Some normal lists only have glazed stones in place of a runestone.
        static bool Stone(int id) => id is >= 67110401 and <= 67110404 or 67110414;
        bool stones = rules.Gear > 0 && !pool.Any(Material);
        if (stones) Add(Pick([.. pool.Where(Stone)]), Boss);
        Add(Pick([.. pool.Where(id => !Material(id) && !Progression(id) && !(stones && Stone(id)))]), Extra);
        return result;
    }

    static readonly JsonSerializerOptions Format = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow };

    /// <summary>Throws <see cref="InvalidDataException"/> with a text for the owner if something is wrong.</summary>
    public static Loot Parse(string text)
    {
        Loot loot;
        try { loot = JsonSerializer.Deserialize<Loot>(Regex.Replace(text, @"(?m)^\s*//.*$", ""), Format) ?? throw new JsonException("empty"); }
        catch (JsonException e) { throw new InvalidDataException($"{FileName} cannot be read{(e.LineNumber is { } line ? $", line {line + 1}" : "")}: {e.Message}"); }
        static bool Fine(double chance, int min, int max) => chance is >= 0 and <= 100 && min >= 1 && max >= min && max <= 1000;
        if (loot.Listed is not { } a || loot.Common is not { } b || loot.Boss is not { } c || !Fine(c.Chance, c.Min, c.Max) || loot.Gear is not { } d || !Fine(d.Chance, d.Min, d.Max) || d.Max > 20
            || loot.Completion is not { } finish || !Fine(finish.Chance, finish.Min, finish.Max) || finish.Max > 20
            || loot.Extra is not { } extra || !Fine(extra.Chance, extra.Min, extra.Max) || loot.Enemies is null || !Fine(a.Chance, a.Min, a.Max) || !Fine(b.Chance, b.Min, b.Max)
            || loot.Enemies.Values.Any(l => l is null || l.Any(e => e is null || !Fine(e.Chance, e.Min, e.Max))))
            throw new InvalidDataException($"{FileName}: chance must be between 0 and 100, min at least 1 and max between min and 1000, for gear at most 20");
        if (loot.RollSeconds is < 5 or > 600 || loot.AssignSeconds is < 5 or > 600)
            throw new InvalidDataException($"{FileName}: rollSeconds and assignSeconds must be between 5 and 600");
        return loot;
    }

    /// <summary>Makes the file with the defaults at the first start.</summary>
    public static Loot Load(string dataDir)
    {
        var path = Path.Combine(dataDir, FileName);
        if (File.Exists(path)) return Parse(File.ReadAllText(path));
        SafeFile.Write(path, System.Text.Encoding.UTF8.GetBytes(Example));
        return Parse(Example);
    }

    public const string Example = """
        // Loot of the enemies. Change it and restart the server. "drops" under rates in server.json multiplies every chance.
        // These amounts and chances are our own rules: the client of the game does not contain them.
        {
            // Personal dungeon rewards. Estimates per source and eligible character, independent of party size.
            // One material or token, one listed boss gear roll OR completion roll, one optional collectible or recipe.
            "boss": { "chance": 100, "min": 1, "max": 1 },
            "gear": { "chance": 50, "min": 1, "max": 1 },
            "completion": { "chance": 100, "min": 1, "max": 1 },
            "extra": { "chance": 5, "min": 1, "max": 1 },

            // Other enemies for which the client lists loot: one item of that list.
            "listed": { "chance": 30, "min": 1, "max": 1 },

            // All other enemies: a healing potion that fits their level (none below level 5). Chance 0 switches it off.
            "common": { "chance": 10, "min": 1, "max": 1 },

            // Own lists, by enemy number. They replace the rules above, every line is rolled by itself. Example:
            //   "702": [ { "item": 17077317, "chance": 50, "min": 1, "max": 3 } ]
            "enemies": {},

            // A group that shares by "need before greed" or by its leader has this long to decide.
            "rollSeconds": 60,
            "assignSeconds": 120
        }
        """;
}
