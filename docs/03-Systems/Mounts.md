---
id: SYS-MOUNTS
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 7581f071ca820c830b628268097815085575c30c3d79a9802e6ed5d493966d91
review_interval_days: 30
sources: [server/Mounts.cs, server/Game.Mounts.cs, server/Fight.Mounts.cs]
tests: [K02, W03]
---
# Mounts

Ownership follows the account, favorites follow the character. Movement survives map changes but hits, combat skills, logout and death dismount. LearnToFly accepts the character's administrative grant or a completed quest in Mounts.Lessons. The latter is derived from quest sources for flight sword item 16777886. The routes below describe the exported data. Classes 0–5 use 4891 or 3978, 6 and 9 use 4293, 7 uses 4288 and 8 falls back to 4891 because map 3007 is absent. Check 481 and stamina before diagnosing boost. Upgrades, two riders and ride_action remain open.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Mounts.md)
