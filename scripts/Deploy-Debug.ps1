<#
.SYNOPSIS
Builds/deploys the Debug example plugin into Paint.NET, launches Paint.NET, and prepares
it for the VS Code debugger attach.

.DESCRIPTION
Intended to run as the VS Code F5 pre-launch task (after the Debug build). The script:
  1. Locates the Paint.NET installation via scripts/Find-PaintDotNet.ps1.
  2. Stops any running Paint.NET instance so the updated plugin files are loaded cleanly.
  3. Requests administrator privileges (UAC) only for copying the Debug output files into
     Paint.NET's Effects\catiqueue-examples folder.
  4. Launches Paint.NET from the non-elevated session so VS Code can attach to it.

.PARAMETER PaintDotNetDir
Optional explicit Paint.NET installation directory.

.PARAMETER SourceDirectory
Optional Debug output directory. Defaults to the examples project's Debug output.
#>
[CmdletBinding()]
param(
  # Internal switch used by the elevated child process to perform only the file copy.
  [switch]$ElevatedCopy,
  # Source directory passed to the elevated child process.
  [string]$SourceDirectory,
  # Destination directory passed to the elevated child process.
  [string]$DestinationDirectory,
  # Optional explicit Paint.NET installation directory.
  [string]$PaintDotNetDir
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
$findScript = Join-Path $PSScriptRoot 'Find-PaintDotNet.ps1'
$defaultSourceDirectory = Join-Path $repoRoot 'catiqueue.PaintDotNet.Toolkit.Examples\bin\Debug\net11.0-windows'
$pluginDllName = 'catiqueue.PaintDotNet.Toolkit.Examples.dll'

function Copy-DebugOutput {
  param(
    [Parameter(Mandatory)][string]$FromDirectory,
    [Parameter(Mandatory)][string]$ToDirectory
  )

  if (-not (Test-Path -LiteralPath $FromDirectory -PathType Container)) {
    throw "Debug output directory not found: $FromDirectory"
  }
  if (-not (Test-Path -LiteralPath (Join-Path $FromDirectory $pluginDllName) -PathType Leaf)) {
    throw "Debug plugin output not found: $(Join-Path $FromDirectory $pluginDllName)"
  }

  if (-not (Test-Path -LiteralPath $ToDirectory -PathType Container)) {
    New-Item -ItemType Directory -Path $ToDirectory -Force | Out-Null
  } else {
    Get-ChildItem -LiteralPath $ToDirectory -Force | Remove-Item -Recurse -Force
    Write-Host "Cleared destination directory: $ToDirectory"
  }

  $files = Get-ChildItem -LiteralPath $FromDirectory -File
  if ($files.Count -eq 0) {
    throw "No files found in Debug output directory: $FromDirectory"
  }
  foreach ($file in $files) {
    Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $ToDirectory $file.Name) -Force
  }

  Write-Host "Copied Debug output files to: $ToDirectory"
  foreach ($file in $files) {
    Write-Host "  $($file.Name)"
  }
}

# Elevated child mode: perform only the copy and exit without building or launching Paint.NET.
if ($ElevatedCopy) {
  if ([string]::IsNullOrWhiteSpace($SourceDirectory) -or [string]::IsNullOrWhiteSpace($DestinationDirectory)) {
    throw '-ElevatedCopy requires -SourceDirectory and -DestinationDirectory.'
  }
  Copy-DebugOutput -FromDirectory $SourceDirectory -ToDirectory $DestinationDirectory
  exit 0
}

if (-not (Test-Path -LiteralPath $findScript -PathType Leaf)) {
  throw "Paint.NET discovery script not found: $findScript"
}

$findProcessArgs = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', $findScript)
if (-not [string]::IsNullOrWhiteSpace($PaintDotNetDir)) {
  $findProcessArgs += @('-PaintDotNetDir', $PaintDotNetDir)
}
$paintNetDir = (& powershell.exe @findProcessArgs | Out-String).Trim()
if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($paintNetDir)) {
  throw 'Could not locate Paint.NET. Set PaintDotNetRuntimeDir or PAINTDOTNET_DIR, or pass -PaintDotNetDir.'
}

$paintNetExe = Join-Path $paintNetDir 'PaintDotNet.exe'
if (-not (Test-Path -LiteralPath $paintNetExe -PathType Leaf)) {
  throw "Paint.NET executable not found: $paintNetExe"
}

$sourceDirectory = if ([string]::IsNullOrWhiteSpace($SourceDirectory)) { $defaultSourceDirectory } else { $SourceDirectory }
$destinationDirectory = Join-Path $paintNetDir 'Effects\catiqueue-examples'

if (-not (Test-Path -LiteralPath $sourceDirectory -PathType Container)) {
  throw "Debug output directory not found: $sourceDirectory. Build the Debug configuration first."
}
if (-not (Test-Path -LiteralPath (Join-Path $sourceDirectory $pluginDllName) -PathType Leaf)) {
  throw "Debug plugin output not found: $(Join-Path $sourceDirectory $pluginDllName). Build the Debug configuration first."
}

# Stop an existing instance so plugin files are not locked and the new process loads the new build.
$running = @(Get-Process -Name 'PaintDotNet' -ErrorAction SilentlyContinue)
if ($running.Count -gt 0) {
  Write-Host 'Stopping running Paint.NET instance(s)...'
  foreach ($process in $running) {
    try {
      $null = $process.CloseMainWindow()
    } catch {
      # Ignore and force-stop below if needed.
    }
  }
  foreach ($process in $running) {
    if (-not $process.WaitForExit(5000)) {
      Stop-Process -Id $process.Id -Force -ErrorAction SilentlyContinue
    }
  }
}

# Copy files with administrator privileges when needed (Program Files is protected).
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = [Security.Principal.WindowsPrincipal]::new($identity)
$isAdmin = $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)

if ($isAdmin) {
  Copy-DebugOutput -FromDirectory $sourceDirectory -ToDirectory $destinationDirectory
} else {
  Write-Host 'Requesting administrator privileges for the plugin copy...'
  $elevatedArgs = "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`" -ElevatedCopy -SourceDirectory `"$sourceDirectory`" -DestinationDirectory `"$destinationDirectory`""
  try {
    $elevatedProcess = Start-Process -FilePath 'powershell.exe' -Verb RunAs -ArgumentList $elevatedArgs -Wait -PassThru
  } catch {
    throw "Administrator elevation was cancelled or failed: $($_.Exception.Message)"
  }
  if ($elevatedProcess.ExitCode -ne 0) {
    throw "Elevated copy failed with exit code $($elevatedProcess.ExitCode)."
  }
}

# Launch from the non-elevated session so VS Code can attach to the process.
$paintNetProcess = Start-Process -FilePath $paintNetExe -PassThru
Write-Host "Launched Paint.NET (PID $($paintNetProcess.Id))."

# Wait briefly for the main window so the runtime and plugins are initialized before attaching.
$deadline = [DateTime]::UtcNow.AddSeconds(15)
while (-not $paintNetProcess.HasExited -and [DateTime]::UtcNow -lt $deadline) {
  $paintNetProcess.Refresh()
  if ($paintNetProcess.MainWindowHandle -ne [IntPtr]::Zero) {
    break
  }
  Start-Sleep -Milliseconds 100
}
if ($paintNetProcess.HasExited) {
  throw "Paint.NET exited during startup with exit code $($paintNetProcess.ExitCode)."
}
Write-Host 'Paint.NET is ready for the debugger.'
