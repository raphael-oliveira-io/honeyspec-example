---
note-type: spec
project: shopping
feature: market-totals
status: ready-for-agent
created: 2026-12-26
tags: [spec, shopping]
---
# market-totals - spec

Back to [[shopping]] · Brief: [[market-totals - brief]]

Terms follow the [[shopping/GLOSSARY|shopping glossary]] and, for prices, the [[prices/GLOSSARY|prices glossary]].

## Problem Statement

I have a shopping list and want to know which supermarket is cheapest for it. The prices are in the `prices` repo, but nothing adds them up for my list. A simple sum would also mislead me: a supermarket that doesn't sell one of my products looks cheap only because that product isn't in its total.

## Solution

A small .NET console app reads `prices.json` and my shopping list and writes one static HTML page. The page has a card per supermarket with my products, their line totals and the total. The cheapest supermarket comes first and is highlighted. Only a supermarket that sells everything on my list can be the cheapest. The others are still shown, clearly marked as incomplete.

## User Stories

1. As a shopper, I want a card for every supermarket, so that I can compare them on one page.
2. As a shopper, I want each card to show the total for my list, so that I know what I would pay there.
3. As a shopper, I want the cheapest supermarket highlighted and first, so that I see the answer at once.
4. As a shopper, I want only complete supermarkets to be highlighted, so that a missing product never makes a supermarket look cheap.
5. As a shopper, I want incomplete supermarkets shown too, so that I can still choose one and buy the rest elsewhere.
6. As a shopper, I want a missing product to keep its place in the card with "not sold here", so that I see exactly what I couldn't buy.
7. As a shopper, I want an incomplete total labelled with the number of missing products, so that I don't mistake it for the price of my whole list.
8. As a shopper, I want to be told when no supermarket sells everything on my list, so that I understand why nothing is highlighted.
9. As a shopper, I want all tied supermarkets highlighted, so that the page doesn't pick one for me arbitrarily.
10. As a shopper, I want to set a quantity for each product, so that the total matches what I actually buy.
11. As a shopper, I want to leave out the quantity when I need one unit, so that the list is quick to write.
12. As a shopper, I want each row to show the product name, quantity and line total, so that I can see how the total is made up.
13. As a shopper, I want to see the unit price when I buy more than one, so that I can check the line total.
14. As a shopper, I want every card to list products in the order of my shopping list, so that I can compare cards row by row.
15. As a shopper, I want a small mark on the lowest price for each product, so that I notice where each one is cheapest.
16. As a shopper, I want promotional prices to count in the total, so that it is what I would really pay.
17. As a shopper, I want the regular price crossed out beside a promotional price, so that I can see the saving.
18. As a shopper, I want to open the page with a double-click, so that I don't need a server or a connection.
19. As the maintainer, I want to edit my shopping list without touching code, so that changing it is effortless.
20. As the maintainer, I want the list to use permanent product ids, so that renaming a product doesn't break it.
21. As the maintainer, I want one command with no required arguments, so that refreshing the page is effortless.
22. As the maintainer, I want to pass other paths for the two input files, so that the repos don't have to sit side by side.
23. As the maintainer, I want an unknown product to stop the app, so that a typing mistake never gives a wrong total.
24. As the maintainer, I want an empty list, an invalid quantity or a repeated product to stop the app, so that the page always reflects a sensible list.
25. As the maintainer, I want a clear message when an input file is missing or unreadable, so that I know which file to fix.
26. As the maintainer, I want every problem in my list reported in one run, so that I can fix them all at once.
27. As the maintainer, I want the existing page left untouched when the app stops, so that I keep the last good one.
28. As the maintainer, I want a stopped run to return a failing exit code, so that scripts can detect it.
29. As the maintainer, I want everything except promotions built on regular prices, so that only one ticket waits for promotional prices.

## Implementation Decisions

**App**

- One solution, `Shopping.sln`, targeting .NET 11, with a console app and a test project.
- One operation takes the path of `prices.json`, the path of the shopping list and the output path. It either writes the page or returns every problem found without touching the output.
- The console entry point is a thin wrapper: it works out the paths, calls the operation, prints the outcome and sets the exit code.
- It is run from the repo root with `dotnet run --project` and the console project. Plain `dotnet run` doesn't work in a folder that holds only a solution.
- The default paths are `../prices/prices.json`, `shopping-list.json` and `market-totals.html`, relative to the current directory. `--prices <path>` and `--list <path>` optionally replace the first two. There is no settings file.

**Inputs**

- `prices.json` follows [[system-0001-prices-json-is-the-contract]] and the shape in [[price-list - spec#Implementation Decisions]]. Fields the app doesn't know are ignored, so `promotionalPrice` has no effect until its ticket is done.
- `shopping-list.json` is committed at the repo root. It is an array of entries, each with a `productId` and an optional whole-number `quantity`, which is 1 if left out:

  ```json
  [
    { "productId": "alba-semi-skimmed-milk-1l", "quantity": 2 },
    { "productId": "graneiro-white-rice-1kg" },
    { "productId": "torra-ground-coffee-250g" }
  ]
  ```

- This example is also the first committed list. It gives one gap and a clear winner at regular prices:

  | Supermarket | Total | Result |
  |---|---|---|
  | Greenbasket | €8.68 | cheapest |
  | Corner Fresh | €9.72 | complete |
  | Maxisave | €3.79 | incomplete: 1 product missing |

**Comparing**

- Money uses a decimal type, never floating point.
- A total covers only the products the supermarket sells. No price is ever made up for a missing product.
- The cheapest supermarket is the complete one with the lowest total. If several tie, all of them are the cheapest. If none is complete, there is no cheapest supermarket.
- The lowest price is worked out per product across all supermarkets, including incomplete ones. All tied prices are marked.
- With the promotional price ticket, the promotional price replaces the regular price in line totals, totals and the lowest price.

**Page**

- The page is `market-totals.html`, ignored by git. It is a single file with its CSS inside, no JavaScript and nothing loaded from elsewhere.
- It is in English, with prices written as €7.53 whatever the machine's regional settings.
- Card order: complete supermarkets from lowest to highest total, then incomplete ones by fewest missing products and then by lowest total. Ties keep the order of `prices.json`.
- Rows follow the shopping list order. Each shows the product name, quantity and line total, plus the unit price when the quantity is above 1. The total is at the bottom of the card.
- A missing product is greyed out, with "not sold here" instead of a price. The total is labelled, for example, "Incomplete: 1 product missing" or "Incomplete: 2 products missing".
- With no complete supermarket, nothing is highlighted and a line at the top says "No supermarket sells everything on your list".
- The highlight and the lowest-price mark are also stated in text, not only by colour.
- With the promotional price ticket, the regular unit price is crossed out beside the promotional unit price. On a promotional row this is shown for a quantity of 1 too.
- Names from the input files are escaped before they go into the HTML.

**Problems that stop the app**

- Either input file is missing or unreadable, which includes invalid JSON.
- The shopping list is empty.
- A quantity is below 1 or not a whole number.
- The same product is listed twice.
- A product is unknown.

Everything that can be checked is reported in the same run, naming the file or product concerned.

**Order of work**

Three tickets at most:

1. The page end to end: both files read, and the cards with rows, totals, missing products, card order and highlight, including ties and no complete supermarket. It is blocked by [[price-list-01-regular-prices]].
2. The problems that stop the app, and the lowest-price mark.
3. The promotional price. It is blocked by ticket 2, whose lowest-price mark it changes, and by [[price-list-03-promotional-price]].

## Testing Decisions

- A good test here checks only what someone outside can see: the written page and the problems reported. It knows nothing about internal types or how the comparison is organised.
- There is one seam, agreed with the maintainer: the operation that takes the two input paths and the output path. The console wrapper has no test of its own.
- Tests write small input files of their own, so a change to the real prices or the real list never breaks them.
- The page carries stable `data-` attributes for the supermarket, the product, the cheapest supermarket, incomplete supermarkets, missing products and the lowest price. Tests find elements through these, never through CSS classes or layout.
- Comparison cases: a clear winner, an incomplete supermarket with the lowest total, a tie for cheapest, no complete supermarket, quantities above 1, card order and row order.
- Page cases: "not sold here", the incomplete label for one and for several products, the unit price only when the quantity is above 1, the price format under another regional setting, and a name with HTML characters.
- Problem cases: one for each problem, one with several at once, and an existing page that stays unchanged. No page is created if there was none.
- With the promotional price ticket: the promotional price counts in the total, can change the cheapest supermarket and the lowest price, and shows the regular price crossed out.
- There is no prior art in code: neither repo has any yet. The single seam follows the one planned in [[price-list - spec#Testing Decisions]].

## Out of Scope

- A database or a server.
- Suggesting how to split the shopping across supermarkets.
- Matching products by name or by generic words such as "milk".
- Replacing a missing product with a similar one.
- Editing the shopping list from the page.
- More than one shopping list per run.
- Any currency other than the euro.
- Checking the rules that `prices` already enforces on `prices.json`.
- Quantity deals, loyalty-card prices and promotion dates, which `prices.json` doesn't have.

## Further Notes

- `prices.json` doesn't exist yet, so ticket 1 can't be finished against real data before [[price-list-01-regular-prices]] is done.
- `prices` needs no change for this feature.

## Tickets

**Status:** 01–03 done

- [x] [[market-totals-01-totals-page]] · `done`
- [x] [[market-totals-02-checks-and-lowest-price]] · `done`
- [x] [[market-totals-03-promotional-price]] · `done`
