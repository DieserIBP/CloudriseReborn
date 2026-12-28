namespace CloudriseReborn;

using Table = Dictionary<object, object?>;

/// <summary>The star maps of the Astral Essence, see <see cref="Astral"/>.</summary>
static partial class Content
{
    static void WriteAstral(Source from)
    {
        // Without the star maps everything else works too, so nothing here may stop the export.
        Astral.File all;
        try { all = AstralContent(from); }
        catch (Exception e) when (e is not OutOfMemoryException) { Program.Log("The star maps of the Astral Essence cannot be read: " + e.Message); all = new([], []); }
        Write(Astral.FileName, all, true);
        Program.Log($"{all.Maps.Values.Sum(m => m.Count)} star maps of the Astral Essence with {all.Maps.Values.SelectMany(m => m.Values).Sum(s => s.Length)} stars, {all.Programs.Count} of their properties have a program");
    }

    /// <summary>
    /// The client's script modules/galaxy reads the table like this: class, way of fighting (1 or 2), number of the star. The lists of a star have one entry for each of its levels.
    /// What it gives stands under level_gain, level, 1 as prop1, prop1_value and so on, always the sum of all levels so far.
    /// </summary>
    static Astral.File AstralContent(Source from) => AstralContent(from.Tables, from.StarPassives);

    public static Astral.File AstralContent(Dictionary<string, Table> t, Dictionary<string, int[]> programs)
    {
        static IEnumerable<(int Key, Table Value)> Each(Table? all) =>
            (all ?? []).Where(p => p.Value is Table && int.TryParse(p.Key.ToString(), out _)).Select(p => (int.Parse(p.Key.ToString()!), (Table)p.Value!)).OrderBy(p => p.Item1);
        static Dictionary<string, double> Gain(Table? g)
        {
            var gain = new Dictionary<string, double>();
            for (int i = 1; i <= 3; i++) if (Str(g, "prop" + i) is { Length: > 0 } prop && Num(g, $"prop{i}_value") is not 0 and var value) gain[prop] = gain.GetValueOrDefault(prop) + value;
            return gain;
        }
        var maps = new Dictionary<int, Dictionary<int, Astral.Star[]>>();
        int bound = 0;
        int[] ranks = [1, 1];
        foreach (var (vocation, masteries) in Each(t.GetValueOrDefault("galaxy")))
            foreach (var (mastery, stars) in Each(masteries))
            {
                if (mastery is not (1 or 2)) continue;
                if (!maps.TryGetValue(vocation, out var own)) maps[vocation] = own = [];
                own[mastery] = [.. Each(stars).Select(s =>
                {
                    int[] costs = [.. Ints(Sub(s.Value, "level_cost")).Select(c => Math.Clamp(c, 0, 1000)).Take(60)];
                    for (int i = 0; i < 2; i++) ranks[i] = Ints(Sub(s.Value, i == 0 ? "pve_level_condition" : "pvp_level_condition")).Append(ranks[i]).Max();
                    if (Sub(s.Value, "achievement_condition") is { } deeds && deeds.Values.Any(d => d is Table { Count: > 0 })) bound++;
                    return new Astral.Star(s.Key, [.. Ints(Sub(s.Value, "parent_id")).Where(p => p != 0)], costs, Ints(Sub(s.Value, "level_condition")),
                        [.. Enumerable.Range(1, costs.Length).Select(level => Gain(Sub(Sub(Sub(s.Value, "level_gain"), (long)level), 1L)))]);
                }).Where(s => s.Costs.Length > 0)];
            }
        if (bound > 0) Program.Log($"{bound} stars ask for an achievement, the client keeps them dark");
        return new(maps, programs, ranks[0], ranks[1]);
    }

    /// <summary>
    /// The passives that make a special property of a star do something. They watch it, so its number is in their program: prop_num_galaxy_1 is property 695.
    /// </summary>
    public static Dictionary<string, int[]> StarPassivesOf(SortedDictionary<string, byte[]> programs)
    {
        const int Series = 2101; // the first digits of all of them
        var all = new SortedDictionary<int, SortedSet<int>>();
        foreach (var (name, code) in programs)
            if (name.Split('/') is ["combat", "passive", var file] && int.TryParse(file.Split('.')[0], out int id) && id / 1000 == Series)
                foreach (long n in Constants(Lua.Load(code)).Where(n => n is >= Astral.FirstSpecial and <= Astral.LastSpecial))
                    (all.TryGetValue((int)n, out var known) ? known : all[(int)n] = []).Add(id);
        return all.ToDictionary(p => $"prop_num_galaxy_{p.Key - Astral.FirstSpecial + 1}", p => p.Value.ToArray());
    }
}
