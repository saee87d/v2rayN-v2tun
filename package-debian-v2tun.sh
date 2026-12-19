#!/usr/bin/env bash
# Build a Debian/Ubuntu/Kali compatible .deb package of v2rayN · v2 Tun UI (Avalonia).
# Usage: ./package-debian-v2tun.sh [--arch x64|arm64|all] [--version 7.25.4+v2tun1]
#                                  [--cores-from DIR | --cores-zip FILE] [--output DIR]
set -euo pipefail

REPO="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
ARCH_ARG=""
VERSION="7.25.4+v2tun1"
OUTPUT_DIR="$REPO/dist"
CORES_FROM=""
CORES_ZIP="${CORES_ZIP:-}"
DOTNET_BIN="${DOTNET:-}"
PKG_NAME="v2rayn-v2tun"
INSTALL_DIR="/opt/v2rayN-v2Tun"

die() { echo "ERROR: $*" >&2; exit 1; }

while [[ $# -gt 0 ]]; do
  case "$1" in
    --arch)       ARCH_ARG="${2:-}"; shift 2 ;;
    --version)    VERSION="${2:-}"; shift 2 ;;
    --output)     OUTPUT_DIR="${2:-}"; shift 2 ;;
    --cores-from) CORES_FROM="${2:-}"; shift 2 ;;
    --cores-zip)  CORES_ZIP="${2:-}"; shift 2 ;;
    -h|--help)
      cat <<EOF
Usage: $0 [options]

  --arch x64|arm64|all     Target architecture (default: host x64/arm64)
  --version VER            Debian package version (default: 7.25.4+v2tun1)
  --output DIR             Output directory (default: $REPO/dist)
  --cores-from DIR         Copy cores/geo data from DIR/bin
  --cores-zip FILE         Extract cores from a v2rayN core bundle zip
  -h, --help               Show this help
EOF
      exit 0 ;;
    *) die "Unknown argument: $1 (use --help)" ;;
  esac
done

# Detect host architecture
HOST_ARCH="$(uname -m)"
case "$HOST_ARCH" in
  x86_64)  DEFAULT_ARCH="x64" ;;
  aarch64) DEFAULT_ARCH="arm64" ;;
  *) die "Unsupported host architecture: $HOST_ARCH (x86_64/aarch64 only)" ;;
esac

if [[ -z "$ARCH_ARG" ]]; then
  ARCH_ARG="$DEFAULT_ARCH"
fi

for tool in dpkg-deb dpkg-architecture curl unzip find sed; do
  command -v "$tool" >/dev/null 2>&1 || die "Missing required tool: $tool"
done

if [[ -z "$DOTNET_BIN" ]]; then
  if command -v dotnet >/dev/null 2>&1; then
    DOTNET_BIN="$(command -v dotnet)"
  elif [[ -x "$HOME/.dotnet/dotnet" ]]; then
    DOTNET_BIN="$HOME/.dotnet/dotnet"
  else
    die "dotnet not found. Install the .NET 10 SDK (10.0.1xx+) or pass DOTNET=/path/to/dotnet."
  fi
fi
export DOTNET_ROOT="${DOTNET_ROOT:-$(dirname "$(dirname "$DOTNET_BIN")")}"
export DOTNET_CLI_TELEMETRY_OPTOUT=1

"$DOTNET_BIN" --version >/dev/null 2>&1 || die "dotnet is not runnable: $DOTNET_BIN"

mapfile -t TARGETS < <(
  case "$ARCH_ARG" in
    all) printf '%s\n' x64 arm64 ;;
    x64|amd64) printf '%s\n' x64 ;;
    arm64|aarch64) printf '%s\n' arm64 ;;
    *) die "Unknown --arch '$ARCH_ARG' (use x64|arm64|all)" ;;
  esac
)
[[ "${#TARGETS[@]}" -gt 0 ]] || die "No targets selected"

mkdir -p "$OUTPUT_DIR"
OUTPUT_DIR="$(cd -- "$OUTPUT_DIR" && pwd)"

fetch_cores_bundle() {
  local rid="$1" dest="$2"
  local file
  case "$rid" in
    linux-x64)   file="v2rayN-linux-64.zip" ;;
    linux-arm64) file="v2rayN-linux-arm64.zip" ;;
    *) die "Unsupported RID for core bundle: $rid" ;;
  esac

  local tmp
  tmp="$(mktemp -d)"

  if [[ -n "$CORES_ZIP" ]]; then
    [[ -f "$CORES_ZIP" ]] || die "Core bundle zip not found: $CORES_ZIP"
    unzip -q "$CORES_ZIP" -d "$tmp" || die "Failed to unpack $CORES_ZIP"
  else
    local url="https://raw.githubusercontent.com/2dust/v2rayN-core-bin/refs/heads/master/$file"
    echo "[+] Downloading core bundle: $url"
    curl -fL --retry 3 "$url" -o "$tmp/cores.zip" || die "Core bundle download failed: $url"
    unzip -q "$tmp/cores.zip" -d "$tmp" || die "Failed to unpack core bundle"
  fi

  local src_bin
  src_bin="$(find "$tmp" -maxdepth 3 -type d -name bin | head -n1 || true)"
  [[ -n "$src_bin" ]] || { rm -rf "$tmp"; die "No bin/ directory inside core bundle"; }
  mkdir -p "$dest"
  cp -a "$src_bin/." "$dest/"
  rm -rf "$tmp"
}

write_launcher() {
  local stage="$1"
  install -m 755 /dev/stdin "$stage/usr/bin/v2rayn-v2tun" <<'EOF'
#!/usr/bin/env bash
set -euo pipefail
DIR="/opt/v2rayN-v2Tun"
cd "$DIR"
exec "$DIR/v2rayN" "$@"
EOF
}

write_desktop_file() {
  local stage="$1"
  cat > "$stage/usr/share/applications/v2rayn-v2tun.desktop" <<'EOF'
[Desktop Entry]
Type=Application
Name=v2rayN (v2 Tun UI)
Name[fa]=v2rayN (رابط v2 Tun)
Comment=Dark v2 Tun style VPN & proxy client (Xray, sing-box, mihomo)
Comment[fa]=کلاینت VPN و پروکسی با رابط کاربری v2 Tun (Xray، sing-box و mihomo)
Exec=v2rayn-v2tun
Icon=v2rayn-v2tun
Terminal=false
Categories=Network;
StartupNotify=true
StartupWMClass=v2rayN
EOF
  chmod 644 "$stage/usr/share/applications/v2rayn-v2tun.desktop"
}

write_maintainer_scripts() {
  local debian_dir="$1"
  install -m 755 /dev/stdin "$debian_dir/postinst" <<'EOF'
#!/bin/sh
set -e
update-desktop-database /usr/share/applications >/dev/null 2>&1 || true
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
  gtk-update-icon-cache -f /usr/share/icons/hicolor >/dev/null 2>&1 || true
fi
exit 0
EOF
  install -m 755 /dev/stdin "$debian_dir/postrm" <<'EOF'
#!/bin/sh
set -e
update-desktop-database /usr/share/applications >/dev/null 2>&1 || true
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
  gtk-update-icon-cache -f /usr/share/icons/hicolor >/dev/null 2>&1 || true
fi
exit 0
EOF
}

build_target() {
  local short="$1" rid deb_arch
  case "$short" in
    x64)   rid="linux-x64";   deb_arch="amd64" ;;
    arm64) rid="linux-arm64"; deb_arch="arm64" ;;
  esac

  echo ""
  echo "[*] Building $PKG_NAME $VERSION for $deb_arch ($rid)"

  local pubdir="$REPO/build/linux/$rid"
  rm -rf "$pubdir"
  mkdir -p "$pubdir"
  "$DOTNET_BIN" publish "$REPO/v2rayN/v2rayN.Desktop/v2rayN.Desktop.csproj" \
    -c Release -r "$rid" \
    -p:PublishSingleFile=false \
    -p:SelfContained=true \
    -o "$pubdir"
  [[ -x "$pubdir/v2rayN" ]] || die "Published executable not found: $pubdir/v2rayN"

  local workdir stage debian_dir
  workdir="$(mktemp -d)"
  stage="$workdir/${PKG_NAME}_${VERSION}_${deb_arch}"
  debian_dir="$stage/DEBIAN"
  mkdir -p "$stage$INSTALL_DIR" "$stage/usr/bin" "$stage/usr/share/applications" \
           "$stage/usr/share/icons/hicolor/256x256/apps" "$debian_dir"

  cp -a "$pubdir/." "$stage$INSTALL_DIR/"
  rm -f "$stage$INSTALL_DIR/NotStoreConfigHere.txt"
  # Marker: installed copy keeps user data in ~/.local/share/v2rayN
  : > "$stage$INSTALL_DIR/NotStoreConfigHere.txt"

  echo "[+] Preparing runtime cores in $INSTALL_DIR/bin"
  if [[ -n "$CORES_FROM" ]]; then
    [[ -d "$CORES_FROM/bin" ]] || die "bin folder not found under '$CORES_FROM'"
    mkdir -p "$stage$INSTALL_DIR/bin"
    cp -a "$CORES_FROM/bin/." "$stage$INSTALL_DIR/bin/"
  else
    fetch_cores_bundle "$rid" "$stage$INSTALL_DIR/bin"
  fi

  local icon="$REPO/v2rayN/v2rayN.Desktop/v2rayN.png"
  [[ -f "$icon" ]] && cp "$icon" "$stage/usr/share/icons/hicolor/256x256/apps/v2rayn-v2tun.png"

  write_launcher "$stage"
  write_desktop_file "$stage"
  write_maintainer_scripts "$debian_dir"

  # Permissions
  find "$stage$INSTALL_DIR" -type d -exec chmod 0755 {} +
  find "$stage$INSTALL_DIR" -type f -exec chmod 0644 {} +
  chmod 0755 "$stage$INSTALL_DIR/v2rayN"
  for exe in xray/xray sing_box/sing-box mihomo/mihomo; do
    [[ -f "$stage$INSTALL_DIR/bin/$exe" ]] && chmod 0755 "$stage$INSTALL_DIR/bin/$exe"
  done
  [[ -f "$stage$INSTALL_DIR/bin/sing_box/libcronet.so" ]] && chmod 0644 "$stage$INSTALL_DIR/bin/sing_box/libcronet.so"

  # Dependencies: compute ELF shlibs then add runtime (dlopen) deps
  local multiarch sys_libdir sys_usrlibdir
  multiarch="$(dpkg-architecture -a"$deb_arch" -qDEB_HOST_MULTIARCH)"
  sys_libdir="/lib/$multiarch"
  sys_usrlibdir="/usr/lib/$multiarch"
  : > "$debian_dir/substvars"

  local -a elf_files=()
  while IFS= read -r f; do
    [[ -n "$f" ]] && elf_files+=("$f")
  done < <(find "$stage$INSTALL_DIR" -type f \( -name "*.so*" -o -perm -111 \) ! -name 'libcoreclrtraceptprovider.so' ! -name '*.png')

  if [[ "${#elf_files[@]}" -gt 0 ]] && command -v dpkg-shlibdeps >/dev/null 2>&1; then
    (
      cd "$workdir"
      dpkg-shlibdeps \
        -l"$stage$INSTALL_DIR" \
        -l"$sys_libdir" \
        -l"$sys_usrlibdir" \
        -T"$debian_dir/substvars" \
        "${elf_files[@]}"
    ) >/dev/null 2>&1 || true
  fi

  local shlibs_depends=""
  if [[ -f "$debian_dir/substvars" ]]; then
    shlibs_depends="$(sed -n 's/^shlibs:Depends=//p' "$debian_dir/substvars" | head -n1 || true)"
    shlibs_depends="$(echo "$shlibs_depends" \
      | sed -E 's/ *\([^)]*\)//g' \
      | sed -E 's/ *, */, /g' \
      | sed -E 's/^, *//; s/, *$//')"
  fi

  local extra_depends="libicu78 | libicu76 | libicu74 | libicu72 | libicu70, libssl3t64 | libssl3, libstdc++6, libgcc-s1, zlib1g, libexpat1, libbz2-1.0, libbrotli1, libpng16-16t64 | libpng16-16, fontconfig, libfontconfig1, libfreetype6, libx11-6, libxext6, libxfixes3, libxrandr2, libxi6, libxcursor1, libxrender1, libxkbcommon0, libxkbcommon-x11-0, libxcb1, libxcb-cursor0, libsm6, libice6, libgl1, desktop-file-utils, xdg-utils, bash, coreutils"

  local final_depends="$extra_depends"
  if [[ -n "$shlibs_depends" ]]; then
    final_depends="$shlibs_depends, $extra_depends"
  fi

  local installed_size
  installed_size="$(du -sk "$stage$INSTALL_DIR" | cut -f1)"

  cat > "$debian_dir/control" <<EOF
Package: $PKG_NAME
Version: $VERSION
Architecture: $deb_arch
Maintainer: SAEED.S.M <https://github.com/saee87d/v2rayN-v2tun>
Homepage: https://github.com/saee87d/v2rayN-v2tun
Section: net
Priority: optional
Installed-Size: $installed_size
Depends: $final_depends
Description: v2rayN · v2 Tun UI (Avalonia) client for Debian/Ubuntu Linux
 Dark v2 Tun style desktop VPN and proxy client built on v2rayN 7.25.4
 with the Avalonia cross-platform UI.
 .
 Includes Xray, sing-box and mihomo cores and geo rule databases.
 Supports VLESS, VMess, Shadowsocks, Trojan, Hysteria2, TUIC, WireGuard,
 SOCKS, HTTP, AnyTLS, Naive, subscriptions, routing, DNS, System Proxy
 and TUN mode.
EOF

  local deb_out="$OUTPUT_DIR/${PKG_NAME}_${VERSION}_${deb_arch}.deb"
  dpkg-deb --root-owner-group --build "$stage" "$deb_out" >/dev/null
  rm -rf "$workdir"

  echo "[OK] Package created: $deb_out"
  echo "     Size: $(du -h "$deb_out" | cut -f1)"
  BUILT_DEBS+=("$deb_out")
}

BUILT_DEBS=()
for t in "${TARGETS[@]}"; do
  build_target "$t"
done

echo ""
echo "================ Build Summary ================="
for pkg in "${BUILT_DEBS[@]}"; do
  echo "  $pkg"
done
echo "Install with: sudo apt install ./<package>.deb"
echo "==============================================="
