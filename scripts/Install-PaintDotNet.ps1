<#
.SYNOPSIS
Downloads and installs the latest Paint.NET MSI from the official release feed.

.DESCRIPTION
Used by CI workflows to provision the Paint.NET runtime required by the test and verification
steps. Downloads the official winmsi x64 release asset, verifies its SHA-256 digest from the
release metadata, and runs msiexec silently.

.PARAMETER Version
Optional release tag or version (for example 5.2.1 or v5.2.1). Defaults to the latest release.

.PARAMETER InstallDirectory
Optional expected installation directory to validate after installation. Defaults to the
directory discovered by scripts/Find-PaintDotNet.ps1.
#>
[CmdletBinding()]
param(
  [string]$Version,
  [string]$InstallDirectory
)

$ErrorActionPreference = 'Stop'

$headers = @{ 'User-Agent' = 'catiqueue-PaintDotNet-Toolkit-CI' }
$releaseUri = if ([string]::IsNullOrWhiteSpace($Version)) {
  'https://api.github.com/repos/paintdotnet/release/releases/latest'
} else {
  $tag = if ($Version.StartsWith('v', [StringComparison]::OrdinalIgnoreCase)) { $Version } else { "v$Version" }
  "https://api.github.com/repos/paintdotnet/release/releases/tags/$tag"
}
$release = Invoke-RestMethod -Uri $releaseUri -Headers $headers
$asset = $release.assets |
  Where-Object { $_.name -match '^paint\.net\..+\.winmsi\.x64\.zip$' } |
  Select-Object -First 1
if ($null -eq $asset) {
  throw "No Paint.NET winmsi x64 release asset was found for '$($release.tag_name)'."
}

$tempDirectory = Join-Path ([IO.Path]::GetTempPath()) ("PaintDotNet.install." + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tempDirectory -Force | Out-Null
try {
  $archivePath = Join-Path $tempDirectory $asset.name
  Write-Host "Downloading Paint.NET $($release.tag_name) from $($asset.browser_download_url) ..."
  Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $archivePath -Headers $headers -UseBasicParsing

  if ($asset.digest -and $asset.digest -like 'sha256:*') {
    $expected = $asset.digest.Substring('sha256:'.Length).ToLowerInvariant()
    $actual = (Get-FileHash -LiteralPath $archivePath -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($actual -ne $expected) {
      throw "Paint.NET installer checksum mismatch. Expected $expected, got $actual."
    }
  }

  $extractDirectory = Join-Path $tempDirectory 'extract'
  Expand-Archive -LiteralPath $archivePath -DestinationPath $extractDirectory -Force
  $msi = Get-ChildItem -LiteralPath $extractDirectory -Filter '*.msi' | Select-Object -First 1
  if ($null -eq $msi) {
    throw "No .msi installer was found in $($asset.name)."
  }

  $logPath = Join-Path $tempDirectory 'install.log'
  $arguments = "/i `"$($msi.FullName)`" /qn /norestart /l*v `"$logPath`""
  Write-Host "Installing Paint.NET $($release.tag_name) ..."
  $process = Start-Process -FilePath 'msiexec.exe' -ArgumentList $arguments -Wait -PassThru
  if ($process.ExitCode -notin @(0, 1641, 3010)) {
    throw "Paint.NET MSI installation failed with exit code $($process.ExitCode). Log: $logPath"
  }

  if ([string]::IsNullOrWhiteSpace($InstallDirectory)) {
    $findScript = Join-Path $PSScriptRoot 'Find-PaintDotNet.ps1'
    $InstallDirectory = ((& $findScript | Out-String).Trim()).TrimEnd('\', '/')
    if ($LASTEXITCODE -ne 0 -or [string]::IsNullOrWhiteSpace($InstallDirectory)) {
      throw 'Paint.NET was installed, but Find-PaintDotNet.ps1 could not locate the runtime.'
    }
  }
  if (-not (Test-Path -LiteralPath (Join-Path $InstallDirectory 'PaintDotNet.Primitives.dll') -PathType Leaf)) {
    throw "Paint.NET runtime was not found at '$InstallDirectory'."
  }
  Write-Host "Installed Paint.NET $($release.tag_name) at $InstallDirectory."
} finally {
  Remove-Item -LiteralPath $tempDirectory -Recurse -Force -ErrorAction SilentlyContinue
}
