---
id: SYS-QUESTS
type: system
implementation: partial
reviewed_at: 2026-12-29
source_digest: e943e555f618f8527b8b857a8e4c6f53eeb1aa23bac73543ab5a22408c05efbe
review_interval_days: 30
sources: [server/Content.cs, server/Quests.cs, server/Crowd.cs, server/Game.Quests.cs, server/Game.Mausoleum.cs, server/Levels.cs, server/Travel.cs, server/SelfTest.Quests.cs]
tests: [W01, W02, W10, W11]
---
# Quests

See [quest inventory](../QUESTS.md). A1 approximates missing scripts by reaching or speaking to traced targets. A2 starts eligible chains at the submitter or automatically, omits unsupported objectives and keeps recognizable combat-only work out. A3 prefers cutscene actors, dialogue, camera, area then guesses. Missing predecessors are replaced by earlier links. Quest amounts and many region radii are approximations. Signs above givers, takers and goals come from `Quests.SignOf`. NPC 8465 on map 5 receives sign 3. Its sign was missing in one client test and appeared when the owner retested, see [QST-002](../05-Development/Tasks/QST-002.md). Quests the developers had put aside are left out.

Internal level 37 displays as 1. Experience approximates three same-level quests or 25 kills per level. Test class 6/7/9 starts on 3006 with 4331/4298/6548 and class 8 fallback on map 5. Confirmed examples include dialogue 921, object 1137, location 1120, monster 1117, custom 3583 and 2573, rewards 3588 and chain 2932–2936 into 2955.

On map 5 the scene zones `huangling` and `gear_260` (the mausoleum) occupy the place of the sword terrace. The cutscene script of the client switches between the two. The server hides the mausoleum on entry. While one of the quests 2941, 2942, 2943, 2944, 2946, 2947 or 2948 is active it shows the mausoleum, hides the terrace and sets the player down at the door. A fall leads back to the door and leaves the terrace visible as well. After the chain the terrace returns. Places of the enemies and of the goal in this hall are set by hand from the height map (source `hand` in the export). It is assumed that zones are visible by default and that collision follows visibility. The lighting of the hall is not switched.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Quests.md)
