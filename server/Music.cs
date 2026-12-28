using System.Text.Json;

namespace CloudriseReborn;

/// <summary>The names of the music in the player's own client, see Content.Music.cs.</summary>
static class Music
{
    static readonly Lazy<string[]> All = new(() =>
    {
        try { return Content.Load<string[]>("music.json"); }
        catch (Exception e) when (e is IOException or JsonException) { return []; }
    });

    public static string[] Find(string part) => [.. All.Value.Where(n => n.Contains(part, StringComparison.OrdinalIgnoreCase))];
}
