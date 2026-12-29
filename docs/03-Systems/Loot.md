---
id: SYS-LOOT
type: system
implementation: partial
reviewed_at: 2026-12-29
source_digest: e2aa494ec610715d16a91deb864bebe465c6617eccd3ad14adcd42f9548ac83d
review_interval_days: 30
sources: [server/Loot.cs, server/Drops.cs, server/Game.Loot.cs, server/Game.Chests.cs, server/Content.Chests.cs, server/Teams.cs, server/Items.cs, server/Equips.cs, server/Content.cs, server/Database.cs]
tests: [D06, D11, D13, D14]
---
# Loot

## Ordinary enemies and party distribution

Operator file data/loot.json supplies probabilities. Default fallback is a healing potion. Use the closest lower difficulty when needed. Up to 20 stacks wait for room. The server rolls once per party using the sum of share weights times rates.drops. World boss gifts are separate and filtered per character. Below the quality threshold, one randomly selected eligible member receives the drop. Leader assignment falls back to rolls if the leader did not participate. Need requires usability and beats greed. Highest roll wins, with a random tie break. When nobody answers, an eligible present member can receive the item. Explicit passes with no winning roll leave it unawarded. Pending rolls are volatile. Check max_own and individual loot semantics before promising original behavior.

## Dungeon bosses and reward chests

The client book catalog_boss_list identifies encounters, participating NPCs and their drop sources. A single ID can cover multiple modes. The export joins these to item_source by map, source and difficulty. A shared encounter pays once on the final defeat using its participation list. Where a book row lists chests out of order (Wild Demon Isle), prefer the chest with an exact item list within that encounter. Split maps can share a source. The nearest easier list never supplies dungeon progression.

Each nearby participant in Teams.Share opens their own copy of a chest in two seconds. A successful opening hides it for that player. Leaving the spot cancels it. When gear comes directly from a raid encounter the server queues a personal draw for the next position update. Queued direct rewards are volatile until delivery. World bosses, ordinary enemies and their party rolls stay separate. Custom enemy lists replace the draw for that source. An override on the defeated boss itself can also pay alongside a chest.

The server saves the last claim period in character_dungeon_loot together with the bag, including empty rolls. Keys are character, map, difficulty and source. Reset follows dungeon_process.dwRefreshType at 06:00 local server time, daily (1), Thursday (2) or Sunday (3). Resetting the instance leaves those claims intact. Practice has no progression and its period follows the client as well, weekly from Sunday. A waiting inventory blocks further chest openings until the player frees space.

## Default personal draws

At normal rates each eligible character gets up to one of each row. Estimates are operator settings in loot.json. An older file without the newer sections takes their defaults. Individual item weights remain unknown.

| Rule | Chance | Candidates |
|---|---|---|
| boss | 100% | One listed material or recruitment order, or extreme boss tokens (`tokens`: 10 in dungeons, 60 in raids) |
| gear | 50% | A listed class-compatible piece at the entrance tier or a listed equipment box |
| completion | 100% | Replaces the gear roll in the completion chest, including Lucky Soul Crystals where listed |
| extra | 5% | One other listed item such as an incarnation, song or recipe |

The sources and client tiers constrain each draw. A missing category gives nothing. For example Yemo Normal lists level 50 boxes on bosses and completion. Hard lists a level 60 box on completion only. Practice and Extreme have no automatic gear. A named equipment box uses a matching book pool when available (97 of 189 descriptions in export 89). Unresolved boxes retain the class and tier fallback. A matched box with no valid piece stays in the bag.

## Fairness

| Rule in loot.json | Default | Basis |
|---|---|---|
| `fairness.sureGear` | 1048, 1050, 1056, 1057 | Public notes for the 2.1 raids: a piece for every player from every boss |
| `fairness.sureAfter` | 4 | The client promises equipment after a number of bosses of one tier and calls the number random. The count is an estimate. It is kept per character and equipment tier in the claims under map 0 |
| `fairness.classLimits` | on | The client names the limits: up to 13, 17 or 20 players more than 3, 4 or 5 of one specialisation, or 5, 6 or 8 of one class. The loss (limit divided by number) is an estimate |
| `fairness.newPieces` | 75 | So often only pieces the character does not own come into question, for chests and boxes. The percentage is an estimate |
| `tokens.raid`, `tokens.dungeon` | 60, 10 | 60 is documented for the first extreme raids, 10 is an estimate |

In raids a group can set need before greed or leader assignment. Then the equipment of a boss is shared in pieces, 3 from 10 players, 4 from 14, 5 from 17 and 6 for 20 as in the client, below that 1 or 2 as our own rule. Everything else stays personal. Groups of the finder, and groups with somebody who has had this boss in the period, always get personal equipment. A shared boss is claimed at once under the negative source number, so resetting the copy gives no second roll.

The completion chest needs 100 percent progress, see [Dungeons](Dungeons.md).

## Coverage

Export 89 has 311 personal reward routes across 31 maps and 83 modes, including token-only encounters. Fourteen item_source lists have no matching enabled encounter. Four refer to mode 5 of maps 1008, 1013, 1014 and 1026, eight to mode 6 of maps 1033 and 1034, and two to source 15012 on map 1048. Do not mix these into a lower difficulty.

## Historical evidence

- [Personal chests](https://www.reddit.com/r/SwordsOfLegends/comments/nh3k00), [party sizes and hard completion](https://www.reddit.com/r/SwordsOfLegends/comments/nyms58) and [2022 player account](https://www.reddit.com/r/MMORPG/comments/xuj559) support individual rewards. The early 50% estimate is anecdotal. The extra chance is a project choice.
- [Extreme dungeons](https://gameforge.com/el-GR/play/swords_of_legends_online/news/2e69c2f1-6608-4bf7-8edd-838caac7864a) describe Sunday resets and tokens. [Sparkwood Garden](https://gameforge.com/en-GB/play/swords_of_legends_online/news/c2237d41-d36c-4327-8cce-40188e449a31) and [Langquan Bridge](https://gameforge.com/cs-CZ/play/swords_of_legends_online/news/1318c718-dafd-4372-aa7a-26d774ba6f58) exclude progression in practice.
- [Patch 2.0.6](https://store.steampowered.com/news/posts/?enddate=1649251070&feed=steam_community_announcements) moved hard-mode Lucky Soul Crystals to the completion chest. [Heart Demon](https://store.steampowered.com/news/posts/?enddate=1661955362&feed=steam_community_announcements) distinguishes normal boxes from hard gear. [2.1.16](https://gameforge.com/en-GB/play/swords_of_legends_online/news/ae11dc1d-5311-4b8c-a142-3583f4e22551) confirms the 270 tier and separate extreme token rewards.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Loot.md)
