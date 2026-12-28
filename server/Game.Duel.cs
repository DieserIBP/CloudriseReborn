namespace CloudriseReborn;

/// <summary>"Duel" in the menu of another player: who has asked whom. What happens then is in <see cref="Fight"/>, Fight.Duel.cs.</summary>
sealed partial class Game
{
    const int AskForDuel = 185, AgreeToDuel = 478, RefuseDuel = 225, DuelAsked = 763;
    const int DuelPatience = 30_000;
    sealed class Asking(Connection from, Connection to) { public readonly Connection From = from, To = to; }
    readonly Lock _askingLock = new();
    readonly List<Asking> _asking = [];

    bool DuelMessage(Connection c, int msg, object?[] a)
    {
        if (msg is not (AskForDuel or AgreeToDuel or RefuseDuel) || !c.InWorld) return false;
        Connection? other;
        lock (_world) other = At(a, 0) is { } pid ? _online.GetValueOrDefault(pid) : null;
        if (other is null || other == c) return true;
        if (msg == AskForDuel) { Challenge(c, other); return true; }
        lock (_askingLock) if (_asking.RemoveAll(o => o.From == other && o.To == c) == 0) return true; // too late, or nobody has asked
        if (msg == AgreeToDuel && _fight.Prepare((Pid(other.Selected!), NameOf(other)), (Pid(c.Selected!), NameOf(c)))) return true;
        NoDuel(other, c);
        if (msg == AgreeToDuel) NoDuel(c, other);
        return true;
    }

    void Challenge(Connection c, Connection other)
    {
        long me = Pid(c.Selected!), whom = Pid(other.Selected!);
        bool may = _fight.MayDuel(me, whom) && !other.Ignores(me);
        var asking = new Asking(c, other);
        lock (_askingLock)
        {
            if (_asking.Exists(o => o.From == c && o.To == other)) return; // still open
            // The window of the client is for one question, and a player asks one after the other
            if (may = may && !_asking.Exists(o => o.To == other || o.From == c)) _asking.Add(asking);
        }
        if (!may) { NoDuel(c, other); return; }
        other.Post(World.ScriptFrame, Pickle.Pack(DuelAsked, me, NameOf(c), DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + DuelPatience));
        _ = Task.Run(async () =>
        {
            await Task.Delay(DuelPatience);
            bool open;
            lock (_askingLock) open = _asking.Remove(asking);
            if (open) NoDuel(c, other);
        });
    }

    /// <summary>The client says in its own words that nothing comes of the duel.</summary>
    static void NoDuel(Connection c, Connection other)
    {
        if (c is { InWorld: true } && other.Selected is { } actor) c.Post(World.ScriptFrame, Pickle.Pack(Fight.DuelOff, Pid(actor), NameOf(other)));
    }

    /// <summary>The flag of a duel is put up or taken away.</summary>
    void Flag(int scene, Quests.Npc flag, bool stands)
    {
        foreach (var o in OnScene(scene))
            if (stands) PutUp(o, flag);
            else if (o.Hide(flag.Uid)) o.Post(World.SyncLeave, World.Leave([flag.Uid]));
    }

    static void PutUp(Connection to, Quests.Npc flag)
    {
        to.Show(flag.Uid);
        to.Post(World.SyncEnter, World.EnterThing(flag, flag.Text("prop_base_model_id")));
        to.Post(World.SyncEnterFinish, World.EnterFinish(flag.Uid));
    }
}
