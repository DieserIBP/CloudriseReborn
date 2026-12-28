# Server architecture

[Dashboard](../00-Home/Dashboard.md) · [Decisions](../08-Decisions/Decisions.md) · [Protocol](../PROTOCOL.md)

## Startup and trust boundaries

launcher.cmd opens the PowerShell/XAML UI. start.cmd and start.ps1 build, locate the game and query server-status.ps1. Program and Config own effective mode. Compare --start-info with --status for an existing process. login.ps1 obtains a ticket from LoginServer and Accounts. start-client.ps1 connects to the local game endpoint. Internet players use tunnel.ps1. See [setup](../SETUP.md) and [hosting](../HOSTING.md).

Connection, Crypto, Oodle and Pickle handle transport. Game dispatches frames to Game.* partials. Game.Rules, Limits, account permissions and handler-specific checks protect state. Check ordinary users separately. Never infer identity from a proxy source address. Game.Commands maps to [commands](../COMMANDS.md). ShopAdmin and ShopArt serve server/shopadmin through a separate loopback listener. shop.cmd can run it independently.

## World and persistence

ClientFolder → ClientTables and Lzma → Content and Ground → local data/content → Travel, Areas, Quests, Combat and feature catalogs. On export changes increment Content.Version. Check the source marker and actual binary separately. See [tools](../TOOLS.md).

Game.World and World publish actors and properties. Fight coordinates actions, enemies, mounts, gestures and sprint. Instances maps logical places to private scenes. Use [systems](../00-Home/Dashboard.md) to find owners and corresponding protocol tables. Bot and SelfTest.* simulate peers without a client.

Game mutations → IStorage in Storage.cs → Database worker → SQLite. OldSaves imports legacy state. SafeFile protects file writes. Couple inventory changes with claims, mail, bank, auction or trade updates in one transaction. See [schema and recovery](../DATABASE.md).
