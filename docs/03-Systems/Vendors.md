---
id: SYS-VENDORS
type: system
implementation: partial
reviewed_at: 2026-12-29
source_digest: ab779ce3acbb4ec43c1ff5943d4880c3a1f6f7a6dd89eab801f638e2b4118433
review_interval_days: 30
sources: [server/Shops.cs, server/Game.Shops.cs]
tests: [B05, W02]
---
# Vendors

Map 14 trading, selling and repurchasing were observed. Buyback is session-only. NPC to shop assignments are inferred. Grocers also sell simple gems and stones for strengthening, see [Equipment](Equipment.md). Reputation, event and arena currencies need further work.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Vendors.md)
