# Auction messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 404 | Client | Search version, name, sort, offset, min/max level, quality, kinds and usable flag, 50 rows |
| 229 / 357 | Client | Own listings or bids |
| 310 | Client | List uids, lots, quantity, starting price, buyout, 1–3 for 12/24/48 hours, anonymous |
| 376 / 308 | Client | Bid or buy now |
| 232 | Client | Withdraw |
| 30 | Client | Market price |
| 387, 406, 431, 485, 249, 134, 117, 82 | Client | Time cards and distribution (unsupported) |
| 590 | Server | Open auctioneer |
| 234 | Server | Results by qob |
| 456 | Server | Lowest unit price |
| 172 | Server | Changed, refresh |

Fields include id, item, price, bid_price, optional buyout (omit if absent), deadline ms, owner_name, bidder_name and anony. Even/odd sort pairs are inferred ascending/descending for time 0, name 2, level 6, bid 8 and buyout 10. Type masks use four 64-bit words with sorted type/class indices from 1. Client defaults list 1/2/4% deposits for 12/24/48 hours against the greater of buyout or fallback starting price and 10 per unit, rounded up. Tax is 5%.
