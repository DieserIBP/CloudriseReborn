namespace CloudriseReborn;

using Table = Dictionary<object, object?>;

/// <summary>The looks of the companions, see <see cref="Pets"/>.</summary>
static partial class Content
{
    static void WritePets(Source from)
    {
        Pets.File all;
        try { all = PetContent(from.Tables); }
        catch (Exception e) when (e is not OutOfMemoryException) { Program.Log("The companions cannot be read: " + e.Message); all = new([]); }
        Write(Pets.FileName, all);
        Program.Log($"{all.Looks.Count} looks for companions, {all.Looks.Values.Count(l => l.Item != 0)} of them come from an item");
    }

    /// <summary>The table "pets" holds several sheets. That of the looks names the slot, the item and with slot_limit the slots a body leaves free.</summary>
    public static Pets.File PetContent(Dictionary<string, Table> t)
    {
        var items = PetItems(t);
        var looks = new SortedDictionary<int, Pets.Kind>();
        foreach (var (key, v) in Sub(t.GetValueOrDefault("pets"), "pet_show_sheet") ?? [])
            if (v is Table look && int.TryParse(key.ToString(), out int id) && id > 0)
                looks[id] = new(Str(look, "name"), items.GetValueOrDefault(id), Math.Clamp(Int(look, "slot"), 1, 4),
                    [.. (Sub(look, "slot_limit") ?? []).Where(s => s.Value is not (null or false or 0L) && int.TryParse(s.Key.ToString(), out _)).Select(s => int.Parse(s.Key.ToString()!)).Where(s => s > 1).Order()]);
        return new(looks);
    }

    /// <summary>Which item brings a look: its effect says so.</summary>
    static Dictionary<int, int> PetItems(Dictionary<string, Table> t)
    {
        var items = new Dictionary<int, int>();
        foreach (var i in t["items"].Values.OfType<Table>()) if (PetLook(Sub(i, "effects")) is > 0 and var look) items.TryAdd(look, Int(i, "tid"));
        return items;
    }

    static int PetLook(Table? effects) => int.TryParse(Str(effects, "Effect_pet_illusion"), out int look) ? look : 0;
}
