---
id: SYS-DUNGEONS
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 62440f1f219f978c4c5b04aee46dce3d0ea6e61c7897737c24e1ce43c27c6f68
review_interval_days: 30
sources: [server/Instances.cs, server/Dungeons.cs, server/Game.Dungeons.cs, server/Content.Packs.cs]
tests: [D01, D02, D04]
---
# Dungeons

C4 uses Place.Copy and Scene to isolate parties. Persist the entrance so logout, restart or disconnect cannot trap players. Default empty lifetime 10 minutes, membership grace 60 seconds, cap 200. Of 31 dungeons, 22 have entrances. Use !dungeon N D for 1007, 1008, 1013, 1014, 1016, 1017, 1026, 1029 and 1064. Packs are absent in 1013–1017 except 1015, 1064, 1009, 1021, 1033, 1040, 1050, 1056 and 1057. Check ground near inferred spawns. Companions and lockouts remain open.

[Client checks](../CLIENT-TESTS.md) · [Protocol index](../PROTOCOL.md)
