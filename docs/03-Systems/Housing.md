---
id: SYS-HOUSING
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 145c43630dd3dc2042a3cf39f2d48ff9b6b67ead1da902af511f906c17d87375
review_interval_days: 30
sources: [server/HomeRules.cs, server/Homes.cs, server/Game.Homes.cs, server/Game.Furniture.cs, server/Game.HomeWork.cs, server/World.cs, server/SelfTest.Housing.cs]
tests: [H01, H02, H03, H04, H05, H06, H07, H08, H09]
---
# Housing

One residence per account. Map 4001 has twenty islands per planet, each planet in its own instance. Lou (11402) offers purchase or travel depending on ownership. First purchase costs 200000 silver, subsequent purchase 50000. Check the Cloudrise entrance at (-32294,6900,39680) and the island 1 return at (-9263,33594,96070). Other return portals use relative offsets. Distinguish entrance, residence travel and return. The ground fix belongs to World, while fall recovery belongs to Game.Homes.

Use !home, !home resources, !home furniture, !home recipes and board 11384 on disposable accounts. !build opens the grid, Residence Items is a catalog. Check version, plot, ownership, permissions, bounds and support relationships on every edit. Removing a support removes its children. The server allows five blueprints and up to 50 co-builders. Visitors can operate lamps and doors. Furniture, supplies and recipes survive release. Itemized templates, essences 1–5, board messages, house currency and resident characters remain gaps.

Introduction 4875–4877 and repeatable tasks are distinct. Visit 2005 and 13264 in Cloudrise, use the portal and submit to Lou. After completion, daily IDs 1, 10 and 13 track planting, harvesting and crafting per character with a 06:00 server reset. Read targets from HomeRules. Action and progress persist together. Validate reward claims once per slot.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Housing.md)
