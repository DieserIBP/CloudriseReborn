# Trading messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 415 | Client | Request by peer ID |
| 81 / 290 | Client | Accept or decline |
| 656 / 569 | Server | Show or close trade prompt |
| 384 | Server | Requester ID and name |
| 512 | Server | Rejected |
| 51 | Server | Begin |
| 512 | Client | Offer inventory item |
| 207 / 204 | Server | Owner and peer item update |
| 164 | Client | Remove slot |
| 647 / 167 | Server | Owner and peer removal |
| 460 | Client | Set amount |
| 16 / 443 | Server | Owner and peer amount |
| 43 / 314 | Client | Lock or unlock |
| 486 / 497 | Server | Self and peer locked |
| 198 / 20 | Server | Self and peer unlocked |
| 243 | Client | Confirm peer offer |
| 706 | Server | Peer confirmed |
| 505 | Client | Cancel |
| 685 / 29 / 774 | Server | Cancelled, success or failure |
| 584 | Server | Client range setting, not emitted by this server |

243 echoes the peer's money and slot map (uid, loc, slot, count). Compare the locked offer before committing. Only bind below 2 can trade. The client default request range without 584 is 5 m, separate from the server limit.
