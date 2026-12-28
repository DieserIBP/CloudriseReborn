---
id: SYS-EQUIPMENT
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 71324112fec270e5bb64564d2ccd451103398fffcfa2fae8f391605929f7c145
review_interval_days: 30
sources: [server/Forge.cs, server/Game.Forge.cs, server/Equips.cs, server/SelfTest.Forge.cs]
tests: [B04, B05]
---
# Equipment

Strengthening consumes material and silver atomically. Enchantments, level and wear must survive trade, mail, auction and buyback. Defeat costs 5% durability by default, unstuck is exempt. Broken gear grants no stats. Repair type 0 or 1 covers all sets, 2 takes location and slot. Gem and socket recovery is pending.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Equipment.md)
