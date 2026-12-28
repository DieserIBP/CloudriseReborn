# Crafting messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 16 | Client | Recipes |
| 137 | Client | Material bag |
| 38 | Client | Craft recipe |
| 481 | Client | Learn recipe by NPC uid and template |
| 469 | Client | Refine material |
| 519 | Client | Convert inventory resource |
| 329 | Client | Convert without slot |
| 11 | Client | Gather, table or teacher |
| 150 | Server | Learned recipes |
| 447 | Server | Recipe learned |
| 565 | Server | Crafted |
| 290 | Server | Failed |
| 468 | Server | Open craft panel |
| 159 | Server | Open teacher |
| 673 | Server | Material bag |
| 554 | Server | Material delta |
| 519 | Server | Start progress |
| 544 | Server | Finish progress |

For npc_restriction the UI needs actor type 1098 = 2 and template 1099 = 7999 within 5 m. Consult items.pocket_material, item_source.collect_source and effects.Effect_master_recipe. Private properties 405 and 406 track profession level and XP. pocket_upgrade supplies thresholds. recipe uses master_exp, first_craft_exp and craft_exp. material.capacity controls storage. 408 talent expenditure is unused.
