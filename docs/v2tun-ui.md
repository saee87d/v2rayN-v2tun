# v2 Tun UI — technical notes

This repository is a standalone edition of v2rayN 7.25.4 (branch `feature/v2tun-ui`). It keeps the upstream `ServiceLib`, `ServiceLib.UdpTest`, `AmazTool`, protocol cores and original dialogs, and adds a dark v2 Tun-style WPF interface in front of them.

## Scope of UI changes

All custom presentation code lives in the WPF project (`v2rayN/v2rayN`):

- `Views/MainWindow.xaml(.cs)` — dark shell with a page host, bottom navigation (`Connection` / `Settings`), hidden `StatusBarView` host for the tray icon and interactions, snackbar and `RootDialog` DialogHost preserved.
- `Views/ConnectionView.xaml(.cs)` — v2 Tun-style connection page:
  - timer and connect/pause button (blue power icon when idle, green pause icon when connected) toggling Windows System Proxy through `StatusBarViewModel.SystemProxySetCmd` / `SystemProxyClearCmd`;
  - `Connected` / `Not connected` status pill that opens Settings;
  - smooth mouse-wheel scrolling (`Common/SmoothScroll.cs`) that also works while the pointer is over configuration rows;
  - subscription/group card (click to switch groups) and last-update time;
  - collapsible configuration list with country flags, protocol/transport label, latency, QR/share and edit actions; selecting a row sets the default server;
  - `+` menu: clipboard import, manual add, local file import, QR from screen/image, custom configs and add subscription;
  - `⋮` menu: service restart, delete all/duplicates/invalid, export configs as base64 share links, TCP ping all, real delay all, sort by test result, clear results and update subscriptions.
- `Views/SettingsView.xaml(.cs)` — dark settings page with the TUN switch and rows wired to the existing settings dialogs.
- `Themes/V2TunTheme.xaml` — palette and control styles.
- `Converters/V2TunConverters.cs`, `Converters/CountryNameMap.cs` — flag, remarks, protocol, latency and timestamp converters.
- `Resources/Flags/*.png` — public-domain flags from [hampusborgos/country-flags](https://github.com/hampusborgos/country-flags), rasterized to 48 px PNGs.
- `App.xaml` — MaterialDesign base theme switched to Dark and the v2 Tun theme merged.
- `v2rayN.csproj` — includes the flag PNG resources.

## Build and run

Requires the .NET 10 SDK (`10.0.1xx` or newer).

```powershell
powershell -ExecutionPolicy Bypass -File .\build-v2tun.ps1
```

The script publishes a self-contained Windows x64 build into `run\`. Runtime cores and rule databases are not tracked by Git; pass `-CoresFrom <folder>` to copy the `bin\` folder from an official v2rayN 7.25.4 package or from an installed copy of this app.

Portable copies keep their data in `guiConfigs\`, `binConfigs\`, `guiLogs\` and `guiTemps\` beside `v2rayN.exe`, as long as the folder is writable.

## Installed mode and data location

The installer places the application in Program Files, which is read-only for standard users. It includes an empty marker file named `NotStoreConfigHere.txt` in the installation folder. When that marker exists, `ServiceLib` treats the folder as non-writable and redirects all runtime data to:

```text
%LOCALAPPDATA%\v2rayN
```

This marker is checked before any write attempt, so data stays out of Program Files even if the app is started elevated. The uninstaller leaves `%LOCALAPPDATA%\v2rayN` in place.

## Installer

`installer/installer.iss` is an Inno Setup 7 script; `installer/build.ps1` stages the payload and compiles it.

- Default destination: `{autopf}\v2rayN-v2Tun` (Program Files on 64-bit Windows), administrator privileges required.
- Optional task `desktopicon` (checked by default) creates the desktop shortcut.
- Start Menu folder, uninstaller and Add/Remove Programs entry are created.
- Payload is compressed with `lzma2/ultra64` and solid compression.
- `guiConfigs`, `binConfigs`, `guiLogs`, `guiTemps`, `guiBackups`, `bin\cache.db` and `configTest*.json` are excluded while staging.
- The installer is unsigned; sign it with your own code-signing certificate before public distribution if desired.

## Linux (Debian/Ubuntu/Kali) edition

The same v2 Tun UI is ported to the cross-platform Avalonia project (`v2rayN/v2rayN.Desktop`):

- `Views/MainWindow.axaml(.cs)` — dark shell, bottom navigation (`Connection` / `Settings`), hidden `StatusBarView` host for tray/status interactions, DialogHost and snackbar.
- `Views/ConnectionView.axaml(.cs)`, `Views/SettingsView.axaml(.cs)` — the v2 Tun pages, wired to the same `ServiceLib` view-models and commands.
- `Views/V2AppearanceDialog.axaml(.cs)` — dark appearance dialog using `ThemeSettingViewModel`.
- `Themes/V2TunTheme.axaml` — palette, converters and `ControlTheme` styles for buttons, list items, switch and navigation.
- `Converters/V2TunConverters.cs`, `Converters/CountryNameMap.cs`, `Assets/Flags/*.png` — flag, remarks, protocol, latency and timestamp converters.
- `Common/V2Icons.cs` — Material Design Icons path data (Apache-2.0); `Common/SmoothScroll.cs` — smooth wheel scrolling.
- `Common/QRCodeAvaloniaUtils.cs` — Linux screen capture for QR scanning using common desktop tools (`xfce4-screenshooter`, `gnome-screenshot`, `spectacle`, `scrot`, `maim`, `grim`, `import`).
- `BackupAndRestoreView.axaml`, `CheckUpdateView.axaml`, `MsgView.axaml`, `SudoPasswordInputView.axaml` — compact dark variants that fit the 460 px v2 Tun window.
- Packaging: `build-v2tun-linux.sh` (portable build) and `package-debian-v2tun.sh` (`.deb` with cores and geo data). Installed copies use `NotStoreConfigHere.txt` so user data lives in `~/.local/share/v2rayN`.

## Watermark and developer link

Both editions (WPF `v2rayN/v2rayN` and Avalonia `v2rayN/v2rayN.Desktop`) carry the same credit:

- **Watermark:** `Build by saeed.samad.motlagh` with `@saee87d` directly beneath it, shown in the Connection and Settings top bars and in the page footers.
- **Connection with Developer:** a row in a `DEVELOPER` section at the bottom of the Settings page showing `github.com/saee87d`; clicking it opens `https://github.com/saee87d` through `ProcUtils.ProcessStart`.

## Known notes

- Legacy dialogs (Add/Edit server, Options, Routing, DNS, etc.) still use the upstream MaterialDesign layout; they render with the dark MaterialDesign theme.
- Built-in update (`AmazTool` + `UpdateService`) is still upstream code; updating from inside the app may replace the executable with the official v2rayN build. Distribute updates through GitHub Releases and ask users to update manually.
- The Windows installer targets Windows 10/11 x64; the Linux Debian package (`package-debian-v2tun.sh`) targets Debian/Ubuntu/Kali x64 (amd64).
