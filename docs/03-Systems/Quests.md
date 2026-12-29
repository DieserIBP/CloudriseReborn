---
id: SYS-QUESTS
type: system
implementation: partial
reviewed_at: 2026-12-29
source_digest: cb980274dda8680bf5ab4bcfbfd6fb65f60e2040a0a31069182bc131007cf301
review_interval_days: 30
sources: [server/Content.cs, server/Quests.cs, server/Crowd.cs, server/Game.Quests.cs, server/Game.Mausoleum.cs, server/Content.Scenes.cs, server/Story.cs, server/Game.Story.cs, server/Levels.cs, server/Travel.cs, server/SelfTest.Quests.cs]
tests: [W01, W02, W10, W11, W12, W13]
---
# Quests

See [quest inventory](../QUESTS.md). A1 approximates missing scripts by reaching or speaking to traced targets. A2 starts eligible chains at the submitter or automatically, omits unsupported objectives and keeps recognizable combat-only work out. A3 prefers cutscene actors, dialogue, camera, area then guesses. Missing predecessors are replaced by earlier links. Quest amounts and many region radii are approximations. Signs above givers, takers and goals come from `Quests.SignOf`. NPC 8465 on map 5 receives sign 3. Its sign was missing in one client test and appeared when the owner retested, see [QST-002](../05-Development/Tasks/QST-002.md). Quests the developers had put aside are left out.

Internal level 37 displays as 1. Experience approximates three same-level quests or 25 kills per level. Test class 6/7/9 starts on 3006 with 4331/4298/6548 and class 8 fallback on map 5. Confirmed examples include dialogue 921, object 1137, location 1120, monster 1117, custom 3583 and 2573, rewards 3588 and chain 2932–2936 into 2955.

On map 5 the scene zones `huangling` and `gear_260` (the mausoleum) occupy the place of the sword terrace. The cutscene script of the client switches between the two. The server hides the mausoleum on entry. While one of the quests 2941, 2942, 2943, 2944, 2946, 2947 or 2948 is active it shows the mausoleum, hides the terrace and sets the player down at the door. A fall leads back to the door and leaves the terrace visible as well. After the chain the terrace returns. Places of the enemies and of the goal in this hall are set by hand from the height map (source `hand` in the export). It is assumed that zones are visible by default and that collision follows visibility. The lighting of the hall is not switched.

## Places of goals

A goal without coordinates or NPC takes the first of these that is known and can be reached on foot from the NPC of the quest: a person named in the name of the region, the stage of the cutscene of the quest (unless a named part of the map is more than 200 m away from it), the named part of the map, the taker or giver on that map, a part of the map named in the hint, then the nearest predecessor. Measured on goals with a known place, a named person is about 10 m off, a part of the map about 50 m. Objects and enemies follow the stage of the cutscene only if the quest leads to no place. NPCs of talks in the middle of a quest have the source `dialog`. The start chain on map 5 up to 2937 is unchanged.

A giver without a known place is left out if a quest comes before: the quest then begins by itself. A taker without a known place is left out if there is something to do: the quest then ends by itself. This adds 114 quests, 64 of the main story. Whoever is already past such a quest has it done without a reward (`Quests.State.CatchUp`).

## Cutscenes of the story

The client table `cutscene_replay` names the quests of each story scene. 146 of its scenes are in this client and have a quest, 135 of them a loaded one. The place comes from the scene file for 113. Encrypted files are left alone, their scenes play without a known place. `Story.Due` decides the moment, which is our own rule: near the stage once everything else in the quest is done, on arriving if the quest leads there, at the latest on submission. Each plays once per character, saved in `character_cutscenes`. 2956 leads on to map 1 and 943 to map 14 after their scene. Whoever leaves during such a scene, or handed the quest in before export 90, gets it again on that map until a later quest is done. 791 begins with the flight to its landing place. Parts of the map that a scene switches are the business of the client. On map 5 the server restores its own state afterwards.

Open: 71 scenes of biographies, because the server has no biographies, about 20 scenes that are missing in this client, and the exact moments.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Quests.md)
