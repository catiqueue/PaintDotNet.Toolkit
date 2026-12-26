---
name: Todo Management
description: Use when reading, adding, inserting, deleting, or extracting TODO.md items through scripts/Todo.ps1. Explains the marker format, descriptive text IDs, and the script operations for agents.
---

# Todo Management

`TODO.md` is an agent-maintained task list, not end-user documentation. Items are stored
between machine-readable markers and referenced by **descriptive, non-numbered text IDs**:

```markdown
<!-- todo:item id="frictionless-key-apis" -->
## Keep key/bind-name APIs frictionless for plugin authors

Body text...
<!-- /todo:item -->
```

## ID conventions

- Use short semantic kebab-case IDs such as `options-model-simplification`,
  `frictionless-key-apis`, or `keys-not-compatibility`.
- Do not use numeric IDs like `TODO-001`.
- IDs start with a letter and may contain letters, digits, hyphens, or underscores.
- IDs must be unique. Add/insert can derive a lowercase slug from `-Title` when `-Id` is
  omitted, or you can pass an explicit `-Id`.
- Keep an item's ID stable when referring to it. If you need to change the wording of an item,
  preserve its marker and ID (or delete and re-add with the same ID only when appropriate).

## Tool: `scripts/Todo.ps1`

Run from the repository root:

```powershell
.\scripts\Todo.ps1 -Action list
.\scripts\Todo.ps1 -Action read -Id frictionless-key-apis
.\scripts\Todo.ps1 -Action first
.\scripts\Todo.ps1 -Action last
.\scripts\Todo.ps1 -Action add -Id my-new-task -Title "My new task" -Body "Details"
.\scripts\Todo.ps1 -Action add -Title "My new task" -Body "Details"
.\scripts\Todo.ps1 -Action insert -Id inserted-task -Index 1 -Title "Inserted" -Body "Details"
.\scripts\Todo.ps1 -Action insert -Before frictionless-key-apis -Title "Before" -Body "Details"
.\scripts\Todo.ps1 -Action insert -After keys-not-compatibility -Title "After" -Body "Details"
.\scripts\Todo.ps1 -Action delete -Id my-new-task
```

Behavior notes:

- `list` prints `<id>` + tab + title for every item.
- `read`, `first`, and `last` print the item text (heading + body) without markers.
- `add` appends an item and prints its new ID.
- `insert` places an item at zero-based `-Index`, before `-Before <id>`, or after
  `-After <id>`, and prints its new ID. Use only one placement option.
- `delete` removes the item and prints a confirmation.
- `-BodyFile <path>` reads a multi-line body from a file instead of `-Body`.
- `-File <path>` operates on another TODO file (useful for tests); the default is `TODO.md` at
  the repository root.
- The script rejects invalid IDs and duplicate IDs. Prefer using the script rather than editing
  `TODO.md` by hand so markers, blank lines, and IDs stay consistent.

## Agent workflow

1. Run `-Action list` to see current IDs and titles.
2. Run `-Action read -Id <id>` to inspect the full item text before acting on it.
3. Use `add`/`insert` to capture new work with a clear semantic ID and title.
4. Use `delete` only when an item is completed or explicitly removed.
5. Use `first`/`last` when you need the boundary items without knowing their IDs.
