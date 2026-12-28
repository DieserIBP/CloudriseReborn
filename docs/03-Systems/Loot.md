---
id: SYS-LOOT
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 05b2da91335f31c2bcb222f80c691f5824bc3abd06b508c53adc0a09a62e058d
review_interval_days: 30
sources: [server/Loot.cs, server/Drops.cs, server/Game.Loot.cs]
tests: [D06]
---
# Loot

Operator file data/loot.json supplies probabilities. Default fallback is a healing potion. Use the closest lower difficulty when needed. Up to 20 stacks wait for room. Need beats greed. Timeout can award to an eligible member. Pending rolls are volatile. Check max_own and individual loot semantics before promising original behavior.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Loot.md)
