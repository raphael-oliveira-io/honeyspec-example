---
note-type: hub
project: system
created: 2026-12-26
tags: [hub, moc]
---
# Market

Market collects prices from different stores and helps decide what to buy and where.

> [!note] Entry point
> This is the vault's entry note. Each project keeps its notes inside its own repo and links back here.

## Projects

| Project | Role | State | Note |
|---|---|---|---|
| [[prices]] | Collects product prices from different stores and makes them comparable. | set up | `prices/` |
| [[shopping]] | Helps decide what to buy and where, using the prices collected by the prices project. | set up | `shopping/` |

## System notes

- [[Architecture]]: how the projects connect and how data flows
- [[System Glossary]]: shared terms and where each project's glossary lives
- [[Local Setup]]: how to run everything locally
- [[Note-Conventions]]: how every note, human or agent, is written
- Decisions that cross projects live in `_Hub/adr/`:
  - [[system-0001-prices-json-is-the-contract]]

## Workflow (SDD)

Every project follows the same cycle with Matt Pocock's skills:

1. `/grill-with-docs` on a brief: an interview that writes the project glossary and ADRs.
2. `/to-spec` writes `docs/specs/<feature>/<feature> - spec.md`.
3. `/to-tickets` writes `docs/specs/<feature>/issues/<feature>-NN-<slug>.md`, with the dependencies between tickets.
4. `/implement` implements the tickets.
