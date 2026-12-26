<#
.SYNOPSIS
Reads and modifies items in TODO.md using stable text IDs.

.DESCRIPTION
Items are stored in TODO.md between markers:

  <!-- todo:item id="options-model-simplification" -->
  ## Title
  Body...
  <!-- /todo:item -->

IDs are descriptive, non-numbered text slugs (for example "frictionless-key-apis").
Use lowercase letters, digits, and hyphens. Add/insert accept an optional -Id; when omitted,
a slug is derived from -Title. Duplicate IDs are rejected.

Actions:
  list    List all items as "<id>`t<title>".
  read    Print the text of the item with -Id.
  add     Append a new item with -Id (optional), -Title, and -Body.
  insert  Insert a new item with -Id (optional) at zero-based -Index (or before/after -Before/-After).
  delete  Remove the item with -Id.
  first   Print the first item's text.
  last    Print the last item's text.

.PARAMETER Action
One of: list, read, add, insert, delete, first, last.

.PARAMETER File
Path to the TODO file. Defaults to TODO.md at the repository root.

.PARAMETER Id
Descriptive text ID for read/delete, or optional ID for add/insert (for example
frictionless-key-apis). Add/insert derive a slug from -Title when omitted.

.PARAMETER Title
Heading for add/insert (without leading ##).

.PARAMETER Body
Markdown body for add/insert.

.PARAMETER BodyFile
Optional path to a file containing the body for add/insert. Overrides -Body.

.PARAMETER Index
Zero-based insertion index for insert. 0 inserts at the start; an index equal to the item
count appends at the end.

.PARAMETER Before
Insert before the item with this ID (mutually exclusive with -Index/-After).

.PARAMETER After
Insert after the item with this ID (mutually exclusive with -Index/-Before).
#>
[CmdletBinding()]
param(
  [Parameter(Mandatory)]
  [ValidateSet('list', 'read', 'add', 'insert', 'delete', 'first', 'last')]
  [string]$Action,

  [string]$File,

  [string]$Id,
  [string]$Title,
  [string]$Body,
  [string]$BodyFile,
  [int]$Index = -1,
  [string]$Before,
  [string]$After
)

$ErrorActionPreference = 'Stop'

$itemPattern = '(?s)<!-- todo:item id="(?<id>[^"]+)" -->\r?\n(?<text>.*?)\r?\n<!-- /todo:item -->'
$root = Split-Path -Parent $PSScriptRoot
$todoPath = if ([string]::IsNullOrWhiteSpace($File)) { Join-Path $root 'TODO.md' } else { $File }
$todoPath = [IO.Path]::GetFullPath($todoPath)

function Read-TodoDocument {
  if (-not (Test-Path -LiteralPath $todoPath -PathType Leaf)) {
    throw "TODO file not found: $todoPath"
  }
  $text = [IO.File]::ReadAllText($todoPath)
  return [regex]::Replace($text, "\r\n|\r", "`n")
}

function Write-TodoDocument {
  param([string]$Text)
  $directory = Split-Path -Parent $todoPath
  if (-not [string]::IsNullOrWhiteSpace($directory) -and -not (Test-Path -LiteralPath $directory -PathType Container)) {
    New-Item -ItemType Directory -Path $directory -Force | Out-Null
  }
  [IO.File]::WriteAllText($todoPath, $Text, [Text.UTF8Encoding]::new($false))
}

function Get-TodoItems {
  param([string]$Text)
  $items = @()
  foreach ($match in [regex]::Matches($Text, $itemPattern)) {
    $itemText = $match.Groups['text'].Value.Trim()
    $firstLine = ($itemText -split "`n", 2)[0].Trim()
    $title = $firstLine -replace '^#+\s*', ''
    $items += [pscustomobject]@{
      Id = $match.Groups['id'].Value
      Text = $itemText
      Title = $title
      Start = $match.Index
      Length = $match.Length
      Match = $match.Value
    }
  }
  return $items
}

function Get-NewId {
  param($Items, [string]$ItemId, [string]$ItemTitle)
  if ([string]::IsNullOrWhiteSpace($ItemTitle)) {
    throw '-Title is required for add/insert.'
  }
  if ([string]::IsNullOrWhiteSpace($ItemId)) {
    $slug = $ItemTitle.Trim().ToLowerInvariant()
    $slug = [regex]::Replace($slug, '[^a-z0-9]+', '-').Trim('-')
    if ($slug.Length -eq 0) {
      throw '-Id is required when -Title has no letters or digits to derive an ID from.'
    }
    $ItemId = $slug
  }
  if ($ItemId -match '^(?i:TODO)-\d+$') {
    throw "Numeric TODO IDs are not allowed; use a descriptive text ID such as '$ItemTitle'."
  }
  if ($ItemId -notmatch '^[A-Za-z][A-Za-z0-9_-]*$') {
    throw "Invalid TODO id '$ItemId'. Use letters, digits, hyphens, or underscores, starting with a letter."
  }
  if (@($Items | Where-Object { $_.Id -eq $ItemId }).Count -gt 0) {
    throw "TODO item id already exists: $ItemId"
  }
  return $ItemId
}

function Get-ItemById {
  param($Items, [string]$ItemId)
  if ([string]::IsNullOrWhiteSpace($ItemId)) {
    throw '-Id is required for this action.'
  }
  $found = @($Items | Where-Object { $_.Id -eq $ItemId })
  if ($found.Count -eq 0) {
    throw "TODO item not found: $ItemId"
  }
  return $found[0]
}

function Format-TodoItem {
  param([string]$ItemId, [string]$ItemTitle, [string]$ItemBody)
  if ([string]::IsNullOrWhiteSpace($ItemTitle)) {
    throw '-Title is required for add/insert.'
  }
  if ($null -eq $ItemBody) {
    $ItemBody = ''
  }
  $normalizedTitle = $ItemTitle.Trim() -replace '^#+\s*', ''
  $normalizedBody = ([regex]::Replace($ItemBody, "\r\n|\r", "`n")).Trim()
  $block = "<!-- todo:item id=`"$ItemId`" -->`n## $normalizedTitle"
  if ($normalizedBody.Length -gt 0) {
    $block += "`n`n$normalizedBody"
  }
  $block += "`n<!-- /todo:item -->"
  return $block
}

function Get-InputBody {
  if (-not [string]::IsNullOrWhiteSpace($BodyFile)) {
    if (-not (Test-Path -LiteralPath $BodyFile -PathType Leaf)) {
      throw "Body file not found: $BodyFile"
    }
    return [IO.File]::ReadAllText($BodyFile)
  }
  return $Body
}

$document = Read-TodoDocument
$items = @(Get-TodoItems -Text $document)

switch ($Action) {
  'list' {
    foreach ($item in $items) {
      Write-Output "$($item.Id)`t$($item.Title)"
    }
    break
  }
  'read' {
    $item = Get-ItemById -Items $items -ItemId $Id
    Write-Output $item.Text
    break
  }
  'first' {
    if ($items.Count -eq 0) { throw 'TODO has no items.' }
    Write-Output $items[0].Text
    break
  }
  'last' {
    if ($items.Count -eq 0) { throw 'TODO has no items.' }
    Write-Output $items[$items.Count - 1].Text
    break
  }
  'delete' {
    $item = Get-ItemById -Items $items -ItemId $Id
    $prefix = $document.Substring(0, $item.Start).TrimEnd()
    $suffix = $document.Substring($item.Start + $item.Length).TrimStart("`r", "`n")
    $updated = if ($suffix.Length -gt 0) { "$prefix`n`n$suffix" } else { "$prefix`n" }
    Write-TodoDocument -Text $updated
    Write-Output "Deleted $($item.Id)"
    break
  }
  'add' {
    $newId = Get-NewId -Items $items -ItemId $Id -ItemTitle $Title
    $block = Format-TodoItem -ItemId $newId -ItemTitle $Title -ItemBody (Get-InputBody)
    $trimmed = $document.TrimEnd()
    $updated = "$trimmed`n`n$block`n"
    Write-TodoDocument -Text $updated
    Write-Output $newId
    break
  }
  'insert' {
    $newId = Get-NewId -Items $items -ItemId $Id -ItemTitle $Title
    $block = Format-TodoItem -ItemId $newId -ItemTitle $Title -ItemBody (Get-InputBody)
    $position = -1

    if (-not [string]::IsNullOrWhiteSpace($Before) -or -not [string]::IsNullOrWhiteSpace($After)) {
      if (-not [string]::IsNullOrWhiteSpace($Before) -and -not [string]::IsNullOrWhiteSpace($After)) {
        throw 'Use only one of -Before, -After, or -Index.'
      }
      if ($Index -ge 0) {
        throw 'Use only one of -Before, -After, or -Index.'
      }
      if (-not [string]::IsNullOrWhiteSpace($Before)) {
        $anchor = Get-ItemById -Items $items -ItemId $Before
        $position = [Array]::IndexOf($items, $anchor)
      } else {
        $anchor = Get-ItemById -Items $items -ItemId $After
        $position = [Array]::IndexOf($items, $anchor) + 1
      }
    } else {
      if ($Index -lt 0) {
        throw '-Index (zero-based) or -Before/-After is required for insert.'
      }
      if ($Index -gt $items.Count) {
        throw "-Index $Index is out of range (0..$($items.Count))."
      }
      $position = $Index
    }

    if ($position -eq $items.Count) {
      $updated = $document.TrimEnd() + "`n`n" + $block + "`n"
    } elseif ($position -eq 0) {
      $firstStart = $items[0].Start
      $updated = $document.Substring(0, $firstStart) + $block + "`n`n" + $document.Substring($firstStart)
    } else {
      $previous = $items[$position - 1]
      $insertAt = $previous.Start + $previous.Length
      $updated = $document.Substring(0, $insertAt) + "`n`n" + $block + $document.Substring($insertAt)
    }
    Write-TodoDocument -Text $updated
    Write-Output $newId
    break
  }
}
