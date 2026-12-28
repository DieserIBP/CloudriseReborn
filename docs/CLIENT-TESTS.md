# Client test matrix

Read [test strategy](06-Testing/Strategy.md) first. Each ID owns its latest scoped outcome. Open means the described check still needs evidence. Partial covers only the observations stated. Record the date, build, setup, expectation, outcome and remaining limits when retesting. Use client-verified only for the full row. [Commands](COMMANDS.md) · [Quest coverage](QUESTS.md)

| ID | Result | Procedure | Evidence and limits |
|---|---|---|---|
| H01 | partial | Buy and rename, check silver, second character and both portals. Walk and jump beyond 20 seconds. | 2026-12-27 purchase, name, shared house, travel confirmed. 2026-12-28 empty plot on planet 101 island 1 held with 242 after relog, jump and about 50 m. Return portal facing and travel after the quarter turn, ponds and other islands open. |
| H02 | partial | Use !home resources, !home furniture, !home recipes and inspect board, storage, fields, bench and workshops. | Building windows and resource grant seen. Verify reachability. |
| H03 | partial | Cross each plot edge and check skill bar replacement, normal build button and !build separately. Press 3 (Select Buildings), rotate with Q/E and confirm a house with left click (15 then 444). Check bar restoration on exit. Place Yellow Tree 4, rotate, move, stack, remove support, check free stock and total ownership, pond corners, repeated edits, draining and invalid placements. | Owner confirmed toolbar transitions and rotation. Skills overlapped. Placement after 3 failed on Float4 decoding. Retest the new style and decoder in game. |
| H04 | open | Save, modify and restore blueprint. Apply template. Compare transforms and stock. Test partial blueprint restoration versus whole-prefab rejection. Save to two slots and load immediately. Repeat the same save and another load within 60 seconds on a non-admin account. Compare the panel with !blueprint. |  |
| H05 | open | Plant, water, !home grow, harvest, upgrade workshop, learn and craft. Compare supplies and actual stock. For watering wait five minutes from planting or the previous watering. | Earlier attempt locked before introduction. Retest after completion. |
| H06 | open | Operate doors and lamps, sit and stand. !leave then !home, relog and restart. Compare layout, name, resources, upgrades and crops. |  |
| H07 | open | Visit from a separate non-admin account B. Local administrators can bypass rule checks. Check live updates, deny editing even after a guest grant, revoke access, block visitors and confirm account isolation. |  |
| H08 | open | Disposable house last. Move, release, compare both charges with the configured prices. Check furniture and ownership. |  |
| H09 | partial | Complete 4875–4877. Check the eligible follow-up at Lou. Ctrl+J should list three tasks and preserve counts on reopening. For export 67 plant twice, harvest twice, produce three units, check a full bag and claim once each. Check relog and 06:00 reset. | Introduction through Lou confirmed 2026-12-27. Empty Ctrl+J reported despite recorded crafting progress. Retest initialization. |
| K01 | partial | Map 2 sprint, jump, Shift, glide, land and jump again. Map 5 wall cutscene, sound and controls. | Glide confirmed 2026-12-27. Double jump and dodge seen. Music after revised teleport open. |
| K02 | partial | Map 2 fish 2528, !fly on, Space, double forward or Shift. Check 1000115, stamina, braking, cooldown and B joining late. | Ground riding and flight in housing and map 2 seen. Boost absent in prior run. Retest. |
| K03 | partial | Map 2 or 5 !enemy. Evade an area before impact. Check chase, reset, health, skill variety, telegraphs and damage. | Basic combat with 615 on map 5 seen. New enemy patterns open. |
| K04 | open | Compare shield 1013069, 1022007 or 1043055 by class, absorb, damage and healing ticks, resource rejection and cooldowns. | Earlier buff 1034052 and charge refill seen separately. |
| K05 | partial | Swap mastery, change choices and glyphs, compare costs and cooldowns across five configurations and relog. | Contributor saw Bard choices and glyphs on 2026-12-26. Other classes limited. |
| K06 | partial | Drag, replace and clear shortcuts, item slots and mouse bindings. Switch mastery and restart. | Chat tabs, timestamps, HUD and populated bars persisted on map 3006. Manual drag open. |
| K07 | partial | Die or use Unstuck. Check revive here, cooldown, travel point, timeout and controls after both paths. | Earlier automatic revive seen. Green Open World Respawn Point visible while alive. Confirm intended behavior. |
| K08 | open | Two clients. Check green healing numbers, target of target, turns, landing, charge end, sight boundaries and late joins. |  |
| D01 | open | !level 40 then !dungeon 1028. Use portal, pick difficulty and check isolated copies with ungrouped B. |  |
| D02 | open | Walk to each boss. Check pack count, strength, placement, terrain and walls. |  |
| D03 | open | Check boss animations, target shifts, area attacks and phases. Compare difficulty loot. !boss 23 on map 6 for world rewards. |  |
| D04 | open | Check !leave, third death button, reentry, reset, disconnect and return position. |  |
| D05 | open | In isolated settings set dungeons.finderPlayers to 2. Two level 40 clients choose second difficulty 1028, solo then grouped. Check roles, reject, timeout and accept into same instance. |  |
| D06 | open | Temporarily set common loot chance to 100 in test data. Kill level 5+ enemies. Compare need, greed, pass, assignment, timers, chat and full bag. |  |
| D07 | open | Restore both test configurations and verify defaults after restart. |  |
| B01 | open | Map 3006 gather, interrupt, convert to material, inspect teacher and table. |  |
| B02 | partial | !learn 6012, !material 4011 10, !material 2021 10, !money 5000. Check table costs and repeat cooking. | Stew and two learned vegetable portions confirmed 2026-12-26 with supplied ingredients. Table open. |
| B03 | open | Use !life 11 and craft. Compare XP, material capacity and vendor scroll learning. |  |
| B04 | open | !level 73 and !kit. Enhance and enchant. Check progress, value, binding and persistence through transfers. |  |
| B05 | open | !wear 50. Compare repair one/all, icon, quoted cost, actual debit and broken equipment. |  |
| B06 | partial | Stack, split, move, sort, discard, expand, change sets and relog. Check invalid moves. | Bank deposit, withdrawal and sort on map 2, bag 24 to 32 and set switching seen. |
| S01 | open | Search, reject, accept, relog, level up, remove, ignore and retest chat, invites, trade and requests. |  |
| S02 | open | Use courier, send offline with money or COD, pay, collect twice, full bag, return and delete. |  |
| S03 | open | Search, sort and filter at auctioneer. List, bid, buy, withdraw, expire and reconcile deposit, mail and fees. |  |
| S04 | open | Create disposable guild, invite, apply, inspect ranks, notes, overhead name and chat. Transfer, leave and disband last. |  |
| S05 | open | !guild exp 100000, !guild tokens 1000 and !npc 7753. Check growth, tasks, skill 113 repair discount, page rights and simultaneous stack withdrawal. Restart. |  |
| S06 | partial | Join requests, readiness, slots, markers, map and loot. Cancel trades by rejection, distance, logout and map change. Test bound goods and full bags. | Two clients saw invite, leadership, party chat, disband and completed trade after unlock/relock. |
| S07 | partial | Map, world and whisper chat, duplicate names, delete only a disposable character and relog. | Local bubbles and moving peers seen. |
| W01 | partial | Check different class starts, wall scene, dialogue, counters, script substitutes, auto-start, submission and omitted goals. | See quest examples in system notes. |
| W02 | partial | Before accepting first map 5 quest compare both maps and filters. Check 379/546, travel points, submap borders, talk/camera/area placements and NPC 5597 on foot. | Minimap seen on map 5. Offers missing before position fix. Retest. |
| W03 | partial | Buy, equip and remove clothing, cape, hairstyle, weapon and mount. Compare preview, peer view, second character, unrelated account and sale expiry. | Purchases, wearing and account balance seen. |
| W04 | partial | Enable disposable banners in Settings. Upload, restart, click preview, disable, change price and restore settings. | Live price change confirmed. Raw PNG failed. Recheck Base64. |
| W05 | partial | Launcher This PC and Manage shop. Restart and compare character, money, position, gear, bars, shop and house. | Launcher, saved position, level and silver observed. Combined restart pending. |
| W06 | partial | Check !help, !who, !where, !tp, !summon, !announce and !kick. Ban only a disposable password account. | Some commands observed without individual coverage. |
| N01 | partial | Local -Accounts -Account TestAdmin. Register ordinary user. Verify movement, NPCs, trading, bank, combat and denied commands. Inspect Rule lines. | Valid ticket and invalid login tested. Ordinary player coverage open. |
| N02 | open | Authorized LAN session on two PCs with passwords. Check names, movement, chat and return to local default. |  |
| N03 | open | Authorized separate networks only. Check TLS tunnel, fingerprint, relog, Linux long packets and real multiplayer. | Loopback bot to WSL tested separately. |
| N04 | open | Fresh clone on another PC. Build, run self-tests, locate installed client and log in. |  |
