# Gameplay roadmap

[Now](05-Development/Task-Board.md#now) · [Workflow board](05-Development/Task-Board.md) · [By area](05-Development/Areas.md) · [Completed tasks](05-Development/Archive.md) · [Client evidence](CLIENT-TESTS.md)

The goal is a complete independent server. Players should be able to enjoy every class, finish the story without administrator help, play dungeons in small groups, pursue goals at endgame and explore outside combat. No release date is assumed.

Work through phases in order. Within a phase, prioritize blockers (1), then breadth (2), then optional depth (3). The current queue selects up to eight immediate tasks. Finish existing investigations and take available multiplayer test opportunities across phases. Record blockers against the affected task. Linked dependencies can be delivered in stages.

## Phase one — Combat and movement

Start with boss 9009 and Blade Heart. Compare rotations for all ten classes, projectile travel, haste, interruption, control effects and immunities. Retest flight boost and cooperative combat.

**Exit check** — Both masteries of each class have a documented rotation. Two ordinary players can see and avoid attacks, manage threat, heal, revive and collect their own rewards. Recheck K17 and K18 under the conditions that exposed the original issues.

## Phase two — From creation to endgame

Follow [PRG-001](05-Development/Tasks/PRG-001.md) without commands. Cover distinct class starts, tutorials, quest offers on both maps, NPC signs, location triggers, cutscenes, respawn, star maps, gear sources and balance. Check all 31 dungeon maps and investigate NPC support for small parties.

**Original access only.** [DNG-001](05-Development/Tasks/DNG-001.md) covers every dungeon and raid. Document the original route and unlock conditions for each map. Check guides and websites against client data. Leave unresolved routes open without substitute entrances.

**Exit check** — Trace one continuous ordinary account run through the main story and an endgame upgrade. Document each class opening separately. Verify original dungeon entrances, completion, reconnects and exits, then repeat representative runs alone and in pairs.

## Phase three — Reasons to return

Connect reputation, merchants, achievements and collections with daily and weekly activities, titles, world bosses, bounties and treasure maps. Check material recovery, account storage and ranking periods. Verify mail before trading through the auction house.

**Exit check** — A player discovers a target, earns and spends its reward, sees lasting progress and returns after a reset. Two accounts can settle a sale without losing or duplicating items or money.

## Phase four — A living world

Follow a catch from fishing to the fish book, cooking and dyeing. Explore rooms, public quests, encounters and area rewards. Develop pets, read books and customize profiles. Build recruitment, replacement, guild activities, land and player mentoring. Apply biography conditions incrementally as NPC friendship and the other prerequisites become available.

**Exit check** — Complete a noncombat activity chain and verify its collection and appearance changes after relog. Recruit a party, replace a member and finish together.

## Phase five — Additional modes

Use verified duels as the basis for team duels, arenas, battlegrounds, weekly records and guild wars. Investigate flight races, parkour, rowing, card games and seasonal activities.

**Exit check** — For each supported mode verify entry, cancellation, scoring, rewards and clean return to normal play.

## Evidence and scope

Client modules and windows are research leads. Before building a mechanic compare public sources with installed data, record links, estimates and unsupported features in the system note, and refine the planned test. Only a real session verifies a client outcome. Preserve failure history until a scoped retest resolves it. The [research list](07-Research/Research.md) retains protocol leads.

B6 housing was accepted on 2026-12-28. Reopen only for reported bugs. The matrix preserves remaining client coverage gaps.

## Dependencies and scheduling

Keep C1 account checks with ordinary users, C2 visibility and movement checks with two clients, and authorized LAN, Internet, Linux and fresh install checks on the release path (N01–N04). Retest professions, equipment, guild growth and bank concurrency alongside their phases.

A1 precedes A2. A3 shares Content and Quests with both. C2 and C3 share World and Fight. A6 and C3 share equipment calculations. Serialize overlapping edits. B1 precedes dungeon groups, B4 precedes guild land, C3 precedes boss and PvP mechanics. Keep client testing serial.

Before release verify another PC, ordinary accounts, sustained load and installation from scratch. A short 50-peer sight test does not establish capacity. Plan a separate isolated 300+ bot workload with CPU, memory, latency, disconnects and storage queue measurements.
