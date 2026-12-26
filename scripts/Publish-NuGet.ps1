<#
.SYNOPSIS
Packs and publishes the toolkit NuGet package.

.DESCRIPTION
Builds the Release NuGet package (.nupkg and .snupkg) and pushes it to a NuGet source.
The API key is read from -ApiKey or the NUGET_API_KEY environment variable. The key is
never printed.

.PARAMETER ApiKey
NuGet API key. When omitted, NUGET_API_KEY is used.

.PARAMETER Source
NuGet package source URL. Defaults to nuget.org.

.PARAMETER SymbolSource
NuGet symbol source URL. Defaults to the same value as -Source.

.PARAMETER OutputDirectory
Optional directory for the generated package files. When omitted, a temporary directory
is used and cleaned up after publishing.

.PARAMETER SkipDuplicate
Passes --skip-duplicate to dotnet nuget push so an existing package version is skipped
instead of failing.
#>
[CmdletBinding()]
param(
  [string]$ApiKey,
  [string]$Source = 'https://api.nuget.org/v3/index.json',
  [string]$SymbolSource,
  [string]$OutputDirectory,
  [switch]$SkipDuplicate
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$toolkitProject = Join-Path $repoRoot 'catiqueue.PaintDotNet.Toolkit\catiqueue.PaintDotNet.Toolkit.csproj'

if (-not (Test-Path -LiteralPath $toolkitProject -PathType Leaf)) {
  throw "Toolkit project not found: $toolkitProject"
}
if ([string]::IsNullOrWhiteSpace($ApiKey)) {
  $ApiKey = $env:NUGET_API_KEY
}
if ([string]::IsNullOrWhiteSpace($ApiKey)) {
  throw 'NuGet API key is required. Pass -ApiKey or set the NUGET_API_KEY environment variable.'
}
if ([string]::IsNullOrWhiteSpace($Source)) {
  throw '-Source cannot be empty.'
}
if ([string]::IsNullOrWhiteSpace($SymbolSource)) {
  $SymbolSource = $Source
}

$createdTempDirectory = $false
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
  $packDirectory = Join-Path ([IO.Path]::GetTempPath()) ("PaintDotNet.Toolkit.publish." + [Guid]::NewGuid().ToString('N'))
  New-Item -ItemType Directory -Path $packDirectory -Force | Out-Null
  $createdTempDirectory = $true
} else {
  $packDirectory = [IO.Path]::GetFullPath($OutputDirectory)
  New-Item -ItemType Directory -Path $packDirectory -Force | Out-Null
}

try {
  Write-Host "Packing $toolkitProject ..."
  & dotnet pack $toolkitProject -c Release --nologo -o $packDirectory
  if ($LASTEXITCODE -ne 0) {
    throw "dotnet pack failed with exit code $LASTEXITCODE."
  }

  $nupkg = Get-ChildItem -LiteralPath $packDirectory -Filter '*.nupkg' |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1
  if ($null -eq $nupkg) {
    throw "No .nupkg was produced in $packDirectory."
  }

  $snupkg = Get-ChildItem -LiteralPath $packDirectory -Filter '*.snupkg' |
    Sort-Object LastWriteTime -Descending |
    Select-Object -First 1
  if ($null -eq $snupkg) {
    throw "No .snupkg was produced in $packDirectory."
  }

  $pushArguments = @(
    'nuget', 'push', $nupkg.FullName,
    '--api-key', $ApiKey,
    '--source', $Source,
    '--symbol-source', $SymbolSource,
    '--symbol-api-key', $ApiKey
  )
  if ($SkipDuplicate) {
    $pushArguments += '--skip-duplicate'
  }

  Write-Host "Pushing $($nupkg.Name) to $Source ..."
  & dotnet @pushArguments
  if ($LASTEXITCODE -ne 0) {
    throw "dotnet nuget push failed with exit code $LASTEXITCODE."
  }

  Write-Host "Published $($nupkg.Name)."
} finally {
  if ($createdTempDirectory) {
    Remove-Item -LiteralPath $packDirectory -Recurse -Force -ErrorAction SilentlyContinue
  }
}
