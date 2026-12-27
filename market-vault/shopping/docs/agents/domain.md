# Domain Docs

How the engineering skills should consume this repo's domain documentation when exploring the codebase.

## Before exploring, read these

- **`GLOSSARY.md`** at the repo root.
- **`docs/adr/`**: read ADRs that touch the area you're about to work in.

If any of these files don't exist, **proceed silently**. Don't flag their absence; don't suggest creating them upfront. The `/domain-modeling` skill (reached via `/grill-with-docs` and `/improve-codebase-architecture`) creates them lazily when terms or decisions actually get resolved.

## File structure

This is a single-context repo:

```
/
├── GLOSSARY.md
├── docs/adr/
│   ├── 0001-<decision-slug>.md
│   └── 0002-<decision-slug>.md
└── src/
```

## Use the glossary's vocabulary

When your output names a domain concept (in an issue title, a refactor proposal, a hypothesis, a test name), use the term as defined in `GLOSSARY.md`. Don't drift to synonyms the glossary explicitly avoids.

If the concept you need isn't in the glossary yet, that's a signal: either you're inventing language the project doesn't use (reconsider) or there's a real gap (note it for `/domain-modeling`).

## Flag ADR conflicts

If your output contradicts an existing ADR, surface it explicitly rather than silently overriding:

> _Contradicts ADR-0007 (event-sourced orders), but worth reopening because…_

<!-- honeyspec:begin -->
## System context (Market)

This repo is one project of the Market system. Before exploring, also read:

- `../_Hub/System Glossary.md`: terms shared by all projects. Terms in `GLOSSARY.md` must not contradict it.
- The contract notes in `../_Hub/` (for example a shared database or API).
- `../_Hub/adr/`: decisions that cross projects.

A decision that affects more than one project becomes an ADR in `../_Hub/adr/`. A local decision becomes an ADR in this repo's `docs/adr/`.

## Obsidian format (overrides the file names in the glossary and ADR formats)

This repo lives in an Obsidian vault. Follow `../_Hub/Note-Conventions.md`. The skills' sections and content stay the same; only the file name and frontmatter change:

- **ADRs:** name them `shopping-NNNN-<slug>.md` in `docs/adr/` (`system-NNNN-<slug>.md` in `../_Hub/adr/`). To number, find the highest NNNN with the same prefix. Frontmatter:
  ```yaml
  ---
  note-type: adr
  project: shopping
  status: proposed | accepted | deprecated | superseded
  tags: [adr, shopping]
  created: YYYY-MM-DD
  ---
  ```
  Right below the title: `Back to [[shopping]]`. Every new ADR goes into the "Decisions" list of `docs/shopping.md`.
  When a new ADR replaces an old one, do not delete the old one (the ADR format says to): set its `status: superseded` and add `superseded-by: "[[<new ADR>]]"`, so the links to it keep working.
- **`GLOSSARY.md`:** keeps its name and structure, with frontmatter `note-type: glossary`, `project: shopping`, `tags: [glossary, shopping]`, `created: YYYY-MM-DD`. Right below the title: `Back to [[shopping]] · [[System Glossary]]`.
<!-- honeyspec:end -->
