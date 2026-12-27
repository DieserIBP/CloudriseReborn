using System.Collections.Immutable;

namespace CloudriseReborn;

/// <summary>
/// The home of an account with everything in it. It never changes, a changed copy takes its place (see <see cref="Homes"/>). Island 0: it was given back,
/// everything else is kept for the next plot.
/// </summary>
sealed record Home(long Id, string Account, int Planet, int Island, string Name, long Owner, string OwnerName, DateTime Bought)
{
    public int Level { get; init; } = 1;
    public int Land { get; init; } = 1;
    /// <summary>Whether others see the home in the list and may ask for the way there.</summary>
    public bool Public { get; init; } = true;
    public string Music { get; init; } = "";
    /// <summary>The number of the piece put up last. Numbers are never used again.</summary>
    public long LastPiece { get; init; }
    public ImmutableArray<long> Pond { get; init; } = NoPond;
    public ImmutableSortedDictionary<int, long> Resources { get; init; } = ImmutableSortedDictionary<int, long>.Empty;
    public ImmutableSortedDictionary<int, long> Facilities { get; init; } = ImmutableSortedDictionary<int, long>.Empty;
    /// <summary>All furniture the home owns, also what stands somewhere.</summary>
    public ImmutableSortedDictionary<int, long> Objects { get; init; } = ImmutableSortedDictionary<int, long>.Empty;
    public ImmutableSortedDictionary<int, long> Essences { get; init; } = ImmutableSortedDictionary<int, long>.Empty;
    public ImmutableSortedSet<int> Recipes { get; init; } = [];
    public ImmutableSortedDictionary<int, Soil> Soils { get; init; } = ImmutableSortedDictionary<int, Soil>.Empty;
    /// <summary>Who may build along.</summary>
    public ImmutableSortedDictionary<long, Guest> Guests { get; init; } = ImmutableSortedDictionary<long, Guest>.Empty;
    public ImmutableDictionary<long, Piece> Pieces { get; init; } = ImmutableDictionary<long, Piece>.Empty;
    /// <summary>Kind 0: the whole home by slot, 1 to 4: prefabs of that size.</summary>
    public ImmutableDictionary<(int Kind, int Slot), Plan> Plans { get; init; } = ImmutableDictionary<(int, int), Plan>.Empty;

    public static readonly ImmutableArray<long> NoPond = [.. new long[HomeRules.WaterCells / 64]];

    public sealed record Soil(int Seed, int Essence, long Planted, int Watered, long WateredAt);
    public sealed record Guest(string Name, long Vocation);
    /// <summary>Where a piece stands: relative to its parent, or to the island if that is 0. White: shown as a model without owning it.</summary>
    public sealed record Piece(long Uid, int Object, long Parent, double X, double Y, double Z, double W, double Yaw, double Pitch, double Roll, double Scale, bool Wall, string State = "", bool White = false, string Links = "");
    public sealed record Plan(string Name, DateTime Saved, ImmutableArray<long> Pond, ImmutableArray<Piece> Pieces);

    public bool Stands => Island != 0;
    public int Facility(int id) => (int)Math.Max(1, Facilities.GetValueOrDefault(id));
    public long Has(int resource) => Resources.GetValueOrDefault(resource);
    public int PondCells => Pond.Sum(PopCount);
    static int PopCount(long n) => System.Numerics.BitOperations.PopCount((ulong)n);
    public (long Real, long White) Placed(int id)
    {
        long real = id == HomeRules.Water ? Pond.Sum(PopCount) : 0, white = 0;
        foreach (var p in Pieces.Values) if (p.Object == id) { if (p.White) white++; else real++; }
        return (real, white);
    }
    public long Points => Pieces.Values.Sum(p => (long)(HomeRules.Data.Objects.GetValueOrDefault(p.Object)?.Points ?? 0));
    public long Render => Pieces.Values.Sum(p => (long)(HomeRules.Data.Objects.GetValueOrDefault(p.Object)?.Render ?? 0));

    /// <summary>The home without so much of each of the twelve kinds, null if something is missing.</summary>
    public Home? Spend(int[] cost)
    {
        var left = Resources;
        for (int i = 0; i < cost.Length; i++)
        {
            if (cost[i] == 0) continue;
            if (Has(i + 1) < cost[i]) return null;
            left = left.SetItem(i + 1, Has(i + 1) - cost[i]);
        }
        return this with { Resources = left };
    }

    /// <summary>What does not fit is lost, as the client warns.</summary>
    public Home Earn(IReadOnlyList<int> gain)
    {
        var most = HomeRules.Limits(this);
        var now = Resources;
        for (int i = 0; i < gain.Count; i++)
            if (gain[i] > 0) now = now.SetItem(i + 1, Math.Max(Has(i + 1), Math.Min(most[i], Has(i + 1) + gain[i])));
        return this with { Resources = now };
    }

    /// <summary>A piece with everything that stands on it, itself first.</summary>
    public List<Piece> With(long uid)
    {
        var all = new List<Piece>();
        if (!Pieces.TryGetValue(uid, out var root)) return all;
        all.Add(root);
        var on = Pieces.Values.Where(p => p.Parent != 0).ToLookup(p => p.Parent);
        // A damaged saved layout must not make a removal or move loop forever.
        var seen = new HashSet<long> { root.Uid };
        for (int i = 0; i < all.Count; i++)
            foreach (var child in on[all[i].Uid])
                if (seen.Add(child.Uid)) all.Add(child);
        return all;
    }
}

/// <summary>What the lists show of a home, and what finds it.</summary>
sealed record HomeEntry(long Id, string Account, int Planet, int Island, string Name, long Owner, string OwnerName, int Level, bool Public);

/// <summary>All homes. The list is always there, a home itself is read when somebody needs it and then kept.</summary>
sealed class Homes
{
    readonly IStorage _store;
    readonly Lock _lock = new();
    readonly Dictionary<long, HomeEntry> _all;
    readonly Dictionary<long, Home> _open = [];
    long _last;

    public Homes(IStorage store)
    {
        _store = store;
        _all = store.HomeEntries().ToDictionary(h => h.Id);
        _last = _all.Count == 0 ? 0 : _all.Keys.Max();
    }

    static HomeEntry Short(Home h) => new(h.Id, h.Account, h.Planet, h.Island, h.Name, h.Owner, h.OwnerName, h.Level, h.Public);

    public Home? Of(string account)
    {
        lock (_lock) return _all.Values.FirstOrDefault(h => h.Account.Equals(account, StringComparison.OrdinalIgnoreCase)) is { } mine ? Open(mine.Id) : null;
    }

    public Home? At(int planet, int island)
    {
        lock (_lock) return island != 0 && _all.Values.FirstOrDefault(h => h.Planet == planet && h.Island == island) is { } here ? Open(here.Id) : null;
    }

    public List<HomeEntry> On(int planet) { lock (_lock) return [.. _all.Values.Where(h => h.Planet == planet && h.Island != 0).OrderBy(h => h.Island)]; }

    Home? Open(long id) => _open.TryGetValue(id, out var h) ? h : _store.Home(id) is { } read ? _open[id] = read : null;

    /// <summary>Puts a changed copy in the place of the home and saves it. The change returns null if it is not possible. Nothing else touches the home meanwhile.</summary>
    public Home? Change(long id, Func<Home, Home?> change)
    {
        lock (_lock)
        {
            if (Open(id) is not { } before || change(before) is not { } after) return null;
            if (ReferenceEquals(before, after)) return after;
            _store.SaveHome(after);
            _all[id] = Short(after);
            return _open[id] = after;
        }
    }

    /// <summary>A plot for an account, its first one or the next after giving one back. Null if somebody else was faster or the account has one.</summary>
    public Home? Buy(string account, long owner, string ownerName, int planet, int island, string name)
    {
        lock (_lock)
        {
            if (island is < 1 or > HomeRules.Islands || !HomeRules.IsPlanet(planet) || At(planet, island) is not null) return null;
            var now = DateTime.UtcNow;
            if (Of(account) is { } old) return old.Stands ? null : Change(old.Id, h => h with { Planet = planet, Island = island, Name = name, Owner = owner, OwnerName = ownerName });
            var home = new Home(++_last, account, planet, island, name, owner, ownerName, now);
            _store.SaveHome(home);
            _all[home.Id] = Short(home);
            return _open[home.Id] = home;
        }
    }

    /// <summary>The first free plot of a galaxy, counted through all universes from 1.</summary>
    public (int Planet, int Island)? Free(long galaxy)
    {
        lock (_lock)
        {
            if (galaxy is < 1 or > 200) return null;
            int first = (int)(galaxy - 1) * HomeRules.GalaxySize + HomeRules.FirstPlanet;
            var taken = _all.Values.Where(h => h.Island != 0).Select(h => (h.Planet, h.Island)).ToHashSet();
            for (int planet = first; HomeRules.IsPlanet(planet) && planet < first + HomeRules.GalaxySize; planet++)
                for (int island = 1; island <= HomeRules.Islands; island++)
                    if (!taken.Contains((planet, island))) return (planet, island);
            return null;
        }
    }

    /// <summary>To another plot, with everything.</summary>
    public Home? Move(long id, int planet, int island)
    {
        lock (_lock)
            return island is < 1 or > HomeRules.Islands || !HomeRules.IsPlanet(planet) || At(planet, island) is not null ? null
                : Change(id, h => h.Stands ? h with { Planet = planet, Island = island } : null);
    }
}
