<#
.SYNOPSIS
Builds the Release single-DLL example plugin, copies it into Paint.NET's
Effects\catiqueue-examples folder with administrator privileges, and launches Paint.NET.

.DESCRIPTION
Run from any PowerShell session:
  powershell -NoProfile -ExecutionPolicy Bypass -File .\deploy-release.ps1

The script builds the solution in Release mode, locates the merged single-DLL output
(catiqueue.PaintDotNet.Toolkit.Examples.dll), requests UAC elevation only for the copy into
Program Files, overwrites the existing plugin DLL, and then starts Paint.NET from the
original non-elevated session.
#>
[CmdletBinding()]
param(
  # Internal switch used by the elevated child process to perform only the file copy.
  [switch]$ElevatedCopy,
  # Source DLL passed to the elevated child process.
  [string]$SourcePath,
  # Destination DLL path passed to the elevated child process.
  [string]$DestinationPath
)

$ErrorActionPreference = 'Stop'

$ReleaseDllName = 'catiqueue.PaintDotNet.Toolkit.Examples.dll'
$DestinationFolder = 'C:\Program Files\Paint.NET\Effects\catiqueue-examples'
$PaintNetExe = 'C:\Program Files\Paint.NET\paintdotnet.exe'

# Copies the built DLL to the destination, creating the folder and overwriting any existing file.
function Copy-ReleaseDll {
  param(
    [Parameter(Mandatory)][string]$From,
    [Parameter(Mandatory)][string]$To
  )

  if (-not (Test-Path -LiteralPath $From -PathType Leaf)) {
    throw "Release output not found: $From"
  }

  $parent = Split-Path -Parent $To
  if (-not (Test-Path -LiteralPath $parent -PathType Container)) {
    New-Item -ItemType Directory -Path $parent -Force | Out-Null
  } else {
    Get-ChildItem -LiteralPath $parent -Force | Remove-Item -Recurse -Force
    Write-Host "Cleared destination directory: $parent"
  }

  # -Force replaces the existing installed plugin DLL every time.
  Copy-Item -LiteralPath $From -Destination $To -Force
  if (-not (Test-Path -LiteralPath $To -PathType Leaf)) {
    throw "Copy failed; destination does not exist: $To"
  }

  Write-Host "Copied plugin DLL:"
  Write-Host "  From: $From"
  Write-Host "  To:   $To"
}

# Elevated child mode: perform only the copy and exit without building or launching Paint.NET.
if ($ElevatedCopy) {
  if ([string]::IsNullOrWhiteSpace($SourcePath) -or [string]::IsNullOrWhiteSpace($DestinationPath)) {
    throw '-ElevatedCopy requires -SourcePath and -DestinationPath.'
  }
  Copy-ReleaseDll -From $SourcePath -To $DestinationPath
  exit 0
}

$repoRoot = $PSScriptRoot
$solution = Join-Path $repoRoot 'PaintDotNet.Toolkit.slnx'
if (-not (Test-Path -LiteralPath $solution -PathType Leaf)) {
  throw "Solution not found: $solution"
}

# Always build Release so the single-DLL output is current before deployment.
Write-Host 'Building Release single-DLL output...'
& dotnet build $solution -c Release --no-restore
if ($LASTEXITCODE -ne 0) {
  throw "Release build failed with exit code $LASTEXITCODE."
}

$releaseDll = Join-Path $repoRoot "catiqueue.PaintDotNet.Toolkit.Examples\bin\Release\net11.0-windows\$ReleaseDllName"
if (-not (Test-Path -LiteralPath $releaseDll -PathType Leaf)) {
  throw "Release single-DLL output not found: $releaseDll"
}
$destinationDll = Join-Path $DestinationFolder $ReleaseDllName

# Check whether the current session already has administrator privileges.
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = [Security.Principal.WindowsPrincipal]::new($identity)
$isAdmin = $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

if ($isAdmin) {
  Copy-ReleaseDll -From $releaseDll -To $destinationDll
} else {
  Write-Host 'Requesting administrator privileges for the copy...'
  # Quote every path because the destination folder contains spaces.
  $elevatedArgs = "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -ElevatedCopy -SourcePath `"$releaseDll`" -DestinationPath `"$destinationDll`""
  try {
    $elevatedProcess = Start-Process -FilePath 'powershell.exe' -Verb RunAs -ArgumentList $elevatedArgs -Wait -PassThru
  } catch {
    throw "Administrator elevation was cancelled or failed: $($_.Exception.Message)"
  }
  if ($elevatedProcess.ExitCode -ne 0) {
    throw "Elevated copy failed with exit code $($elevatedProcess.ExitCode)."
  }
}

if (-not (Test-Path -LiteralPath $PaintNetExe -PathType Leaf)) {
  throw "Paint.NET executable not found: $PaintNetExe"
}

# Launch Paint.NET after the updated plugin DLL is in place.
Start-Process -FilePath $PaintNetExe
Write-Host 'Launched Paint.NET.'
