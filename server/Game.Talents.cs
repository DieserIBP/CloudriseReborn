namespace CloudriseReborn;

/// <summary>What the choices and glyphs of the skill book do, see <see cref="Talents"/>. Choosing them is in Game.Preferences.cs.</summary>
sealed partial class Game
{
    async Task<bool> TalentMessage(Connection c, int msg, object?[] a, CancellationToken stop)
    {
        if (msg != Talents.Look) return false;
        if (!c.InWorld || a is not [long whom, ..]) return true;
        LuaTable? theirs;
        lock (_world) theirs = _online.GetValueOrDefault(whom) is { InWorld: true } o ? o.Selected : null;
        if (theirs is not null) await c.Send(stop, Talents.Theirs, whom, Combat.Choices((theirs[IStorage.PreferenceKey] as LuaTable)?[(long)Combat.Chosen] as LuaTable));
        return true;
    }

    /// <summary>The passives of the character count from now on. Returns them.</summary>
    int[] Learn(Connection c)
    {
        var preferences = c.Selected![IStorage.PreferenceKey] as LuaTable;
        c.Passives = Combat.PassivesOf(c.Items!.Vocation, preferences);
        _fight.Learn(Pid(c.Selected), c.Perks = new(c.Passives));
        return c.Passives;
    }

    /// <summary>After a change in the skill book: the client hears which passives are gone and which are new.</summary>
    async Task Relearn(Connection c, CancellationToken stop)
    {
        int[] had = c.Passives, has = Learn(c);
        foreach (int id in had.Except(has)) await c.Send(stop, Talents.Remove, Pid(c.Selected!), id);
        foreach (int id in has.Except(had)) await c.Send(stop, Talents.Add, Pid(c.Selected!), id, 1);
    }

    /// <summary>A skill from a choice has to be chosen.</summary>
    static bool HasTalentFor(Connection c, int skill) =>
        !Combat.IsChoice(c.Items!.Vocation, skill) || Combat.Learned(c.Items.Vocation, false, c.Selected![IStorage.PreferenceKey] as LuaTable)[skill] is not null;
}
