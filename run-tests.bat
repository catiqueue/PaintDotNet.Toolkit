@echo off
setlocal

set "REPO_ROOT=%~dp0"
if "%REPO_ROOT:~-1%"=="\" set "REPO_ROOT=%REPO_ROOT:~0,-1%"
set "FIND_SCRIPT=%REPO_ROOT%\scripts\Find-PaintDotNet.ps1"
set "TEST_PROJECT=%REPO_ROOT%\catiqueue.PaintDotNet.Toolkit.Tests\catiqueue.PaintDotNet.Toolkit.Tests.csproj"

if not exist "%FIND_SCRIPT%" (
  echo Find-PaintDotNet.ps1 not found at "%FIND_SCRIPT%".
  exit /b 1
)

if not exist "%TEST_PROJECT%" (
  echo Test project not found at "%TEST_PROJECT%".
  exit /b 1
)

set "PaintDotNetRuntimeDir="
for /f "usebackq delims=" %%I in (`powershell -NoProfile -ExecutionPolicy Bypass -File "%FIND_SCRIPT%"`) do set "PaintDotNetRuntimeDir=%%I"

if not defined PaintDotNetRuntimeDir (
  echo Could not locate Paint.NET. Set PaintDotNetRuntimeDir or PAINTDOTNET_DIR to the Paint.NET install directory.
  exit /b 1
)

echo Using Paint.NET runtime directory: %PaintDotNetRuntimeDir%
set "DOTNET_ReadyToRun=0"

if "%~1"=="" (
  dotnet test "%TEST_PROJECT%" -c Debug
) else (
  dotnet test "%TEST_PROJECT%" -c Debug %*
)
exit /b %ERRORLEVEL%
