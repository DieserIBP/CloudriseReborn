---
id: SYS-COMBAT
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 97d9fd01dba10bca5b87703494d0bc35bebb72d18f04df177c3c0657a5e1f6b7
review_interval_days: 30
sources: [server/Combat.cs, server/Fight.cs, server/Fight.Enemies.cs, server/Game.Fight.cs, server/Resources.cs, server/Buffs.cs, server/Cooldowns.cs, server/Talents.cs, server/Game.Talents.cs, server/Content.Attacks.cs]
tests: [K03, K04, K05, K08]
---
# Combat

Known casts must pass Resources.Affords after talent cost adjustments. Allowed logs uncertain failures and permits administrators. Qi maximum 100, recovery 5% per second, KP every 5 s. A rejected cast resynchronizes resources. Buff renewal retains ticks, oldest shield absorbs first. Skill levels, physical projectiles, haste and scripted passives remain incomplete.

Attack matching uses skeleton, weapon and animation names. Export investigation matched 641/692 world enemies, fallback 2154. Delayed areas check position at impact. Test a fleeing target and enemy reset. Talent effects were identified for 42 passives and 19 glyphs. Seven glyph points and full access are local rules.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Combat.md)
