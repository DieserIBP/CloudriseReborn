---
id: SYS-PRACTICE
type: system
implementation: implemented
reviewed_at: 2026-12-28
source_digest: fb04484a8eb1d154c0ee5877ff50b3298a7a8cf7872e15c0db31eaaa9b9ccc17
review_interval_days: 30
sources: [server/Trials.cs, server/Game.Trials.cs, server/Fight.Practice.cs, server/Game.Hints.cs, server/Game.Inspect.cs]
tests: [K10, W08, W09]
---
# Practice, guided test and hints

- **Guided test**: `!test` reads `docs/GUIDED-TEST.txt`, or `data/tests.txt` if it exists. It prepares each case with commands, says what to do and asks one question. Answers go to `data/test-results.txt`, and `server.log` marks where a case begins. Move confirmed cases into the [test matrix](../CLIENT-TESTS.md) and remove them from the list.
- **Practice post**: `!dummy (LEVEL)` never falls, does not fight back, has a golden shell and tells the damage per second eight seconds after the last hit.
- **Hints for beginners**: the client asks for them (78) and counts how often each was seen. The server answers and saves the count. `!hints off` ends them for a character.
- **Looking at others**: the card of another player shows equipment, choices, glyphs and stars. Picture and background are empty and the own card cannot be designed.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Windows.md)
