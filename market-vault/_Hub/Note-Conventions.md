---
note-type: hub
project: system
sdd: mattpocock
created: 2026-12-26
tags: [hub, conventions]
---
# Note-Conventions

Back to [[Market]]

How **every markdown note** in Market is written, by a person or by an agent or skill: specs, tickets, briefs, ADRs, glossaries, project notes and Hub notes. It does not apply to `README.md`, `CLAUDE.md`, `AGENTS.md`, the files in `docs/agents/` or anything inside `.claude/` or `.agents/`.

These rules only change **how a file is written**, so Obsidian can link and show it. They never change what a skill does.

The vault is the folder that holds `_Hub/`. Obsidian resolves wikilinks by **file name** across the whole vault.

> [!note] Automatic validation
> The `honeyspec` plugin's hook checks every note written or edited inside a vault that has `.obsidian/` and `_Hub/Note-Conventions.md`, and tells the agent what to fix. It only warns; add `hook-mode: block` to this note's frontmatter to make problems blocking.

## 1. Required frontmatter
Every note starts with YAML:
```yaml
---
note-type: hub | project | brief | spec | ticket | map | adr | glossary | note
project: system | <project slug>
tags: [<note-type>, <project>, ...]
created: YYYY-MM-DD
---
```
The SDD may require more fields per note type (section 6).

## 2. Links
- To another note in the vault: **always a wikilink**, `[[Note Name]]`, `[[Note Name|text]]` or `[[Note Name#Section]]`. Never a relative markdown link (`[x](../y.md)`) between notes.
- To code or config files: write the path in `code`, without a link.
- To external URLs: a normal markdown link.
- Right below the title, a navigation line to the parent note: `Back to [[Parent Note]]`. Project notes go back to [[Market]].

## 3. Unique names in the vault
A file name must be unique across the whole vault, because wikilinks resolve by name. The project note is named after the repo, as `<Repo>.md`. Section 6 gives the patterns for the files the SDD writes, and the only allowed exceptions.

## 4. Every note is linked from its parent
Every new note is linked from its parent note. A note that nothing links to is an error.

## 5. Formatting
- Callouts instead of plain quotes to highlight something: `> [!note]`, `> [!warning]`, `> [!question]` (open questions), `> [!decision]` (decisions made).
- Diagrams in ` ```mermaid ` blocks.
- `- [ ]` checklists for acceptance criteria and next steps.
- Tags only in the frontmatter.
- Domain terms follow [[System Glossary]] and the project glossary.
- Never write secrets (keys, passwords, connection strings with passwords).

<!-- honeyspec:profile:begin -->
## 6. SDD rules (Matt Pocock)
Files written by Matt Pocock's skills (`mattpocock/skills`). The skills' configuration in each repo's `docs/agents/` says where each file goes.

Extra frontmatter fields:
- spec, brief, map, ticket: `feature: <slug>` and `status:` (the triage strings in the repo's `docs/agents/triage-labels.md`, or the state the skill writes)
- ticket: `blocked-by: ["[[<ticket name>]]"]`, or `[]` when nothing blocks it
- adr: `status: proposed | accepted | deprecated | superseded`, and `superseded-by: "[[...]]"` when it applies

File names:
- **Spec, brief, map**: `docs/specs/<feature>/<feature> - spec.md`, `<feature> - brief.md`, `<feature> - map.md`
- **Ticket**: `docs/specs/<feature>/issues/<feature>-NN-<slug>.md`
- **ADR**: `<project>-NNNN-<slug>.md` in the repo's `docs/adr/`. System ADRs are `system-NNNN-<slug>.md` in `_Hub/adr/`. Numbering is sequential per prefix.
- **Exception:** the project glossary keeps the name the skills require, `GLOSSARY.md` (and `GLOSSARY-MAP.md` in multi-context repos). Link it by path: `[[<Repo>/GLOSSARY|<Repo> glossary]]`.

Features that cross projects: each repo has its own spec and issues, with its own feature slug (for example `store-currency-pair` in one repo and `show-currency-pair` in the other), because spec names must be unique in the vault. An issue that waits on another repo's issue lists it by wikilink in `blocked-by`.

Parents for the `Back to` line: specs and briefs go back to the project note, tickets to the spec, ADRs to the project note (system ADRs to [[Market]]).

Ticket progress: every spec has a `## Tickets` section with a status line and one checklist item per ticket, in order:

```markdown
## Tickets

**Status:** 01–02 done → **next: 03**

- [x] [[<feature>-01-<slug>]] · `done`
- [ ] [[<feature>-02-<slug>]] · `ready-for-agent` · blocked by 01
```

Whenever a ticket's `status:` changes, update this checklist and the status line in the same change.
<!-- honeyspec:profile:end -->
