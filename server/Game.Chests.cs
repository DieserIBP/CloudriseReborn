using System.Collections.Concurrent;

namespace CloudriseReborn;

/// <summary>
/// The reward chests of the dungeons. The client has one for each boss and difficulty and one for the whole dungeon, and it lists the loot
/// with the chests, not with the bosses. Where they stood, when they appeared and how many finds they held ran on the server of the original game,
/// here they stand next to the place of the boss as soon as it is defeated. Opening one shares its loot by the rules of the group, once.
/// </summary>
sealed partial class Game
{
    const int OpenTime = 2000; // our own rule

    sealed record Chest(Quests.Npc Npc, int Map, int Scene, int Difficulty, IReadOnlyDictionary<long, double> Shares);

    long _lastChest = 4_500_000; // above the portals, below everything that is created while the server runs
    readonly ConcurrentDictionary<long, Chest> _chests = [];
    readonly ConcurrentDictionary<(int Scene, int Tid), byte> _chestsPut = []; // each of them comes once per copy

    /// <summary>Puts up what the defeat of a boss has earned. True if its loot lies in a chest, also if that still waits for the boss next to it.</summary>
    bool PutChests(Enemy boss, IReadOnlyDictionary<long, double> shares, int difficulty)
    {
        if (!boss.Npc.Boss || difficulty == 0 || !Dungeons.All.TryGetValue(boss.Map, out var dungeon)) return false;
        var alive = _fight.On(boss.Scene).Where(e => e.Npc.Boss).Select(e => e.Npc.Tid).ToHashSet();
        bool Done(Dungeons.Stop s) => !s.Bosses.Any(b => b.Difficulties.Contains(difficulty) && alive.Contains(b.Tid));
        if (dungeon.Stops.FirstOrDefault(s => s.Bosses.Any(b => b.Tid == boss.Npc.Tid)) is not { } stop) return false;

        void Put(Dungeons.Chest chest, float[] at)
        {
            if (!_chestsPut.TryAdd((boss.Scene, chest.Tid), 0)) return;
            var npc = new Quests.Npc(chest.Tid, Interlocked.Increment(ref _lastChest), at[0], at[1], at[2], at[3], chest.Template, boss.Npc.Level) { Mode = difficulty };
            _chests[npc.Uid] = new(npc, boss.Map, boss.Scene, difficulty, shares);
            foreach (var o in OnScene(boss.Scene)) if (o.InWorld) Present(o, npc);
            Program.Log($"Chest {chest.Tid} on copy {boss.Scene}");
        }
        var own = Dungeons.ChestAt(stop.Chests, difficulty);
        if (own is not null && Done(stop)) Put(own, stop.ChestAt);
        if (Dungeons.ChestAt(dungeon.Rewards, difficulty) is { } reward && dungeon.Stops.All(Done)) Put(reward, stop.RewardAt);
        return own is not null;
    }

    static void Present(Connection to, Quests.Npc chest)
    {
        if (!to.Show(chest.Uid)) return;
        to.Post(World.SyncEnter, World.EnterNpc(chest));
        to.Post(World.SyncEnterFinish, World.EnterFinish(chest.Uid));
    }

    /// <summary>The unopened chests, for a player who arrives on the copy.</summary>
    void PresentChests(Connection c) { foreach (var chest in _chests.Values.Where(x => x.Scene == c.Place.Scene)) Present(c, chest.Npc); }

    void ClearChests(int scene)
    {
        foreach (var (uid, chest) in _chests) if (chest.Scene == scene) _chests.TryRemove(uid, out _);
        foreach (var key in _chestsPut.Keys) if (key.Scene == scene) _chestsPut.TryRemove(key, out _);
    }

    /// <summary>The player clicks a chest. False if it is none.</summary>
    async Task<bool> ChestTalk(Connection c, long uid, CancellationToken stop)
    {
        if (!_chests.TryGetValue(uid, out var chest)) return false;
        if (chest.Scene != c.Place.Scene || !Allowed(c, IsNear(c.Place, chest.Npc), "chest too far away")) return true;
        if (!chest.Shares.ContainsKey(Pid(c.Selected!))) { await Tell(c, "This chest belongs to those who defeated the boss.", stop); return true; }
        await Cast(c, OpenTime, "Opening", () =>
        {
            if (!Holds(c) || !_chests.TryRemove(uid, out _)) return Task.FromResult(false); // somebody was faster
            foreach (var o in OnScene(chest.Scene)) if (o.Hide(uid)) o.Post(World.SyncLeave, World.Leave([uid]));
            Program.Log($"Chest {chest.Npc.Tid} on copy {chest.Scene} opened by {Pid(c.Selected!)}");
            ShareLoot(chest.Map, chest.Npc.Tid, chest.Npc.Level, chest.Shares, chest.Difficulty, true);
            return Task.FromResult(true);
        }, stop);
        return true;
    }
}
