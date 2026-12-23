@echo off
rem Runs deploy-release.ps1 with PowerShell execution policy bypassed for this invocation.
setlocal
set "SCRIPT=%~dp0deploy-release.ps1"
if not exist "%SCRIPT%" (
  echo PowerShell script not found: "%SCRIPT%"
  exit /b 1
)
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT%" %*
exit /b %ERRORLEVEL%
