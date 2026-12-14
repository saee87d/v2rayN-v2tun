# Changelog

All notable changes to **v2rayN · v2 Tun UI** are documented here.

## [7.25.4-v2tun.1] - 2026-12-15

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
