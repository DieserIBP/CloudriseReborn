# Vendors messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 606 | Server | Shop descriptor, uid, shop |
| 29 | Client | Merchant UID, shop, goods, quantity, destination and displayed price |
| 158 | Client | Merchant UID, shop, item and slot |
| 340, 219 | Server | Update buyback list |
| 287 | Client | Buy back |
| 219 → 53, 361 → 82 | Client | Vendor and other map locations |
| 52, 447, 141 | Client | Repair handled by Game.Forge. Shop and reputation requests 447 and 141 are research leads |

606 sends name, type, repair_coef, purchase_restrictions_info, repurchase_items, is_debris_shop and goods. Rows provide id, tid, price, shop_id and bundle. Repair 52 is handled in Game.Forge. Reputation goods need further work.
