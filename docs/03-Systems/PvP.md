---
id: SYS-PVP
type: system
implementation: open
reviewed_at: 2026-12-28
source_digest: 83c73a64b32fe5afdbb273bcab41c4b55b149a7b88a1a9aff1a48c866a52d74f
review_interval_days: 30
sources: [server/Fight.cs, server/Combat.cs, server/Instances.cs]
tests: [K08]
---
# PvP

No dedicated implementation is recorded. Start with consensual duels, inspect duel events and pvpratio1. Decide target validity, damage, death and safe termination before arena_queue 262, pvprank and pvp5v5rank. K08 is a prerequisite visibility check only.

[Client checks](../CLIENT-TESTS.md) · [Protocol index](../PROTOCOL.md)
