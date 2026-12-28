# Mail messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 363 | Client | List uncached mailbox |
| 165 | Client | Read first time |
| 296 | Client | Recipient, subject, body up to 1536 bytes, money or COD, up to 8 slot/uid/count/location records, paper |
| 218 / 98 | Client | Pay or collect funds |
| 190 | Client | Collect item |
| 50 / 44 | Client | Return or delete |
| 130 | Client | Courier request recognized, no summon implemented |
| 432 | Server | Open mailbox |
| 129 / 220 | Server | All letters or new letter |
| 205 | Server | Contents and read state |
| 15 | Server | Sent |
| 23 | Server | Paid |
| 323 / 740 | Server | Money or item collected |
| 47 / 563 | Server | Returned or deleted |
| 577, 75 | Server | Courier and paper (client research only) |

mail_id, type, status (free/read), title, sender_name, remit and charge (both numeric), stationery, timestamp and deadline in ms. appendixes maps slots to template and count in summaries or full items in details. Return unpaid player letters with contents. Delete empty letters only. Standard postage is 30 per attachment, minimum 30.
