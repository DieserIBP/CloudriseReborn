---
id: SYS-WINDOWS
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 406c17a1182e8581e5be80e9ee98ce06e5979dac6c53692cf520a1f01248ef58
review_interval_days: 30
sources: [server/Game.Windows.cs, server/Gestures.cs, server/Fight.Gestures.cs]
tests: [K07]
---
# Windows

Allow only registered script/function pairs for 467. Unstuck enters death and opens the revive selector. Local rule allows a full-health revive here every three minutes or travel point fallback after 60 seconds. Paid, camp and player-assisted options are incomplete. Check 29 gestures plus rock-paper-scissors with two players within 10 m. Invitation expires in 20 s.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Windows.md)
