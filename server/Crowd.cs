namespace CloudriseReborn;

/// <summary>
/// Room for those whose place the client does not name. They are put next to somebody they belong to, and often that is the same spot for a whole crowd: nobody could click on
/// the one he is looking for. So each of them gets a spot of his own nearby, and enemies stand outside, away from the people.
/// </summary>
static class Crowd
{
    const double Room = 260, Arrival = 350, Farthest = 6400; // between two of them, and around the place where players arrive
    const double Outside = 3000, EnemyRoom = 500;
    public const double FarOutside = 12_000;

    /// <summary>Everybody in reach of their first spot, those with the smallest number first. The ones with a known place stay where they are.</summary>
    public static Quests.Npc[] Spread(Quests.Npc[] all, Place? arrival, Func<Quests.Npc, int> rank, Func<double, double, double, double, IEnumerable<(int X, int Y, int Z)>> around)
    {
        var taken = new Dictionary<(int, int), List<(double X, double Y)>>();
        static (int, int) In(double x, double y) => ((int)Math.Floor(x / Room), (int)Math.Floor(y / Room));
        void Take(double x, double y) => (taken.TryGetValue(In(x, y), out var here) ? here : taken[In(x, y)] = []).Add((x, y));
        bool Free(double x, double y)
        {
            if (arrival is { } a && Away(a.X - x, a.Y - y) < Arrival) return false;
            var (cx, cy) = In(x, y);
            for (int i = -1; i <= 1; i++) for (int k = -1; k <= 1; k++) if (taken.TryGetValue((cx + i, cy + k), out var here) && here.Any(p => Away(p.X - x, p.Y - y) < Room)) return false;
            return true;
        }
        foreach (var n in all) if (n.From != "guess") Take(n.X, n.Y);
        var moved = new Dictionary<long, Quests.Npc>();
        foreach (var n in all.Where(n => n.From == "guess").OrderBy(rank).ThenBy(n => n.Tid))
        {
            var at = n;
            if (!Free(n.X, n.Y))
                for (double far = 800; far <= Farthest; far *= 2)
                    if (around(n.X, n.Y, n.Z, far).Where(s => Free(s.X, s.Y)).Cast<(int X, int Y, int Z)?>().FirstOrDefault() is { } spot)
                    {
                        at = n with { X = spot.X, Y = spot.Y, Z = spot.Z, Face = (float)(Math.Atan2(n.Y - spot.Y, n.X - spot.X) * 180 / Math.PI) };
                        break;
                    }
            Take(at.X, at.Y);
            moved[n.Uid] = at;
        }
        return [.. all.Select(n => moved.GetValueOrDefault(n.Uid, n))];
    }

    static double Away(double x, double y) => Math.Sqrt(x * x + y * y);

    /// <summary>Whether somebody peaceful stands so close that an enemy there should leave players alone.</summary>
    public static bool IsNear(IEnumerable<Quests.Npc> people, Quests.Npc enemy) => people.Any(p => Away(p.X - enemy.X, p.Y - enemy.Y) < Outside / 2 && Math.Abs(p.Z - enemy.Z) < 1000);

    /// <summary>
    /// Where an enemy can stand that belongs to a place: the closest spot one can walk to that is outside. In a town that does not end, the one that is farthest from everybody.
    /// </summary>
    /// <param name="reachable">Spots and how far the way there is, the closest first.</param>
    public static float[]? Outdoors(IEnumerable<(float[] At, double Far)> reachable, IReadOnlyCollection<float[]> people, IReadOnlyCollection<float[]> enemies)
    {
        float[]? best = null;
        double most = 0;
        foreach (var (at, far) in reachable)
        {
            if (far > FarOutside) break;
            double Next(IReadOnlyCollection<float[]> all) => all.Count == 0 ? double.MaxValue : all.Min(p => Away(p[0] - at[0], p[1] - at[1]));
            if (far < 800 || Next(enemies) < EnemyRoom) continue;
            double off = Next(people);
            if (off >= Outside) return at;
            if (off > most) (best, most) = (at, off);
        }
        return best;
    }
}
