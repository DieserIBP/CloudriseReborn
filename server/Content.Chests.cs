using System.Text.Json;
using System.Text.RegularExpressions;
using Table = System.Collections.Generic.Dictionary<object, object?>;

namespace CloudriseReborn;

/// <summary>Which reward chest belongs to which boss of a dungeon.</summary>
static partial class Content
{
    const string ChestFolder = "PQ奖励箱子", Cleared = "秘境通关"; // the client's folder of the chests, and the name of the one for the whole dungeon

    /// <summary>
    /// The client names a chest after its boss and lists its loot by map and difficulty, that is the only link between them. Some names differ a little
    /// ("·荒变" for a changed form), so what is left over goes to the boss without a chest whose name has the most in common.
    /// Chests of bosses without a known place stay unused. Gives the stops their chests and returns those for the whole dungeon.
    /// </summary>
    static Dungeons.Chest[] ChestContent(Source from, int map, List<Dungeons.Stop> stops, Func<long, Dictionary<string, JsonElement>> template)
    {
        var when = new SortedDictionary<int, SortedSet<int>>();
        foreach (var s in from.Tables["item_source"].Values.OfType<Table>())
            foreach (Match m in Regex.Matches(Str(s, "scene_source"), $@"(?<!\d){map}\*(\d+):npc_id=\{{([\d,]+)\}}"))
                foreach (int tid in m.Groups[2].Value.Split(',').Select(x => int.TryParse(x, out int n) ? n : 0))
                    if (Str(Sub(from.Tables["npcs"], (long)tid), "category").Contains(ChestFolder) && Sub(from.Tables["new_npcs"], (long)tid) is not null)
                    {
                        if (!when.TryGetValue(tid, out var list)) when[tid] = list = [];
                        list.Add(int.Parse(m.Groups[1].Value));
                    }
        static string Plain(string s) => s.StartsWith("L(\"") ? s[3..^2] : s;
        string Name(int tid) => Plain(Str(Sub(from.Tables["new_npcs"], (long)tid), "prop_base_name"));
        static int Common(string a, string b)
        {
            for (int n = Math.Min(a.Length, b.Length); n > 1; n--)
                for (int i = 0; i + n <= a.Length; i++) if (b.Contains(a.Substring(i, n), StringComparison.Ordinal)) return n;
            return 0;
        }
        var left = when.GroupBy(c => Name(c.Key)).ToDictionary(g => g.Key, g => g.Select(c => new Dungeons.Chest(c.Key, [.. c.Value], template(c.Key))).ToArray());
        left.Remove(Cleared, out var rewards);
        for (int i = 0; i < stops.Count; i++)
            foreach (var b in stops[i].Bosses)
                if (stops[i].Chests.Length == 0 && left.Remove(Name(b.Tid), out var same)) stops[i] = stops[i] with { Chests = same };
        for (int i = 0; i < stops.Count; i++)
            if (stops[i].Chests.Length == 0 && !stops[i].Bosses.Any(b => Listed(from, map, b.Tid)) && left.Count > 0
                && left.MaxBy(l => stops[i].Bosses.Max(b => Common(l.Key, Name(b.Tid)))) is var near && stops[i].Bosses.Max(b => Common(near.Key, Name(b.Tid))) > 1)
            {
                Program.Log($"Dungeon {map}: the chest {near.Key} counts for {Name(stops[i].Bosses[0].Tid)}");
                left.Remove(near.Key);
                stops[i] = stops[i] with { Chests = near.Value };
            }
        return rewards ?? [];
    }

    /// <summary>Whether the client lists loot with the boss itself.</summary>
    static bool Listed(Source from, int map, int tid) => from.Tables["item_source"].Values.OfType<Table>()
        .Any(s => Regex.IsMatch(Str(s, "scene_source"), $@"(?<!\d){map}\*\d+:npc_id=\{{(\d+,)*{tid}[,}}]"));
}
