namespace CloudriseReborn;

/// <summary>What enemies leave. The steps that play a fight are in SelfTest.Teams.cs.</summary>
static partial class SelfTest
{
    static void Looting(string dir)
    {
        var rules = Loot.Load(dir);
        Expect(File.Exists(Path.Combine(dir, Loot.FileName)) && Loot.Load(dir) is { Listed.Chance: 30, Common.Chance: 10, Enemies.Count: 0 } && rules.Listed.Min == 1,
            "loot.json wird beim ersten Start angelegt und gelesen");
        static bool Refused(string text) { try { Loot.Parse(text); return false; } catch (InvalidDataException) { return true; } }
        Expect(Refused("{\"listed\":{\"chance\":101}}") && Refused("{\"comon\":{}}") && Refused("{\"common\":{\"chance\":5,\"min\":3,\"max\":2}}")
            && Refused("{\"enemies\":{\"1\":[null]}}") && Refused("not json"), "Fehler in loot.json werden gemeldet");

        const int Map = 1009, Boss = 1390, Nobody = 615;
        var listed = Items.LootOf(Map, Boss);
        var (easy, hard) = (Items.LootOf(Map, Boss, 4), Items.LootOf(Map, Boss, 7));
        Expect(listed.SequenceEqual(easy) && Items.LootOf(Map, Boss, 1).SequenceEqual(easy) && hard.Length > 0 && !hard.SequenceEqual(easy)
            && Items.LootOf(Map, Boss, 99).SequenceEqual(hard), "jede Schwierigkeit hat ihre Liste, ohne Schwierigkeit gilt die leichteste");
        var sure = new Loot { Listed = new() { Chance = 100 }, Common = new() { Chance = 100, Min = 2, Max = 2 } };
        static bool All(int tid) => true;
        Expect(listed.Length > 1 && sure.Roll(Map, Boss, 50, All, 1) is [var one] && listed.Contains(one.Tid) && one.Count == 1, "ein Gegner mit Liste des Clients gibt eines davon");
        Expect(sure.Roll(Map, Boss, 50, _ => false, 1).Count == 0 && sure.Roll(Map, Boss, 50, All, 0).Count == 0, "nichts Unbrauchbares, nichts bei Rate 0");
        Expect(sure.Roll(Map, Nobody, 30, All, 1) is [var food] && food.Count == 2 && Items.UseOf(food.Tid) is { Heal: > 0 } && Items.Of(food.Tid)!.Level <= 30,
            "andere Gegner geben Heiltränke passend zur Stufe");
        Expect(new Loot { Listed = new(), Common = new() }.Roll(Map, Nobody, 30, All, 1).Count == 0, "ohne Regel fällt nichts");
        const int Potion = 17077317;
        var own = new Loot { Listed = new() { Chance = 100 }, Enemies = new() { [Boss] = [new() { Item = Potion, Chance = 100, Min = 2, Max = 3 }, new() { Item = Potion, Chance = 0 }] } };
        Expect(own.Roll(Map, Boss, 50, All, 1) is [var mine] && mine.Tid == Potion && mine.Count is 2 or 3, "eine eigene Liste ersetzt die Regeln");

        Expect(new Loot { Listed = new(), Common = new() }.Roll(Map, Boss, 50, All, 1, 4, true) is [var certain] && easy.Contains(certain.Tid) && Loot.Parse("{\"listed\":{\"chance\":30}}").Boss.Chance == 100
            && new Loot { Boss = new() }.Roll(Map, Boss, 50, All, 1, 4, true).Count == 0 && Refused("{\"boss\":{\"chance\":101}}"), "Dungeonbosse geben sicher etwas, auch mit einer älteren loot.json");
        foreach (var (id, d) in Dungeons.All)
            foreach (int mode in d.Modes.Keys)
            {
                bool Gives(int tid) => new Loot().Roll(id, tid, 50, _ => true, 1, mode, true) is [var one] && Items.LootOf(Items.LootMap(id, tid), tid, mode).Contains(one.Tid);
                foreach (var s in d.Stops.Where(s => s.Bosses.Any(b => b.Difficulties.Contains(mode))))
                    Expect(Dungeons.ChestAt(s.Chests, mode) is { } box ? Gives(box.Tid) && s.ChestAt.Length == 4 : s.Bosses.Any(b => Gives(b.Tid)), $"Dungeon {id}, Schwierigkeit {mode}: Boss {s.Bosses[0].Tid} hat Beute");
                if (Dungeons.ChestAt(d.Rewards, mode) is { } last) Expect(Gives(last.Tid), $"Dungeon {id}, Schwierigkeit {mode}: Kiste für den Abschluss");
            }
        Expect(Dungeons.All[1001].Stops.Select(s => Dungeons.ChestAt(s.Chests, 1)!.Tid).SequenceEqual([10000167, 10000168, 10000169]) && Dungeons.ChestAt(Dungeons.All[1001].Rewards, 1)!.Tid == 10000170
            && Dungeons.ChestAt(Dungeons.All[1028].Stops[0].Chests, 3)!.Tid == 10000273 && Dungeons.ChestAt(Dungeons.All[1010].Stops[0].Chests, 2)!.Tid == 10000185, "Kisten gehören zum Boss ihres Namens");

        var guaranteed = new Loot { Gear = new() { Chance = 100 }, Extra = new() { Chance = 0 } };
        foreach (var (map, dungeon) in Dungeons.All)
            foreach (var (mode, info) in dungeon.Modes)
            {
                var encounters = dungeon.Finale(mode) is { } hidden ? dungeon.Stops.Append(hidden) : dungeon.Stops;
                foreach (var encounter in encounters.Where(s => s.Bosses.Any(b => b.Difficulties.Contains(mode))))
                {
                    int source = Dungeons.ChestAt(encounter.Chests, mode, map)?.Tid ?? encounter.Direct;
                    var pool = Items.ExactLoot(map, source, mode);
                    var personal = guaranteed.Personal(map, mode, source, 1, 1);
                    Expect(source > 0 && (info.Gear == 0 || personal.Count > 0) && personal.All(item => (pool.Contains(item.Tid) || item.Tid == info.Token) && Items.For(item.Tid, 1))
                        && (!info.Practice || personal.Count == 0) && (info.Token == 0 || personal.Any(x => x.Tid == info.Token)),
                        $"Dungeon {map}/{mode}: personal source {source}");
                }
            }
        Expect(guaranteed.Personal(1028, 3, 10000273, 1, 1) is [(67116965, 1)] &&
            guaranteed.Personal(1028, 3, 10000268, 1, 1).Count(x => x.Tid == 16786956) == 1 &&
            guaranteed.Personal(1041, 3, 10000327, 1, 1).Any(x => x.Tid == 16789552), "Hard completion gear and crystals stay in their chest");
        Expect(Dungeons.All[1028].Finale(2) is null && Dungeons.All[1028].Finale(3) is { } finale && finale.Bosses.Single().Tid == 5666
            && Dungeons.ChestAt(finale.Chests, 3)?.Tid == 10000275 && Items.UseOf(16778427)?.Pool is { Length: > 0 } boxPool
            && boxPool.All(Items.ExactLoot(1010, 10000181, 1).Contains), "Yemo hidden boss and boss-specific equipment box");
        foreach (int size in new[] { 1, 5, 10, 20 })
        {
            var results = Enumerable.Range(0, size).Select(index => guaranteed.Personal(1010, 1, 197, index % 10, 1)).ToArray();
            Expect(results.All(draw => draw.Count(entry => Items.IsEquip(entry.Tid)) == 1 && draw.Count == 2),
                $"Personal gear does not depend on group size {size}");
        }
        var thursday = new DateTime(2026, 12, 31, 6, 0, 0);
        Expect(new[] { 1, 2, 3 }.All(refresh => {
            var morning = refresh == 3 ? thursday.AddDays(3) : thursday;
            return Loot.Period(refresh, morning.AddSeconds(-1)) < Loot.Period(refresh, morning)
                && Loot.Period(refresh, morning) == Loot.Period(refresh, morning.AddHours(23));
        }), "Personal resets at six, daily or on Thursday or Sunday");
        var saved = Bag.From(null, 1);
        saved.Claim(1028, 3, 10000273, 54);
        var loaded = Bag.From(saved.Save(), 1);
        Expect(loaded.Claimed(1028, 3, 10000273, 54) && !loaded.Claimed(1028, 3, 10000273, 55)
            && !loaded.Claimed(1028, 2, 10000273, 54) && !loaded.Claimed(1028, 3, 10000274, 54), "Claims survive loading and distinguish mode, source and period");
        var often = Enumerable.Range(0, 400).Select(_ => Equips.Piece(60, 1, 73)).ToArray();
        Expect(often.All(k => Equips.Of(k)!.Level == 60 && Goods.QualityOf(k) == 5) && often.Select(k => Items.Of(k)!.Slots).Distinct().Count() > 10, "Ausrüstung: die beste Qualität der Stufe, für alle Plätze");
        Expect(Equips.Piece(60, 1, Levels.First) is not 0 and var early && Items.Of(early)!.Level <= Levels.First && Equips.Of(early)!.Level < 60 && Equips.Piece(0, 1, 73) == 0, "Ausrüstung: niemand bekommt etwas, das er noch nicht tragen kann");
        Expect(Loot.Parse(Loot.Example).Gear.Chance == 50 && Refused("{\"gear\":{\"max\":21}}")
            && Refused("{\"extra\":{\"chance\":101}}") && guaranteed.Personal(1010, 1, 197, 1, 0).Count == 0,
            "Personal chances respect configuration and rate zero");
        foreach (var (box, worth) in new[] { (16786952, 15), (16786954, 35), (16786955, 50), (16786956, 60), (16778134, 75), (16778427, 75) })
        {
            var opener = Bag.From(null, 1);
            opener.Give(box, 1);
            int[] Of() => [.. Enumerable.Range(0, 200).Select(s => opener.At(Bag.Pack, s)?.Tid ?? 0)];
            Expect(Items.UseOf(box)?.Gear == worth && opener.UseItem(Bag.Pack, Array.IndexOf(Of(), box)) == 0 && opener.Count(box) == 0
                && Of().Count(t => Equips.Of(t)?.Level == worth && Items.For(t, 1)) == 1, $"Kiste {box} gibt ein Ausrüstungsteil der Stufe {worth}");
        }

        var bag = Bag.From(null, 1);
        int stack = Items.Of(Potion)!.Stack;
        Expect(bag.Loot(Potion, 1) == true, "Beute liegt in der Tasche");
        Expect(bag.Loot(Potion, stack * 30) == false && bag.Waiting == 1, "was keinen Platz hat, wartet");
        for (int i = 1; i < Bag.MostWaiting; i++) bag.Loot(Potion, stack);
        Expect(bag.Waiting == Bag.MostWaiting && bag.Loot(Potion, 1) is null && bag.Waiting == Bag.MostWaiting, "die Warteschlange hat eine Grenze");

        var drops = new Drops();
        Drops.Drop Open(long leader, long until = 100) => new()
        {
            Uid = drops.NextUid(), Tid = Potion, Count = 1, Looters = [1, 2, 3], Usable = [1, 2], Leader = leader, Until = until,
        };
        var roll = Open(0);
        drops.Add(roll);
        Expect(drops.Answer(4, roll.Uid, Drops.Pass) is null && drops.Answer(3, roll.Uid, Drops.Need) is null && drops.Answer(1, roll.Uid, 5) is null
            && drops.Assign(1, roll.Uid, 2) is null, "wer nicht darf, zählt nicht");
        Expect(drops.Answer(3, roll.Uid, Drops.Greed) is { Done: false } && drops.Answer(3, roll.Uid, Drops.Pass) is null
            && drops.Answer(1, roll.Uid, Drops.Pass) is { Done: false } && drops.Answer(2, roll.Uid, Drops.Need) is { Done: true, Points: >= 1 and <= 100 }
            && drops.Count == 0 && drops.Answer(2, roll.Uid, Drops.Need) is null, "jeder antwortet einmal, dann ist der Fund weg");
        Expect(Drops.Winner(roll, new HashSet<long> { 1, 2, 3 }) == 2 && Drops.Winner(roll, new HashSet<long> { 1, 3 }) == 3
            && Drops.Winner(roll, new HashSet<long> { 1 }) == 0, "Bedarf vor Gier, wer passt oder fehlt, bekommt nichts");
        var silent = Open(0);
        drops.Add(silent);
        Expect(drops.Due(99).Count == 0 && drops.Due(100) is [var late] && late == silent && drops.Count == 0
            && Drops.Winner(silent, new HashSet<long> { 2, 3 }) == 2, "antwortet niemand, bekommt ihn einer, der ihn benutzen kann");
        var held = Open(1);
        drops.Add(held);
        Expect(drops.Assign(2, held.Uid, 2) is null && drops.Assign(1, held.Uid, 9) is null && drops.Assign(1, held.Uid, 3) == held
            && drops.Assign(1, held.Uid, 2) is null && Drops.Winner(held, new HashSet<long> { 1, 2, 3 }) == 3, "der Anführer gibt ihn einmal");
    }
}
