<p align="center">
  <img src="v2rayN/v2rayN.Desktop/v2rayN.png" width="112" alt="v2rayN v2 Tun UI logo">
</p>

<h1 align="center">v2rayN · v2 Tun UI</h1>

<p align="center">
  <strong>A dark, streamlined v2 Tun-inspired VPN &amp; proxy client for Windows and Linux, built on the complete v2rayN 7.25.4 codebase.</strong>
</p>

<p align="center">
  <a href="https://github.com/saee87d/v2rayN-v2tun/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/saee87d/v2rayN-v2tun?style=flat-square"></a>
  <a href="https://github.com/saee87d/v2rayN-v2tun/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/saee87d/v2rayN-v2tun/total?style=flat-square"></a>
  <a href="LICENSE"><img alt="License: GPL-3.0" src="https://img.shields.io/badge/license-GPL--3.0-blue?style=flat-square"></a>
  <img alt="Platform: Windows 10/11 x64" src="https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D6?style=flat-square">
  <img alt="Platform: Debian/Ubuntu/Kali Linux x64" src="https://img.shields.io/badge/platform-Debian%2FUbuntu%2FKali%20Linux%20x64-E95420?style=flat-square">
</p>

## Overview

**v2rayN · v2 Tun UI** is a complete desktop client distribution, not a theme-only add-on. This repository contains the full v2rayN 7.25.4 source tree together with the v2 Tun UI edition: a redesigned dark shell with the complete upstream networking engine, reproducible build scripts, installers and release assets.

The upstream engine (`ServiceLib`, protocol cores, routing, DNS, subscriptions and the existing dialogs) is preserved. The v2 Tun UI edition adds a focused connection workspace and settings page on top of it for both platforms:

- **Windows 10/11 x64** — WPF client (`v2rayN/v2rayN/`) packaged with Inno Setup.
- **Debian / Ubuntu / Kali Linux x64** — Avalonia client (`v2rayN/v2rayN.Desktop/`) packaged as a `.deb`.

It is a free, open-source (GPL-3.0) **VPN and proxy client** for **Xray**, **sing-box** and **mihomo**, supporting VLESS, VMess, Shadowsocks, Trojan, Hysteria2, TUIC, WireGuard, SOCKS, HTTP, AnyTLS and Naive profiles, subscription groups, routing, DNS, System Proxy and TUN mode.

## Screenshots

<p align="center">
  <img src="docs/images/v2tun-connection.png" width="260" alt="Connection page - not connected" />
  &nbsp;
  <img src="docs/images/v2tun-connected.png" width="260" alt="Connection page - connected" />
</p>
<p align="center">
  <img src="docs/images/v2tun-settings.png" width="260" alt="Settings page" />
  &nbsp;
  <img src="docs/images/v2tun-add-menu.png" width="260" alt="Add and import menu" />
</p>

<p align="center"><sub>Connection page (not connected / connected), Settings page and the <code>+</code> import menu.</sub></p>

## Download and install

Get the latest installers from the [Releases](https://github.com/saee87d/v2rayN-v2tun/releases) page.

### Windows 10 / 11 x64

| | |
|---|---|
| **Installer** | `v2rayN-v2Tun-Setup-7.25.4.exe` |
| **Size** | 103.1 MB |
| **Platform** | Windows 10 / 11 x64 |
| **Default install folder** | `C:\Program Files\v2rayN-v2Tun` |
| **User data** | `%LOCALAPPDATA%\v2rayN` |
| **License** | GNU GPL v3.0 |

1. Download the installer from the latest release.
2. Run it and approve the UAC prompt. The default destination is Program Files; you can change it in the wizard.
3. Leave **Add Desktop Shortcut** checked if you want a desktop icon (Start Menu shortcuts and the uninstaller are always created).
4. On the final page you can launch the app immediately.

The installer is currently **unsigned**, so Windows SmartScreen may show a warning before running it. The uninstaller removes the program and its shortcuts but keeps your settings in `%LOCALAPPDATA%\v2rayN` unless you remove that folder yourself.

### Debian / Ubuntu / Kali Linux x64

| | |
|---|---|
| **Package** | `v2rayn-v2tun_7.25.4+v2tun1_amd64.deb` |
| **Size** | 95 MB |
| **Platform** | Debian / Ubuntu / Kali Linux x64 (amd64) |
| **Install folder** | `/opt/v2rayN-v2Tun` |
| **Launcher** | `/usr/bin/v2rayn-v2tun` (menu entry: **v2rayN (v2 Tun UI)**) |
| **User data** | `~/.local/share/v2rayN` |
| **License** | GNU GPL v3.0 |

```bash
sudo apt install ./v2rayn-v2tun_7.25.4+v2tun1_amd64.deb
```

Or, if installing with `dpkg`:

```bash
sudo dpkg -i ./v2rayn-v2tun_7.25.4+v2tun1_amd64.deb
sudo apt -f install
```

Run the app from the application menu (**v2rayN (v2 Tun UI)**) or from a terminal:

```bash
v2rayn-v2tun
```

On Linux, **System Proxy** is applied through the desktop's `gsettings`/KDE configuration, and **TUN mode** asks for the sudo password in a dialog (same as upstream v2rayN). User data is stored in `~/.local/share/v2rayN`, while runtime cores are copied there from `/opt/v2rayN-v2Tun/bin` on first launch. See [README-Linux.md](README-Linux.md) for full details.

## Highlights

- **v2 Tun shell** — dark layout with a page host and bottom navigation for **Connection** and **Settings** (WPF on Windows, Avalonia on Linux).
- **Connection workspace** — connect/pause power button wired to System Proxy, connection status pill, subscription/group card, and a collapsible configuration list with country flags, protocol/transport labels, latency, QR/share and edit actions.
- **Import and maintenance tools** — clipboard import, manual add by protocol, local file import, QR import from screen or image, custom configs, subscription management, restart service, cleanup/sort/export actions, TCP ping and real-delay tests.
- **Settings workspace** — dark settings page with the TUN switch and shortcuts into the existing upstream settings dialogs, plus a **Connection with Developer** button opening [github.com/saee87d](https://github.com/saee87d).
- **Watermark** — both editions show the subtle credit **Build by saeed.samad.motlagh** with **@saee87d** beneath it on the Connection and Settings pages.
- **Full v2rayN engine** — Xray, sing-box and mihomo cores, system proxy/TUN support, routing, DNS, subscriptions and all original dialogs.
- **Complete delivery** — source code, Git submodule, build scripts, Windows Inno Setup installer, Debian package builder, changelog and released binaries.

## Supported cores and protocols

- **Core engines:** Xray-core, sing-box, mihomo (Clash Meta)
- **Proxy protocols:** VLESS, VMess, Shadowsocks, Trojan, Hysteria2, TUIC, WireGuard, SOCKS, HTTP, AnyTLS, Naive, custom/outbound configs, policy groups and proxy chains
- **Client features:** subscription groups, routing rules, DNS settings, System Proxy, TUN mode, latency and speed tests, QR code share/import, clipboard import, portable mode
- **Platforms:** Windows 10 / 11 x64; Debian / Ubuntu / Kali Linux x64 (amd64)

## Project layout

| Path | Purpose |
|---|---|
| `v2rayN/v2rayN/` | Windows WPF client; contains the v2 Tun views, theme, converters and flag resources |
| `v2rayN/ServiceLib/` | Upstream service/config/core management library |
| `v2rayN/v2rayN.Desktop/` | Avalonia desktop client; contains the Linux v2 Tun views, theme, converters and flag resources |
| `v2rayN/GlobalHotKeys/` | Git submodule for global hotkey support |
| `build-v2tun.ps1` | Publishes the self-contained Windows x64 build into `run\` |
| `installer/` | Inno Setup script and build script for the offline Windows installer |
| `build-v2tun-linux.sh` | Publishes the self-contained Linux build into `run-linux/` |
| `package-debian-v2tun.sh` | Builds the Debian/Ubuntu/Kali `.deb` package into `dist/` |
| `README-Linux.md` | Linux edition notes, build and packaging instructions (Persian) |
| `docs/v2tun-ui.md` | Technical notes for the v2 Tun UI changes |
| `CHANGELOG.md` | Release history |

## Build from source

### Windows

**Requirements:** Windows 10/11 x64, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), Git, and PowerShell.

```powershell
git clone --recursive https://github.com/saee87d/v2rayN-v2tun.git
cd v2rayN-v2tun
dotnet --version
powershell -ExecutionPolicy Bypass -File .\build-v2tun.ps1
```

The script publishes a self-contained build into `run\` (ignored by Git). Runtime cores and databases (`bin\`: Xray, sing-box, mihomo, geo data and `srss` rules) are not stored in the source repository. You can copy them from an official v2rayN 7.25.4 package or from the installed app:

```powershell
powershell -ExecutionPolicy Bypass -File .\build-v2tun.ps1 -CoresFrom 'C:\Program Files\v2rayN-v2Tun'
```

Run `run\v2rayN.exe` afterwards. A portable copy stores its data next to the executable.

### Linux (Debian / Ubuntu / Kali)

**Requirements:** Linux x64 (or arm64 for cross-build), [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), `curl`, `unzip`, `dpkg-deb`.

```bash
git clone --recursive https://github.com/saee87d/v2rayN-v2tun.git
cd v2rayN-v2tun
./build-v2tun-linux.sh x64
# portable build: run-linux/linux-x64/v2rayN
```

To build the Debian package together with the runtime cores:

```bash
./package-debian-v2tun.sh --arch x64
# output: dist/v2rayn-v2tun_7.25.4+v2tun1_amd64.deb
```

You can pass `--cores-zip <file>` or `--cores-from <dir>` to use offline cores instead of downloading the core bundle.

## Build the installer

**Requirements:** [Inno Setup 7](https://jrsoftware.org/isinfo.php) and a populated `run\` directory from the build step above.

```powershell
powershell -ExecutionPolicy Bypass -File .\installer\build.ps1
```

The script stages `run\` in a temporary folder, excludes personal settings, logs and runtime caches, adds `NotStoreConfigHere.txt` (so the installed app stores data in `%LOCALAPPDATA%\v2rayN`), and compiles `installer\v2rayN-v2Tun-Setup-7.25.4.exe`. Pass `-ISCC <path>` if `ISCC.exe` is not in a standard install location.

## Important notes

- **Auto-update:** the built-in updater is still upstream code. Updating from inside the app may replace this edition with the official v2rayN executable. Update manually from this repository's Releases page instead.
- **Legacy dialogs:** Add/Edit server, Options, Routing, DNS and other original dialogs keep the upstream layout and inherit the dark theme on both Windows and Linux.
- **Platforms:** the WPF client and Inno Setup installer target Windows x64; the Avalonia client and Debian package target Linux (amd64) on Debian, Ubuntu and Kali.
- **No personal data in releases:** the installers ship clean and do not contain any server profiles, subscriptions, logs or databases.

## Credits and license

This project is based on [v2rayN](https://github.com/2dust/v2rayN) 7.25.4 by 2dust and contributors; upstream commit history is preserved. The v2 Tun UI edition, installers and release packaging are maintained by [SAEED.S.M](https://github.com/saee87d). Country flag images come from [hampusborgos/country-flags](https://github.com/hampusborgos/country-flags) (public domain). Icons are from Material Design Icons (Pictogrammers, Apache-2.0).

Licensed under the **GNU General Public License v3.0** — see [LICENSE](LICENSE). As a derivative of v2rayN, this project remains under the same license and keeps all upstream copyright and attribution notices.
