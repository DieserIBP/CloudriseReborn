# World messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 772 | Server | Load map with pid, scene descriptor, position and 4706187382722034291 |
| 330 | Server | Logged out |
| 97 | Client | Position x/y/z each frame |
| 262 | Client | Travel point ID and optional class talent flag, 190 on failure |
| 352 | Client | Unstuck, no arguments |
| 115 | Client | Chat channel, text, target |
| 159 | Client | Selected target |

Remove all actors including self with frame 9 before 772 or the client can retain stale coordinates and send frame 3 twice. The scene descriptor has scene_uid, scene_tid, scene_lv, scene_type, is_pvp, is_switch and is_load. Ignore old-map movement until frame 3. Chat 378 echoes channel, sender link, text and recipient. Channels 0–6 are vicinity, whisper, party, instance, map, world and guild. Escape special characters in links as decimal escapes. Property 185 tracks targets. Cutscenes use 289 (name, ms, immediate, skippable), 153 stop and 303 end (false on cancel).
