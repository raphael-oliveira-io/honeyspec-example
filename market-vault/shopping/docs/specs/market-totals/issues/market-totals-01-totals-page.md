---
note-type: ticket
project: shopping
feature: market-totals
status: done
blocked-by: ["[[price-list-01-regular-prices]]"]
created: 2026-12-26
tags: [ticket, shopping]
---
# 01: Show the total per supermarket on one page

Back to [[market-totals - spec]]

**What to build:** running one command from the repo root turns `prices.json` and my shopping list into a page with a card per supermarket. The cheapest supermarket comes first and is highlighted, and a supermarket with a missing product is clearly incomplete. The rules are in [[market-totals - spec#Implementation Decisions]].

- [x] `Shopping.sln` targets .NET 11 and holds a console app and a test project. Build output and `market-totals.html` are ignored by git.
- [x] One operation takes the two input paths and the output path, and writes the page. The console entry point only wraps it, and all tests go through the operation with small input files of their own.
- [x] With no app arguments, the default paths in the spec are used. `--prices <path>` and `--list <path>` replace the input paths.
- [x] `shopping-list.json` is committed with the example list in the spec. A quantity that is left out counts as 1.
- [x] Fields in `prices.json` that the app doesn't know are ignored. Only the regular price is used.
- [x] Every supermarket has a card. Rows follow the shopping list order and show the product name, quantity and line total, plus the unit price when the quantity is above 1. The total is at the bottom.
- [x] A missing product keeps its row, greyed out, with "not sold here" and no price. The total is labelled with the number of missing products, with the right singular or plural.
- [x] Only a complete supermarket is highlighted, even when an incomplete one has a lower total. All supermarkets tied for cheapest are highlighted.
- [x] With no complete supermarket, nothing is highlighted, "No supermarket sells everything on your list" is at the top and the cards still appear.
- [x] Cards follow the order in the spec: complete ones by total, then incomplete ones by missing products and total, with ties in `prices.json` order.
- [x] Money is held in a decimal type and written as €7.53 whatever the machine's regional settings.
- [x] The page is one file with its CSS inside, no JavaScript and nothing loaded from elsewhere. Names are escaped, and the highlight is also stated in text.
- [x] The page has the `data-` attributes the spec asks for, except the one for the lowest price, and tests find elements only through them.
- [x] With the real `prices.json` and the committed list, the page shows Greenbasket €8.68 as cheapest, Corner Fresh €9.72, and Maxisave €3.79 with 1 product missing.
