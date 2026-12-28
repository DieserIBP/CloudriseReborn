namespace CloudriseReborn;

using Table = Dictionary<object, object?>;

/// <summary>How the enemies behave and whether one sees them walk.</summary>
static partial class Content
{
    /// <summary>
    /// From the client's table ai_data: a row for the number of an enemy, for some another one at a difficulty of a dungeon (difficulty * 2^32 + number), and row 0 for the rest.
    /// The client itself looks there whether an enemy attacks on its own, with a sight of 0 its name is yellow. The other fields were for the original server.
    /// </summary>
    internal static SortedDictionary<long, Combat.Mind> MindContent(Table? rows, IEnumerable<int> tids)
    {
        const int Modes = 8;
        var all = new SortedDictionary<long, Combat.Mind>();
        void Add(long key)
        {
            if (Sub(rows, key) is not { } r) return;
            static int Units(double v) => (int)(v is > 0 and < 100 ? v * 100 : v); // in case some are in meters
            all[key] = new(Units(Num(r, "prop_ai_alert_range")), Int(r, "prop_ai_alert_angle"), Units(Num(r, "prop_ai_battle_range")), Int(r, "prop_ai_action_time"), Int(r, "prop_ai_skill_action_time"));
        }
        Add(0);
        int[] kinds = [.. tids.Distinct()];
        foreach (int tid in kinds) for (long mode = 0; mode <= Modes; mode++) Add((mode << 32) + tid);
        var sights = kinds.Select(tid => all.GetValueOrDefault(tid) ?? all.GetValueOrDefault(0)).OfType<Combat.Mind>().Select(m => m.Sight).ToArray();
        string Most(IEnumerable<int> values) => string.Join(", ", values.GroupBy(v => v).OrderByDescending(g => g.Count()).Take(6).Select(g => $"{g.Key} ({g.Count()})"));
        Program.Log($"{sights.Count(s => s > 0)} of {kinds.Length} enemies attack on their own, the others only fight back. Sight: {Most(sights)}. Way from their place: {Most(all.Values.Select(m => m.Range))}. "
            + $"Pauses: {Most(all.Values.Select(m => m.Pause))}, after a skill {Most(all.Values.Select(m => m.SkillPause))}");
        // Hardly anybody? Then we read it wrong, and a world where nobody moves is worse than one where everybody attacks.
        return sights.Count(s => s > 0) * 10 >= kinds.Length ? all : [];
    }

    /// <summary>
    /// The client takes the names of the steps from a set of moves (monster_action), one for peace and one for the fight, and plays what the body has. Without any the figure glides.
    /// Still: those without steps for peace, some say so themselves ("-1"). Stances: for those without steps for the fight another set that their body knows.
    /// </summary>
    internal static (int[] Still, SortedDictionary<int, int> Stances) StepContent(Table npcs, Table sets, IEnumerable<int> tids, Func<Table, Func<string, bool>?> bodyOf)
    {
        var still = new List<int>();
        var stances = new SortedDictionary<int, int>();
        int known = 0, none = 0;
        var byNumber = sets.Values.OfType<Table>().OrderBy(s => Int(s, "ID")).ToArray();
        foreach (int tid in tids.Distinct())
        {
            if (Sub(npcs, (long)tid) is not { } npc || bodyOf(npc) is not { } body) continue;
            bool Has(string name) => name != "" && body(name);
            bool Runs(Table? set) => Has(Str(set, "run_f")) || Has(Str(set, "walk_f"));
            var (peace, fight) = (Sub(sets, (long)Int(npc, "prop_base_action_normal")), Sub(sets, (long)Int(npc, "prop_base_action_combat")));
            known++;
            if (!Has(Str(npc, "prop_npc_action_overwrite_walk_f") switch { "-1" => "", "" => Str(peace, "walk_f"), var own => own })) still.Add(tid);
            if (Runs(fight)) continue;
            none++;
            string stands = Str(Sub(fight, "idle"), 1L);
            // It should stand there as before if it can.
            if (byNumber.Where(s => Runs(s) && Has(Str(Sub(s, "idle"), 1L))).OrderByDescending(s => Str(Sub(s, "idle"), 1L) == stands).ThenByDescending(s => s == peace).ThenByDescending(s => Has(Str(s, "run_f"))).FirstOrDefault() is { } other)
                stances[tid] = Int(other, "ID");
        }
        Program.Log($"Steps of {known} enemies: {still.Count} have none for peace and do not stroll, {none} have none for the fight, {stances.Count} of those get other moves");
        // The same caution: if it is the most of them, the names do not mean what we think.
        return (still.Count * 5 > known * 3 ? [] : [.. still.Order()], none * 5 > known * 3 ? [] : stances);
    }
}
