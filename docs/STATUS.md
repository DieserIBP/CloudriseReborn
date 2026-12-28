# Current status

[Dashboard](00-Home/Dashboard.md) · [Roadmap](ROADMAP.md) · [Test evidence](CLIENT-TESTS.md) · [Handover policy](09-Handover/README.md)

**Housing accepted by the owner on 2026-12-28.** Export 78 moves the residence portal to (-8719,33955,96055) on island 1 and turns it ten degrees toward the marked line in the overhead view. All islands use the same local adjustment. Cloudrise stays unchanged. Expect Cloudrise and residence headings of 331 and 270 degrees on island 1, 51 and 350 degrees on island 14. Final portal visuals and travel are unverified in game. Reopen housing only for reported bugs. Keep unverified cases in the [matrix](CLIENT-TESTS.md). Resume non-housing work from the [roadmap](ROADMAP.md).

Earlier reports for future investigation include shortcut overlap, placement after selecting buildings, blueprint UI, empty Ctrl+J and a lingering workshop bar. No matching blueprint request was seen. The placement decoder and task initialization changed since the reports.

The ground held on planet 101, island 1 in the 2026-12-28 real-client comparison. Other islands, visitors, ponds and placed objects are outside that result. See [Housing](03-Systems/Housing.md) and [wire sequence](04-Protocol/Housing.md). The regular server may be older than the checkout. Verify the running build before drawing conclusions. Export version alone cannot identify it.

The 2026-12-28 documentation review used a separate Release build. Configuration validation and all eight self-test groups passed. No new client session. H05: repeated furniture crafting worked but the progress bar stayed visible. The new type 8 progress messages still need in-game confirmation. Map offers and the green respawn marker still need follow-up. See [open work](05-Development/Task-Board.md).

The 2026-12-28 contribution adds boss encounters from files, golden shells, skill programs of the installed client, threat, walking enemies, duels, the star map, companions and a guided test. All ten self-test groups passed. One Bard saw much of it in the client on 2026-12-26 to 28 and reported faults that are fixed since, so repeat `!test` before relying on the revised parts, it asks again for everything that failed. Start with [boss programs](05-Development/Tasks/CMB-001.md) for the next step. Two-client cases K13, S08, S09 and W09 have never been seen. Export 78 reads the game data once more and takes one to two minutes.

The rider test now measures the rush up to its stop frame. The previous fixed window included a later walk back into range. Repeat D08 in the client.

The changelog groups changes by Berlin calendar date. Documentation checks reject undated, repeated or out-of-order day headings.

The English vault replaces the previous project notes. Use Git history for past states. Read `09-Handover/ACTIVE.md` if present on this branch. No session diary is required.
