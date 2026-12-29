---
id: SYS-LOOT
type: system
implementation: partial
reviewed_at: 2026-12-29
source_digest: 4e613b32450243712f472ee9708b4a43b373e9d479115929f23009b198343e83
review_interval_days: 30
sources: [server/Loot.cs, server/Drops.cs, server/Game.Loot.cs, server/Game.Chests.cs, server/Content.Chests.cs, server/Teams.cs]
tests: [D06, D11]
---
# Loot

Operator file data/loot.json supplies probabilities. Default fallback is a healing potion. Use the closest lower difficulty when needed. Up to 20 stacks wait for room. The server rolls once per party using the sum of share weights times rates.drops. World boss gifts are separate and filtered per character. Below the quality threshold, one randomly selected eligible member receives the drop. Leader assignment falls back to rolls if the leader did not participate. Need requires usability and beats greed. Highest roll wins, with a random tie break. When nobody answers, an eligible present member can receive the item. Explicit passes with no winning roll leave it unawarded. Pending rolls are volatile. Check max_own and individual loot semantics before promising original behavior.

## Dungeon bosses and reward chests

The client lists the loot of most dungeon bosses with a chest, not with the boss: NPCs of the folder `秘境\PQ奖励箱子` (model `furniture_box_025_l1_light_red`, action text "open the chest"), one per boss and difficulty, named after the boss, plus one named `秘境通关` for the whole dungeon. `item_source.scene_source` names map, difficulty and chest. Content.Chests.cs links them by name. Names that differ go to the boss without a chest with the most characters in common, the export logs each. Bosses that stand together share one chest. The nearest easier chest counts for a difficulty without one, as with all loot. Chests of hidden last bosses without a known place stay unused.

From the client: which chests exist, their look and their lists. Our own rules, because the original ran on its server: the place (3 meters beside the boss's place, 6 for the one of the dungeon), that they appear at once, two seconds to open, one find per chest and party. Whoever shared in the defeat may open it. Opening shares the find by the rules of the party and removes the chest for everybody. It is gone with the copy.

Dungeon bosses without a chest keep their list and drop at once. The rule `boss` (100% by default, also for an older loot.json without it) covers both. Dungeons that are the harder half of another one (1007, 1016, 1017, 1029) use the lists of that one. An own list by boss number still drops at the boss.

The easiest difficulty has only two items per chest, and neither has a use on this server yet: 16786954 and the companion token 16789719. The box 16786955 of the next difficulty has no known content either.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Loot.md)
