---
note-type: ticket
project: prices
feature: price-list
status: done
blocked-by: ["[[price-list-02-validation]]"]
created: 2026-12-26
tags: [ticket, prices]
---
# 03: Add the promotional price

Back to [[price-list - spec]]

**What to build:** `prices.json` shows which prices are on promotion. A price entry on promotion has a `promotionalPrice` beside its `regularPrice`, which is never overwritten, so `shopping` can use the lower price and show the saving.

> [!note] shopping waits for this
> The promotion ticket in [[shopping]] depends on this field and lists this ticket in its `blocked-by`, once it exists.

- [x] A price in the price list can have a promotional price. Its regular price stays required.
- [x] The four promotional prices in the spec's data table are in the price list, and their regular prices are unchanged.
- [x] `promotionalPrice` appears only in entries on promotion. Elsewhere the field is left out, not `null`.
- [x] Apart from the added field, `prices.json` is the same as before.
- [x] A promotional price equal to or higher than the regular price is reported as a problem.
- [x] A promotional price that is zero, negative or has more than two decimal places is reported as a problem.
- [x] These problems behave like those in ticket 02: they are reported with all the others, and the existing file stays unchanged.
- [x] Tests go through the same operation, and the regenerated `prices.json` is committed.
