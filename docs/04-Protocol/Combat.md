# Combat messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 336 | Server | Full cooldown ends by skill replaces property 1395 |
| 406 | Server | Incremental cooldowns identified in client research, no server send |
| 548 | Server | Rejected cast with player ID, skill ID and cooldown end |
| 567 | Server | Start buff, owner, rays, custom values, duration, end ms, run_script_on_client, source, caster, stacks, template, instance |
| 612 | Server | End by owner and instance |
| 262, 602 | Server | Stack or timer delta, server refreshes with 567 |

`World.Cast.From` normally reads the skill at offset 165 in client frame 9, with offset 150 as a fallback for dodge. The body begins with skill i32, target i64, conditional vector, target point, direction, extra table and trailer. Frame 15 relays the validated cast. The server can rebuild it from the current position. Cooldown checks allow 300 ms of tolerance. Insufficient charges trigger a 460 update. 348 reports source, target, real boolean flags, signed health delta and effect. Lua treats zero as true. 149/460 set all/one charge groups (curr_layer, start_time, end_time in server ms). Buff duration zero means permanent. Field seven controls client scripts. addition_result 2 applies addition_params. duration_effects_type 11 changes a property. Control masks include 1/32 slow, 2/64 stun, 4 freeze, 8/128 root and 16/256 silence.

Resource IDs 1/4/5/6/12 mean health, Qi, KP, KP2 and shield. cost_point_type 1/2/3/5 means fixed, percent maximum, percent remaining or base multiple. Client compute_result_system combines basic_value + attack × ratio1, weapon spread ±10%, skill multiplier, defense 303, type defense 799/800 and critical bonus. PvP uses pvpratio1, 801 and 1522. The server approximates defense and critical damage.

Resource checks tolerate a shortfall of 10% of maximum Qi or one class point. Source kind in 348 is 1 skill or 2 buff. Absorbed damage is a flat list of buff, caster and amount triples. resource 12 uses shield_buff_tid. condition_type1 6 excludes an existing buff, 2 requires one. Periodic effects use duration_effect_first and duration_effect_interval in milliseconds. Glyphs reference passive_skill_id and imp_func can be abs, per or overwrite.
