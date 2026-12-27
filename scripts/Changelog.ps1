<#
.SYNOPSIS
Reads and updates release sections in CHANGELOG.md and keeps version files in sync.

.DESCRIPTION
Release headings use Semantic Versioning (MAJOR.MINOR.PATCH) in CHANGELOG.md:

  ## 1.0.0

  - Entry text...

Actions:
  list     List release versions newest first as "<version>`t<entry count>".
  read     Print the release section for -Version (heading and entries).
  current  Print the newest release version.
  patch    Add a new release bumping PATCH (MAJOR.MINOR.PATCH+1).
  minor    Add a new release bumping MINOR and resetting PATCH to 0.
  major    Add a new release bumping MAJOR and resetting MINOR and PATCH to 0.
  amend    Update the newest release section: optionally retitle it with -Version and/or
           append entries with -Entry or -EntryFile.

patch/minor/major prepend a new release section to CHANGELOG.md, update <Version> in
catiqueue.PaintDotNet.Toolkit.csproj, and update <ToolkitFileVersion> in
Directory.Build.props to MAJOR.(MINOR*100+PATCH) for four-part versions.
amend updates the newest release heading and version files when -Version is supplied and
appends entries when -Entry or -EntryFile is supplied. At least one of -Version, -Entry, or
-EntryFile is required.
The resulting release version is printed on success.

.PARAMETER Action
One of: list, read, current, patch, minor, major, amend.

.PARAMETER File
Path to the changelog file. Defaults to CHANGELOG.md at the repository root.

.PARAMETER VersionFile
Path to the toolkit project file containing <Version>. Defaults to
catiqueue.PaintDotNet.Toolkit/catiqueue.PaintDotNet.Toolkit.csproj.

.PARAMETER PropsFile
Path to Directory.Build.props containing <ToolkitFileVersion>. Defaults to
Directory.Build.props at the repository root.

.PARAMETER Version
Release version for read or amend (for example 1.0.0).

.PARAMETER Entry
Markdown entry text for patch/minor/major/amend. Lines without an existing bullet marker are
prefixed with "- ".

.PARAMETER EntryFile
Optional path to a file containing raw markdown entries for patch/minor/major/amend. Overrides
-Entry and is inserted without automatic bullet prefixing.
#>
[CmdletBinding()]
param(
  [Parameter(Mandatory)]
  [ValidateSet('list', 'read', 'current', 'patch', 'minor', 'major', 'amend')]
  [string]$Action,

  [string]$File,
  [string]$VersionFile,
  [string]$PropsFile,

  [string]$Version,
  [string]$Entry,
  [string]$EntryFile
)

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$changelogPath = if ([string]::IsNullOrWhiteSpace($File)) { Join-Path $root 'CHANGELOG.md' } else { $File }
$versionFilePath = if ([string]::IsNullOrWhiteSpace($VersionFile)) {
  Join-Path $root 'catiqueue.PaintDotNet.Toolkit/catiqueue.PaintDotNet.Toolkit.csproj'
} else {
  $VersionFile
}
$propsPath = if ([string]::IsNullOrWhiteSpace($PropsFile)) { Join-Path $root 'Directory.Build.props' } else { $PropsFile }

$changelogPath = [IO.Path]::GetFullPath($changelogPath)
$versionFilePath = [IO.Path]::GetFullPath($versionFilePath)
$propsPath = [IO.Path]::GetFullPath($propsPath)

function Read-TextDocument {
  param([string]$Path)
  if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) {
    throw "File not found: $Path"
  }
  $text = [IO.File]::ReadAllText($Path)
  return [regex]::Replace($text, "\r\n|\r", "`n")
}

function Write-TextDocument {
  param([string]$Path, [string]$Text)
  $directory = Split-Path -Parent $Path
  if (-not [string]::IsNullOrWhiteSpace($directory) -and -not (Test-Path -LiteralPath $directory -PathType Container)) {
    New-Item -ItemType Directory -Path $directory -Force | Out-Null
  }
  [IO.File]::WriteAllText($Path, $Text, [Text.UTF8Encoding]::new($false))
}

function Get-Releases {
  param([string]$Text)
  $matches = [regex]::Matches($Text, '(?m)^##\s+(?<version>\d+\.\d+\.\d+)[ \t]*$')
  $releases = @()
  for ($i = 0; $i -lt $matches.Count; $i++) {
    $match = $matches[$i]
    $end = if ($i + 1 -lt $matches.Count) { $matches[$i + 1].Index } else { $Text.Length }
    $section = $Text.Substring($match.Index, $end - $match.Index).Trim()
    $body = $section.Substring($match.Length).Trim()
    $entryCount = ([regex]::Matches($body, '(?m)^-\s+')).Count
    $releases += [pscustomobject]@{
      Version = $match.Groups['version'].Value
      Start = $match.Index
      Section = $section
      EntryCount = $entryCount
    }
  }
  return $releases
}

function Get-InputEntry {
  if (-not [string]::IsNullOrWhiteSpace($EntryFile)) {
    if (-not (Test-Path -LiteralPath $EntryFile -PathType Leaf)) {
      throw "Entry file not found: $EntryFile"
    }
    return [pscustomobject]@{
      Text = [IO.File]::ReadAllText($EntryFile)
      Raw = $true
    }
  }
  return [pscustomobject]@{
    Text = $Entry
    Raw = $false
  }
}

function Format-Entry {
  param([string]$Text, [bool]$Raw)
  if ($null -eq $Text) {
    $Text = ''
  }
  $normalized = ([regex]::Replace($Text, "\r\n|\r", "`n")).Trim()
  if ($normalized.Length -eq 0) {
    throw '-Entry or -EntryFile with non-empty content is required for patch/minor/major.'
  }
  if ($Raw) {
    return $normalized
  }
  $formatted = @()
  foreach ($line in ($normalized -split "`n")) {
    $line = $line.TrimEnd()
    if ($line.Length -eq 0) {
      $formatted += ''
    } elseif ($line -match '^\s*(?:[-*+]|\d+\.)\s+' -or $line -match '^\s') {
      $formatted += $line
    } else {
      $formatted += "- $line"
    }
  }
  return ($formatted -join "`n").Trim()
}

function Get-NextVersion {
  param([string]$CurrentVersion, [string]$Level)
  $parts = $CurrentVersion -split '\.'
  $major = [int]$parts[0]
  $minor = [int]$parts[1]
  $patch = [int]$parts[2]
  switch ($Level) {
    'major' {
      $major++
      $minor = 0
      $patch = 0
    }
    'minor' {
      $minor++
      $patch = 0
    }
    'patch' {
      $patch++
    }
  }
  return "$major.$minor.$patch"
}

function Get-EncodedFileVersion {
  param([string]$Version)
  if ($Version -notmatch '^\d+\.\d+\.\d+$') {
    throw "Invalid release version '$Version'. Expected MAJOR.MINOR.PATCH."
  }
  $parts = $Version -split '\.'
  $major = [int]$parts[0]
  $minor = [int]$parts[1]
  $patch = [int]$parts[2]
  if ($patch -gt 99) {
    throw "Cannot encode patch $patch into the four-part version; patch must be 0..99."
  }
  $encodedMinor = ($minor * 100) + $patch
  if ($encodedMinor -gt 65534) {
    throw "Encoded minor version $encodedMinor exceeds the 16-bit assembly version limit."
  }
  return "$major.$encodedMinor"
}

function Get-UpdatedVersionText {
  param([string]$Path, [string]$Tag, [string]$NewValue)
  $text = Read-TextDocument -Path $Path
  $matches = [regex]::Matches($text, "(<$Tag>)([^<]*)(</$Tag>)")
  if ($matches.Count -ne 1) {
    throw "Expected exactly one <$Tag> element in $Path (found $($matches.Count))."
  }
  $match = $matches[0]
  return $text.Substring(0, $match.Index) +
    $match.Groups[1].Value + $NewValue + $match.Groups[3].Value +
    $text.Substring($match.Index + $match.Length)
}

$document = Read-TextDocument -Path $changelogPath
$releases = @(Get-Releases -Text $document)

switch ($Action) {
  'list' {
    foreach ($release in $releases) {
      Write-Output "$($release.Version)`t$($release.EntryCount)"
    }
    break
  }
  'current' {
    if ($releases.Count -eq 0) {
      throw 'Changelog has no release headings.'
    }
    Write-Output $releases[0].Version
    break
  }
  'read' {
    if ([string]::IsNullOrWhiteSpace($Version)) {
      throw '-Version is required for read.'
    }
    $found = @($releases | Where-Object { $_.Version -eq $Version })
    if ($found.Count -eq 0) {
      throw "Changelog release not found: $Version"
    }
    Write-Output $found[0].Section
    break
  }
  'amend' {
    if ($releases.Count -eq 0) {
      throw 'Changelog has no release headings to amend.'
    }
    $currentRelease = $releases[0]
    $newVersion = $currentRelease.Version
    $versionChanged = $false
    if (-not [string]::IsNullOrWhiteSpace($Version)) {
      $requestedVersion = $Version.Trim()
      [void] (Get-EncodedFileVersion -Version $requestedVersion)
      if ($requestedVersion -ne $currentRelease.Version) {
        if (@($releases | Where-Object { $_.Version -eq $requestedVersion }).Count -gt 0) {
          throw "Changelog release already exists: $requestedVersion"
        }
        $newVersion = $requestedVersion
        $versionChanged = $true
      }
    }

    $hasEntry = -not [string]::IsNullOrWhiteSpace($Entry) -or -not [string]::IsNullOrWhiteSpace($EntryFile)
    if (-not $versionChanged -and -not $hasEntry) {
      throw 'amend requires -Version and/or -Entry or -EntryFile.'
    }

    $sectionEnd = if ($releases.Count -gt 1) { $releases[1].Start } else { $document.Length }
    $sectionText = $document.Substring($currentRelease.Start, $sectionEnd - $currentRelease.Start).TrimEnd()
    if ($versionChanged) {
      $firstNewline = $sectionText.IndexOf("`n")
      $sectionBody = if ($firstNewline -ge 0) { $sectionText.Substring($firstNewline) } else { '' }
      $sectionText = "## $newVersion$sectionBody"
    }
    if ($hasEntry) {
      $inputEntry = Get-InputEntry
      $formattedEntry = Format-Entry -Text $inputEntry.Text -Raw $inputEntry.Raw
      $firstNewline = $sectionText.IndexOf("`n")
      $hasBody = $firstNewline -ge 0 -and
        -not [string]::IsNullOrWhiteSpace($sectionText.Substring($firstNewline + 1))
      $separator = if ($hasBody) { "`n" } else { "`n`n" }
      $sectionText = "$sectionText$separator$formattedEntry"
    }

    $before = $document.Substring(0, $currentRelease.Start).TrimEnd()
    $after = $document.Substring($sectionEnd).Trim()
    $updatedChangelog = if ($after.Length -gt 0) {
      "$before`n`n$sectionText`n`n$after`n"
    } else {
      "$before`n`n$sectionText`n"
    }

    if ($versionChanged) {
      $encodedFileVersion = Get-EncodedFileVersion -Version $newVersion
      $updatedVersionFile = Get-UpdatedVersionText -Path $versionFilePath -Tag 'Version' -NewValue $newVersion
      $updatedPropsFile = Get-UpdatedVersionText -Path $propsPath -Tag 'ToolkitFileVersion' -NewValue $encodedFileVersion
      Write-TextDocument -Path $versionFilePath -Text $updatedVersionFile
      Write-TextDocument -Path $propsPath -Text $updatedPropsFile
    }

    Write-TextDocument -Path $changelogPath -Text $updatedChangelog
    Write-Output $newVersion
    break
  }
  default {
    if ($releases.Count -eq 0) {
      throw 'Changelog has no release headings to bump.'
    }
    $newVersion = Get-NextVersion -CurrentVersion $releases[0].Version -Level $Action
    if (@($releases | Where-Object { $_.Version -eq $newVersion }).Count -gt 0) {
      throw "Changelog release already exists: $newVersion"
    }

    $inputEntry = Get-InputEntry
    $formattedEntry = Format-Entry -Text $inputEntry.Text -Raw $inputEntry.Raw
    $firstReleaseStart = $releases[0].Start
    $before = $document.Substring(0, $firstReleaseStart).TrimEnd()
    $after = $document.Substring($firstReleaseStart).TrimEnd()
    $newSection = "## $newVersion`n`n$formattedEntry"
    $updatedChangelog = "$before`n`n$newSection`n`n$after`n"

    $encodedFileVersion = Get-EncodedFileVersion -Version $newVersion
    $updatedVersionFile = Get-UpdatedVersionText -Path $versionFilePath -Tag 'Version' -NewValue $newVersion
    $updatedPropsFile = Get-UpdatedVersionText -Path $propsPath -Tag 'ToolkitFileVersion' -NewValue $encodedFileVersion

    Write-TextDocument -Path $changelogPath -Text $updatedChangelog
    Write-TextDocument -Path $versionFilePath -Text $updatedVersionFile
    Write-TextDocument -Path $propsPath -Text $updatedPropsFile
    Write-Output $newVersion
  }
}
