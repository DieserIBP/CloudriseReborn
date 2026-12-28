---
id: SYS-VENDORS
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 8450f064298c48438edb3a4d5f7291fb2b1a0c3e23521e288fd72b655ce78646
review_interval_days: 30
sources: [server/Shops.cs, server/Game.Shops.cs]
tests: [B05, W02]
---
# Vendors

Map 14 trading, selling and repurchasing were observed. Buyback is session-only. NPC to shop assignments are inferred. Reputation, event and arena currencies need further work.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Vendors.md)
