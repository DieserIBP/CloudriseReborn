# Astral Essence messages

[Protocol index](../PROTOCOL.md) · [Astral Essence](../03-Systems/Astral.md)

| ID | Starts at | Meaning |
|---|---|---|
| 408 | Client | Light a star for the mastery and configuration in use, with everything before it |
| 270 → 505 | Client | Look at the map of another character |
| 369 | Server | Everything: `{[mastery]={[configuration]={lv, exp, distribution={[star]=level}}}, unlocks={[mastery]={[star]=bits}}, level_points={[level]=points}}` |
| 564 | Server | Newly lit stars, list of `{id, lv}` |
| 61, 232 | Server | One star unlocked, not used here |

Properties 452 points, 453 spent, 345 level, 1023 has to be above 0. 1386, 417, 496 and 497 belong to saved configurations. The table `galaxy` holds `parent_id`, `level_cost`, `level_condition`, `need_unlock` and `level_gain` per star, the values of a level include those of the level before. 695 to 763 are the special stars.
