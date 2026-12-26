---
note-type: ticket
project: shopping
feature: market-totals
status: done
blocked-by: ["[[market-totals-02-checks-and-lowest-price]]", "[[price-list-03-promotional-price]]"]
created: 2026-12-26
tags: [ticket, shopping]
---
# 03: Use promotional prices

Back to [[market-totals - spec]]

**What to build:** the page shows what I would really pay. A promotional price counts in the totals, and the regular price is crossed out beside it so that I can see the saving.

- [x] When a price entry has a `promotionalPrice`, it replaces the regular price in the line total, the total and the lowest price. Without one, nothing changes.
- [x] A row on promotion shows the regular unit price crossed out beside the promotional unit price, for a quantity of 1 too.
- [x] The two prices are also told apart in text, not only by the crossing out.
- [x] A promotional price can change the cheapest supermarket, the card order and the lowest-price mark.
- [x] A promotion never makes an incomplete supermarket the cheapest.
- [x] Tests go through the same operation, with input files of their own.
- [x] With the real `prices.json` and the committed list, the page shows Greenbasket €8.36 as cheapest, Corner Fresh €8.72, and Maxisave €3.79 with 1 product missing. The lowest-price mark is on Greenbasket for the milk, Maxisave for the rice and Corner Fresh for the coffee.
