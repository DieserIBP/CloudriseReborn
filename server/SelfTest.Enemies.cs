namespace CloudriseReborn;

using Table = Dictionary<object, object?>;

/// <summary>What the client's tables say about the behaviour of enemies and their steps.</summary>
static partial class SelfTest
{
    static void EnemyContent()
    {
        static Table Row(params (string Key, object? Value)[] all) => all.ToDictionary(x => (object)x.Key, x => x.Value);
        static Table List(params object[] all) => all.Select((v, i) => (Key: (object)(long)(i + 1), Value: (object?)v)).ToDictionary(x => x.Key, x => x.Value);
        var minds = Content.MindContent(new() { [0L] = Row(("prop_ai_alert_range", 0L)), [5L] = Row(("prop_ai_alert_range", 900L), ("prop_ai_alert_angle", 120L), ("prop_ai_battle_range", 3500L)),
            [(2L << 32) + 5] = Row(("prop_ai_alert_range", 15L)), [6L] = Row(("prop_ai_alert_range", 0L), ("prop_ai_action_time", 2000L)) }, [5, 6, 7]);
        Expect(minds[5] is { Sight: 900, Angle: 120, Range: 3500 } && minds[(2L << 32) + 5].Sight == 1500 && minds[6] is { Sight: 0, Pause: 2000 } && minds[0].Sight == 0 && minds.Count == 4, "Sichtweite der Gegner, auch je Schwierigkeit");
        Expect(Content.MindContent(new() { [0L] = Row(("prop_ai_alert_range", 0L)) }, [5, 6, 7]).Count == 0 && Content.MindContent(null, [5]).Count == 0, "sagt die Tabelle über niemanden etwas, gilt die eigene Regel");

        // 1 walks as it should. 2 says itself that it does not walk in peace. 3 has no steps for the fight, its body knows those of set 12. 4 has a body without a list.
        Table Npc(long id, long peace, long fight, string walk = "") => Row(("ID", id), ("prop_base_action_normal", peace), ("prop_base_action_combat", fight), ("prop_npc_action_overwrite_walk_f", walk));
        Table Set(long id, string idle, string walk, string run) => Row(("ID", id), ("idle", List(idle)), ("walk_f", walk), ("run_f", run));
        var npcs = new Table { [1L] = Npc(1, 10, 11), [2L] = Npc(2, 10, 11, "-1"), [3L] = Npc(3, 10, 13), [4L] = Npc(4, 10, 11), [5L] = Npc(5, 10, 11), [6L] = Npc(6, 10, 11) };
        var sets = new Table { [10L] = Set(10, "stand", "walk", "run"), [11L] = Set(11, "ready", "", "charge"), [12L] = Set(12, "low", "creep", "sprint"), [13L] = Set(13, "low", "no such", "") };
        string[] body = ["stand", "walk", "run", "ready", "charge", "low", "sprint"];
        var (still, stances) = Content.StepContent(npcs, sets, [1, 2, 3, 4, 5, 6], npc => npc["ID"] is 4L ? null : body.Contains);
        Expect(still is [2] && stances.Count == 1 && stances[3] == 12, "wer im Frieden keine Schritte hat, bleibt stehen, wer im Kampf keine hat, bekommt andere");
        (still, stances) = Content.StepContent(npcs, sets, [1, 2, 3, 4, 5, 6], _ => name => name == "stand");
        Expect(still.Length == 0 && stances.Count == 0, "passt fast nichts, stimmt unsere Lesart nicht, und alles bleibt, wie es war");
    }
}
