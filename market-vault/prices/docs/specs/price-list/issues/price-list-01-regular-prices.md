---
note-type: ticket
project: prices
feature: price-list
status: done
blocked-by: []
created: 2026-12-26
tags: [ticket, prices]
---
# 01: Write the regular prices to prices.json

Back to [[price-list - spec]]

**What to build:** running one command from the repo root, with no arguments, writes `prices.json` with the whole price list: three supermarkets, ten products and their regular prices. The file is committed, so `shopping` can read it right after a clone. The contract shape and the data are in [[price-list - spec#Implementation Decisions]].

- [x] `Prices.sln` targets .NET 11 and holds a console app and a test project.
- [x] The price list is typed in C# with exactly the regular prices in the spec's data table.
- [x] One operation takes a price list and an output path and writes the file. The console entry point only wraps it, and all tests go through it.
- [x] The file has the fields agreed in the spec, with `currency` set to `"EUR"`. There is no `promotionalPrice`, version number or timestamp.
- [x] Prices are JSON numbers, held in a decimal type in code.
- [x] A product that a supermarket doesn't sell has no entry for it: no `null` and no zero. The three gaps in the spec are there.
- [x] Supermarkets, products and prices keep the order they are typed in.
- [x] Writing the same price list twice gives identical files. Encoding and line endings don't depend on the machine or on git settings.
- [x] `prices.json` is committed at the repo root, and a test fails if it differs from what the app writes.
- [x] Tests read the file as plain JSON, not through the app's own types.
- [x] Build output is ignored by git.
