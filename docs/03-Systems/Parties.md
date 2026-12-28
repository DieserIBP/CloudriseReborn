---
id: SYS-PARTIES
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 771fb4d8bc03a35a288aba07f4e03b72587af516ac98ec8dabe22571e0830d8f
review_interval_days: 30
sources: [server/Teams.cs, server/Game.Teams.cs, server/Game.Chat.cs]
tests: [S06, S07, K08]
---
# Parties

Local rules cap parties at 40 and invitations at 60 seconds. Nearby members within 80 m share quest progress. Check leadership after map changes, offline slots, markers, ready checks, group chat and late join. Recruitment and voice remain open.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Parties.md)
