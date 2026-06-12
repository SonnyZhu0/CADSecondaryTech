@echo off
setlocal enabledelayedexpansion

set "PGP_PATH="
set "SUPPORT_DIR="
set "FORCE_MODE="

:parse_args
if "%~1"=="" goto args_done
if /i "%~1"=="--pgp" (
  set "PGP_PATH=%~2"
  shift
  shift
  goto parse_args
)
if /i "%~1"=="--support" (
  set "SUPPORT_DIR=%~2"
  shift
  shift
  goto parse_args
)
if /i "%~1"=="--to-left" (
  set "FORCE_MODE=left"
  shift
  goto parse_args
)
if /i "%~1"=="--to-right" (
  set "FORCE_MODE=right"
  shift
  goto parse_args
)
if /i "%~1"=="-h" goto usage
if /i "%~1"=="--help" goto usage
echo [WARN] Unknown argument: %~1
shift
goto parse_args

:args_done
set "SCRIPT_DIR=%~dp0"
set "INSTALLER=%SCRIPT_DIR%install_singlehand_shortcuts.bat"

if not exist "%INSTALLER%" (
  echo [ERROR] Installer not found: %INSTALLER%
  exit /b 1
)

if "%PGP_PATH%"=="" (
  for /f "delims=" %%i in ('powershell -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference='Stop'; $roots = Get-ChildItem -Path (Join-Path $env:APPDATA 'Autodesk') -Directory -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'AutoCAD*' }; $hits = @(); foreach ($r in $roots) { $hits += Get-ChildItem -Path $r.FullName -Recurse -Filter 'acad.pgp' -File -ErrorAction SilentlyContinue }; if ($hits.Count -gt 0) { $hits | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName }"') do (
    set "PGP_PATH=%%i"
  )
)

if "%PGP_PATH%"=="" (
  echo [ERROR] Could not find acad.pgp automatically. Provide --pgp "path\to\acad.pgp"
  exit /b 1
)

if not exist "%PGP_PATH%" (
  echo [ERROR] acad.pgp not found: %PGP_PATH%
  exit /b 1
)

if "%FORCE_MODE%"=="" (
  set "CURRENT_MODE=unknown"
  powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "$ErrorActionPreference='Stop'; " ^
    "$pgp = '%PGP_PATH%'; " ^
    "$raw = Get-Content -Raw -Path $pgp; " ^
    "if ($raw -match '; >>> SINGLEHAND_SHORTCUTS START \(LEFT\)') { exit 11 }; " ^
    "if ($raw -match '; >>> SINGLEHAND_SHORTCUTS START \(RIGHT\)') { exit 22 }; " ^
    "exit 0"

  if %errorlevel%==11 (
    set "CURRENT_MODE=left"
    set "TARGET_MODE=right"
  ) else if %errorlevel%==22 (
    set "CURRENT_MODE=right"
    set "TARGET_MODE=left"
  ) else (
    set "CURRENT_MODE=none"
    set "TARGET_MODE=left"
  )
) else (
  set "CURRENT_MODE=forced"
  set "TARGET_MODE=%FORCE_MODE%"
)

echo [INFO] acad.pgp      : %PGP_PATH%
echo [INFO] current mode  : %CURRENT_MODE%
echo [INFO] target mode   : %TARGET_MODE%

set "MODE_ARG=-ll"
if /i "%TARGET_MODE%"=="right" set "MODE_ARG=-rr"

set "CMD_ARGS=%MODE_ARG%"
if not "%PGP_PATH%"=="" set "CMD_ARGS=%CMD_ARGS% --pgp "%PGP_PATH%""
if not "%SUPPORT_DIR%"=="" set "CMD_ARGS=%CMD_ARGS% --support "%SUPPORT_DIR%""

echo [INFO] invoking installer...
call "%INSTALLER%" %CMD_ARGS%
if errorlevel 1 (
  echo [ERROR] Switch failed.
  exit /b 1
)

echo [OK] Switch complete. Active mode: %TARGET_MODE%
echo [NEXT] Open AutoCAD, run REINIT, and enable PGP File.
exit /b 0

:usage
echo Usage:
echo   switch_mode.bat [--pgp "C:\path\acad.pgp"] [--support "C:\path\Support"] [--to-left ^| --to-right]
echo.
echo Behavior:
echo   1) Auto-detect current managed mode from acad.pgp block marker.
echo   2) If LEFT -^> switch to RIGHT; if RIGHT -^> switch to LEFT.
echo   3) If no managed block found, default target is LEFT.
echo.
echo Optional force:
echo   --to-left    Force install left mode
echo   --to-right   Force install right mode
exit /b 0
