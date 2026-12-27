---
name: Changelog Management
description: Use when adding changelog entries or bumping the toolkit version through scripts/Changelog.ps1. Explains patch/minor/major bumps and synchronization with project version files.
---

# Changelog Management

`CHANGELOG.md` stores release sections newest first using Semantic Versioning
(`MAJOR.MINOR.PATCH`). Use `scripts/Changelog.ps1` instead of editing release headings or version
files by hand so all version locations stay in sync.

## Version levels

- **patch** - backward-compatible bug fixes, performance work, documentation, tests, and build
  tooling. `1.0.0` becomes `1.0.1`.
- **minor** - backward-compatible public APIs, controls, generators, or features. `1.0.0` becomes
  `1.1.0` (PATCH resets to 0).
- **major** - breaking public API or genuinely compatibility-sensitive changes. `1.0.0` becomes
  `2.0.0` (MINOR and PATCH reset to 0). Include migration notes in the entry. Runtime UI key
  layout or generated property-name changes are not compatibility-sensitive and do not require
  a major bump.

Each bump prepends a new `## MAJOR.MINOR.PATCH` section with your entry and updates:

- `<Version>` in `catiqueue.PaintDotNet.Toolkit/catiqueue.PaintDotNet.Toolkit.csproj`
- `<ToolkitFileVersion>` in `Directory.Build.props` to `MAJOR.(MINOR*100+PATCH)`

The four-part file/assembly/product version is
`MAJOR.(MINOR*100+PATCH).<days-since-2000>.<seconds/2>`. Patch numbers must stay in `0..99`.

## Tool: `scripts/Changelog.ps1`

Run from the repository root:

```powershell
.\scripts\Changelog.ps1 -Action list
.\scripts\Changelog.ps1 -Action current
.\scripts\Changelog.ps1 -Action read -Version 1.0.0
.\scripts\Changelog.ps1 -Action patch -Entry "Fixed edge-case validation in example options."
.\scripts\Changelog.ps1 -Action minor -Entry "Added a new public helper API."
.\scripts\Changelog.ps1 -Action major -Entry "Removed obsolete APIs.`n`nMigration: replace X with Y."
.\scripts\Changelog.ps1 -Action amend -Version 2.0.0 -Entry "Updated unreleased release notes."
.\scripts\Changelog.ps1 -Action amend -Entry "Added an entry to the newest release."
.\scripts\Changelog.ps1 -Action patch -EntryFile .\entry.md
```

Behavior notes:

- `list` prints `<version>` + tab + bullet count for each release, newest first.
- `current` prints the newest release version.
- `read -Version <x.y.z>` prints the release heading and entries.
- `patch`, `minor`, and `major` print the new version on success.
- `amend` updates the newest release section: `-Version` retitles it and updates the version
  files, while `-Entry`/`-EntryFile` appends entries. At least one of `-Version`, `-Entry`, or
  `-EntryFile` is required. Use it for unreleased sections that need relabeling or additional
  entries.
- `-Entry` accepts one or more lines; non-indented lines without a bullet marker are prefixed
  with `- `. Existing bullets and indented continuation lines are preserved.
- `-EntryFile <path>` inserts raw markdown entries without automatic bullet prefixing and
  overrides `-Entry`.
- `-File`, `-VersionFile`, and `-PropsFile` override the default paths (useful for tests).
- Entries must be ASCII text, UTF-8 without BOM, and LF line endings; run
  `scripts/Check-TextEncoding.ps1` after adding multi-line entry files.

## Agent workflow

1. Run `-Action current` (or `-Action list`) to see the current version.
2. Decide whether the change is a patch, minor, or major bump using the levels above.
3. Run the matching action with a concise entry describing the user-visible change.
4. For an unreleased newest release section that only needs a relabel or more entries, use
   `-Action amend` with `-Version` and/or `-Entry`/`-EntryFile`.
5. Do not delete or rewrite existing release headings unless the user explicitly asks.
6. Let the script update the project version files; do not edit them separately.
