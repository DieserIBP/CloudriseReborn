# Admin commands

Type them into the game's chat line. They start with `!`. The server checks administrator rights except for the player commands below.
Private command feedback goes to the caller. Some commands only change game state. `!announce` broadcasts to world chat.

For real-client observations see [the test matrix](CLIENT-TESTS.md), especially W06 and H01–H03. For example, `!build` opened a preview. Successful placement is a separate check.

## Becoming an administrator

- **Playing alone on your own PC (default start):** there are no passwords and everybody is an administrator. Nothing to do.
- **With passwords:** `.\start.cmd -Accounts -Account <name>` (or `-Lan`). If the account has no password yet, you choose one and the
  account becomes administrator. Characters from the default start belong to the account `local`.
- **An existing account:** stop nothing, run on the server PC
  `dotnet run -c Release --project server -- --grant-admin <name> --data data` and sign in again.
  `--revoke-admin <name>` takes the role away, which counts from the next command on.

Players who register themselves are never administrators.

## For every player

`!guild disband NAME` ends your own guild for good. Only its leader can do that, and the name has to be typed in full. The client has no button for it.

`!leave` exits a dungeon or housing planet. It prefers the saved outside position. With no saved position it tries the dungeon travel point, then the class start. Housing falls back directly to the class start.

`!build` asks the client to enter build mode on your own building plot. Stand on the plot and save any open prefab first. The on-screen build button also handles the prefab save prompt.

`!blueprint` lists and refreshes the five slots on your own plot. Use `!blueprint save 1`, `!blueprint name 1 River Hall` and `!blueprint load 1` with slots 1–5. Saving overwrites that slot. Loading replaces the current layout including the pond. Save the current layout in a spare slot first. Ordinary accounts can save each slot once a minute and load once a minute across all slots.

`!relocate` opens the relocation map near Lou on the housing planet if you already have a home.

## Commands

`player` is the name of a character that is online. Spaces in names work. Without a player the command applies to you.
Parts in parentheses are optional.

| Command | What it does |
|---|---|
| `!help (command)` | Lists the commands |
| `!who` | Players online with level and map |
| `!where (player)` | Map and position |
| `!level N (player)` | Set the level, 1 to 73 |
| `!item ID (count) (player)` | Give items, up to 1000 at once. What finds no room arrives when there is some |
| `!gift ID COUNT player` | Send items by letter, up to 100 at once. Also works for a player who is offline |
| `!money AMOUNT (player)` | Give silver (up to 1,000,000,000 at once), a negative amount takes it away |
| `!coins AMOUNT (player)` | Give shop coins, a negative amount takes them away. The coins belong to the account, so all its characters share them |
| `!heal (player)` | Full health, qi and class points |
| `!kit (player)` | Silver, material and an enchantment for the weapon that is worn. If it cannot be strengthened, a better one for the class comes along: put it on. Best tried at level 73 |
| `!wear PERCENT (player)` | Adds 1–100 percent wear to equipped gear for repair tests |
| `!fly (on or off) (player)` | Allow flying without the quest for it, for good. `off` takes that back, whoever has done the quest still flies |
| `!tp player` or `!tp city` | Travel to an online player or a map by name. An online player with the same name takes priority. |
| `!summon player` | Bring a player to you |
| `!map N` or `!map name` | Travel to a map with a travel point, even if a player shares the name. `!map Cloudrise` and `!map 14` go to the same place. |
| `!guild exp N`, `!guild tokens N` | Give your own guild experience (without the limit of a day) or guild tokens, up to 2,000,000 at once |
| `!start` | Travel to the starting point |
| `!npc ID` | Travel to an NPC |
| `!boss (NUMBER)` | Without anything the list of bosses in the open world, with a number to one of them |
| `!dungeon (ID) (difficulty)` | Without anything the list of dungeons, with an ID to its entrance, with a difficulty straight into it |
| `!home` | Travel to your own home, without one to the planet where plots are sold |
| `!home resources (N)` | Replaces all 12 resource balances with their limits or the requested amount clamped to 0–100000. Use only on test homes |
| `!home furniture (ID)` | Tops up a sample selection and pond water. An optional object ID includes that object in the selection |
| `!home recipes` | Learn all housing recipes |
| `!home level N`, `!home facilities N` | Set home level (1–10 in export 67) or all seven facility levels (1–5) |
| `!home grow` | Backdate all plantings by 23 hours and reset their last watering timestamps |
| `!announce text` | Message to everybody, in the world chat |
| `!kick player` | Disconnect a player |
| `!ban player-or-account` | Lock the account and disconnect it. A player who is offline has to be named by the account. Needs accounts with passwords |
| `!unban account` | Unlock the account |
| `!enemy (ID)` | Put an enemy at your position, for testing (default 615) |
| `!buff ID` | Give yourself a buff, for testing |
| `!learn ID-or-all (player)` | Learn a recipe without teacher and price, for testing |
| `!material ID COUNT (player)` | Put materials into the pocket, limited by capacity and a change of at most 1000 per command. Use a negative count to remove materials |
| `!life LEVEL (player)` | Set the profession level (1 to 12), for testing |

The German forms `!karte`, `!stufe`, `!gegner` and `!hilfe` work too, `!goto` is the same as `!tp`.

Use the full English or German map name. Case, spaces and punctuation do not matter.
If several maps share a name, choose one of the numbers shown with `!map`.

## Good to know

- Item, NPC and enemy IDs are the numbers of the client's own tables. There is no search by name yet.
- There is no revive command: a fallen character chooses in a window where to stand up, and returns to the travel point by itself after one minute.
- Administrators cannot be banned. Take the role away first.
- A ban locks the account, not the person: with open registration they can create a new account.
