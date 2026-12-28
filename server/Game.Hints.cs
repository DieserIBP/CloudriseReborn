namespace CloudriseReborn;

/// <summary>
/// The hints for beginners (modules/tutorial and addons/GameGuide of the client). The client brings their texts and knows when one is due.
/// It asks the server to start it, and the server counts how often a player has seen it: the client asks no more when that is often enough.
/// </summary>
static class Hints
{
    public const int Start = 78, End = 284;            // from the client: hint, value for it / hint, broken off
    public const int Started = 278, Ended = 690;       // to the client: hint, how often seen, value / hint, how often seen
    public const int Seen = 445;                       // prop_sys_tutorial: {[hint] = how often}
    public const long Off = 1_000_000 + Seen;          // ours, kept beside the count: the player wants no hints. No property of the client has such a number
    public const int Last = 10_000, Most = 1_000;      // the client's highest number is below 400

    public static long CountOf(LuaTable? preferences, long hint) => (preferences?[(long)Seen] as LuaTable)?[hint] as long? ?? 0;

    /// <summary>Null if nothing changes: a wrong number, or already more hints than there can be.</summary>
    public static LuaTable? Counted(LuaTable? preferences, long hint)
    {
        var seen = preferences?[(long)Seen] as LuaTable;
        long count = CountOf(preferences, hint);
        return hint is < 1 or > Last || count >= Last || count == 0 && seen?.Hash.Count >= Most ? null : PlayerPreferences.With(seen, hint, count + 1);
    }
}

sealed partial class Game
{
    async Task<bool> HintMessage(Connection c, int msg, object?[] a, CancellationToken stop)
    {
        if (msg is not (Hints.Start or Hints.End)) return false;
        if (!c.InWorld || c.Selected is not { } actor || !Holds(c) || a.FirstOrDefault() is not (long hint and >= 1 and <= Hints.Last)) return true;
        var saved = actor[IStorage.PreferenceKey] as LuaTable;
        if (msg == Hints.Start)
        {
            if (saved?[Hints.Off] is true) return true;
            c.HintsShown.Add(hint); // the client asks again while it is still shown, for example at each red mark on the ground, and ignores the answer then
            await c.Send(stop, Hints.Started, hint, Hints.CountOf(saved, hint), a.ElementAtOrDefault(1) is long value ? value : null);
            return true;
        }
        // Broken off, for example because the window was closed: it counts if it was there to see. Done without the hint: nobody needs it any more.
        bool shown = c.HintsShown.Remove(hint), broken = a.ElementAtOrDefault(1) is true;
        if ((shown || !broken) && Hints.Counted(saved, hint) is { } seen)
        {
            saved = Keep(c, Hints.Seen, seen);
            await c.SendFrame(World.SyncUpdate, World.Preference(Pid(actor), Hints.Seen, seen), stop);
        }
        if (shown) await c.Send(stop, Hints.Ended, hint, Hints.CountOf(saved, hint));
        return true;
    }

    /// <summary>!hints off and !hints on, for every player.</summary>
    async Task<bool> HintCommand(Connection c, string line, CancellationToken stop)
    {
        var w = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (!w[0].Equals("!hints", StringComparison.OrdinalIgnoreCase)) return false;
        if (!Allowed(c, c.Watch.Lines.Take(), "too many chat lines")) return true;
        await With(c, stop, async () =>
        {
            if (!c.InWorld || c.Selected is not { } actor || !Holds(c)) return;
            bool off = w.ElementAtOrDefault(1)?.Equals("off", StringComparison.OrdinalIgnoreCase) == true, on = w.ElementAtOrDefault(1)?.Equals("on", StringComparison.OrdinalIgnoreCase) == true;
            if (off)
            {
                Keep(c, Hints.Off, true);
                foreach (long hint in c.HintsShown) await c.Send(stop, Hints.Ended, hint, Hints.CountOf(actor[IStorage.PreferenceKey] as LuaTable, hint));
                c.HintsShown.Clear();
            }
            else if (on)
            {
                Keep(c, Hints.Off, null);
                Keep(c, Hints.Seen, null);
                await c.SendFrame(World.SyncUpdate, World.Preference(Pid(actor), Hints.Seen, new LuaTable()), stop);
            }
            await Tell(c, off ? "No more hints for beginners" : on ? "All hints for beginners are shown again" : "Use: !hints off or !hints on", stop);
        });
        return true;
    }
}
