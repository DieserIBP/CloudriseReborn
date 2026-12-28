using System.Collections.Concurrent;
using System.Text;

namespace CloudriseReborn;

static partial class SelfTest
{
    /// <summary>The music of boss fights: its names, the file of a boss, and who hears it.</summary>
    static async Task MusicRules()
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        Content.MusicNames(Encoding.UTF8.GetBytes("\u0008\u0011event:/bgm/a_1/b-2.c\u0003[q_bgm event=\\\"event:/bgm/zwei\\\"]event:/bgm/ event:/voice/x 甲event:/bgm/a_1/b-2.c'event:/bgm/ende"), names);
        Expect(names.SequenceEqual(["event:/bgm/a_1/b-2.c", "event:/bgm/ende", "event:/bgm/zwei"]), "Musik: die Namen aus den Dateien des Clients");

        const string File = """{ "boss": 990009, "name": "Lied", "music": "event:/bgm/eins", "phases": [ { "name": "A", "untilHealth": 50, "steps": [] }, { "name": "B", "untilHealth": 20, "music": "event:/bgm/zwei", "steps": [] }, { "name": "C", "steps": [] } ] }""";
        var run = new Choreography.Run(Choreography.Read(File), 0);
        string all = run.Music;
        foreach (double part in new[] { 0.5, 0.2 }) { run.Advance(part, false, 1000); all += " " + run.Music; }
        Expect(all == "event:/bgm/eins event:/bgm/zwei event:/bgm/zwei", "Musik: die der Datei, bis eine Phase andere nennt");
        bool Wrong(string json) { try { Choreography.Read(json); return false; } catch (InvalidDataException) { return true; } }
        Expect(Wrong(File.Replace("event:/bgm/eins", "eins")) && Wrong(File.Replace("event:/bgm/zwei", "zwei")), "Musik: ein falscher Name wird gemeldet");

        // 1 fights, 2 is on the same map, 3 on another. The second enemy stands in a copy of a dungeon with 4 and 5
        var stats = new Stats(1, Levels.First, []);
        var copy = new Instance(1_000_009, 7, 0, "test", new(7, 0, 0, 0, 0));
        var scenes = new ConcurrentDictionary<long, Place>(new Dictionary<long, Place> { [1] = new(5, 100, 0, 0, 180), [2] = new(5, 200, 0, 0, 180), [3] = new(6, 100, 0, 0, 180), [4] = new(7, 100, 0, 0, 180) { Copy = copy }, [5] = new(7, 200, 0, 0, 180) { Copy = copy } });
        var heard = new ConcurrentQueue<(long Pid, string Name)>();
        byte[] Piece(long pid, string name) => World.Music(pid, name);
        var fight = new Fight((_, _, _, _) => { }, (_, _, _) => { }, (_, _) => { }, pid => scenes.GetValueOrDefault(pid), (_, _, _) => { }, _ => stats, _ => null,
            (pid, type, frame) => { if (type == World.SyncUpdate) foreach (var name in new[] { "", "event:/bgm/x" }) if (frame.AsSpan().SequenceEqual(Piece(pid, name))) heard.Enqueue((pid, name)); },
            (_, _, _) => { }, scene => [.. scenes.Where(p => scene is null || p.Value.Scene == scene).Select(p => p.Key)]) { OtherRules = new() { Attack = false, Stroll = false }, OtherMusic = "event:/bgm/x" };
        var outside = fight.Add(new(615, 5_000_997, 0, 0, 0, 0, []) { Boss = true, Size = 1000 }, 5);
        var inside = fight.Add(new(615, 5_000_998, 0, 0, 0, 0, []) { Boss = true, Size = 1000 }, 7, scenes[4].Scene);
        fight.Add(new(615, 5_000_996, 0, 0, 0, 0, []) { Size = 1000 }, 6).Attackers.Add(3); // no boss
        using var end = new CancellationTokenSource();
        var running = fight.Run(end.Token);
        await Task.Delay(700);
        Expect(heard.IsEmpty, "Musik: ohne Kampf keine");
        outside.Attackers.Add(1);
        inside.Attackers.Add(4);
        async Task<string> Until(int count) { for (int i = 0; i < 150 && heard.Count < count; i++) await Task.Delay(20); return string.Join(" ", heard.OrderBy(h => h.Pid).Select(h => h.Pid + h.Name)); }
        var first = await Until(3);
        Expect(first == "1event:/bgm/x 4event:/bgm/x 5event:/bgm/x", "Musik: draußen hört sie, wer kämpft, im Dungeon jeder: " + first);
        heard.Clear();
        scenes[1] = new(6, 100, 0, 0, 180); // away to another map
        scenes[5] = new(5, 100, 0, 0, 180);
        var second = await Until(2);
        Expect(second == "1 5" && heard.Count == 2, "Musik: wer geht, hört wieder die der Gegend: " + second);
        end.Cancel();
        await running;
    }
}
