---
note-type: brief
project: prices
feature: price-list
status: needs-triage
created: 2026-12-26
tags: [brief, prices]
---
# price-list - brief

Back to [[prices]]

> [!note] What this note is
> The input for `/grill-with-docs`. It gathers what we already know and the proposed ideas, but **it is not the spec**. The grilling confirms or drops each point and writes the glossary and ADRs, then `/to-spec` writes `price-list - spec`.

## 1. Problem
The `shopping` repo needs product prices from several supermarkets, in a form it can compare. Nothing provides them yet.

## 2. What exists today / what stays the same
- Neither `prices` nor `shopping` has any code yet.
- The data lives in this repo. There is no database and no API.

## 3. Proposed changes
- A .NET console app, `Prices.sln`, that writes `prices.json`.
- About ten products, each with its price at three supermarkets.
- Some of the prices are on promotion.
- `shopping` reads `prices.json`, so the file is the contract between the two repos.

## 4. Out of scope
- A database.
- An API.

## 5. Open questions for the grilling
1. What goes in `prices.json`?
2. How does `shopping` find the file?

> [!decision] Answers from the grilling
> Where these differ from sections 1 to 3, these win. Terms follow the [[prices/GLOSSARY|prices glossary]].
>
> **Contents**
> - The file states facts only. `shopping` does all the comparing: the cheapest supermarket per product and for a whole list.
> - A product is one exact item. It can be missing at a supermarket: that entry is left out (no `null`, no zero), and `shopping` handles the gap.
> - Top level: `currency` (`"EUR"`), `supermarkets` (`id`, `name`) and `products` (`id`, `name`, `prices`). Each entry in `prices` has `supermarketId` and `regularPrice`, a plain decimal.
> - Ids are readable and permanent.
> - The only kind of promotion is a lower price for one unit: no quantity deals, no loyalty-card prices, no dates.
> - `promotionalPrice` sits beside `regularPrice`, which is always kept. It is left out when there is no promotion.
> - The data is invented: three supermarkets, ten products and at least two gaps. About four promotional prices come with the later ticket.
>
> **App**
> - The data is typed in C#. The app validates it and writes the file.
> - It fails if a product has no price anywhere, or if a promotional price is not lower than the regular price. It then reports the problem and leaves the existing `prices.json` untouched.
> - It targets .NET 11 and runs from the repo root with no arguments.
>
> **Finding the file**
> - See [[system-0001-prices-json-is-the-contract]].
>
> **Order of work**
> - Regular prices first. The promotional price is its own later ticket.
> - `shopping` can start on `regularPrice` alone. Only its promotion ticket waits, with ours in its `blocked-by`.

## 6. Loose ideas
- None yet.

## 7. Next steps (SDD)
- [x] Fill in sections 1 to 6
- [x] `/grill-with-docs` on this brief
- [x] `/to-spec` → [[price-list - spec]]
- [x] `/to-tickets` → listed in [[price-list - spec#Tickets]]
- [ ] `/implement`, ticket by ticket
