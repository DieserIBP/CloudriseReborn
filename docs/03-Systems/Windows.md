---
id: SYS-WINDOWS
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: bc0d6b1be435493141c2bab0046b163b695dda38c8c154c6807af86c3f744f95
review_interval_days: 30
sources: [server/Game.Windows.cs, server/Gestures.cs, server/Fight.Gestures.cs, server/GuildRules.cs]
tests: [K07]
---
# Windows

Allow only registered script/function pairs for 467. Unstuck enters death and opens the revive selector. Type 1 revives at full health on the spot with a 180-second cooldown (90 with guild skill 105). Type 3 or a 60-second timeout returns the player to the instance entrance inside a dungeon, or to the map travel point with a class starting location as fallback elsewhere. Type 5 leaves the dungeon. Paid, camp and player-assisted options are incomplete. Check 29 gestures plus rock-paper-scissors with two players within 10 m. Invitation expires in 20 s.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Windows.md)
