<#
.SYNOPSIS
Verifies the merged Release example plugin DLL produced by ILLink/ILRepack.

.DESCRIPTION
Runs a small .NET file-based verifier against the merged plugin DLL and Paint.NET runtime:
checks generated PluginSupportInfo attributes, constructs each example plugin (exercising
expression-tree bindings), and verifies the merged output does not reference the toolkit
assembly or contain merged BCL types.

.PARAMETER PluginPath
Path to the merged Release example plugin DLL.

.PARAMETER PaintDotNetDir
Paint.NET installation directory used to resolve runtime assemblies.
#>
[CmdletBinding()]
param(
  [Parameter(Mandatory)][string]$PluginPath,
  [Parameter(Mandatory)][string]$PaintDotNetDir
)

$ErrorActionPreference = 'Stop'
$env:DOTNET_ReadyToRun = '0'
$PaintDotNetDir = $PaintDotNetDir.Trim().TrimEnd('\', '/')

$verifier = Join-Path $PSScriptRoot 'Verify-ReleasePlugin.cs'
if (-not (Test-Path -LiteralPath $verifier -PathType Leaf)) {
  throw "Verifier source not found: $verifier"
}
if (-not (Test-Path -LiteralPath $PluginPath -PathType Leaf)) {
  throw "Merged Release plugin not found: $PluginPath"
}
if (-not (Test-Path -LiteralPath $PaintDotNetDir -PathType Container)) {
  throw "Paint.NET directory not found: $PaintDotNetDir"
}

$tempDir = Join-Path ([IO.Path]::GetTempPath()) ("PaintDotNet.Toolkit.verify." + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tempDir -Force | Out-Null
try {
  $tempVerifier = Join-Path $tempDir 'Verify-ReleasePlugin.cs'
  Copy-Item -LiteralPath $verifier -Destination $tempVerifier
  & dotnet run $tempVerifier -- $PluginPath $PaintDotNetDir
  if ($LASTEXITCODE -ne 0) {
    throw "Release merged plugin smoke test failed with exit code $LASTEXITCODE."
  }
} finally {
  Remove-Item -LiteralPath $tempDir -Recurse -Force -ErrorAction SilentlyContinue
}
