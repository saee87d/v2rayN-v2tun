# Changelog

All notable changes to **v2rayN · v2 Tun UI** are documented here.

## [7.25.4-v2tun.1] - 2026-12-15

Linux (Debian/Ubuntu/Kali) edition added on 2026-12-19.

### Added (Linux edition)

- Avalonia port of the v2 Tun UI in `v2rayN/v2rayN.Desktop`: dark shell with Connection and Settings pages, Configuration list with country flags, latency, protocol labels, QR/share/edit actions, `+` import menu, `⋮` maintenance menu, subscription groups popup and smooth wheel scrolling.
- Debian package `v2rayn-v2tun_7.25.4+v2tun1_amd64.deb` (95 MB) bundling Xray, sing-box and mihomo cores plus geo databases and `srss` rules.
- Linux settings dialect: TUN mode sudo-password prompt, GNOME/XFCE/KDE system proxy, QR screen capture through desktop screenshot tools, dark Appearance dialog and compact dark dialogs for Backup/Restore, Messages, Check Update and sudo password input.
- New build and packaging scripts: `build-v2tun-linux.sh` and `package-debian-v2tun.sh`; Persian documentation in `README-Linux.md`.
- Installed-mode data redirection to `~/.local/share/v2rayN` via `NotStoreConfigHere.txt`, with fallback when `~/.local/share` does not exist yet.

### Changed (2026-12-19)

- Added the watermark **Build by saeed.samad.motlagh** with **@saee87d** beneath it (top bar and footer) to both the Windows (WPF) and Linux (Avalonia) clients.
- Added a **Connection with Developer** button at the bottom of the Settings page in both editions; it opens `https://github.com/saee87d`.
- Rebuilt the Windows installer (`v2rayN-v2Tun-Setup-7.25.4.exe`) and the Debian package (`v2rayn-v2tun_7.25.4+v2tun1_amd64.deb`) with these changes and refreshed the GitHub Release assets.

First public GitHub release of the v2 Tun UI edition, built on v2rayN 7.25.4.

### Added

- Offline Windows x64 installer (`v2rayN-v2Tun-Setup-7.25.4.exe`):
  - installs to `C:\Program Files\v2rayN-v2Tun` by default;
  - optional desktop shortcut (enabled by default), Start Menu shortcuts and uninstaller;
  - stores runtime data in `%LOCALAPPDATA%\v2rayN` via the `NotStoreConfigHere.txt` marker;
  - does not include personal profiles, subscriptions, logs or caches.
- Inno Setup project and build script under `installer/`.
- Project README, technical notes and changelog for standalone distribution.

### UI

- Dark v2 Tun-style shell with bottom navigation for **Connection** and **Settings**.
- Connection page with connect/pause toggle, status pill, subscription card, configuration list, country flags, protocol labels, latency, QR/share/edit actions and import/export maintenance menus.
- Settings page with TUN switch and shortcuts to existing upstream settings dialogs.
- Smooth wheel scrolling and polished connection power-state styling (blue idle state, not-connected pill).

### Engine

- Full v2rayN 7.25.4 source tree retained: WPF and Avalonia clients, `ServiceLib`, `AmazTool`, hotkey submodule and existing dialogs.
- Xray, sing-box and mihomo runtime cores plus geo databases are delivered in the installer.
- Independent of the built-in upstream auto-updater; update manually from GitHub Releases.

### Credits

Based on [v2rayN](https://github.com/2dust/v2rayN) 7.25.4 by 2dust and contributors. Licensed under GPL-3.0.
