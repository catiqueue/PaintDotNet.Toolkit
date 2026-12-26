---
name: Text Encoding Safety
description: Use when creating or editing repository text files. Explains the ASCII/UTF-8-no-BOM/LF standard, byte-safe editing workflow, and encoding verification script.
---

# Text Encoding Safety

This repository standardizes all tracked text files to avoid BOM, line-ending, and
mojibake churn:

- **ASCII only** in tracked text files. Use `-` instead of em/en dashes and write `Section 8.2`
  instead of using the section-sign character.
- **UTF-8 without BOM** (which is plain ASCII for compliant files).
- **LF line endings** for every text file except Windows batch files (`*.bat`), which use
  **CRLF**.

`.gitattributes` and `.editorconfig` encode these defaults, and `scripts/Check-TextEncoding.ps1`
validates every tracked file. `build.ps1` runs the check automatically.

## Safe editing rules

1. Prefer targeted edits over rewriting whole files.
2. Do not use PowerShell text pipelines (`Get-Content`/`Set-Content`/`Out-File`/`Out-String`)
   to rewrite files; they can change BOM and line endings.
3. If you must write a file with PowerShell, use byte-level I/O and explicitly write UTF-8
   without BOM plus the correct EOL (`LF`, or `CRLF` for `.bat`):
   - read bytes, strip any UTF-8 BOM, decode strict UTF-8
   - normalize line endings to the target style
   - encode with `[Text.UTF8Encoding]::new($false)` and `WriteAllBytes`
4. Keep comments and docs ASCII-only; do not paste smart quotes, arrows, section signs, or
   replacement characters.
5. After edits, run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Check-TextEncoding.ps1
```

6. Inspect `git diff --numstat` and `git ls-files --eol <path>` if a diff unexpectedly touches
   every line; that usually means an EOL/BOM change.

## Notes

- New files should be created directly in the standard format.
- If a file legitimately needs Unicode content, discuss changing the policy and the checker
  instead of bypassing it.
