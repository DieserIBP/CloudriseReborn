# Friends messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 7 | Client | Search name and type, nil player or 1 group |
| 503 | Client | Request |
| 104 | Client | Prompt response |
| 401 | Client | Remove |
| 396 / 375 | Client | Ignore or unignore |
| 435 | Client | Window notification |
| 458, 531, 553, 463, 280, 480, 25 | Client | Mood, suggestions, notes and groups (unsupported) |
| 665 | Server | Identity records |
| 370 | Server | Friend list |
| 313 / 541 | Server | Added or removed |
| 657 | Server | Field changed |
| 387 | Server | Ignored list |
| 109 / 328 | Server | Ignored added or removed |
| 434 | Server | Search results |
| 656 / 569 | Server | Request prompt |
| 270 | Server | Client error code |

Identity fields include pid, name, lv, vocation, portrait, gid, is_online, scene_tid, offline_time in ms, mood, guild_name and a required social_rank_list table. A friend entry includes pid, is_mutual, group_id, value, lv and memo. Pending requests hide location. Use tag friend on 656.
