---
id: SYS-GUILDS
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 88291e2e264f9a13bd6ff0ed7e375355bc9916580473a4bd510fa09bf7c25bba
review_interval_days: 30
sources: [server/Guilds.cs, server/Guilds.Bank.cs, server/Guilds.Growth.cs, server/GuildRules.cs, server/Game.Guilds.cs]
tests: [S04, S05]
---
# Guilds

Ten ranks, offline applications, leadership and chat. Leaders cannot delete their character. Weekly skills can be prepaid for four weeks. Day resets at 06:00, week on Thursday. Implemented effects include pages 2/7/10/13/15, membership 4/9/12/14/16, XP 1/6, postage 11, gathering 101/105 and repair 113. Bank pages hold 60 slots. Check both page rights on swap. Storage and bag change together. Disband requires empty storage. Land, war, boss, rename and repair fund remain open.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Guilds.md)
