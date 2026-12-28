using System.Text.RegularExpressions;

namespace CloudriseReborn;

/// <summary>
/// Looking at another player. The menu of a player opens a card (addons/AvatarCard) with equipment, chosen skills, glyphs and stars, and an item in a line of the chat shows its hint.
/// The choices are answered in Game.Talents.cs, the stars in Game.Astral.cs.
/// </summary>
sealed partial class Game
{
    /// <summary>Client: the card, the equipment, the glyphs and the configuration in use of a player, and an item of the chat. Server: the answers.</summary>
    internal const int AskCard = 332, AskGear = 230, AskGlyphs = 354, AskConfiguration = 386, AskLinked = 516, TheirCard = 768, TheirGear = 496, TheirGlyphs = 155, TheirConfiguration = 534, Linked = 404;

    async Task<bool> InspectMessage(Connection c, int msg, object?[] a, CancellationToken stop)
    {
        if (msg is not (AskCard or AskGear or AskGlyphs or AskConfiguration or AskLinked)) return false;
        if (!c.InWorld || !Holds(c)) return true;
        if (msg == AskLinked)
        {
            // From the text of a link, so it may be a number in quotation marks. Without an answer the client shows nothing.
            if (a.ElementAtOrDefault(1) switch { long n => n, string s when long.TryParse(s, out long n) => n, _ => 0 } is not 0 and var uid && LinkedItem(uid) is { } item) await c.Send(stop, Linked, item, uid);
            return true;
        }
        if (At(a, 0) is not { } whom) return true;
        LuaTable? actor;
        World.Outfit outfit;
        lock (_world) (actor, outfit) = _online.GetValueOrDefault(whom) is { InWorld: true } o ? (o.Selected, o.Outfit) : (null, c.Outfit); // both are replaced, never changed
        if (actor is null)
        {
            if (msg == AskCard) await Tell(c, "This player is not in the game right now", stop);
            return true;
        }
        int vocation = actor["prop_base_vocation"] is long v ? (int)v : 0;
        var saved = actor[IStorage.PreferenceKey] as LuaTable;
        await (msg switch
        {
            AskCard => c.Send(stop, TheirCard, CardOf(actor, outfit.Level)),
            AskGear => c.Send(stop, TheirGear, whom, vocation, outfit.Level, outfit.Gear ?? new()),
            AskGlyphs => c.Send(stop, TheirGlyphs, whom, Combat.Pages(vocation, saved)),
            _ => c.Send(stop, TheirConfiguration, whom, Combat.ConfigurationsOf(saved)),
        });
        return true;
    }

    /// <summary>
    /// The card: about the player, the picture, the background and the stickers. In the original everybody could design it, here all are alike.
    /// A sticker with the number 0 says where the picture lies between the others, without it the client stops.
    /// </summary>
    static LuaTable CardOf(LuaTable actor, int level) => new(
        new LuaTable()
            .Set("player_info", new LuaTable().Set("name", actor["prop_base_name"] as string ?? "").Set("portrait", actor["prop_sys_portrait"] as long? ?? 0L).Set("server", 1L)
                .Set("vocation", actor["prop_base_vocation"] as long? ?? 0L).Set("level", (long)level).Set("camp", 0L).Set("desc", "").Set("is_online", true))
            .Set("score_info", new LuaTable()).Set("relation_info", new LuaTable().Set("target_pid", 0L)).Set("tag_list", new LuaTable()),
        new LuaTable(), new LuaTable(), new LuaTable(new LuaTable().Set("ID", 0L)));

    // ---- items in the chat

    const int MostLinked = 1000;
    readonly Dictionary<long, LuaTable> _linked = []; // by the number of the item, as it was when somebody showed it
    readonly Queue<long> _linkedOrder = [];           // both under _linked

    [GeneratedRegex(@"\[link type=""item""[^\]]*? uid=""(\d{1,18})""")] private static partial Regex ItemLink();

    /// <summary>A player shows things of its own in the chat. Whoever clicks on them asks for them only by their number.</summary>
    void KeepLinked(Connection c, string text)
    {
        foreach (Match m in ItemLink().Matches(text).Take(10))
        {
            if (!long.TryParse(m.Groups[1].Value, out long uid) || uid == 0 || c.Items?.RecordOf(uid) is not { } item) continue;
            lock (_linked)
            {
                if (!_linked.ContainsKey(uid)) _linkedOrder.Enqueue(uid);
                _linked[uid] = item;
                while (_linkedOrder.Count > MostLinked) _linked.Remove(_linkedOrder.Dequeue());
            }
        }
    }

    LuaTable? LinkedItem(long uid) { lock (_linked) return _linked.GetValueOrDefault(uid); }
}
