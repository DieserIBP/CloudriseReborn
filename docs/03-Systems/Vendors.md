---
id: SYS-VENDORS
type: system
implementation: partial
reviewed_at: 2026-12-29
source_digest: c3aa369b79a1e9ccccc1db836c1c26b932c338728e32a166af94701dd400e59d
review_interval_days: 30
sources: [server/Shops.cs, server/Game.Shops.cs]
tests: [B05, W02]
---
# Vendors

Map 14 trading, selling and repurchasing were observed. Buyback is session-only. NPC to shop assignments are inferred. Reputation, event and arena currencies need further work. Only the recipe scrolls of the reputation shops are offered, by the food merchants.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Vendors.md)
