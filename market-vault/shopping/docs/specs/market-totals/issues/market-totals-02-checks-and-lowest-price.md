---
note-type: ticket
project: shopping
feature: market-totals
status: done
blocked-by: ["[[market-totals-01-totals-page]]"]
created: 2026-12-26
tags: [ticket, shopping]
---
# 02: Stop on a bad shopping list and mark the lowest prices

Back to [[market-totals - spec]]

**What to build:** a mistake in my shopping list never gives a page that looks right but isn't: the app reports every problem in one run and keeps the last good page. On a good page, a small mark shows where each product has its lowest price.

**Checks**

- [x] Each of these is reported as a problem:
  - `prices.json` or the shopping list is missing or unreadable, including invalid JSON
  - the shopping list is empty
  - a quantity is below 1 or not a whole number
  - the same product is listed twice
  - a product is unknown
- [x] A missing product, which some supermarket doesn't sell, is not a problem.
- [x] Everything that can be checked is reported together, each problem naming the file or product concerned.
- [x] When there is any problem, an existing page stays unchanged, and no page is created if there was none.
- [x] The console app prints the problems and returns a failing exit code. A valid run returns success.
- [x] Tests go through the operation from ticket 01: one for each problem, and one with several at once.

**Lowest price**

- [x] On every card, the row with a product's lowest price has a small mark, stated in text and not only by colour. It has its own `data-` attribute.
- [x] Incomplete supermarkets count, so they can have the mark too. All tied prices are marked.
- [x] The mark is clearly less prominent than the highlight on the cheapest supermarket.
- [x] With the real `prices.json` and the committed list, Maxisave has the mark for the milk and the rice, and Greenbasket for the coffee.
