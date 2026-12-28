---
id: SYS-AUCTION
type: system
implementation: partial
reviewed_at: 2026-12-28
source_digest: 02b2e08a7f7e3aa9ec8b3db83d36e34f0e48528727332a7527475ca11a23063e
review_interval_days: 30
sources: [server/AuctionHouse.cs, server/Game.Auction.cs, server/Goods.cs]
tests: [S03]
---
# Auction

Items and proceeds arrive by mail. Active seller and highest bidder characters cannot be deleted. Increment at least one silver. Last ten minutes extend to ten. Deposit is lost on withdrawal or expiry. Auction mail lasts 365 days. Search scans listings. Time cards are unsupported.

[Client checks](../CLIENT-TESTS.md) · [Wire reference](../04-Protocol/Auction.md)
