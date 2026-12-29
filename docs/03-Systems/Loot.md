---
id: SYS-LOOT
type: system
implementation: partial
reviewed_at: 2026-12-29
source_digest: 3be0f7329992d4d44857ed9649cc1d1cdafe2be4db0260d96ac0dc943951de3e
review_interval_days: 30
sources: [server/Loot.cs, server/Drops.cs, server/Game.Loot.cs, server/Game.Chests.cs, server/Content.Chests.cs, server/Teams.cs, server/Items.cs, server/Equips.cs, server/Content.cs, server/Database.cs]
tests: [D06, D11]
---
# Loot

## Ordinary enemies and party distribution

Operator file data/loot.json supplies probabilities. Default fallback is a healing potion. Use the closest lower difficulty when needed. Up to 20 stacks wait for room. The server rolls once per party using the sum of share weights times rates.drops. World boss gifts are separate and filtered per character. Below the quality threshold, one randomly selected eligible member receives the drop. Leader assignment falls back to rolls if the leader did not participate. Need requires usability and beats greed. Highest roll wins, with a random tie break. When nobody answers, an eligible present member can receive the item. Explicit passes with no winning roll leave it unawarded. Pending rolls are volatile. Check max_own and individual loot semantics before promising original behavior.

## Dungeon bosses and reward chests

The client book catalog_boss_list identifies encounters, participating NPCs and their drop sources. A single ID can cover multiple modes. The export joins these to item_source by map, source and difficulty. A shared encounter pays once on the final defeat using its participation list. Where a book row lists chests out of order (Wild Demon Isle), prefer the chest with an exact item list within that encounter. Split maps can share a source. The nearest easier list never supplies dungeon progression.

Each nearby participant in Teams.Share opens their own copy of a chest in two seconds. A successful opening hides it for that player. Leaving the spot cancels it. When gear comes directly from a raid encounter the server queues a personal draw for the next position update. Queued direct rewards are volatile until delivery. World bosses, ordinary enemies and their party rolls stay separate. Custom enemy lists replace the draw for that source. An override on the defeated boss itself can also pay alongside a chest.

The server saves the last claim period in character_dungeon_loot together with the bag, including empty rolls. Keys are character, map, difficulty and source. Reset follows dungeon_process.dwRefreshType at 06:00 local server time, daily (1), Thursday (2) or Sunday (3). Resetting the instance leaves those claims intact. Practice has no progression and no saved period. A waiting inventory blocks further chest openings until the player frees space.

## Default personal draws

At normal rates each eligible character gets up to one of each row. Group size and distribution settings do not alter the probabilities. Estimates are operator settings in loot.json. Individual item weights, original token quantities and duplicate protection remain unknown.

| Rule | Chance | Candidates |
|---|---|---|
| boss | 100% | One listed material or recruitment order, or an extreme boss token |
| gear | 50% | A listed class-compatible piece at the entrance tier or a listed equipment box |
| completion | 100% | Replaces the gear roll in the completion chest, including Lucky Soul Crystals where listed |
| extra | 5% | One other listed item such as an incarnation, song or recipe |

The sources and client tiers constrain each draw. A missing category gives nothing. For example Yemo Normal lists level 50 boxes on bosses and completion. Hard lists a level 60 box on completion only. Practice and Extreme have no automatic gear. A named equipment box uses a matching book pool when available (97 of 189 descriptions in export 88). Unresolved boxes retain the class and tier fallback. A matched box with no valid piece stays in the bag.

## Coverage

Export 88 has 311 personal reward routes across 31 maps and 83 modes, including token-only encounters. Fourteen item_source lists have no matching enabled encounter. Four refer to mode 5 of maps 1008, 1013, 1014 and 1026, eight to mode 6 of maps 1033 and 1034, and two to source 15012 on map 1048. Do not mix these into a lower difficulty.

## Historical evidence

- [Personal chests](https://www.reddit.com/r/SwordsOfLegends/comments/nh3k00), [party sizes and hard completion](https://www.reddit.com/r/SwordsOfLegends/comments/nyms58) and [2022 player account](https://www.reddit.com/r/MMORPG/comments/xuj559) support individual rewards. The early 50% estimate is anecdotal. The extra chance is a project choice.
- [Extreme dungeons](https://gameforge.com/el-GR/play/swords_of_legends_online/news/2e69c2f1-6608-4bf7-8edd-838caac7864a) describe Sunday resets and tokens. [Sparkwood Garden](https://gameforge.com/en-GB/play/swords_of_legends_online/news/c2237d41-d36c-4327-8cce-40188e449a31) and [Langquan Bridge](https://gameforge.com/cs-CZ/play/swords_of_legends_online/news/1318c718-dafd-4372-aa7a-26d774ba6f58) exclude progression in practice.
- [Patch 2.0.6](https://store.steampowered.com/news/posts/?enddate=1649251070&feed=steam_community_announcements) moved hard-mode Lucky Soul Crystals to the completion chest. [Heart Demon](https://store.steampowered.com/news/posts/?enddate=1661955362&feed=steam_community_announcements) distinguishes normal boxes from hard gear. [2.1.16](https://gameforge.com/en-GB/play/swords_of_legends_online/news/ae11dc1d-5311-4b8c-a142-3583f4e22551) confirms the 270 tier and separate extreme token rewards.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Loot.md)
