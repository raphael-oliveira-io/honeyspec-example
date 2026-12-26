---
note-type: spec
project: prices
feature: price-list
status: ready-for-agent
created: 2026-12-26
tags: [spec, prices]
---
# price-list - spec

Back to [[prices]] · Brief: [[price-list - brief]]

Terms follow the [[prices/GLOSSARY|prices glossary]].

## Problem Statement

I want `shopping` to tell me where each product is cheapest and which supermarket is cheapest for my whole list. It has no prices to work with: nothing provides them in a form it can read and compare.

## Solution

A small .NET console app holds the price list in its code, checks it and writes it to `prices.json`. The file is committed in this repo, and `shopping` reads it from the sibling folder. It states facts only: which supermarkets exist, which products each one sells, and at what regular price. Promotional prices are added to the same file in a later ticket, beside the regular prices.

## User Stories

1. As the maintainer, I want to run one command with no arguments, so that updating `prices.json` is effortless.
2. As the maintainer, I want to type the price list in C#, so that the data lives in this repo without a database or an API.
3. As the maintainer, I want to leave out a price when a supermarket doesn't sell a product, so that I never invent one.
4. As the maintainer, I want the app to reject a product with no price anywhere, so that a useless entry never reaches `shopping`.
5. As the maintainer, I want the app to reject repeated ids and references to unknown supermarkets, so that typing mistakes don't break the contract.
6. As the maintainer, I want the app to reject prices that aren't valid euro amounts, so that a slip of the keyboard doesn't distort a comparison.
7. As the maintainer, I want every problem reported in one run, naming the product and supermarket, so that I can fix them all at once.
8. As the maintainer, I want the existing `prices.json` left untouched when validation fails, so that `shopping` keeps working on the last good file.
9. As the maintainer, I want a failed run to return a failing exit code, so that scripts can detect it.
10. As the maintainer, I want the same data to always give an identical file, so that a diff shows only real changes.
11. As the maintainer, I want to add a promotional price without touching the regular price, so that the regular price is never lost.
12. As the maintainer, I want the app to reject a promotional price that isn't lower than the regular price, so that every promotion is a real one.
13. As the maintainer, I want to end a promotion by removing its promotional price and running the app again, so that there are no dates to manage.
14. As the `shopping` developer, I want `prices.json` available right after cloning, so that I don't have to run this app first.
15. As the `shopping` developer, I want a list of all supermarkets, so that I can tell "doesn't sell this product" from "doesn't exist".
16. As the `shopping` developer, I want a missing price to be a missing entry, so that I never mistake a zero or a `null` for a price.
17. As the `shopping` developer, I want permanent ids, so that references I store survive a change of name.
18. As the `shopping` developer, I want the currency stated in the file, so that I don't have to assume it.
19. As the `shopping` developer, I want to build on regular prices before promotional prices exist, so that only my promotion work has to wait.
20. As the `shopping` developer, I want both prices when there is a promotion, so that I can show the saving.
21. As a shopper, I want each product to be the same item at every supermarket, so that comparing prices is fair.

## Implementation Decisions

**Contract** (see [[system-0001-prices-json-is-the-contract]])

- The shape agreed in the grilling, shown with a promotional price at one supermarket and a gap at the third:

  ```json
  {
    "currency": "EUR",
    "supermarkets": [
      { "id": "greenbasket", "name": "Greenbasket" },
      { "id": "corner-fresh", "name": "Corner Fresh" },
      { "id": "maxisave", "name": "Maxisave" }
    ],
    "products": [
      {
        "id": "torra-ground-coffee-250g",
        "name": "Torra ground coffee 250 g",
        "prices": [
          { "supermarketId": "greenbasket", "regularPrice": 4.49 },
          { "supermarketId": "corner-fresh", "regularPrice": 4.99, "promotionalPrice": 3.99 }
        ]
      }
    ]
  }
  ```

- `regularPrice` is always present in a price entry. `promotionalPrice` is left out when there is no promotion, and does not exist at all until its ticket is done.
- Prices are JSON numbers in euros and use a decimal type in code, never floating point.
- The file has no version number and no timestamp.
- Supermarkets, products and prices are written in the order they are typed. Encoding and line endings are fixed, so the output does not depend on the machine.

**App**

- One solution, `Prices.sln`, targeting .NET 11, with a console app and a test project.
- One operation takes a price list and an output path. It validates first, then either writes the file or returns every problem found without touching the file.
- The console entry point is a thin wrapper: it passes in the real price list and the path of `prices.json` in the current directory (the repo root), prints the outcome and sets the exit code.

**Validation**

- Every product has at least one price.
- Supermarket ids are unique, and so are product ids.
- Every price refers to a listed supermarket, and a product has at most one price entry per supermarket.
- Every price is greater than zero and has at most two decimal places.
- With the promotional price ticket: a promotional price is lower than the regular price.

**Order of work**

- Regular prices come first and are usable on their own.
- The promotional price is a separate, later ticket: the field, its validation rule and its data. The promotion ticket in `shopping` lists it in `blocked-by`.

**Data**

Supermarkets, brands and prices are invented. A dash is a gap.

| Id | Name | Greenbasket | Corner Fresh | Maxisave |
|---|---|---|---|---|
| `alba-semi-skimmed-milk-1l` | Alba semi-skimmed milk 1 L | 1.15 | 1.29 | 1.05 |
| `graneiro-white-rice-1kg` | Graneiro white rice 1 kg | 1.89 | 2.15 | 1.69 |
| `nonna-lia-spaghetti-500g` | Nonna Lia spaghetti 500 g | 1.19 | 1.35 | 0.99 |
| `olivar-olive-oil-750ml` | Olivar extra virgin olive oil 750 ml | 8.29 | 9.79 | 8.49 |
| `quinta-eggs-12` | Quinta free-range eggs, 12 | 3.29 | 2.95 | 3.09 |
| `torra-ground-coffee-250g` | Torra ground coffee 250 g | 4.49 | 4.99 | - |
| `alba-butter-250g` | Alba butter 250 g | 2.79 | 2.99 | 2.59 |
| `maren-tuna-olive-oil-120g` | Maren tuna in olive oil 120 g | 1.79 | - | 1.65 |
| `horta-chopped-tomatoes-400g` | Horta chopped tomatoes 400 g | 0.79 | 1.09 | 0.85 |
| `brisa-washing-up-liquid-500ml` | Brisa washing-up liquid 500 ml | 2.49 | 2.89 | - |

Promotional prices, added by the later ticket:

| Product | Supermarket | Regular price | Promotional price | Effect |
|---|---|---|---|---|
| `alba-semi-skimmed-milk-1l` | Greenbasket | 1.15 | 0.99 | becomes the cheapest |
| `olivar-olive-oil-750ml` | Maxisave | 8.49 | 7.49 | becomes the cheapest |
| `torra-ground-coffee-250g` | Corner Fresh | 4.99 | 3.99 | becomes the cheapest |
| `alba-butter-250g` | Corner Fresh | 2.99 | 2.79 | still not the cheapest |

## Testing Decisions

- A good test here checks only what someone outside can see: the content of the written file and the problems reported. It knows nothing about internal types or how validation is organised.
- There is one seam, agreed with the maintainer: the operation that takes a price list and an output path. The console wrapper has no test of its own.
- Tests read the written file as plain JSON, not through the app's own types, so that renaming a field in code fails a test instead of silently changing the contract.
- With the real price list: the file has the agreed fields, three supermarkets, ten products and the expected gaps, and the committed `prices.json` matches what the app writes.
- With deliberately broken price lists: each validation rule is reported, several problems are reported together, and an existing file stays unchanged.
- Writing the same price list twice gives identical files.
- With the promotional price ticket: the field appears only where there is a promotion, and the regular price is still there beside it.
- There is no prior art: neither repo has code or tests yet.

## Out of Scope

- A database or an API.
- Any comparison, such as marking the cheapest supermarket. That belongs to `shopping`.
- How `shopping` reads the file, handles gaps or reports a missing file. That belongs to its own spec.
- Quantity deals, loyalty-card prices and promotion dates.
- Generic products and unit prices (per kilogram or litre).
- More than one currency.
- Real supermarkets, real prices and collecting prices automatically.

## Further Notes

- The committed `prices.json` must be regenerated in the same change as the data. The test on the committed file catches it when that is forgotten.
- The reader's side of the contract belongs to [[shopping]], and is planned there.

## Tickets

**Status:** 01–03 done

- [x] [[price-list-01-regular-prices]] · `done`
- [x] [[price-list-02-validation]] · `done`
- [x] [[price-list-03-promotional-price]] · `done`
