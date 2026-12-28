---
id: SYS-BOSSES
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: a5688527455fdb96b40da4bfc54dd18d2052f572684eb4ce63058e7904a939fa
review_interval_days: 30
sources: [server/Content.Bosses.cs, server/WorldBosses.cs, server/Fight.Enemies.cs]
tests: [D03]
---
# Bosses

C5 uses dungeon journal names and difficulty. 80 of 96 dungeon bosses have matched skills. Highest damage draws aggro. Test new actions below half health and faster cadence below 30%. Fifteen world bosses have placements, others lack usable locations or overlap. Dungeon boss health scales by 12 times the difficulty's minimum party size. Power is 1.5 for a minimum above one. Reducing the finder target does not rescale the encounter. World bosses use a health factor of 40 and the highest quest enemy level on the map, falling back to the starting level. The bosses.health setting multiplies both factors. Timing and scaling are custom. Interrupts, transformations, adds and taunts remain incomplete.

[Client checks](../CLIENT-TESTS.md) · [Protocol index](../PROTOCOL.md)
