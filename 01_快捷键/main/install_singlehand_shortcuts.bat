@echo off
setlocal enabledelayedexpansion

set "MODE=left"
set "PGP_PATH="
set "SUPPORT_DIR="

:parse_args
if "%~1"=="" goto args_done
if /i "%~1"=="-ll" (
  set "MODE=left"
  shift
  goto parse_args
)
if /i "%~1"=="-rr" (
  set "MODE=right"
  shift
  goto parse_args
)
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
if /i "%~1"=="-h" goto usage
if /i "%~1"=="--help" goto usage
echo [WARN] Unknown argument: %~1
shift
goto parse_args

:args_done
set "SCRIPT_DIR=%~dp0"
set "LISP_SOURCE=%SCRIPT_DIR%lisp\custom_cmd.lsp"

if /i "%MODE%"=="right" (
  set "TEMPLATE=%SCRIPT_DIR%templates\acad_right.pgp"
) else (
  set "TEMPLATE=%SCRIPT_DIR%templates\acad_left.pgp"
)

if not exist "%TEMPLATE%" (
  echo [ERROR] Template not found: %TEMPLATE%
  exit /b 1
)

if not exist "%LISP_SOURCE%" (
  echo [ERROR] AutoLISP file not found: %LISP_SOURCE%
  exit /b 1
)

if "%PGP_PATH%"=="" (
  for /f "delims=" %%i in ('powershell -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference='Stop'; $roots = Get-ChildItem -Path (Join-Path $env:APPDATA 'Autodesk') -Directory -ErrorAction SilentlyContinue | Where-Object { $_.Name -like 'AutoCAD*' }; $hits = @(); foreach ($r in $roots) { $hits += Get-ChildItem -Path $r.FullName -Recurse -Filter 'acad.pgp' -File -ErrorAction SilentlyContinue }; if ($hits.Count -gt 0) { $hits | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName }"') do (
    set "PGP_PATH=%%i"
  )
)

if "%PGP_PATH%"=="" (
  echo [ERROR] Could not find acad.pgp automatically. Provide it with --pgp "path\to\acad.pgp"
  exit /b 1
)

if not exist "%PGP_PATH%" (
  echo [ERROR] acad.pgp not found: %PGP_PATH%
  exit /b 1
)

if "%SUPPORT_DIR%"=="" (
  for /f "delims=" %%i in ('powershell -NoProfile -ExecutionPolicy Bypass -Command "Split-Path -Parent '%PGP_PATH%'"') do (
    set "SUPPORT_DIR=%%i"
  )
)

echo [INFO] Mode        : %MODE%
echo [INFO] acad.pgp    : %PGP_PATH%
echo [INFO] Support dir : %SUPPORT_DIR%

for /f "delims=" %%i in ('powershell -NoProfile -ExecutionPolicy Bypass -Command "Get-Date -Format yyyyMMdd_HHmmss"') do set "TS=%%i"
copy /y "%PGP_PATH%" "%PGP_PATH%.bak_%TS%" >nul
if errorlevel 1 (
  echo [ERROR] Failed to backup acad.pgp
  exit /b 1
)

powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$ErrorActionPreference='Stop'; " ^
  "$pgp = '%PGP_PATH%'; " ^
  "$template = '%TEMPLATE%'; " ^
  "$content = Get-Content -Raw -Path $pgp; " ^
  "$content = [regex]::Replace($content, '(?ms)^; >>> SINGLEHAND_SHORTCUTS START .*?^; <<< SINGLEHAND_SHORTCUTS END .*?(\r?\n)?', ''); " ^
  "$block = Get-Content -Raw -Path $template; " ^
  "$newContent = $content.TrimEnd() + [Environment]::NewLine + [Environment]::NewLine + $block.Trim() + [Environment]::NewLine; " ^
  "Set-Content -Path $pgp -Value $newContent -Encoding Ascii"
if errorlevel 1 (
  echo [ERROR] Failed to patch acad.pgp
  exit /b 1
)

copy /y "%LISP_SOURCE%" "%SUPPORT_DIR%\custom_cmd.lsp" >nul
if errorlevel 1 (
  echo [ERROR] Failed to copy custom_cmd.lsp to support dir
  exit /b 1
)

set "ACADDOC=%SUPPORT_DIR%\acaddoc.lsp"
powershell -NoProfile -ExecutionPolicy Bypass -Command ^
  "$ErrorActionPreference='Stop'; " ^
  "$acaddoc = '%ACADDOC%'; " ^
  "$line = '(if (not c:KH) (load \"custom_cmd.lsp\"))'; " ^
  "if (-not (Test-Path $acaddoc)) { Set-Content -Path $acaddoc -Value $line -Encoding Ascii; exit 0 }; " ^
  "$existing = Get-Content -Raw -Path $acaddoc; " ^
  "if ($existing -notmatch 'custom_cmd\.lsp') { Add-Content -Path $acaddoc -Value $line -Encoding Ascii }"
if errorlevel 1 (
  echo [ERROR] Failed to update acaddoc.lsp
  exit /b 1
)

echo [OK] Installation complete.
echo [NEXT] Start AutoCAD and run REINIT, then check PGP File.
exit /b 0

:usage
echo Usage:
echo   install_singlehand_shortcuts.bat [-ll ^| -rr] [--pgp "C:\path\acad.pgp"] [--support "C:\path\Support"]
echo.
echo Modes:
echo   -ll   Install LEFT mode (default)
echo   -rr   Install RIGHT mode
echo.
echo Examples:
echo   install_singlehand_shortcuts.bat
echo   install_singlehand_shortcuts.bat -rr
echo   install_singlehand_shortcuts.bat -ll --pgp "C:\Users\name\AppData\Roaming\Autodesk\...\Support\acad.pgp"
exit /b 0
