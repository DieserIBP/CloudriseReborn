namespace CloudriseReborn;

/// <summary>Choosing talents in the skill book, see <see cref="Talents"/>.</summary>
sealed partial class Game
{
    async Task<bool> TalentMessage(Connection c, int msg, object?[] a, CancellationToken stop)
    {
        if (msg is not (Talents.Choose or Talents.Look)) return false;
        if (!c.InWorld || c.Selected is not { } actor || c.Items is not { } bag || !Holds(c)) return true;
        if (msg == Talents.Look)
        {
            if (a is not [long whom, ..]) return true;
            LuaTable? theirs;
            lock (_world) theirs = _online.GetValueOrDefault(whom) is { InWorld: true } o ? o.Selected : null;
            if (theirs is not null) await c.Send(stop, Talents.Theirs, whom, Talents.Of(theirs));
            return true;
        }

        if (a is not [long row, long option, ..] || row is <= 0 or > int.MaxValue || Combat.TalentOf((int)row) is not { } talent
            || talent.Vocation != bag.Vocation || option < 1 || option > talent.Options.Length || talent.Options[option - 1] is not { Id: > 0 } wanted) { c.Log("Talent is not known"); return true; }
        // The client leaves out what it takes for granted.
        long mastery = a.ElementAtOrDefault(2) as long? ?? Math.Max(1, talent.Mastery), configuration = a.ElementAtOrDefault(3) as long? ?? 1;
        if (mastery is < 1 or > Talents.Masteries || configuration is < 1 or > Talents.Configurations || talent.Mastery != 0 && talent.Mastery != mastery) return true;
        if (!Allowed(c, bag.Level >= wanted.Level, $"talent {row} needs a higher level")) return true;
        long pid = Pid(actor);
        if (!Allowed(c, !_fight.IsFighting(pid), "talents cannot be changed in a fight")) return true;

        var old = Talents.Of(actor);
        var next = Talents.With(old, (int)mastery, (int)configuration, row, option);
        var saved = PlayerPreferences.With(actor[IStorage.PreferenceKey] as LuaTable, (long)Talents.Property, next);
        c.Selected = PlayerPreferences.With(actor, IStorage.PreferenceKey, saved); // a new table: other threads read the character at any time
        Store(c, IStorage.PreferenceKey, saved);
        await c.Send(stop, Talents.Chosen, row, option, mastery, configuration);
        if (!Talents.IsActive((int)mastery, (int)configuration)) return true;

        int[] had = Talents.Passives(bag.Vocation, old), has = Learn(c);
        foreach (int id in had.Except(has)) await c.Send(stop, Talents.Remove, pid, id);
        foreach (int id in has.Except(had)) await c.Send(stop, Talents.Add, pid, id, 1);
        var known = Talents.Known(bag.Vocation, next);
        if (known.Hash.Count != Talents.Known(bag.Vocation, old).Hash.Count || !wanted.Passive)
            await c.SendFrame(World.SyncUpdate, World.Preference(pid, Talents.Skills, known), stop);
        c.Log($"Talent {row}: option {option}");
        return true;
    }

    /// <summary>The passives of the character count from now on. Returns them.</summary>
    int[] Learn(Connection c)
    {
        int[] passives = Talents.Passives(c.Items!.Vocation, Talents.Of(c.Selected));
        _fight.Learn(Pid(c.Selected!), c.Perks = new(passives));
        return passives;
    }

    /// <summary>A skill that comes from a talent needs this talent.</summary>
    static bool HasTalentFor(Connection c, int skill) =>
        Combat.TalentSkill(c.Items!.Vocation, skill) is not { } id || Talents.Picked(c.Items.Vocation, Talents.Of(c.Selected)).Any(o => o.Id == id);
}
