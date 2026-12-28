namespace CloudriseReborn;

/// <summary>
/// The companion that follows a character, in the client "pet". Everybody has one, and it can take on different looks: a body and up to three things it wears.
/// Which looks there are and which item brings one comes from the client's table "pets". The client moves it on its own, it only has to hear how each player's companion looks.
/// Feeding it and its skills are not built.
/// </summary>
static class Pets
{
    /// <summary>From the client: it wants to know the companion, another look, the companion of somebody else.</summary>
    public const int Open = 264, Create = 529, Change = 452, Look = 465;
    /// <summary>Also from the client, not built: feeding (with an item, with equipment), raising a skill and switching it on.</summary>
    public const int Feed = 234, FeedGear = 550, Raise = 189, Apply = 527;
    /// <summary>To the client: everything, the companion after one of the two messages above, the answer to a new look, a look somebody has now, the companion of somebody else.</summary>
    public const int Whole = 383, Created = 367, Changed = 397, News = 442, Got = 455, Theirs = 593;
    /// <summary>prop_sys_pet_shows, prop_sys_show_pet and prop_switch_pet, without which the client does not open the window.</summary>
    public const int Shows = 228, Visible = 146, Switch = 1024;
    /// <summary>The client's number for "it worked".</summary>
    public const long Done = 7399098717843740817;
    /// <summary>Where the settings of the character keep it, the number is that of the message.</summary>
    public const long Key = Whole;
    const int Slots = 4;

    /// <summary>Slot 1 is the body. With: the slots a body leaves free for more.</summary>
    public sealed record Kind(string Name, int Item, int Slot, int[] With);
    public sealed record File(SortedDictionary<int, Kind> Looks);

    public const string FileName = "pets.json";
    static readonly Lazy<File> _file = new(() => Content.Bytes(FileName) is null ? new([]) : Content.Load<File>(FileName));
    static File? _other;
    static File Data => _other ?? _file.Value;
    /// <summary>Only for the self test, which has no tables of the client.</summary>
    internal static void Replace(File? file) => _other = file;

    public static IReadOnlyDictionary<int, Kind> All => Data.Looks;
    /// <summary>The look everybody has: the first body. 0 if the client has none.</summary>
    public static int First => Data.Looks.FirstOrDefault(l => l.Value.Slot == 1).Key;

    /// <summary>The looks somebody has.</summary>
    public static SortedSet<int> Of(LuaTable? preferences)
    {
        var own = new SortedSet<int>();
        if (First != 0) own.Add(First);
        foreach (var (id, _) in ((preferences?[Key] as LuaTable)?["looks"] as LuaTable)?.Hash ?? []) if (id is long n && All.ContainsKey((int)n)) own.Add((int)n);
        return own;
    }

    /// <summary>How the companion looks at the moment: one look for each slot, 0 for none. Without a body it is not there.</summary>
    public static int[] Shown(LuaTable? preferences) => Checked((preferences?[Key] as LuaTable)?["shows"] as LuaTable, preferences) ?? new int[Slots];

    static int At(LuaTable? t, int slot) => (t?.Array.ElementAtOrDefault(slot - 1) ?? t?[(long)slot]) is long n and > 0 and < int.MaxValue ? (int)n : 0;

    /// <summary>The looks of a message, null if one does not belong to the player or does not go with the body.</summary>
    public static int[]? Checked(LuaTable? wanted, LuaTable? preferences)
    {
        int[] looks = [.. Enumerable.Range(1, Slots).Select(slot => At(wanted, slot))];
        if (looks[0] == 0) return looks.All(l => l == 0) ? looks : null;
        var own = Of(preferences);
        for (int slot = 1; slot <= Slots; slot++)
        {
            int look = looks[slot - 1];
            if (look != 0 && (!own.Contains(look) || All[look].Slot != slot || slot > 1 && !All[looks[0]].With.Contains(slot))) return null;
        }
        return looks;
    }

    public static LuaTable With(LuaTable? preferences, int look)
    {
        var own = preferences?[Key] as LuaTable;
        return PlayerPreferences.With(own, "looks", PlayerPreferences.With(own?["looks"] as LuaTable, (long)look, 1L));
    }

    public static LuaTable Wearing(LuaTable? preferences, int[] looks) => PlayerPreferences.With(preferences?[Key] as LuaTable, "shows", Table(looks));

    /// <summary>The looks as the client wants them, by slot.</summary>
    public static LuaTable Table(int[] looks)
    {
        var t = new LuaTable();
        for (int slot = 1; slot <= looks.Length; slot++) if (looks[slot - 1] != 0) t.Set((long)slot, (long)looks[slot - 1]);
        return t;
    }

    /// <summary>The companion itself. Without skills the client leaves that page empty.</summary>
    public static LuaTable Companion(LuaTable? preferences) => new LuaTable().Set("name", "").Set("level", 1L).Set("exp", 0L).Set("shows", Table(Shown(preferences))).Set("skills", new LuaTable());

    /// <summary>The companion and the looks its owner has, for message 383.</summary>
    public static LuaTable Everything(LuaTable? preferences)
    {
        var looks = new LuaTable();
        foreach (int look in Of(preferences)) looks.Set((long)look, true);
        return new LuaTable().Set("pet", Companion(preferences)).Set("pet_show_list", looks);
    }
}
