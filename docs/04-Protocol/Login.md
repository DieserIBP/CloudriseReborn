# Login messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 414 | Server | Connected |
| 402 → 495 | Client | Server list, group and realm mapping, homeland_groups, own server and account IDs |
| 292 → 228 | Client | Character list |
| 304 → 628 | Client | Create character |
| 270 | Server | Error i64, duplicate name 5391046069930669593 replaces 628 |
| 166 | Client | Delete character, refresh list instead of 84 |
| 10 → 772 | Client | Select character and load map |
| 392 | Client | Quit |

Frame 0 login carries dictionary ID (16 bytes), network address (6, never log it), then Pickle (ticket first, account third). Reply ok then 414 or error auth-failed. 495 carries server and realm maps, group_list and assignments. The window title and selection showed the server name. Templates for 228 include prop_sys_equips and prop_sys_show_exterior. Preview of cape, formal wear and trails needs testing.
