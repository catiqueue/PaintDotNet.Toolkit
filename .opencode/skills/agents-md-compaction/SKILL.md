---
name: AGENTS.md Maintenance
description: Use when creating, compacting, or updating AGENTS.md so it remains a concise onboarding guide for new agents without losing project goals, standards, architectural decisions, workflows, or tooling.
---

# AGENTS.md Maintenance

## Purpose

`AGENTS.md` is the compact onboarding contract for new agents working in this repository. It
must be small enough not to pollute context while still teaching an agent:

- what the project is and its main goals;
- coding standards and architectural invariants;
- build, test, package, CI, and debugging workflows;
- the main tooling, scripts, package layout, and repository conventions;
- where to find deeper details without repeating them in `AGENTS.md`.

Keep it high-signal and concise. Do not turn it into a full design document; move long
rationale, examples, and historical details into `README.md`, `CONTRIBUTING.md`,
`CHANGELOG.md`, source comments, or skills, and link to them from `AGENTS.md`.

## Compaction/creation workflow

1. Inspect the live repository first:
   - current `AGENTS.md`;
   - `README.md`, `CONTRIBUTING.md`, `CHANGELOG.md`, `TODO.md`;
   - `.opencode/skills/`, `scripts/`, `build.ps1`/`build.bat`, project files, and CI config;
   - `git status --short --branch` and recent history.
2. Extract the must-keep facts:
   - project purpose and scope;
   - exact validation/build/debug commands and runtime requirements;
   - git/merge/commit, roadmap/TODO, and skill/untracked-file conventions;
   - UI/model/binding/rendering architecture invariants;
   - validation/exception/comment/encoding standards;
   - generator, package, and example responsibilities.
3. Remove or condense:
   - repeated explanations and long rationale already covered elsewhere;
   - exhaustive lists that belong in code comments or detailed docs;
   - stale statements (check paths, commands, tooling, and `.gitignore`/tracked status);
   - implementation minutiae that do not change how an agent should work.
4. Rewrite as short, imperative bullets with clear headings. Preserve exact commands, paths,
   type/API names, and non-obvious constraints. Keep caveats and TODO/design-review notes when
   they affect how an agent should behave.
5. Verify:
   - every referenced command/path exists;
   - no critical invariant or workflow from the previous file was lost;
   - the file is easy to scan and materially shorter than a full design spec;
   - encoding/line endings match the existing file.

## Suggested structure

1. **Title + onboarding pointer** — one short paragraph and links to deeper docs.
2. **Workflow, build, and debugging** — validation, Paint.NET runtime discovery, F5/debug,
   package/tooling, git/roadmap/TODO conventions.
3. **Architecture invariants** — nodes/builders/keys, separation of concerns, organization,
   comments/encoding, validation.
4. **UI/model/bindings/rendering** — only rules that affect implementation decisions.
5. **Generators, math, examples** — responsibilities and important constraints.

## Rules

- Prefer removing duplication over deleting meaning: move detail to the canonical doc and link.
- Keep standards and architectural decisions explicit; do not bury them in vague summaries.
- Do not invent new project rules while compacting; reflect the current codebase and docs.
- If behavior is under design review, state that clearly (for example, a TODO item) rather than
  presenting an outdated assumption as settled.
- Keep exact commands and identifiers; paraphrase explanations, not APIs.
