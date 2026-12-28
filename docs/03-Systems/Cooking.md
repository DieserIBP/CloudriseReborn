---
id: SYS-COOKING
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 687116cbd713c15707c344afe8fb475aef383aed49b7615117da135b27d6a2d3
review_interval_days: 30
sources: [server/Cooking.cs, server/Game.Crafting.cs]
tests: [B02]
---
# Cooking

Allow four ingredients plus fuel. Prefer the most explicit recipe then lowest ID. Recheck ingredients per portion. Map 3006 tests used supplied items. Merchant 57 provides basic ingredients. Recipe sources, randomized bonuses, fishing and dyes remain incomplete.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Cooking.md)
