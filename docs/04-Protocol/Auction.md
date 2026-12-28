# Auction messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 404 | Client | Search version, name, sort, offset, min/max level, quality, kinds and usable flag, 50 rows |
| 229 / 357 | Client | Own listings or bids |
| 310 | Client | First item UID in an array, lots, quantity, starting price, buyout, 1–3 for 12/24/48 hours, anonymous |
| 376 / 308 | Client | Bid or buy now |
| 232 | Client | Withdraw |
| 30 | Client | Market price |
| 387, 406, 431, 485, 249, 134, 117, 82 | Client | Time cards and distribution (unsupported) |
| 590 | Server | Open auctioneer |
| 234 | Server | Results by qob, 88 for own listings and 89 for own bids |
| 456 | Server | Minimum unit price from live lots, zero if none. Prefer buyout when present |
| 172 | Server | Changed, refresh |

Fields include id, item, price, bid_price, optional buyout (omit if absent), deadline ms, owner_name, bidder_name and anony. The server sorts even codes ascending and odd codes descending for time 0, name 2, level 6, bid 8 and buyout 10. The first row is one-based, with ties broken by listing ID. Type masks use four 64-bit words with sorted type/class indices from 1. Client defaults list 1/2/4% deposits for 12/24/48 hours against the greater of buyout or fallback starting price and 10 per unit, rounded up. Tax is 5%.
