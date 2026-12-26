# Issue tracker: Local Markdown

Issues and specs for this repo live as markdown files in `.scratch/`.

## Conventions

- One feature per directory: `.scratch/<feature-slug>/`
- The spec is `.scratch/<feature-slug>/spec.md`
- Implementation issues are one file per ticket at `.scratch/<feature-slug>/issues/<NN>-<slug>.md`, numbered from `01`, never a single combined tickets file
- Triage state is recorded as a `Status:` line near the top of each issue file (see `triage-labels.md` for the role strings)
- Comments and conversation history append to the bottom of the file under a `## Comments` heading

## When a skill says "publish to the issue tracker"

Create a new file under `.scratch/<feature-slug>/` (creating the directory if needed).

## When a skill says "fetch the relevant ticket"

Read the file at the referenced path. The user will normally pass the path or the issue number directly.

## Wayfinding operations

Used by `/wayfinder`. The **map** is a file with one **child** file per ticket.

- **Map**: `.scratch/<effort>/map.md` (the Notes / Decisions-so-far / Fog body).
- **Child ticket**: `.scratch/<effort>/issues/NN-<slug>.md`, numbered from `01`, with the question in the body. A `Type:` line records the ticket type (`research`/`prototype`/`grilling`/`task`); a `Status:` line records `claimed`/`resolved`.
- **Blocking**: a `Blocked by: NN, NN` line near the top. A ticket is unblocked when every file it lists is `resolved`.
- **Frontier**: scan `.scratch/<effort>/issues/` for files that are open, unblocked, and unclaimed; first by number wins.
- **Claim**: set `Status: claimed` and save before any work.
- **Resolve**: append the answer under an `## Answer` heading, set `Status: resolved`, then append a context pointer (gist + link) to the map's Decisions-so-far in `map.md`.

<!-- sdd-vault:begin -->
## Obsidian format (overrides the paths and file names above)

This repo lives in an Obsidian vault (the folder that holds `../_Hub`). Everything above still holds, with these changes so Obsidian can see and link the files. They change where files go and how they are named, never what a skill does.

- **Folder:** use `docs/specs/<feature-slug>/` instead of `.scratch/<feature-slug>/`. Obsidian hides folders that start with a dot.
- **File names must be unique in the vault**, because Obsidian links by file name:
  - spec: `docs/specs/<feature-slug>/<feature-slug> - spec.md`
  - map: `docs/specs/<feature-slug>/<feature-slug> - map.md`
  - optional brief: `docs/specs/<feature-slug>/<feature-slug> - brief.md`
  - issues: `docs/specs/<feature-slug>/issues/<feature-slug>-<NN>-<slug>.md`
- **Frontmatter:** every file starts with YAML. The `Status:` and `Blocked by:` lines move into it; any other line a skill writes (such as wayfinder's `Type:`) stays where the skill puts it.
  ```yaml
  ---
  note-type: spec | ticket | brief | map
  project: shopping
  tags: [<note-type>, shopping]
  created: YYYY-MM-DD
  feature: <feature-slug>
  status: <the Status value the skill would write>
  blocked-by: ["[[<feature-slug>-01-<slug>]]"]   # issues only; [] when nothing blocks
  ---
  ```
- **Features that cross projects:** this repo keeps its own spec and issues, under a feature slug of its own (never the same slug as another repo's spec). An issue that waits on an issue in another repo lists it by wikilink in `blocked-by`, such as `["[[store-currency-pair-01-<slug>]]"]`. When the work here turns out to be needed **before** an issue in another repo, add this repo's issue to that issue's `blocked-by` and to its line in that repo's spec checklist, in the same change: the other repo's sessions cannot know it otherwise.
- **Links** between spec, issues, map and Hub notes are wikilinks `[[...]]`. Right below the title: `Back to [[shopping]]` in specs, maps and briefs, `Back to [[<feature-slug> - spec]]` in issues.
- **Progress:** the spec has a `## Tickets` section. When publishing issues, write this section in the spec **first**, listing every issue about to be created, then write the issue files: a `**Status:** NN done → **next: NN**` line and one checklist item per issue, in order, such as `` - [x] [[<feature-slug>-01-<slug>]] · `done` `` or `` - [ ] [[<feature-slug>-02-<slug>]] · `ready-for-agent` · blocked by 01 ``. **Whenever an issue's `status:` changes, update that checklist and the status line in the same change, editing the spec first and the issue after.**
<!-- sdd-vault:end -->
