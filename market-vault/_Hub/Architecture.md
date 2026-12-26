---
note-type: hub
project: system
created: 2026-12-26
tags: [hub, architecture]
---
# Architecture

Back to [[Market]]

```mermaid
flowchart LR
    A[prices] -- writes --> B[(prices.json)]
    B -- read by --> C[shopping]
```

## Integration

> [!decision] A committed JSON file
> `prices` writes `prices.json` at its repo root and commits it. `shopping` reads it from the sibling folder, `../prices/prices.json` by default, with a configurable path. There is no shared database and no API. See [[system-0001-prices-json-is-the-contract]].

## Projects

- [[prices]]: Collects product prices from different stores and makes them comparable.
- [[shopping]]: Helps decide what to buy and where, using the prices collected by the prices project.
