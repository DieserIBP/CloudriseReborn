namespace CloudriseReborn;

sealed partial class Fight
{
    /// <summary>Ends enemies of a map at once, as if these players had fought them. Only for the self-test.</summary>
    internal int Finish(int scene, Func<Enemy, bool> which, params long[] by)
    {
        var died = new List<(Enemy Enemy, long[] By)>();
        lock (_lock)
            foreach (var e in _enemies.Values.Where(e => e.Scene == scene && !e.Dead && which(e)).ToArray())
            {
                e.Hp = 0;
                SendAway(e);
                died.Add((e, by));
            }
        Bury(died);
        return died.Count;
    }
}
