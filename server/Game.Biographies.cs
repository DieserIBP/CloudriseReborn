namespace CloudriseReborn;

/// <summary>The window of the biographies, and the way to those of their places that have no travel point.</summary>
sealed partial class Game
{
    async Task<bool> BiographyMessage(Connection c, int msg, object?[] a, CancellationToken stop)
    {
        if (msg is not (Biographies.Start or Biographies.Stop)) return false;
        if (!c.InWorld || c.Quests is not { } s || a.FirstOrDefault() is not long id) return true;
        if (msg == Biographies.Start && id is > 0 and < int.MaxValue) await Biographies.Play(c, s, (int)id, stop);
        else if (msg == Biographies.Stop && id != 0 && id == s.Biography) await Biographies.Leave(c, s, stop);
        await SaveQuests(c, stop);
        return true;
    }

    /// <summary>While the player walks: a new day brings other biographies, and a hidden place is reached with the help of the server.</summary>
    async Task WatchBiography(Connection c, CancellationToken stop)
    {
        if (c.Quests is not { } s || !c.InWorld) return;
        if (s.Open is not null && s.Day != Loot.Period(1, DateTime.Now)) await Biographies.Send(c, s, stop);
        if (s.Biography == 0 || Biographies.Next(s) is not var (quest, at, off) || c.Brought == (quest, at.Map)) return;
        long pid = Pid(c.Selected!);
        if (at.Map == c.Place.Map || !Biographies.IsHidden(at.Map) || c.Place.Copy is not null || c.Watching is not null || c.Lifting is not null || _fight.DeathOf(pid) is not null || _fight.IsFighting(pid)) return;
        c.Brought = (quest, at.Map);
        c.Log($"→ Biography {s.Biography} goes on on map {at.Map}");
        await Tell(c, "Your biography goes on in a place without a travel point. You can leave with the map, !biography brings you back", stop);
        await GoTo(c, Biographies.Beside(at, off), stop);
    }

    /// <summary>"!biography", for every player: back to the hidden place of the running biography.</summary>
    async Task<bool> BiographyCommand(Connection c, string line, CancellationToken stop)
    {
        if (!line.Trim().Equals("!biography", StringComparison.OrdinalIgnoreCase)) return false;
        if (!Allowed(c, c.Watch.Lines.Take(), "too many chat lines")) return true;
        await With(c, stop, () => BackToBiography(c, stop));
        return true;
    }

    async Task BackToBiography(Connection c, CancellationToken stop)
    {
        if (!c.InWorld) return;
        if (c.Quests is not { Biography: not 0 } s) await Tell(c, "No biography is running. Ctrl+L opens the window to start one", stop);
        else if (Biographies.Next(s) is not var (_, at, _)) await Tell(c, "The next step of your biography has no known place", stop);
        else if (at.Map == c.Place.Map) await Tell(c, "The next step of your biography is on this map. Follow the quest list", stop);
        else if (!Biographies.IsHidden(at.Map)) await Tell(c, "The next step of your biography is on another map. Click the quest in the list to see it", stop);
        else if (c.Place.Copy is not null) await Tell(c, "Leave the dungeon first", stop);
        else { c.Brought = null; await WatchBiography(c, stop); }
    }
}
