---
id: SYS-FINDER
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 0ddf84a199d67a73bf332284c1e2dc96613828c992ed2dc786702946550e7277
review_interval_days: 30
sources: [server/Finder.cs, server/Game.Finder.cs]
tests: [D05, D07]
---
# Finder

Join solo or as a party, select roles and confirm the match. Server role window 20 s versus 15 in the UI. A rejection releases the signing party while other candidates retain order. Largest party supplies leader. No in-progress refill or equipment rating enforcement.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Finder.md)
