---
note-type: ticket
project: prices
feature: price-list
status: done
blocked-by: ["[[price-list-01-regular-prices]]"]
created: 2026-12-26
tags: [ticket, prices]
---
# 02: Reject an invalid price list

Back to [[price-list - spec]]

**What to build:** a mistake in the price list never reaches `shopping`. The app checks the price list before writing. If anything is wrong, it reports every problem in one run and leaves the existing `prices.json` as it was.

- [x] Each of these is reported as a problem:
  - a product with no price anywhere
  - a repeated supermarket id
  - a repeated product id
  - a price for a supermarket that isn't listed
  - more than one price entry for the same product at the same supermarket
  - a price that is zero, negative or has more than two decimal places
- [x] A gap, where a supermarket doesn't sell a product, is not a problem.
- [x] All problems are reported together, each naming the product and supermarket it concerns, where there is one.
- [x] When there is any problem, an existing file stays unchanged, and no file is created if there was none.
- [x] The console app prints the problems and returns a failing exit code. A valid run returns success.
- [x] Tests go through the operation from ticket 01, using deliberately broken price lists: one for each rule, and one with several problems at once.
- [x] The real price list passes, and the committed `prices.json` doesn't change.
