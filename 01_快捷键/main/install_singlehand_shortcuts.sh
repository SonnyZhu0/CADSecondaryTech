#!/usr/bin/env bash
set -euo pipefail

MODE="left"
PGP_PATH=""
SUPPORT_DIR=""

usage() {
  echo "Usage: ./install_singlehand_shortcuts.sh [-ll|-rr] [--pgp /path/to/acad.pgp] [--support /path/to/Support]"
  echo ""
  echo "Modes:"
  echo "  -ll    Install LEFT mode (default)"
  echo "  -rr    Install RIGHT mode"
}

while [[ $# -gt 0 ]]; do
  case "$1" in
    -ll)
      MODE="left"
      shift
      ;;
    -rr)
      MODE="right"
      shift
      ;;
    --pgp)
      PGP_PATH="$2"
      shift 2
      ;;
    --support)
      SUPPORT_DIR="$2"
      shift 2
      ;;
    -h|--help)
      usage
      exit 0
      ;;
    *)
      echo "[WARN] Unknown argument: $1"
      shift
      ;;
  esac
done

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
LISP_SOURCE="$SCRIPT_DIR/lisp/custom_cmd.lsp"

if [[ "$MODE" == "right" ]]; then
  TEMPLATE="$SCRIPT_DIR/templates/acad_right.pgp"
else
  TEMPLATE="$SCRIPT_DIR/templates/acad_left.pgp"
fi

if [[ ! -f "$TEMPLATE" ]]; then
  echo "[ERROR] Template not found: $TEMPLATE"
  exit 1
fi

if [[ ! -f "$LISP_SOURCE" ]]; then
  echo "[ERROR] AutoLISP file not found: $LISP_SOURCE"
  exit 1
fi

if [[ -z "$PGP_PATH" ]]; then
  CANDIDATES=(
    "$HOME/.config/Autodesk"
    "$HOME/Autodesk"
    "$HOME/AppData/Roaming/Autodesk"
  )

  for base in "${CANDIDATES[@]}"; do
    if [[ -d "$base" ]]; then
      found="$(find "$base" -type f -name acad.pgp 2>/dev/null | head -n 1 || true)"
      if [[ -n "$found" ]]; then
        PGP_PATH="$found"
        break
      fi
    fi
  done
fi

if [[ -z "$PGP_PATH" ]]; then
  echo "[ERROR] Could not find acad.pgp automatically. Use --pgp /path/to/acad.pgp"
  exit 1
fi

if [[ ! -f "$PGP_PATH" ]]; then
  echo "[ERROR] acad.pgp not found: $PGP_PATH"
  exit 1
fi

if [[ -z "$SUPPORT_DIR" ]]; then
  SUPPORT_DIR="$(dirname "$PGP_PATH")"
fi

echo "[INFO] Mode        : $MODE"
echo "[INFO] acad.pgp    : $PGP_PATH"
echo "[INFO] Support dir : $SUPPORT_DIR"

TS="$(date +%Y%m%d_%H%M%S)"
cp "$PGP_PATH" "$PGP_PATH.bak_$TS"

TMP_FILE="$(mktemp)"
awk '
  BEGIN { skip=0 }
  /^; >>> SINGLEHAND_SHORTCUTS START / { skip=1; next }
  /^; <<< SINGLEHAND_SHORTCUTS END / { skip=0; next }
  skip==0 { print }
' "$PGP_PATH" > "$TMP_FILE"

{
  echo ""
  cat "$TEMPLATE"
  echo ""
} >> "$TMP_FILE"

cp "$TMP_FILE" "$PGP_PATH"
rm -f "$TMP_FILE"

cp "$LISP_SOURCE" "$SUPPORT_DIR/custom_cmd.lsp"

ACADDOC="$SUPPORT_DIR/acaddoc.lsp"
LOAD_LINE='(if (not c:KH) (load "custom_cmd.lsp"))'
if [[ ! -f "$ACADDOC" ]]; then
  echo "$LOAD_LINE" > "$ACADDOC"
else
  if ! grep -q "custom_cmd.lsp" "$ACADDOC"; then
    echo "$LOAD_LINE" >> "$ACADDOC"
  fi
fi

echo "[OK] Installation complete."
echo "[NEXT] Start AutoCAD and run REINIT, then check PGP File."
