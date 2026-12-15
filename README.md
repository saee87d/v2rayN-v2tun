<p align="center">
  <img src="v2rayN/v2rayN.Desktop/v2rayN.png" width="112" alt="v2rayN v2 Tun UI logo">
</p>

<h1 align="center">v2rayN · v2 Tun UI</h1>

<p align="center">
  <strong>A dark, streamlined v2 Tun-inspired Windows VPN &amp; proxy client built on the complete v2rayN 7.25.4 codebase.</strong>
</p>

<p align="center">
  <a href="https://github.com/saee87d/v2rayN-v2tun/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/saee87d/v2rayN-v2tun?style=flat-square"></a>
  <a href="https://github.com/saee87d/v2rayN-v2tun/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/saee87d/v2rayN-v2tun/total?style=flat-square"></a>
  <a href="LICENSE"><img alt="License: GPL-3.0" src="https://img.shields.io/badge/license-GPL--3.0-blue?style=flat-square"></a>
  <img alt="Platform: Windows 10/11 x64" src="https://img.shields.io/badge/platform-Windows%2010%2F11%20x64-0078D6?style=flat-square">
</p>

## Overview

**v2rayN · v2 Tun UI** is a complete Windows desktop client distribution, not a theme-only add-on. This repository contains the full v2rayN 7.25.4 source tree together with the v2 Tun UI edition: a redesigned dark WPF shell, the complete upstream networking engine, reproducible build scripts, an offline installer definition, and release assets.

The upstream engine (`ServiceLib`, protocol cores, routing, DNS, subscriptions and the existing dialogs) is preserved. The v2 Tun UI edition adds a focused connection workspace and settings page on top of it.

It is a free, open-source (GPL-3.0) **Windows VPN and proxy client** for **Xray**, **sing-box** and **mihomo**, supporting VLESS, VMess, Shadowsocks, Trojan, Hysteria2, TUIC, WireGuard, SOCKS, HTTP, AnyTLS and Naive profiles, subscription groups, routing, DNS, System Proxy and TUN mode.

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

Get the latest offline installer from the [Releases](https://github.com/saee87d/v2rayN-v2tun/releases) page.

| | |
|---|---|
| **Installer** | `v2rayN-v2Tun-Setup-7.25.4.exe` |
| **Size** | 103.2 MB |
| **Platform** | Windows 10 / 11 x64 |
| **Default install folder** | `C:\Program Files\v2rayN-v2Tun` |
| **User data** | `%LOCALAPPDATA%\v2rayN` |
| **License** | GNU GPL v3.0 |

1. Download the installer from the latest release.
2. Run it and approve the UAC prompt. The default destination is Program Files; you can change it in the wizard.
3. Leave **Add Desktop Shortcut** checked if you want a desktop icon (Start Menu shortcuts and the uninstaller are always created).
4. On the final page you can launch the app immediately.

The installer is currently **unsigned**, so Windows SmartScreen may show a warning before running it. The uninstaller removes the program and its shortcuts but keeps your settings in `%LOCALAPPDATA%\v2rayN` unless you remove that folder yourself.

## Highlights

- **v2 Tun shell** — dark WPF layout with a page host and bottom navigation for **Connection** and **Settings**.
- **Connection workspace** — connect/pause power button wired to Windows System Proxy, connection status pill, subscription/group card, and a collapsible configuration list with country flags, protocol/transport labels, latency, QR/share and edit actions.
- **Import and maintenance tools** — clipboard import, manual add by protocol, local file import, QR import from screen or image, custom configs, subscription management, restart service, cleanup/sort/export actions, TCP ping and real-delay tests.
- **Settings workspace** — dark settings page with the TUN switch and shortcuts into the existing upstream settings dialogs.
- **Full v2rayN engine** — Xray, sing-box and mihomo cores, system proxy/TUN support, routing, DNS, subscriptions and all original dialogs (rendered with the dark Material theme).
- **Complete delivery** — source code, Git submodule, build scripts, Inno Setup installer project, changelog and released binaries.

## Supported cores and protocols

- **Core engines:** Xray-core, sing-box, mihomo (Clash Meta)
- **Proxy protocols:** VLESS, VMess, Shadowsocks, Trojan, Hysteria2, TUIC, WireGuard, SOCKS, HTTP, AnyTLS, Naive, custom/outbound configs, policy groups and proxy chains
- **Client features:** subscription groups, routing rules, DNS settings, System Proxy, TUN mode, latency and speed tests, QR code share/import, clipboard import, portable mode
- **Platforms:** Windows 10 / 11 x64

## Project layout

| Path | Purpose |
|---|---|
| `v2rayN/v2rayN/` | Windows WPF client; contains the v2 Tun views, theme, converters and flag resources |
| `v2rayN/ServiceLib/` | Upstream service/config/core management library |
| `v2rayN/v2rayN.Desktop/` | Upstream Avalonia desktop project |
| `v2rayN/GlobalHotKeys/` | Git submodule for global hotkey support |
| `build-v2tun.ps1` | Publishes the self-contained Windows x64 build into `run\` |
| `installer/` | Inno Setup script and build script for the offline installer |
| `docs/v2tun-ui.md` | Technical notes for the v2 Tun UI changes |
| `CHANGELOG.md` | Release history |

## Build from source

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

## Build the installer

**Requirements:** [Inno Setup 7](https://jrsoftware.org/isinfo.php) and a populated `run\` directory from the build step above.

```powershell
powershell -ExecutionPolicy Bypass -File .\installer\build.ps1
```

The script stages `run\` in a temporary folder, excludes personal settings, logs and runtime caches, adds `NotStoreConfigHere.txt` (so the installed app stores data in `%LOCALAPPDATA%\v2rayN`), and compiles `installer\v2rayN-v2Tun-Setup-7.25.4.exe`. Pass `-ISCC <path>` if `ISCC.exe` is not in a standard install location.

## Important notes

- **Auto-update:** the built-in updater is still upstream code. Updating from inside the app may replace this edition with the official v2rayN executable. Update manually from this repository's Releases page instead.
- **Legacy dialogs:** Add/Edit server, Options, Routing, DNS and other original dialogs keep the upstream MaterialDesign layout and now inherit the dark theme.
- **Windows only:** the installer and build script target Windows x64. The upstream Avalonia and cross-platform packaging scripts are kept in the tree for reference.
- **No personal data in releases:** the installer ships clean and does not contain any server profiles, subscriptions, logs or databases.

## Credits and license

This project is based on [v2rayN](https://github.com/2dust/v2rayN) 7.25.4 by 2dust and contributors; upstream commit history is preserved. The v2 Tun UI edition, installer and release packaging are maintained by [SAEED.S.M](https://github.com/saee87d). Country flag images come from [hampusborgos/country-flags](https://github.com/hampusborgos/country-flags) (public domain).

Licensed under the **GNU General Public License v3.0** — see [LICENSE](LICENSE). As a derivative of v2rayN, this project remains under the same license and keeps all upstream copyright and attribution notices.
