# Equipment messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 256 | Client | Enhance |
| 369 | Client | Enchant |
| 52 | Client | Repair |
| 239, 547, 69 | Client | Gems and identification (research) |
| 618 | Server | Item fields |
| 146 / 401 | Server | Enhancement success or failure |
| 38 | Server | Equipped durability |
| 515 | Server | Opens the window at the smith, it closes itself beyond 5 m |
| 30 | Client | Market price of an item, asked by every hint, also far from the auction house |

equip_prop stores durability (full 100000, only for weapons and armour: jewelry with a number breaks the hints of everything worn), strengthen_level, basic_prop, hyper_prop and enchant_prop. The third stat component holds the enhancement gain. Index strengthen_cost by type, class, quality, current level, mode and template level. Enchantment checks part_mask, vocation_restriction, target_restriction and level limits. Round repair_coef × buy_price × 0.01 × missing fraction up per piece. A zero coefficient hides repair controls.

Game.Forge treats location 1 as the currently worn set. 256 needs location and slot. 369 needs those two values for the target followed by the same pair for the charm. 52 takes merchant UID, shop ID and type, with location and slot for type 2. A 401 reply can mean an invalid request or an unsuccessful roll. Compare inventory and costs to distinguish them.
