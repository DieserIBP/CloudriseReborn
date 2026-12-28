using System.Collections.Immutable;

namespace CloudriseReborn;

/// <summary>
/// Furniture: putting up, moving and taking away, the pond, doors, lamps and seats, saved states of a home and prefabs.
/// The client has checked everything already, the server checks it again. If they disagree the player gets the island once more as it really is.
/// </summary>
sealed partial class Game
{
    // From the client. The first value of the first six is the version of the island, which we do not need: there is only one order of changes.
    const int PutPiece = 15, PutPrefab = 194, TakePiece = 64, MovePiece = 116, FloodCell = 475, SetPiece = 21, SitDown = 493, TouchPiece = 156,
        SavePlan = 245, LoadPlan = 555, NamePlan = 330, KeepPrefab = 124, PrefabFromItem = 210, PrefabToItem = 440, ClearPrefab = 374;
    // To the client
    const int PieceAdded = 444, PrefabAdded = 174, PieceTaken = 120, PieceMoved = 89, PieceSet = 217, CellFlooded = 162, SeatChanged = 133,
        PlanSaved = 357, PlanLoaded = 136, PlanNamed = 502, PrefabKept = 104, PrefabCleared = 343, IslandPrefab = 771;

    const long BuildVersion = 1;
    const int PlanSlots = 5, PlanRest = 60_000; // the client itself saves and loads once a minute. How many slots there are is our own rule
    const int MostLinks = 50;
    readonly System.Collections.Concurrent.ConcurrentDictionary<long, long> _loadAgain = []; // load cooldown per home

    static bool IsBuilding(int msg) => msg is PutPiece or PutPrefab or TakePiece or MovePiece or FloodCell or SetPiece or SitDown or TouchPiece
        or SavePlan or LoadPlan or NamePlan or KeepPrefab or PrefabFromItem or PrefabToItem or ClearPrefab;

    static LuaTable PieceView(Home.Piece p, IEnumerable<long>? on = null) => new LuaTable().Set("uid", p.Uid).Set("tid", p.Object).Set("parent", p.Parent)
        .Set("pos", new Float4(p.X, p.Y, p.Z, p.W)).Set("ori", new Float4(p.Yaw, p.Pitch, p.Roll, 0))
        .Set("scale", p.Scale).Set("wall", p.Wall).Set("children", Keyed((on ?? []).Select(u => KeyValuePair.Create(u, true)), u => u, _ => true))
        .Set("interactive", p.State).Set("white", p.White ? true : null).Set("links", Keyed(LinksOf(p).Select(u => KeyValuePair.Create(u, true)), u => u, _ => true));
    static IEnumerable<long> LinksOf(Home.Piece p) => p.Links.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(long.Parse);

    static LuaTable PlansView(Home h)
    {
        var t = new LuaTable().Set("extra_slot_num", PlanSlots - 1);
        for (int slot = 1; slot <= PlanSlots; slot++)
            t.Array.Add(h.Plans.GetValueOrDefault((0, slot)) is { } p ? new LuaTable().Set("timestamp", InMilliseconds(p.Saved)).Set("name", p.Name) : new LuaTable().Set("timestamp", 0).Set("name", ""));
        return t;
    }

    static LuaTable PrefabView(Home h, Home.Plan p) => new LuaTable().Set("inst_map", new LuaTable([.. p.Pieces.Select(x => (object?)PieceView(x))])).Set("name", p.Name)
        .Set("timestamp", InMilliseconds(p.Saved)).Set("uid", 0).Set("pid", h.Owner);
    static LuaTable PrefabsView(Home h) => new([.. Enumerable.Range(1, 4).Select(size => (object?)Keyed(h.Plans.Where(p => p.Key.Kind == size), k => (long)k.Slot, p => PrefabView(h, p)).Set("extra_slot_num", 0))]);

    async Task Build(Connection c, int msg, object?[] a, CancellationToken stop)
    {
        // Plans checks plot ownership for layout changes. Personal prefab storage is independent of the scene.
        if (msg is SavePlan or LoadPlan or NamePlan or KeepPrefab or PrefabFromItem or PrefabToItem or ClearPrefab) { await Plans(c, msg, a, stop); return; }
        if (HomeHere(c) is not { } home) return;
        if (_fight.DeathOf(Pid(c.Selected!)) is not null) return;
        switch (msg)
        {
            case SitDown when a.ElementAtOrDefault(0) is long seat:
                Sit(c, home, seat);
                return;
            case TouchPiece when a.ElementAtOrDefault(0) is long touched:
                if (home.Pieces.TryGetValue(touched, out var thing) && HomeRules.Data.Objects.GetValueOrDefault(thing.Object) is { Buff: > 0 } gives) _fight.Give(Pid(c.Selected!), gives.Buff);
                return;
            // Doors and lamps are for everybody who is there.
            case SetPiece when a.ElementAtOrDefault(1) is long used && a.ElementAtOrDefault(2) is "interactive" && a.ElementAtOrDefault(3) is null or string { Length: <= 32 }:
                var state = a.ElementAtOrDefault(3) as string ?? "";
                if (!state.All(char.IsAsciiLetterOrDigit)) return;
                if (_homes.Change(home.Id, h => h.Pieces.GetValueOrDefault(used) is { } p && HomeRules.Data.Objects.GetValueOrDefault(p.Object) is { Script.Length: > 0 }
                    ? h with { Pieces = h.Pieces.SetItem(used, p with { State = state }) } : null) is { } switched) Show(switched, PieceSet, used, "interactive", state);
                return;
        }
        if (!Owns(c, home) || !HomeRules.OnPlot(c.Place, home.Island)) { await Resync(c, home, stop); return; }
        bool ok = msg switch
        {
            PutPiece => At(a, 1) is { } tid && Standing(a, 2) is { } at && Put(home, tid, at),
            MovePiece => a.ElementAtOrDefault(1) is long uid && Standing(a, 2) is { } to && Move(home, uid, to),
            TakePiece => a.ElementAtOrDefault(1) is long gone && Take(home, gone),
            PutPrefab => Standing(a, 1) is { } place && a.ElementAtOrDefault(6) is LuaTable list && PutAll(home, list, place),
            FloodCell => At(a, 1) is { } cell && At(a, 2) is long wet && wet is 0 or 1 && Flood(home, cell, wet == 1),
            SetPiece => a.ElementAtOrDefault(1) is long piece && a.ElementAtOrDefault(2) is string what && SetTo(home, piece, what, a.ElementAtOrDefault(3)),
            _ => false,
        };
        if (!ok) { c.Log($"Building message {msg} is not possible"); await Resync(c, home, stop); }
    }

    /// <summary>The island once more as it is: the client shows what it has tried already.</summary>
    async Task Resync(Connection c, Home home, CancellationToken stop)
    {
        if (c.Watch.Resync.Take() && _homes.At(home.Planet, home.Island) is { } now) await c.Send(stop, IslandAgain, now.Island, IslandView(now, c));
    }

    // ---- where something stands: position, turn, size, on a wall, on which other piece

    sealed record Stand(double X, double Y, double Z, double W, double Yaw, double Pitch, double Roll, double Scale, bool Wall, long Parent);

    static Stand? Standing(object?[] a, int from)
    {
        static double? Axis(LuaTable t, string name, int index) => Num(t[name] ?? t.Array.ElementAtOrDefault(index));
        static LuaTable? Vector(object? v) => v is Float4 f ? new LuaTable(f.X, f.Y, f.Z, f.W) : v as LuaTable;
        if (Vector(a.ElementAtOrDefault(from)) is not { } pos || Vector(a.ElementAtOrDefault(from + 1)) is not { } ori || Num(a.ElementAtOrDefault(from + 2)) is not { } scale) return null;
        if (Axis(pos, "x", 0) is not { } x || Axis(pos, "y", 1) is not { } y || Axis(pos, "z", 2) is not { } z) return null;
        if (Axis(ori, "x", 0) is not { } yaw || Axis(ori, "y", 1) is not { } pitch || Axis(ori, "z", 2) is not { } roll) return null;
        if (new[] { x, y, z }.Any(v => Math.Abs(v) > HomeRules.Reach) || new[] { yaw, pitch, roll }.Any(v => Math.Abs(v) > 10_000)) return null;
        double w = Math.Clamp(Axis(pos, "w", 3) ?? 0, -HomeRules.Reach, HomeRules.Reach);
        return new(x, y, z, w, yaw, pitch, roll, scale, a.ElementAtOrDefault(from + 3) is true or 1L, a.ElementAtOrDefault(from + 4) as long? ?? 0);
    }

    static bool FitsSize(HomeRules.Object o, double scale) => o.Scalable ? scale >= o.Smallest - 0.001 && scale <= o.Largest + 0.001 : scale is > 0 and <= 10;
    static Home.Piece Placed(long uid, int tid, Stand at) => new(uid, tid, at.Parent, at.X, at.Y, at.Z, at.W, at.Yaw, at.Pitch, at.Roll, at.Scale, at.Wall);

    bool Put(Home home, long tid, Stand at)
    {
        if (tid is < 1 or > int.MaxValue || tid == HomeRules.Water || !HomeRules.Data.Objects.TryGetValue((int)tid, out var o) || !FitsSize(o, at.Scale)) return false;
        var after = _homes.Change(home.Id, h =>
        {
            var land = HomeRules.Data.Lands[h.Land];
            if (at.Parent != 0 && !h.Pieces.ContainsKey(at.Parent) || h.Pieces.Count >= land.Objects || h.Render + o.Render > land.Render || h.Placed((int)tid).Real >= h.Objects.GetValueOrDefault((int)tid)) return null;
            long uid = h.LastPiece + 1;
            return h with { LastPiece = uid, Pieces = h.Pieces.Add(uid, Placed(uid, (int)tid, at)) };
        });
        if (after is null) return false;
        Show(after, PieceAdded, PieceView(after.Pieces[after.LastPiece]));
        return true;
    }

    bool Move(Home home, long uid, Stand to)
    {
        var after = _homes.Change(home.Id, h =>
        {
            if (!h.Pieces.TryGetValue(uid, out var p) || !FitsSize(HomeRules.Data.Objects[p.Object], to.Scale)) return null;
            if (to.Parent != 0 && (!h.Pieces.ContainsKey(to.Parent) || h.With(uid).Any(on => on.Uid == to.Parent))) return null; // not on itself
            return h with { Pieces = h.Pieces.SetItem(uid, Placed(uid, p.Object, to) with { State = p.State, White = p.White, Links = p.Links }) };
        });
        if (after is null) return false;
        Show(after, PieceMoved, PieceView(after.Pieces[uid], after.Pieces.Values.Where(p => p.Parent == uid).Select(p => p.Uid)));
        return true;
    }

    /// <summary>
    /// Takes a piece away, always with everything on it. The client can also ask to leave that where it is, but its way to compute the new places is not known.
    /// Nothing is lost, all of it goes back into the store.
    /// </summary>
    bool Take(Home home, long uid)
    {
        long[] gone = [];
        var after = _homes.Change(home.Id, h =>
        {
            gone = [.. h.With(uid).Select(p => p.Uid)];
            return gone.Length == 0 ? null : h with { Pieces = h.Pieces.RemoveRange(gone) };
        });
        if (after is null) return false;
        Show(after, PieceTaken, new LuaTable([.. gone.Select(u => (object?)u)]), true);
        foreach (var o in Around(after)) if (o.Visit.Seat is { } seat && gone.Contains(seat.Piece)) StandUp(o);
        return true;
    }

    bool Flood(Home home, long cell, bool wet)
    {
        if (cell is < 0 or >= HomeRules.WaterCells) return false;
        int at = (int)cell / 64;
        long bit = 1L << (int)(cell % 64);
        bool changed = false;
        var after = _homes.Change(home.Id, h =>
        {
            if ((h.Pond[at] & bit) != 0 == wet) return h;
            if (wet && (h.PondCells >= HomeRules.MostWater || h.PondCells >= h.Objects.GetValueOrDefault(HomeRules.Water))) return null;
            changed = true;
            return h with { Pond = h.Pond.SetItem(at, h.Pond[at] ^ bit) };
        });
        if (after is null) return false;
        if (changed) Show(after, CellFlooded, cell, wet ? 1 : 0);
        return true;
    }

    /// <summary>"white": shown as a model that needs none from the store. "links": the doors a switch opens.</summary>
    bool SetTo(Home home, long uid, string what, object? value)
    {
        long[] links = [];
        if (what == "links")
        {
            if (value is not (null or LuaTable)) return false;
            links = [.. ((value as LuaTable)?.Hash ?? []).Where(l => l.Value is true).Select(l => l.Key).OfType<long>().Concat(((value as LuaTable)?.Array ?? []).Select((l, i) => (On: l is true, Uid: i + 1L)).Where(l => l.On).Select(l => l.Uid)).Distinct()];
            if (links.Length > MostLinks) return false;
        }
        else if (what != "white" || value is not (null or bool)) return false;
        var after = _homes.Change(home.Id, h =>
        {
            if (!h.Pieces.TryGetValue(uid, out var p)) return null;
            if (what == "links") return links.All(h.Pieces.ContainsKey) ? h with { Pieces = h.Pieces.SetItem(uid, p with { Links = string.Join(',', links) }) } : null;
            bool white = value is true;
            if (white == p.White) return h;
            if (white ? !HomeRules.Data.Objects[p.Object].White : h.Placed(p.Object).Real >= h.Objects.GetValueOrDefault(p.Object)) return null;
            return h with { Pieces = h.Pieces.SetItem(uid, p with { White = white }) };
        });
        if (after is null) return false;
        Show(after, PieceSet, uid, what, what == "white" ? value is true ? true : null : Keyed(links.Select(l => KeyValuePair.Create(l, true)), l => l, _ => true));
        return true;
    }

    async Task ClearHome(Connection c, CancellationToken stop)
    {
        if (HomeHere(c) is not { } home || !Owns(c, home) || !HomeRules.OnPlot(c.Place, home.Island)) return;
        if (_homes.Change(home.Id, h => h with { Pieces = h.Pieces.Clear(), Pond = Home.NoPond }) is { } empty) await ShowAgain(empty, stop);
    }

    async Task ShowAgain(Home h, CancellationToken stop)
    {
        foreach (var o in Around(h)) { o.Visit.Seat = null; await o.Send(stop, IslandAgain, h.Island, IslandView(h, o)); }
    }

    // ---- seats

    void Sit(Connection c, Home home, long uid)
    {
        if (c.Visit.Seat is { } now) { StandUp(c); if (now.Piece == uid) return; }
        if (!home.Pieces.TryGetValue(uid, out var piece) || !HomeRules.Data.Seats.TryGetValue(piece.Object, out int seats)) return;
        int slot;
        lock (_world)
        {
            var taken = _online.Values.Where(o => o.Visit.Seat?.Piece == uid && o.Visit.Island == home.Island && PlanetOf(o.Place) == home.Planet).Select(o => o.Visit.Seat!.Value.Slot).ToHashSet();
            slot = Enumerable.Range(1, seats).FirstOrDefault(s => !taken.Contains(s));
            if (slot == 0) return;
            c.Visit.Seat = (uid, slot, c.Place, Environment.TickCount64);
        }
        Show(home, SeatChanged, Pid(c.Selected!), uid, slot);
    }

    void StandUp(Connection c)
    {
        if (c.Visit.Seat is not { } seat) return;
        c.Visit.Seat = null;
        if (HomeHere(c) is { } home) Show(home, SeatChanged, Pid(c.Selected!), seat.Piece, null);
    }

    /// <summary>Whoever walks away does not sit any more. Sitting down itself moves the player too, so the place only counts a moment later.</summary>
    void StandUpIfGone(Connection c)
    {
        if (c.Visit.Seat is not { } seat) return;
        if (Environment.TickCount64 - seat.Since < 2000) c.Visit.Seat = seat with { At = c.Place };
        else if (Math.Pow(c.Place.X - seat.At.X, 2) + Math.Pow(c.Place.Y - seat.At.Y, 2) > 100 * 100) StandUp(c);
    }

    // ---- prefabs and saved states

    /// <summary>
    /// The pieces of a prefab as the client sends them: the first one is the root, each names the number of the piece it stands on, which comes before it. Null if something is wrong.
    /// </summary>
    static ImmutableArray<Home.Piece>? Pieces(LuaTable list, int most)
    {
        var rows = list.Array.Count > 0 ? list.Array : [.. list.Hash.Where(p => p.Key is long).OrderBy(p => (long)p.Key).Select(p => p.Value)];
        if (rows.Count is 0 || rows.Count > most) return null;
        var all = ImmutableArray.CreateBuilder<Home.Piece>();
        var known = new Dictionary<long, long>();
        foreach (var row in rows)
        {
            if (row is not LuaTable t || t["tid"] is not long tid || tid is < 1 or > int.MaxValue || t["uid"] is not long uid || !HomeRules.Data.Objects.TryGetValue((int)tid, out var o)) return null;
            if (Standing([t["pos"], t["ori"], t["scale"] ?? 1L, t["wall"], t["parent"] ?? 0L], 0) is not { } at || !FitsSize(o, at.Scale) || !o.Prefab && all.Count > 0) return null;
            long parent = 0;
            if (all.Count > 0 && !known.TryGetValue(at.Parent, out parent)) return null;
            if (!known.TryAdd(uid, all.Count + 1)) return null;
            all.Add(Placed(all.Count + 1, (int)tid, at with { Parent = parent }));
        }
        return all.ToImmutable();
    }

    bool PutAll(Home home, LuaTable list, Stand at)
    {
        if (Pieces(list, HomeRules.Data.Plans.Values.Max(p => p.Objects) + 1) is not { } pieces) return false;
        // The root is one of the four empty bases, everybody has them.
        bool based = pieces[0].Object is >= 1 and <= 4;
        if (!FitsSize(HomeRules.Data.Objects[pieces[0].Object], at.Scale)) return false;
        long first = 0;
        var after = _homes.Change(home.Id, h =>
        {
            var land = HomeRules.Data.Lands[h.Land];
            if (at.Parent != 0 && !h.Pieces.ContainsKey(at.Parent) || h.Pieces.Count + pieces.Length > land.Objects || h.Render + pieces.Sum(p => (long)HomeRules.Data.Objects[p.Object].Render) > land.Render) return null;
            if (pieces.Skip(based ? 1 : 0).GroupBy(p => p.Object).Any(g => h.Placed(g.Key).Real + g.Count() > h.Objects.GetValueOrDefault(g.Key))) return null;
            first = h.LastPiece;
            var added = pieces.Select(p => p.Uid == 1 ? Placed(first + 1, p.Object, at) with { White = based } : p with { Uid = first + p.Uid, Parent = first + p.Parent });
            return h with { LastPiece = first + pieces.Length, Pieces = h.Pieces.AddRange(added.Select(p => KeyValuePair.Create(p.Uid, p))) };
        });
        if (after is null) return false;
        var on = after.Pieces.Values.Where(p => p.Uid > first && p.Parent > first).ToLookup(p => p.Parent, p => p.Uid);
        Show(after, PrefabAdded, new LuaTable([.. after.Pieces.Values.Where(p => p.Uid > first + 1).OrderBy(p => p.Uid).Select(p => (object?)PieceView(p, on[p.Uid]))]), PieceView(after.Pieces[first + 1], on[first + 1]));
        return true;
    }

    /// <summary>A saved state: everything that is there again, as far as the home owns enough. What is missing becomes a model, or stays away with all that stood on it.</summary>
    static Home Restored(Home h, Home.Plan plan)
    {
        var land = HomeRules.Data.Lands[h.Land];
        var left = h.Objects.ToDictionary();
        var there = new Dictionary<long, Home.Piece>();
        long render = 0;
        foreach (var p in plan.Pieces)
        {
            if (!HomeRules.Data.Objects.TryGetValue(p.Object, out var o) || p.Parent != 0 && !there.ContainsKey(p.Parent) || there.Count >= land.Objects || render + o.Render > land.Render) continue;
            bool white = p.White || left.GetValueOrDefault(p.Object) < 1;
            if (white && !o.White && p.Object > 4) continue;
            if (!white) left[p.Object]--;
            render += o.Render;
            there[p.Uid] = p with { White = white };
        }
        var pond = h.Objects.GetValueOrDefault(HomeRules.Water) >= plan.Pond.Sum(n => (long)System.Numerics.BitOperations.PopCount((ulong)n)) ? plan.Pond : Home.NoPond;
        return h with { Pieces = there.ToImmutableDictionary(), Pond = pond, LastPiece = Math.Max(h.LastPiece, there.Keys.DefaultIfEmpty().Max()) };
    }

    /// <summary>The pieces so that each comes after the one it stands on.</summary>
    static ImmutableArray<Home.Piece> InOrder(Home h)
    {
        var on = h.Pieces.Values.ToLookup(p => p.Parent);
        var all = on[0].OrderBy(p => p.Uid).ToList();
        for (int i = 0; i < all.Count; i++) all.AddRange(on[all[i].Uid]);
        return [.. all];
    }

    async Task Plans(Connection c, int msg, object?[] a, CancellationToken stop)
    {
        if (_homes.Of(c.Account) is not { Stands: true } mine) { await Tell(c, "You do not have a home", stop); return; }
        if (msg is (SavePlan or LoadPlan or NamePlan) && !OnOwnPlot(c))
        {
            await Tell(c, "Stand on your own building plot.", stop);
            return;
        }
        switch (msg)
        {
            case SavePlan or LoadPlan when At(a, 0) is >= 1 and <= PlanSlots and var slot:
                // The panel times saves per slot and loads separately.
                long now = Environment.TickCount64;
                long wait = msg == LoadPlan ? _loadAgain.GetValueOrDefault(mine.Id) - now
                    : mine.Plans.TryGetValue((0, (int)slot), out var prior) ? InMilliseconds(prior.Saved) + PlanRest - Milliseconds : 0;
                if (wait > 0 && !c.Admin) { await Tell(c, $"Please wait {(wait + 999) / 1000} seconds", stop); return; }
                if (msg == LoadPlan)
                {
                    if (!mine.Plans.TryGetValue((0, (int)slot), out var plan)) { await Tell(c, "Nothing is saved there", stop); return; }
                    if (_homes.Change(mine.Id, h => Restored(h, plan)) is not { } restored) return;
                    _loadAgain[mine.Id] = now + PlanRest;
                    await ShowAgain(restored, stop);
                    TellOwner(restored, PlanLoaded, slot, 0);
                }
                else
                {
                    var saved = _homes.Change(mine.Id, h => h with { Plans = h.Plans.SetItem((0, (int)slot), new(h.Plans.GetValueOrDefault((0, (int)slot))?.Name ?? $"Blueprint {slot}", DateTime.UtcNow, h.Pond, InOrder(h))) })!;
                    await SendOwnHome(c, stop);
                    TellOwner(saved, PlanSaved, slot, InMilliseconds(saved.Plans[(0, (int)slot)].Saved));
                }
                break;
            case NamePlan when At(a, 0) is >= 1 and <= PlanSlots and var slot && a.ElementAtOrDefault(1) is string name:
                if (!IsHomeName(name = name.Trim())) { await Tell(c, "The name needs 2 to 10 letters or digits", stop); return; }
                if (_homes.Change(mine.Id, h => h.Plans.TryGetValue((0, (int)slot), out var p) ? h with { Plans = h.Plans.SetItem((0, (int)slot), p with { Name = name }) } : null) is { } named) TellOwner(named, PlanNamed, slot, name);
                else await Tell(c, "Save this blueprint before naming it.", stop);
                break;
            case KeepPrefab when At(a, 1) is >= 1 and <= 4 and var size && At(a, 2) is { } slot && a.ElementAtOrDefault(3) is LuaTable list:
            {
                var limit = HomeRules.Data.Plans[(int)size];
                var title = (a.ElementAtOrDefault(4) as string ?? "").Trim();
                if (slot < 1 || slot > HomeRules.Data.Levels[mine.Level].Plans[size - 1] || !IsHomeName(title)) { await Tell(c, "This prefab cannot be saved: no such place, or the name does not have 2 to 10 letters or digits", stop); return; }
                if (Pieces(list, limit.Objects + 1) is not { } pieces || pieces[0].Object != size || pieces.Sum(p => (long)HomeRules.Data.Objects[p.Object].Render) > limit.Render) { await Tell(c, "This prefab is too large or has pieces that cannot be part of one", stop); return; }
                if (_homes.Change(mine.Id, h => h with { Plans = h.Plans.SetItem(((int)size, (int)slot), new(title, DateTime.UtcNow, Home.NoPond, pieces)) }) is not { } kept) return;
                var plan = kept.Plans[((int)size, (int)slot)];
                await c.Send(stop, PrefabKept, a.ElementAtOrDefault(0), size, slot, InMilliseconds(plan.Saved), 0, Pid(c.Selected!), title);
                Show(kept, IslandPrefab, size, slot, PrefabView(kept, plan));
                break;
            }
            case ClearPrefab when At(a, 0) is >= 1 and <= 4 and var size && At(a, 1) is >= 1 and <= 100 and var slot:
                if (_homes.Change(mine.Id, h => h with { Plans = h.Plans.Remove(((int)size, (int)slot)) }) is not { } cleared) return;
                TellOwner(cleared, PrefabCleared, size, slot);
                Show(cleared, IslandPrefab, size, slot, null);
                break;
            case PrefabFromItem or PrefabToItem:
                await Tell(c, "Prefabs as items are not possible on this server yet", stop);
                break;
            default:
                c.Log($"Home message {msg}: unexpected values");
                break;
        }
    }
}
