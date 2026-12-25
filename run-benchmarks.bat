@echo off
setlocal

set "REPO_ROOT=%~dp0"
if "%REPO_ROOT:~-1%"=="\" set "REPO_ROOT=%REPO_ROOT:~0,-1%"
set "FIND_SCRIPT=%REPO_ROOT%\scripts\Find-PaintDotNet.ps1"
set "BENCH_PROJECT=%REPO_ROOT%\catiqueue.PaintDotNet.Toolkit.Benchmarks\catiqueue.PaintDotNet.Toolkit.Benchmarks.csproj"

if not exist "%FIND_SCRIPT%" (
  echo Find-PaintDotNet.ps1 not found at "%FIND_SCRIPT%".
  exit /b 1
)

if not exist "%BENCH_PROJECT%" (
  echo Benchmark project not found at "%BENCH_PROJECT%".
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
  dotnet run --project "%BENCH_PROJECT%" -c Release -- --filter "*"
) else (
  dotnet run --project "%BENCH_PROJECT%" -c Release -- %*
)
exit /b %ERRORLEVEL%
