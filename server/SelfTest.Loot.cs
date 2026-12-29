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

        // Equipment of the bosses: the item levels are those of the entrance window
        int Worth(int map, int mode) => Dungeons.GearLevel(map, 0, mode);
        Expect((Worth(1028, 1), Worth(1028, 2), Worth(1028, 3), Worth(1028, 7)) == (15, 50, 60, 60) && (Worth(1009, 7), Worth(1009, 4), Worth(1009, 5), Worth(1009, 6)) == (105, 105, 120, 120),
            "Ausrüstung: jede Schwierigkeit hat ihre Gegenstandsstufe, heroisch und Übung folgen den anderen");
        foreach (var (id, d) in Dungeons.All)
            foreach (var (mode, m) in d.Modes)
            {
                int tid = d.Stops.SelectMany(s => s.Bosses).First(b => b.Difficulties.Contains(mode)).Tid, worth = Dungeons.GearLevel(id, tid, mode);
                Expect(worth > 0 && Enumerable.Range(0, 10).Where(v => Combat.IsClass(v)).All(v => Enumerable.Range(0, 20).All(_ => Equips.Piece(worth, v, m.Level) is not 0 and var piece && Items.For(piece, v) && Items.Of(piece)!.Level <= m.Level
                    && Equips.Of(piece) is { Pvp: false } k && k.Level <= worth && Equips.Draw(piece).Basic.Length > 0)), $"Dungeon {id}, Schwierigkeit {mode}: Ausrüstung bis Stufe {worth} für jede Klasse");
            }
        var often = Enumerable.Range(0, 400).Select(_ => Equips.Piece(60, 1, 73)).ToArray();
        Expect(often.All(k => Equips.Of(k)!.Level == 60 && Goods.QualityOf(k) == 5) && often.Select(k => Items.Of(k)!.Slots).Distinct().Count() > 10, "Ausrüstung: die beste Qualität der Stufe, für alle Plätze");
        Expect(Equips.Piece(60, 1, Levels.First) is not 0 and var early && Items.Of(early)!.Level <= Levels.First && Equips.Of(early)!.Level < 60 && Equips.Piece(0, 1, 73) == 0, "Ausrüstung: niemand bekommt etwas, das er noch nicht tragen kann");
        Expect(new Loot().Pieces(Boss, 1, 1) == 1 && new Loot().Pieces(Boss, 5, 1) == 1 && new Loot().Pieces(Boss, 6, 1) == 2 && new Loot().Pieces(Boss, 5, 0) == 0 && own.Pieces(Boss, 5, 1) == 0
            && Loot.Parse("{\"listed\":{\"chance\":30}}").Gear.Chance == 100 && Loot.Parse(Loot.Example).Gear.Chance == 100 && Loot.Parse("{\"gear\":{\"chance\":0}}").Pieces(Boss, 5, 1) == 0 && Refused("{\"gear\":{\"chance\":100,\"max\":21}}"),
            "Ausrüstung: ein Teil je angefangene fünf Spieler, auch mit einer älteren loot.json, abschaltbar");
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
