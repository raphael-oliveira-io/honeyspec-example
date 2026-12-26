---
note-type: brief
project: shopping
feature: market-totals
status: needs-triage
created: 2026-12-26
tags: [brief, shopping]
---
# market-totals - brief

Back to [[shopping]]

> [!note] What this note is
> The input for `/grill-with-docs`. It gathers what we already know and the proposed ideas, but **it is not the spec**. The grilling confirms or drops each point and writes the glossary and ADRs, then `/to-spec` writes `market-totals - spec`.

## 1. Problem
I have a shopping list and want to know which supermarket is cheapest for it. The prices are in the `prices` repo, but nothing adds them up for my list.

## 2. What exists today / what stays the same
- `shopping` has no code yet.
- `prices` provides `prices.json`, read from `../prices/prices.json` by default, with a configurable path. See [[system-0001-prices-json-is-the-contract]].
- `prices.json` states facts only. All comparing happens here.
- A product that a supermarket doesn't sell has no price entry there. Handling that gap is up to `shopping`. See [[price-list - spec]].
- `prices.json` does not exist yet: it comes with [[price-list-01-regular-prices]]. Promotional prices come later, with [[price-list-03-promotional-price]].

## 3. Proposed changes
- A .NET console app, `Shopping.sln`, that reads `prices.json` and my shopping list.
- It writes one static HTML page with a card per supermarket.
- Each card shows my items and their total.
- The cheapest supermarket is highlighted.

## 4. Out of scope
- A database.
- A server.

## 5. Open questions for the grilling
1. What does the page show?
2. What happens when a product is missing at one supermarket?

> [!decision] Answers from the grilling
> Where these differ from sections 1 to 3, these win. Terms follow the [[shopping/GLOSSARY|shopping glossary]].
>
> **Comparing**
> - Only a complete supermarket can be the cheapest. An incomplete one still shows its total, marked as incomplete.
> - No price is ever made up for a missing product.
> - In a tie, every tied supermarket is highlighted and every tied lowest price is marked.
> - If no supermarket is complete, nothing is highlighted and a line at the top says "No supermarket sells everything on your list". The cards still appear.
>
> **Shopping list**
> - `shopping-list.json` at the repo root, committed, with a configurable path.
> - Each entry has a product id from `prices.json` and a whole-number quantity, which is 1 if left out.
> - Unknown products stop the app: it reports all of them at once and leaves the existing page untouched.
> - These also stop the app, with a clear message, a failing exit code and the existing page untouched: either input file missing or unreadable, an empty list, a quantity below 1 or not a whole number, the same product listed twice.
>
> **Page**
> - Each row shows the product name, quantity and line total, plus the unit price when the quantity is above 1. The total is at the bottom of the card.
> - Every card lists the products in shopping list order.
> - A small mark shows the lowest price for each product. The page doesn't suggest splitting the shopping.
> - A missing product keeps its place in the card, greyed out, with "not sold here" instead of a price. The total is then labelled, for example, "Incomplete: 1 product missing".
> - Complete supermarkets come first, from lowest to highest total. Incomplete ones follow, fewest missing products first, then lowest total. Tied cards keep the order of `prices.json`.
> - The page is `market-totals.html` at the repo root, ignored by git. It is a single file with its CSS inside and no JavaScript, in English, with prices written as €7.53.
>
> **App**
> - It targets .NET 11 and runs from the repo root with one `dotnet run` command and no app arguments. The exact command is in [[market-totals - spec]].
> - `--prices <path>` and `--list <path>` optionally replace the default paths. There is no settings file.
>
> **Promotions**
> - The promotional price counts in the total, with the regular price crossed out beside it.
>
> **Order of work**
> - Three tickets at most. The promotional price is the last one, blocked by [[price-list-03-promotional-price]]. The rest uses regular prices only.
> - Ticket 1, the page end to end: read both files and write the cards with rows, totals, missing products, card order and the highlight, including ties and no complete supermarket. Blocked by [[price-list-01-regular-prices]].
> - Ticket 2, the checks and the lowest-price mark: everything that stops the app, plus the mark on each product's lowest price.
> - Ticket 3, the promotional price.

## 6. Loose ideas
- None yet.

## 7. Next steps (SDD)
- [x] Fill in sections 1 to 6
- [x] `/grill-with-docs` on this brief
- [x] `/to-spec` → [[market-totals - spec]]
- [x] `/to-tickets` → listed in [[market-totals - spec#Tickets]]
- [ ] `/implement`, ticket by ticket
