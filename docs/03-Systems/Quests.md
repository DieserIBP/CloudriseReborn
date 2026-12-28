---
id: SYS-QUESTS
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 0e578381e77115e5e57500e9f889294dd682ada7a18214f1b5efdc51f02cb954
review_interval_days: 30
sources: [server/Content.cs, server/Quests.cs, server/Game.Quests.cs, server/Levels.cs, server/Travel.cs, server/SelfTest.Quests.cs]
tests: [W01, W02]
---
# Quests

See [quest inventory](../QUESTS.md). A1 approximates missing scripts by reaching or speaking to traced targets. A2 starts eligible chains at the submitter or automatically, omits unsupported objectives and keeps recognizable combat-only work out. A3 prefers cutscene actors, dialogue, camera, area then guesses. Missing predecessors are replaced by earlier links. Quest amounts and many region radii are approximations.

Internal level 37 displays as 1. Experience approximates three same-level quests or 25 kills per level. Test class 6/7/9 starts on 3006 with 4331/4298/6548 and class 8 fallback on map 5. Confirmed examples include dialogue 921, object 1137, location 1120, monster 1117, custom 3583 and 2573, rewards 3588 and chain 2932–2936 into 2955.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Quests.md)
