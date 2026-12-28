# Current status

[Dashboard](00-Home/Dashboard.md) · [Roadmap](ROADMAP.md) · [Test evidence](CLIENT-TESTS.md) · [Handover policy](09-Handover/README.md)

**Start with [HOU-002](05-Development/Tasks/HOU-002.md).** The grass retest via !build showed a house preview, overlapping skill bar and no rotation or placement. The sampled server traffic contained no request 15. After the introduction, cross the grass boundary on your own island and as a guest. Only the owner should see the build bar inside the square. Check the normal button, Q/E, left click, request 15, response 444, persistence and skill bar restoration on departure. Continue with H04 and H05. Ctrl+J was empty despite a recorded crafting increment. Retest task initialization, reopening, claims and the follow-up at Lou.

H04 needs a real-client check. The reported blueprint issue had no matching save or load request in the sampled traffic. Compare the panel with !blueprint on a disposable plot. Automated peers covered separate timers, water boundaries, stock shortages and visitor refresh. Verify the pond visuals and relog in game.

Export 68 turns the island 1 return portal from 241 to 331 degrees at the same position. Verify facing and travel in game (H01).

The ground held on planet 101, island 1 in the 2026-12-28 real-client comparison. Other islands, visitors, ponds and placed objects are outside that result. See [Housing](03-Systems/Housing.md) and [wire sequence](04-Protocol/Housing.md). The regular server may be older than the checkout. Verify the running build before drawing conclusions. Export version alone cannot identify it.

The 2026-12-28 documentation review used a separate Release build. Configuration validation and all eight self-test groups passed. No new client session. For furniture crafting, `600,0` also occurs on failure. Check the stock change in 164 before recording success. Flight boost, map offers and the green respawn marker still need follow-up. See [open work](05-Development/Task-Board.md).

The English vault replaces the previous project notes. Use Git history for past states. Read `09-Handover/ACTIVE.md` if present on this branch. No session diary is required.
