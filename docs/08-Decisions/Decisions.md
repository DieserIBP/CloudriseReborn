# Architecture decisions

Retrospective records of the current design. Reasons describe observable constraints. Unknown historical alternatives are left unspecified. When replacing a decision, retain its ID and link to its successor.

| ID       | Accepted decision                            | Reason and consequence                                                                                                   |
| -------- | -------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------ |
| ADR-0001 | SQLite behind IStorage                       | Ownership transfers need atomic commits. Append migration steps, preserve compatibility and test restoration.            |
| ADR-0002 | Separate player and world data               | Regenerating catalogs must preserve accounts, characters and houses.                                                     |
| ADR-0003 | Generate content locally                     | Client text and assets stay outside Git. Export changes invalidate local caches.                                         |
| ADR-0004 | One house per account                        | Characters share the plot. Residence task progress remains character-specific.                                           |
| ADR-0005 | Instance identity separate from map template | Multiple parties or planets can use one map without sharing actors. Save a safe return location for temporary instances. |
| ADR-0006 | Server authority                             | Recheck state and distance at mutation time. Log uncertain rule violations for administrator diagnosis.                  |
| ADR-0007 | Shared English Markdown vault                | Readable in Git and Obsidian. Both assistants use the same instructions and evidence. Keep local UI preferences private. |
| ADR-0008 | Boss encounters as files of our own    | Times come from recordings and videos of fights or are guessed, never from client files. Anyone can correct a fight without a build.                         |
| ADR-0009 | Run skill programs of the installed client | The missing halves of skills are read from the player's own executable at the first start. No program or row is committed, and tables remain the fallback. |

[Architecture](../02-Architecture/Overview.md) · [Workflow](../01-Project/Workflow.md)
