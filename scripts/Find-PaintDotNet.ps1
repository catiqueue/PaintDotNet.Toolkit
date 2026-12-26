#requires -Version 5.1
<#
.SYNOPSIS
Finds the Paint.NET installation directory used by the test and benchmark projects.

.DESCRIPTION
Searches, in order:
  1. The -PaintDotNetDir parameter.
  2. The PaintDotNetRuntimeDir or PAINTDOTNET_DIR environment variables.
  3. The Windows registry (Paint.NET TARGETDIR/InstallDir values and the
     paintdotnet.exe App Paths entry).
  4. Common installation folders under Program Files, Program Files (x86), and LocalAppData.

A candidate is accepted only when it contains PaintDotNet.Primitives.dll. The resolved
directory is written to stdout so it can be captured by a caller, for example:
  $env:PaintDotNetRuntimeDir = & .\scripts\Find-PaintDotNet.ps1

.PARAMETER PaintDotNetDir
Optional explicit Paint.NET directory to validate and return.

.EXAMPLE
.\scripts\Find-PaintDotNet.ps1
#>
[CmdletBinding()]
param(
  [string]$PaintDotNetDir
)

$ErrorActionPreference = 'Stop'

function Resolve-PaintDotNetDirectory {
  param([string]$Candidate)

  if ([string]::IsNullOrWhiteSpace($Candidate)) {
    return $null
  }

  $expanded = [Environment]::ExpandEnvironmentVariables($Candidate.Trim().Trim('"'))
  if (-not (Test-Path -LiteralPath $expanded -PathType Container)) {
    return $null
  }

  if (-not (Test-Path -LiteralPath (Join-Path $expanded 'PaintDotNet.Primitives.dll') -PathType Leaf)) {
    return $null
  }

  return (Resolve-Path -LiteralPath $expanded).Path.TrimEnd('\', '/')
}

function Resolve-PaintDotNetExecutableDirectory {
  param([string]$Candidate)

  if ([string]::IsNullOrWhiteSpace($Candidate)) {
    return $null
  }

  $expanded = [Environment]::ExpandEnvironmentVariables($Candidate.Trim().Trim('"'))
  # Uninstall/App Paths values can be quoted or include an icon index.
  if ($expanded.StartsWith('"')) {
    $closingQuote = $expanded.IndexOf('"', 1)
    if ($closingQuote -gt 0) {
      $expanded = $expanded.Substring(1, $closingQuote - 1)
    }
  } else {
    $comma = $expanded.IndexOf(',')
    if ($comma -gt 0) {
      $expanded = $expanded.Substring(0, $comma)
    }
  }

  if (Test-Path -LiteralPath $expanded -PathType Leaf) {
    return (Split-Path -Parent $expanded).TrimEnd('\', '/')
  }

  return $null
}

function Get-RegistryValue {
  param(
    [ValidateSet('HKLM', 'HKCU')]
    [string]$Hive,
    [string]$SubKey,
    [string]$ValueName
  )

  $root = if ($Hive -eq 'HKLM') {
    [Microsoft.Win32.Registry]::LocalMachine
  } else {
    [Microsoft.Win32.Registry]::CurrentUser
  }

  $key = $null
  try {
    $key = $root.OpenSubKey($SubKey)
    if ($null -eq $key) {
      return $null
    }
    return [string]$key.GetValue($ValueName)
  } catch {
    return $null
  } finally {
    if ($null -ne $key) {
      $key.Close()
    }
  }
}

if (-not [string]::IsNullOrWhiteSpace($PaintDotNetDir)) {
  $explicit = Resolve-PaintDotNetDirectory $PaintDotNetDir
  if ($null -eq $explicit) {
    Write-Error "Paint.NET directory '$PaintDotNetDir' does not exist or does not contain PaintDotNet.Primitives.dll." -ErrorAction Continue
    exit 1
  }
  Write-Output $explicit
  exit 0
}

$candidates = New-Object System.Collections.Generic.List[string]

foreach ($environmentName in @('PaintDotNetRuntimeDir', 'PAINTDOTNET_DIR')) {
  $value = [Environment]::GetEnvironmentVariable($environmentName)
  if (-not [string]::IsNullOrWhiteSpace($value)) {
    $candidates.Add($value)
  }
}

$registryValues = @(
  @('HKLM', 'SOFTWARE\paint.net', 'TARGETDIR'),
  @('HKLM', 'SOFTWARE\WOW6432Node\paint.net', 'TARGETDIR'),
  @('HKLM', 'SOFTWARE\paint.net', 'InstallDir'),
  @('HKLM', 'SOFTWARE\paint.net', 'InstallLocation'),
  @('HKCU', 'SOFTWARE\paint.net', 'TARGETDIR'),
  @('HKCU', 'SOFTWARE\paint.net', 'InstallDir'),
  @('HKCU', 'SOFTWARE\paint.net', 'InstallLocation'),
  @('HKLM', 'SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\paintdotnet.exe', ''),
  @('HKLM', 'SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\App Paths\paintdotnet.exe', ''),
  @('HKCU', 'SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\paintdotnet.exe', '')
)

foreach ($entry in $registryValues) {
  $value = Get-RegistryValue -Hive $entry[0] -SubKey $entry[1] -ValueName $entry[2]
  if (-not [string]::IsNullOrWhiteSpace($value)) {
    $candidates.Add($value)
  }
}

$programFiles = [Environment]::GetEnvironmentVariable('ProgramFiles')
$programFilesX86 = [Environment]::GetEnvironmentVariable('ProgramFiles(x86)')
$localAppData = [Environment]::GetEnvironmentVariable('LOCALAPPDATA')
foreach ($root in @($programFiles, $programFilesX86, $localAppData)) {
  if (-not [string]::IsNullOrWhiteSpace($root)) {
    $candidates.Add((Join-Path $root 'paint.net'))
  }
}

$seen = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
foreach ($candidate in $candidates) {
  $resolved = Resolve-PaintDotNetDirectory $candidate
  if ($null -eq $resolved) {
    $executableDirectory = Resolve-PaintDotNetExecutableDirectory $candidate
    if ($null -ne $executableDirectory) {
      $resolved = Resolve-PaintDotNetDirectory $executableDirectory
    }
  }

  if ($null -ne $resolved -and $seen.Add($resolved)) {
    Write-Output $resolved
    exit 0
  }
}

Write-Error "Could not locate a Paint.NET installation containing PaintDotNet.Primitives.dll. Pass -PaintDotNetDir or set PaintDotNetRuntimeDir." -ErrorAction Continue
exit 1
