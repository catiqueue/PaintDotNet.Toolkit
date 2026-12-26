<#
.SYNOPSIS
Checks tracked repository text files for the required encoding and line-ending format.

.DESCRIPTION
Enforces the repository text standard:
  - ASCII-only text (no non-ASCII/mojibake characters)
  - UTF-8 without BOM
  - LF line endings for all files except Windows batch files (*.bat), which use CRLF

Run from anywhere; exits non-zero and lists offending files if any check fails.
#>
[CmdletBinding()]
param(
  [string]$Root
)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($Root)) {
  $Root = Split-Path -Parent $PSScriptRoot
}
$Root = [IO.Path]::GetFullPath($Root)

$git = Get-Command git -ErrorAction SilentlyContinue
if ($null -eq $git) {
  throw 'git is required to enumerate tracked files.'
}

$files = & git -C $Root ls-files
if ($LASTEXITCODE -ne 0) {
  throw "git ls-files failed in $Root."
}

$errors = New-Object System.Collections.Generic.List[string]
$checked = 0

foreach ($relativePath in $files) {
  if ([string]::IsNullOrWhiteSpace($relativePath)) { continue }
  $path = Join-Path $Root $relativePath
  if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { continue }

  $bytes = [IO.File]::ReadAllBytes($path)
  $checked++

  $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
  if ($hasBom) {
    $errors.Add("$relativePath`: UTF-8 BOM is not allowed.")
  }

  $offset = if ($hasBom) { 3 } else { 0 }
  try {
    $utf8 = [Text.UTF8Encoding]::new($false, $true)
    $text = $utf8.GetString($bytes, $offset, $bytes.Length - $offset)
  } catch {
    $errors.Add("$relativePath`: file is not valid UTF-8.")
    continue
  }

  $nonAscii = [regex]::Matches($text, '[^\x00-\x7F]')
  if ($nonAscii.Count -gt 0) {
    $first = $nonAscii[0]
    $codePoint = [int][char]$first.Value[0]
    $errors.Add("$relativePath`: non-ASCII character U+$($codePoint.ToString('X4')) found (use ASCII text).")
  }

  $isBatch = $relativePath.EndsWith('.bat', [StringComparison]::OrdinalIgnoreCase)
  if ($isBatch) {
    if ([regex]::IsMatch($text, '(?<!\r)\n')) {
      $errors.Add("$relativePath`: batch files must use CRLF line endings.")
    }
  } else {
    if ($text.IndexOf("`r", [StringComparison]::Ordinal) -ge 0) {
      $errors.Add("$relativePath`: line endings must be LF (no CR characters).")
    }
  }
}

if ($errors.Count -gt 0) {
  Write-Host "Text encoding check failed ($($errors.Count) issue(s) across $checked file(s)):"
  foreach ($errorMessage in $errors) {
    Write-Host "  $errorMessage"
  }
  exit 1
}

Write-Host "Text encoding check passed for $checked tracked file(s)."
exit 0
