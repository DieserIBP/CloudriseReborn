# World messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 772 | Server | Load map with pid, scene descriptor, position and 4706187382722034291 |
| 330 | Server | Logged out |
| 97 | Client | Position x/y/z each frame |
| 262 | Client | First argument is the travel point ID. Unknown points are logged without a 190 reply |
| 352 | Client | Unstuck, no arguments |
| 115 | Client | Chat channel, text, target |
| 159 | Client | Mode 1 and target ID update the selection. Hover mode 2 is ignored |

Remove all actors including self with frame 9 before 772 or the client can retain stale coordinates and send frame 3 twice. The scene descriptor has scene_uid, scene_tid, scene_lv, scene_type, is_pvp, is_switch and is_load. Ignore old-map movement until frame 3. Chat 378 echoes channel, sender link, text and recipient. Channels 0–6 are vicinity, whisper, party, instance, map, world and guild. Escape special characters in links as decimal escapes. Property 185 tracks targets. For a pending lift, 289 starts a cutscene (name, ms, immediate, skippable) and 303 completes the lift even if skipped. The position handler also checks a 90-second timeout. Stop message 153 is a client research lead.

## Position, rewards and chat

Position updates also drain queued defeats and loot. A defeat advances relevant quests, then awards share-weighted silver, shop coins when enabled and XP with the guild kill multiplier. Item changes go through ItemNews. The position handler requests a save after more than 30 seconds since the last one. Check this path before diagnosing missing delayed rewards.

Channel 3 requires a copy. Both 3 and 4 compare scene identity, so two parties in separate copies of one map do not share map chat. Whisper targets are online character IDs. Ignored senders are filtered server-side. Party and guild messages use membership. Chat commands beginning with ! are dispatched separately.
