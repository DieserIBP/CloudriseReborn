---
id: SYS-MOVEMENT
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: b3bbfe57c55df1f6dd6bbccc39b50a8dbfab37a8427d4100d66de54a603a4c2e
review_interval_days: 30
sources: [server/World.cs, server/Game.World.cs, server/Game.Sight.cs, server/Fight.Sprint.cs, server/Game.Rules.cs, server/Travel.cs, server/Areas.cs]
tests: [K01, K08, W02]
---
# Movement

Use 100 as normal running speed. Up to 60 walks. Sight enters at 100 m and leaves beyond 120 m in 3D. NPCs remain map-wide. Map 5 blocks flight. Submaps use the smallest containing rectangle ignoring elevation. Compare stationary turns, late arrival, landing, target updates and healing on two clients. Test the wall cutscene after LiftTo for music and input. A 50-peer split and reunite is a short self-test only.

[Client checks](../CLIENT-TESTS.md) · [Protocol index](../PROTOCOL.md)
