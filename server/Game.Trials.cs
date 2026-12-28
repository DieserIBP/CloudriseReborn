namespace CloudriseReborn;

/// <summary>!test, !yes, !no and !skip, see <see cref="Trials"/>.</summary>
sealed partial class Game
{
    async Task<bool> TrialCommand(Connection c, string line, CancellationToken stop)
    {
        if (!Trials.IsOwn(line) || !MayCommand(c) || !c.InWorld || c.Selected is null) return false;
        var w = line[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (w.Length == 0) return false;
        Task Say(string text) => Tell(c, text, stop);
        var all = Trials.All();
        if (all.Length == 0) { await Say("There is no list of tests, it should be in docs/GUIDED-TEST.txt"); return true; }
        var results = Trials.Results();
        bool pair = SignedIn().Count(o => o.InWorld) > 1;
        // First what nobody has answered, those for two only while there are two.
        Trials.Trial? Next() => all.FirstOrDefault(t => !results.ContainsKey(t.Title) && (pair || !t.Together));
        int NumberOf(Trials.Trial t) => Array.IndexOf(all, t) + 1;

        string word = w[0].ToLowerInvariant();
        if (word != "test")
        {
            if (all.FirstOrDefault(t => t.Title == c.Trial) is not { } done) { await Say("No test is running. !test begins one"); return true; }
            string answer = word switch { "yes" or "ja" => "yes", "no" or "nein" => "no", _ => "skipped" }, note = string.Join(' ', w.Skip(1));
            Trials.Note(done.Title, answer, note);
            results[done.Title] = new(answer, note);
            c.Trial = "";
            c.Log($"Test \"{done.Title}\": {answer} {note}");
            await Say(Next() is { } then ? $"Noted. !test goes on with number {NumberOf(then)}: {then.Title}" : $"Noted. {(all.All(t => results.ContainsKey(t.Title)) ? "That was the last one" : "The others need a second player")}. The answers are in data/test-results.txt");
            return true;
        }

        if (w.ElementAtOrDefault(1)?.Equals("list", StringComparison.OrdinalIgnoreCase) == true)
        {
            foreach (var t in all) await Say($"{NumberOf(t)} {t.Title}{(t.Together ? " (two players)" : "")}: {(results.TryGetValue(t.Title, out var r) ? $"{r.Answer} {r.Note}" : "open")}");
            return true;
        }
        var trial = w.Length > 1 ? int.TryParse(w[1], out int n) && n >= 1 && n <= all.Length ? all[n - 1] : null : all.FirstOrDefault(t => t.Title == c.Trial) ?? Next();
        if (trial is null)
        {
            await Say(w.Length > 1 ? $"!test begins the next one, !test 1 to !test {all.Length} a certain one, !test list shows all" : "Nothing is open. !test list shows all, !test NUMBER repeats one");
            return true;
        }
        c.Trial = trial.Title;
        c.Log($"Test {NumberOf(trial)} \"{trial.Title}\" begins");
        foreach (var command in trial.Commands) await Command(c, command, stop);
        _ = ShowTrial(c, trial, NumberOf(trial), all.Length);
        return true;
    }

    /// <summary>What to do and the question. A command may have led to another map, then it waits until the player is there.</summary>
    static async Task ShowTrial(Connection c, Trials.Trial trial, int number, int all)
    {
        await Task.Delay(300);
        bool away = !c.InWorld;
        for (int i = 0; i < 240 && !c.InWorld; i++) await Task.Delay(500);
        if (away) await Task.Delay(3000); // the windows of the client come a moment later
        if (!c.InWorld || c.Selected is not { } me || c.Trial != trial.Title) return;
        void Line(string text) => c.Post(World.ScriptFrame, Pickle.Pack(World.ChatMessage, 0L, World.PlayerLink(me), text, null));
        Line($"Test {number} of {all}: {trial.Title}");
        foreach (var words in trial.Words) Line(words);
        Line($"{trial.Question} (!yes, !no WHAT HAPPENED, !skip)");
        c.Post(World.ScriptFrame, Pickle.Pack(World.Warning("yellow", $"Test {number}: {trial.Title}")));
    }
}
