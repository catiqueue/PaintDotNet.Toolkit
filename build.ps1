<#
.SYNOPSIS
Restores, builds, verifies, and tests the PaintDotNet.Toolkit solution.

.DESCRIPTION
Builds the solution in Debug and Release with warnings treated as errors, verifies the
Release ILLink/ILRepack single-DLL output and the toolkit NuGet package contents, and runs
the xUnit tests against a discovered Paint.NET runtime.

.PARAMETER PaintDotNetDir
Optional Paint.NET installation directory. When omitted, scripts/Find-PaintDotNet.ps1 is
used to locate the runtime.

.PARAMETER SkipRestore
Skips dotnet restore (for example when packages were already restored).

.PARAMETER SkipTests
Builds and verifies outputs without running tests. Tests are run by default.
#>
[CmdletBinding()]
param(
  [string]$PaintDotNetDir,
  [switch]$SkipRestore,
  [switch]$SkipTests
)

$ErrorActionPreference = 'Stop'

$repoRoot = $PSScriptRoot
$solution = Join-Path $repoRoot 'PaintDotNet.Toolkit.slnx'
$toolkitProject = Join-Path $repoRoot 'catiqueue.PaintDotNet.Toolkit\catiqueue.PaintDotNet.Toolkit.csproj'
$examplesProject = Join-Path $repoRoot 'catiqueue.PaintDotNet.Toolkit.Examples\catiqueue.PaintDotNet.Toolkit.Examples.csproj'
$testProject = Join-Path $repoRoot 'catiqueue.PaintDotNet.Toolkit.Tests\catiqueue.PaintDotNet.Toolkit.Tests.csproj'
$findScript = Join-Path $repoRoot 'scripts\Find-PaintDotNet.ps1'
$releaseDir = Join-Path $repoRoot 'catiqueue.PaintDotNet.Toolkit.Examples\bin\Release\net11.0-windows'
$releaseDll = Join-Path $releaseDir 'catiqueue.PaintDotNet.Toolkit.Examples.dll'
$releasePdb = Join-Path $releaseDir 'catiqueue.PaintDotNet.Toolkit.Examples.pdb'

function Invoke-DotNet {
  param([string[]]$Arguments)
  Write-Host "> dotnet $($Arguments -join ' ')"
  & dotnet @Arguments
  if ($LASTEXITCODE -ne 0) {
    throw "dotnet $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
  }
}

if (-not (Test-Path -LiteralPath $solution -PathType Leaf)) {
  throw "Solution not found: $solution"
}
if (-not (Test-Path -LiteralPath $findScript -PathType Leaf)) {
  throw "Paint.NET discovery script not found: $findScript"
}

$encodingCheck = Join-Path $repoRoot 'scripts\Check-TextEncoding.ps1'
if (-not (Test-Path -LiteralPath $encodingCheck -PathType Leaf)) {
  throw "Text encoding check script not found: $encodingCheck"
}
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $encodingCheck
if ($LASTEXITCODE -ne 0) {
  throw "Text encoding check failed with exit code $LASTEXITCODE."
}

if (-not $SkipRestore) {
  Invoke-DotNet -Arguments @('restore', $solution, '--nologo')
}

Invoke-DotNet -Arguments @('build', $solution, '-c', 'Debug', '--no-restore', '--nologo', '-warnaserror')
Invoke-DotNet -Arguments @('build', $solution, '-c', 'Release', '--no-restore', '--nologo', '-warnaserror')

# Verify the Release ILLink/ILRepack output left only the merged plugin DLL and its PDB.
if (-not (Test-Path -LiteralPath $releaseDll -PathType Leaf)) {
  throw "Release single-DLL output not found: $releaseDll"
}
if (-not (Test-Path -LiteralPath $releasePdb -PathType Leaf)) {
  throw "Release PDB output not found: $releasePdb"
}
$unexpectedReleaseFiles = @(
  Get-ChildItem -LiteralPath $releaseDir -Force |
    Where-Object { $_.Name -notin @('catiqueue.PaintDotNet.Toolkit.Examples.dll', 'catiqueue.PaintDotNet.Toolkit.Examples.pdb') }
)
if ($unexpectedReleaseFiles.Count -gt 0) {
  $names = ($unexpectedReleaseFiles | ForEach-Object Name) -join ', '
  throw "Release output contains unexpected files: $names"
}
Write-Host 'Verified Release single-DLL output.'

$findProcessArgs = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', $findScript)
if (-not [string]::IsNullOrWhiteSpace($PaintDotNetDir)) {
  $findProcessArgs += @('-PaintDotNetDir', $PaintDotNetDir)
}
$resolvedPaintDotNet = (& powershell.exe @findProcessArgs | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($resolvedPaintDotNet)) {
  throw 'Could not locate Paint.NET. Set PaintDotNetRuntimeDir or PAINTDOTNET_DIR, or pass -PaintDotNetDir.'
}
$resolvedPaintDotNet = $resolvedPaintDotNet.Trim().TrimEnd('\', '/')
$env:PaintDotNetRuntimeDir = $resolvedPaintDotNet
$env:DOTNET_ReadyToRun = '0'
Write-Host "Using Paint.NET runtime directory: $env:PaintDotNetRuntimeDir"

$verifyScript = Join-Path $repoRoot 'scripts\Verify-ReleasePlugin.ps1'
if (-not (Test-Path -LiteralPath $verifyScript -PathType Leaf)) {
  throw "Release plugin verifier not found: $verifyScript"
}
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $verifyScript -PluginPath $releaseDll -PaintDotNetDir $resolvedPaintDotNet
if ($LASTEXITCODE -ne 0) {
  throw "Release merged plugin smoke test failed with exit code $LASTEXITCODE."
}

# Verify the toolkit package contains the toolkit assembly, bundled generator analyzer, and README.
$packDir = Join-Path ([IO.Path]::GetTempPath()) ("PaintDotNet.Toolkit.pack." + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $packDir -Force | Out-Null
try {
  Invoke-DotNet -Arguments @('pack', $toolkitProject, '-c', 'Release', '--no-build', '--nologo', '-o', $packDir)
  $nupkg = Get-ChildItem -LiteralPath $packDir -Filter '*.nupkg' | Select-Object -First 1
  if ($null -eq $nupkg) {
    throw "Toolkit package was not produced in $packDir."
  }
  $snupkg = Get-ChildItem -LiteralPath $packDir -Filter '*.snupkg' | Select-Object -First 1
  if ($null -eq $snupkg) {
    throw "Toolkit symbols package was not produced in $packDir."
  }
  Add-Type -AssemblyName System.IO.Compression.FileSystem
  $zip = [IO.Compression.ZipFile]::OpenRead($nupkg.FullName)
  try {
    $entries = @($zip.Entries | ForEach-Object FullName)
  } finally {
    $zip.Dispose()
  }
  if (-not ($entries | Where-Object { $_ -like 'lib/*/catiqueue.PaintDotNet.Toolkit.dll' })) {
    throw "Toolkit package is missing the toolkit assembly. Entries: $($entries -join ', ')"
  }
  foreach ($requiredEntry in @(
    'analyzers/dotnet/cs/catiqueue.PaintDotNet.Toolkit.Generators.dll',
    'README.md'
  )) {
    if ($entries -notcontains $requiredEntry) {
      throw "Toolkit package is missing '$requiredEntry'. Entries: $($entries -join ', ')"
    }
  }
  Write-Host "Verified toolkit package contents: $($nupkg.Name)"
} finally {
  Remove-Item -LiteralPath $packDir -Recurse -Force -ErrorAction SilentlyContinue
}

if (-not $SkipTests) {
  Invoke-DotNet -Arguments @('test', $testProject, '-c', 'Debug', '--no-build', '--nologo')
}

Write-Host 'Build, release verification, smoke test, package verification, and tests succeeded.'
