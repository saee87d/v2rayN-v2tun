# v2 Tun style UI (v2rayN 7.25.4, WPF)

This workspace is an isolated fork of v2rayN 7.25.4 (`feature/v2tun-ui` branch).
`ServiceLib`, `ServiceLib.UdpTest`, `AmazTool`, `bin/` cores and all original dialogs are untouched.

## What changed (WPF project only)

- `v2rayN/v2rayN/Views/MainWindow.xaml(.cs)` — dark shell with page host, bottom navigation
  (`Connection` / `Settings`), hidden `StatusBarView` host (tray icon + interactions),
  snackbar and `RootDialog` DialogHost preserved.
- `v2rayN/v2rayN/Views/ConnectionView.xaml(.cs)` — v2 Tun style connection page:
  - timer and green connect/pause button (toggles Windows System Proxy through
    `StatusBarViewModel.SystemProxySetCmd` / `SystemProxyClearCmd`);
  - `Connected` / `Disconnected` pill (opens Settings);
  - subscription/group card (click to switch groups) and last update time;
  - collapsible CONFIGURATIONS list with flag PNGs, protocol/transport label ("VLESS / TCP"),
    latency, QR/share button and edit button; selecting a row sets the default server;
  - `+` menu: clipboard import, manual add (protocol submenu), local file import,
    QR from screen/image, custom config submenu, add subscription;
  - `⋮` menu: service restart, delete all/duplicates/invalid, export non-custom configs
    to clipboard (base64 share links), TCP ping all, real delay all, sort by test result,
    clear test results, update subscriptions.
- `v2rayN/v2rayN/Views/SettingsView.xaml(.cs)` — dark settings page with TUN switch and rows
  wired to existing settings/dialogs.
- `v2rayN/v2rayN/Themes/V2TunTheme.xaml` — palette and control styles.
- `v2rayN/v2rayN/Converters/V2TunConverters.cs`, `CountryNameMap.cs` — flag, remarks, protocol,
  latency and timestamp converters.
- `v2rayN/v2rayN/Resources/Flags/*.png` — public-domain flags from
  [hampusborgos/country-flags](https://github.com/hampusborgos/country-flags), rasterized to 48px PNG.
- `v2rayN/v2rayN/App.xaml` — MaterialDesign base theme switched to Dark and new theme merged.
- `v2rayN/v2rayN/v2rayN.csproj` — includes flag PNG resources.

## Build and run

Requires .NET 10 SDK (`10.0.1xx` or newer). On this machine the SDK is installed locally at
`C:\Users\ASUS\AppData\Local\Temp\opencode\dotnet10\dotnet.exe` (not system-wide).

```powershell
powershell -ExecutionPolicy Bypass -File .\build-v2tun.ps1
```

The build publishes into `run\`. A ready-to-run preview exists in `run\`:
its `bin\` and `guiConfigs\` were copied from the original folder and its config was adjusted
to local port `20808` and `SysProxyType = 2` (Unchanged) so it can run next to the original app
without touching the original proxy settings.

## Known notes

- The original folder `C:\Users\ASUS\Desktop\v2rayN-windows-64` is never modified.
- Legacy dialogs (Add/Edit server, Option settings, Routing, DNS, etc.) still use the original
  MaterialDesign layout; they now render with the dark MaterialDesign theme.
- Built-in update (`AmazTool` + `UpdateService`) is still the upstream code; updating the GUI
  would replace this exe with the official one.

## Portable shortcut

`v2rayN (v2 Tun UI).lnk` in the folder root launches `run\v2rayN.exe` relative to the shortcut's own folder (its stored absolute target is a non-existent placeholder, so Windows falls back to the stored relative path `.\run\v2rayN.exe`). Copy the whole folder anywhere; the shortcut still runs the local copy.

