# Companion messages

[Protocol index](../PROTOCOL.md) · [Companions](../03-Systems/Companions.md)

| ID | Starts at | Meaning |
|---|---|---|
| 264 → 383 | Client | Ask for the companion on every map. Answer `{pet, pet_show_list}` |
| 529 → 367 | Client | Create one |
| 452 → 397, 442 | Client | Change looks by slot, 1 body, 2 to 4 accessories. 397 carries 7399098717843740817 for success |
| 465 → 593 | Client | Companion of another character |
| 455 | Server | New look, shown in the chat |
| 234, 550, 189, 527 | Client | Feeding and skills, not built |

The record is `{name, level, exp, shows, skills}`. Properties 228 looks, 146 visible, 1024 allows the window.
