namespace CloudriseReborn;

/// <summary>
/// Loot of defeated enemies, see <see cref="Loot"/> and <see cref="Drops"/>. The messages are read from the client's
/// modules/drop: with "need before greed" or "the leader assigns" set in the group, good finds wait for a decision,
/// everything else goes straight into the bag.
/// </summary>
sealed partial class Game
{
    const int LootNotice = 489, RollStart = 37, AssignStart = 28, RollPoints = 178, RollWon = 777, Assigned = 55;

    readonly Drops _drops = new();

    /// <summary>
    /// A group gets one roll of the dice for all of it, who is alone one of their own. Each find goes to one member who can use it,
    /// or the group decides. Nothing is rolled or given twice for one defeat.
    /// </summary>
    void Spoils(Enemy enemy, IReadOnlyDictionary<long, double> shares)
    {
        int difficulty = _instances.DifficultyOf(enemy.Scene); // 0 outside of dungeons
        lock (_world)
            // A boss of the open world has something for everybody.
            foreach (var gift in WorldBosses.GiftsOf(enemy.Npc.Uid))
                foreach (long pid in shares.Keys)
                    if (_online.TryGetValue(pid, out var lucky) && lucky.Items is { } bag && Items.For(gift.Item, bag.Vocation)) lucky.Looted.Enqueue((gift.Item, gift.Count));
        // The loot of most dungeon bosses lies in a chest. An own list of the owner of the server still counts for the boss itself.
        if (PutChests(enemy, shares, difficulty) && !Loot.Now.Enemies.ContainsKey(enemy.Npc.Tid)) return;
        ShareLoot(enemy.Map, enemy.Npc.Tid, enemy.Npc.Level, shares, difficulty, enemy.Npc.Boss && difficulty != 0);
    }

    /// <summary>Rolls what an enemy or a chest holds and shares it. Sure: a dungeon boss or its chest, see <see cref="Loot.Boss"/>.</summary>
    void ShareLoot(int map, int tid, int level, IReadOnlyDictionary<long, double> shares, int difficulty, bool sure)
    {
        // The groups first: their lock must not be taken while holding the list of players.
        var groups = shares.ToDictionary(s => s.Key, s => _teams!.LootRules(s.Key));
        lock (_world)
        {
            foreach (var party in shares.Where(s => _online.GetValueOrDefault(s.Key)?.Items is not null)
                .GroupBy(s => groups[s.Key]?.Team ?? -s.Key, s => (Pid: s.Key, Conn: _online[s.Key], Share: s.Value)))
            {
                var members = party.ToList();
                var rules = groups[members[0].Pid];
                bool Usable(int tid) => members.Any(m => Items.For(tid, m.Conn.Items!.Vocation));
                double share = members.Sum(m => m.Share);
                foreach (var (item, count) in Loot.Now.Roll(map, tid, level, Usable, (sure ? Math.Max(1, share) : share) * Config.Now.Rates.Drops, difficulty, sure))
                    HandOut(item, count, members.FindAll(m => Items.For(item, m.Conn.Items!.Vocation)));
                if (sure && Dungeons.GearLevel(map, tid, difficulty) is > 0 and var worth)
                    for (int n = Loot.Now.Pieces(tid, members.Count, Math.Max(1, share) * Config.Now.Rates.Drops); n > 0; n--)
                    {
                        // Made for one of them, but whoever can wear it as well may win it.
                        var one = members[Random.Shared.Next(members.Count)].Conn.Items!;
                        if (Equips.Piece(worth, one.Vocation, one.Level) is not 0 and var piece)
                            HandOut(piece, 1, members.FindAll(m => Items.For(piece, m.Conn.Items!.Vocation) && m.Conn.Items.Level >= Items.Of(piece)!.Level));
                    }

                void HandOut(int item, int count, List<(long Pid, Connection Conn, double Share)> can)
                {
                    if (rules is { Way: Teams.NeedFirst or Teams.LeaderAssigns } g && members.Count > 1 && Goods.QualityOf(item) >= g.Grade)
                    {
                        Decide(g, item, count, members.ConvertAll(m => (m.Pid, m.Conn)), [.. can.Select(m => m.Pid)]);
                        return;
                    }
                    var winner = can[Random.Shared.Next(can.Count)];
                    winner.Conn.Looted.Enqueue((item, count));
                    if (sure) Program.Log($"Loot {item} x{count} of {tid} for {winner.Pid}");
                    var notice = Pickle.Pack(LootNotice, winner.Pid, new LuaTable().Set("uid", 0L).Set("tid", item).Set("num", count));
                    foreach (var m in members)
                        if (m.Pid != winner.Pid && m.Conn.InWorld) m.Conn.Post(World.ScriptFrame, notice);
                }
            }
        }
    }

    /// <summary>Opens the roll window of everybody, or the assign window of the leader.</summary>
    void Decide(Teams.Sharing group, int tid, int count, List<(long Pid, Connection Conn)> members, HashSet<long> usable)
    {
        // The leader assigns. If the leader did not take part, the group rolls instead.
        long leader = group.Way == Teams.LeaderAssigns && members.Any(m => m.Pid == group.Leader) ? group.Leader : 0;
        int roll = Loot.Now.RollSeconds, assign = Loot.Now.AssignSeconds;
        var drop = new Drops.Drop
        {
            Uid = _drops.NextUid(), Tid = tid, Count = count, Looters = [.. members.Select(m => m.Pid)], Usable = usable, Leader = leader,
            // A little longer than the client counts, its own "pass" at the end should still arrive.
            Until = Environment.TickCount64 + (leader == 0 ? roll + 3 : assign) * 1000L,
        };
        _drops.Add(drop);
        long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var item = new LuaTable().Set("uid", drop.Uid).Set("tid", tid).Set("num", count).Set("bind", 0).Set("state", 0)
            .Set("roll_time", roll * 1000).Set("disp_time", assign * 1000).Set("operate_time", 0)
            .Set("roll_end", now + roll * 1000L).Set("disp_end", now + assign * 1000L);
        if (leader == 0)
        {
            var frame = Pickle.Pack(RollStart, item);
            foreach (var m in members) if (m.Conn.InWorld) m.Conn.Post(World.ScriptFrame, frame);
            return;
        }
        var uids = new LuaTable([.. members.Select(m => (object?)m.Pid)]);
        var about = new LuaTable();
        foreach (var m in members)
            about.Set(m.Pid, new LuaTable().Set("index", group.Places.GetValueOrDefault(m.Pid, 1))
                .Set("voc", m.Conn.Items!.Vocation).Set("name", m.Conn.Selected?["prop_base_name"] as string ?? ""));
        var window = Pickle.Pack(AssignStart, item, leader, uids, about);
        foreach (var m in members) if (m.Pid == leader && m.Conn.InWorld) m.Conn.Post(World.ScriptFrame, window);
    }

    bool DropMessage(Connection c, int msg, object?[] a)
    {
        long pid = c.Selected?["pid"] is long p ? p : 0;
        switch (msg)
        {
            case 160 when a.ElementAtOrDefault(0) is long uid && At(a, 1) is { } choice: // the answer of a roll window
                if (_drops.Answer(pid, uid, (int)choice) is not { } said) break;
                var points = Pickle.Pack(RollPoints, pid, new LuaTable().Set("uid", uid).Set("tid", said.Drop.Tid), choice, said.Points);
                lock (_world) foreach (var o in Here(said.Drop)) o.Post(World.ScriptFrame, points);
                if (said.Done) Settle(said.Drop);
                break;
            case 138 when a.ElementAtOrDefault(0) is long uid && a.ElementAtOrDefault(1) is long target: // the leader has chosen
                lock (_world) if (!_online.ContainsKey(target)) break;
                if (_drops.Assign(pid, uid, target) is { } drop) Settle(drop);
                break;
            case 160 or 138:
                break;
            default: return false;
        }
        return true;
    }

    // Only under lock (_world)
    IEnumerable<Connection> Here(Drops.Drop d) =>
        d.Looters.Select(p => _online.GetValueOrDefault(p)).OfType<Connection>().Where(o => o.InWorld);

    /// <summary>Gives a decided drop to its winner and tells the others.</summary>
    void Settle(Drops.Drop d)
    {
        lock (_world)
        {
            var here = d.Looters.Where(p => _online.GetValueOrDefault(p)?.Items is not null).ToHashSet();
            long winner = Drops.Winner(d, here);
            if (winner != 0) _online[winner].Looted.Enqueue((d.Tid, d.Count));
            var about = new LuaTable().Set("uid", d.Uid).Set("tid", d.Tid).Set("num", d.Count);
            // A roll tells who has won. An assignment, or nobody, closes the window of the leader.
            var frame = d.Leader == 0 && winner != 0 ? Pickle.Pack(RollWon, winner, about) : Pickle.Pack(Assigned, about, winner);
            foreach (var o in Here(d)) o.Post(World.ScriptFrame, frame);
            Program.Log($"Loot {d.Tid} x{d.Count}: {(winner == 0 ? "nobody takes it" : "for " + winner)}");
        }
    }

    /// <summary>Once a second: decides what nobody has decided in time.</summary>
    void SettleDrops()
    {
        foreach (var drop in _drops.Due(Environment.TickCount64)) Settle(drop);
    }

    static async Task TakeLoot(Connection c, CancellationToken stop)
    {
        while (c.Items is { } bag && c.Looted.TryDequeue(out var found))
            if (bag.Loot(found.Tid, found.Count) is var taken && taken != true)
                await Tell(c, taken is null ? "Your bag is full. This loot is lost." : "Your bag is full. The loot waits until there is room.", stop);
    }
}
