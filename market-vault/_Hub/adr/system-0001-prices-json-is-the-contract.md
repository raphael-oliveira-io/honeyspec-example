---
note-type: adr
project: system
status: accepted
created: 2026-12-26
tags: [adr, system]
---
# prices.json is the contract between prices and shopping

Back to [[Market]]

`shopping` needs the prices that `prices` holds. The data is small and typed by hand, so `prices` writes it to `prices.json`, committed at its repo root, and `shopping` reads that file from the sibling folder through a configurable path. This works right after a clone, with nothing to run or host, and `prices` never needs to know who reads the file.

## Considered Options

- **An API or a shared database:** something to run and host for about ten products.
- **`prices` writes a copy into `shopping`:** `prices` would have to know its readers.
- **An agreed folder outside both repos:** the file would belong to no repo, and its changes would not show in a diff.

## Consequences

- The two repos must sit side by side, or the path must be configured in `shopping`.
- The generated file is committed on purpose. It has no timestamp, so running the app again on the same data gives an identical file.
- The file has no version number. Fields may be added, but renaming or removing one means changing `shopping` at the same time. `shopping` ignores fields it does not know.
- Ids are permanent: a name may change, but an id is never changed or reused.
