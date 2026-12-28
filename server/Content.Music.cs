using System.Text;

namespace CloudriseReborn;

static partial class Content
{
    /// <summary>
    /// The names of the music the client's own files mention, for !music and the files of the boss fights. Which music belonged to which boss is not among them:
    /// the original server told it the players, see property 455.
    /// </summary>
    static void WriteMusic(Source from)
    {
        try
        {
            if (from.Raw is not null) from.Raw.Find(d => MusicNames(d, from.Music));
            MusicNames(from.Archive.Read("data/tables/locale/en.tab"), from.Music);
            Write("music.json", from.Music, true);
            Program.Log($"Pieces of music: {from.Music.Count}");
        }
        catch (Exception e) when (e is not OutOfMemoryException) { Program.Log("The names of the music could not be read: " + e.Message); } // the game works without them
    }

    /// <summary>All names of music in a file, whatever is around them. A name ends with the first character that does not belong into one.</summary>
    public static void MusicNames(ReadOnlySpan<byte> d, ISet<string> into)
    {
        var start = "event:/bgm/"u8;
        while (d.IndexOf(start) is >= 0 and var at)
        {
            d = d[at..];
            int end = start.Length;
            while (end < d.Length && end < 200 && (d[end] is (byte)'_' or (byte)'/' or (byte)'-' or (byte)'.' || char.IsAsciiLetterOrDigit((char)d[end]))) end++;
            if (end > start.Length) into.Add(Encoding.ASCII.GetString(d[..end]));
            d = d[end..];
        }
    }
}
