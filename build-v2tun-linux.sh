#!/usr/bin/env bash
# Build the v2rayN · v2 Tun UI (Avalonia) edition for Linux.
# Usage: ./build-v2tun-linux.sh [x64|arm64] [--cores-from <dir>] [--cores-zip <zip>]
set -euo pipefail

REPO="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
ARCH="x64"
CORES_FROM=""
CORES_ZIP="${CORES_ZIP:-}"
DOTNET_BIN="${DOTNET:-}"

while [[ $# -gt 0 ]]; do
  case "$1" in
    x64|amd64)   ARCH="x64"; shift ;;
    arm64|aarch64) ARCH="arm64"; shift ;;
    --cores-from) CORES_FROM="${2:-}"; shift 2 ;;
    --cores-zip)  CORES_ZIP="${2:-}"; shift 2 ;;
    -h|--help)
      cat <<EOF
Usage: $0 [x64|arm64] [--cores-from <dir>] [--cores-zip <zip>]

  x64|arm64          Target architecture (default: x64)
  --cores-from DIR   Copy runtime cores/geo data from DIR/bin
  --cores-zip FILE   Extract runtime cores from a v2rayN core bundle zip
  (without options the Linux core bundle is downloaded from 2dust/v2rayN-core-bin)
EOF
      exit 0 ;;
    *) echo "Unknown argument: $1" >&2; exit 1 ;;
  esac
done

case "$ARCH" in
  x64)   RID="linux-x64";   BUNDLE="v2rayN-linux-64.zip" ;;
  arm64) RID="linux-arm64"; BUNDLE="v2rayN-linux-arm64.zip" ;;
esac

if [[ -z "$DOTNET_BIN" ]]; then
  if command -v dotnet >/dev/null 2>&1; then
    DOTNET_BIN="$(command -v dotnet)"
  elif [[ -x "$HOME/.dotnet/dotnet" ]]; then
    DOTNET_BIN="$HOME/.dotnet/dotnet"
  else
    echo "dotnet not found. Install the .NET 10 SDK or pass DOTNET=/path/to/dotnet." >&2
    exit 1
  fi
fi

export DOTNET_ROOT="${DOTNET_ROOT:-$(dirname "$(dirname "$DOTNET_BIN")")}"
export DOTNET_CLI_TELEMETRY_OPTOUT=1

OUT="$REPO/run-linux/$RID"
rm -rf "$OUT"
mkdir -p "$OUT"

echo "[*] Publishing v2rayN.Desktop for $RID -> $OUT"
"$DOTNET_BIN" publish "$REPO/v2rayN/v2rayN.Desktop/v2rayN.Desktop.csproj" \
  -c Release -r "$RID" \
  -p:PublishSingleFile=false \
  -p:SelfContained=true \
  -o "$OUT"

if [[ -n "$CORES_FROM" ]]; then
  [[ -d "$CORES_FROM/bin" ]] || { echo "bin folder not found under '$CORES_FROM'." >&2; exit 1; }
  echo "[*] Copying runtime cores from $CORES_FROM/bin"
  mkdir -p "$OUT/bin"
  cp -a "$CORES_FROM/bin/." "$OUT/bin/"
elif [[ -n "$CORES_ZIP" ]]; then
  [[ -f "$CORES_ZIP" ]] || { echo "Core bundle zip not found: $CORES_ZIP" >&2; exit 1; }
  TMP="$(mktemp -d)"
  trap 'rm -rf "$TMP"' EXIT
  unzip -q "$CORES_ZIP" -d "$TMP"
  SRC_BIN="$(find "$TMP" -maxdepth 3 -type d -name bin | head -n1 || true)"
  [[ -n "$SRC_BIN" ]] || SRC_BIN="$TMP/bin"
  [[ -d "$SRC_BIN" ]] || { echo "No bin/ directory inside $CORES_ZIP" >&2; exit 1; }
  mkdir -p "$OUT/bin"
  cp -a "$SRC_BIN/." "$OUT/bin/"
else
  echo "[*] Downloading runtime cores bundle ($BUNDLE)"
  TMP="$(mktemp -d)"
  trap 'rm -rf "$TMP"' EXIT
  URL="https://raw.githubusercontent.com/2dust/v2rayN-core-bin/refs/heads/master/$BUNDLE"
  curl -fL --retry 3 "$URL" -o "$TMP/cores.zip"
  unzip -q "$TMP/cores.zip" -d "$TMP"
  SRC_BIN="$(find "$TMP" -maxdepth 3 -type d -name bin | head -n1 || true)"
  [[ -n "$SRC_BIN" ]] || { echo "No bin/ directory inside core bundle" >&2; exit 1; }
  mkdir -p "$OUT/bin"
  cp -a "$SRC_BIN/." "$OUT/bin/"
fi

chmod +x "$OUT/v2rayN" 2>/dev/null || true
for f in "$OUT/bin/xray/xray" "$OUT/bin/sing_box/sing-box" "$OUT/bin/mihomo/mihomo"; do
  [[ -f "$f" ]] && chmod +x "$f"
done

echo "[OK] Build ready: $OUT"
echo "     Run: cd \"$OUT\" && ./v2rayN"
