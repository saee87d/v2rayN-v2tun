# v2 Tun style UI for v2rayN (Windows / WPF) — Design

## Goal

Replace only the WPF presentation layer of v2rayN 7.25.4 with a dark, single-column UI
modelled on the v2 Tun Android app, while keeping `ServiceLib` and the bundled cores
byte-for-byte unchanged.

## Non-goals

- No changes to `ServiceLib`, `ServiceLib.UdpTest`, `ServiceLib.Tests`, `AmazTool`, or `bin/` cores.
- No changes to config/DB formats (`guiConfigs/guiNConfig.json`, `guiNDB.db`).
- Original install folder `C:\Users\ASUS\Desktop\v2rayN-windows-64` is never written to.

## Isolation

- All work happens in `C:\Users\ASUS\Desktop\v2rayN-v2tun` (git branch `feature/v2tun-ui`).
- Runtime tests use a copy of the app data in `...\v2rayN-v2tun\run` (separate local port),
  never the original data directory.

## UI structure

- `MainWindow`: dark shell, page host + bottom navigation (Connection / Settings),
  hidden `StatusBarView` host for tray icon and its interactions, DialogHost `RootDialog`
  and Snackbar preserved.
- `ConnectionView`: v2 Tun connection screen.
  - Top bar with `+` (import/add menu popup) and `⋮` (bulk actions menu popup).
  - Connection timer, big green connect/pause button toggling System Proxy
    (`StatusBarViewModel.SystemProxySetCmd` / `SystemProxyClearCmd`), Connected pill.
  - Subscription card bound to `ProfilesViewModel.SelectedSub` (group switcher popup),
    last update time (`UpdateTime`, Unix seconds).
  - Collapsible CONFIGURATIONS card with the `ProfilesViewModel.ProfileItems` list:
    flag (from `IpInfo` country code + bundled PNG flags), remarks, protocol/transport,
    delay, QR/share and edit buttons; selecting a row sets it as default server
    (`SetDefaultServerCmd`).
- `SettingsView`: dark list of settings rows wired to existing MainWindowViewModel /
  ProfilesViewModel commands and existing dialogs (Option, Routing, DNS, Subscriptions,
  Hotkey, Full config template, Backup/Restore, Check update, Messages, Theme, ...).
  TUN toggle bound to `StatusBarViewModel.EnableTun`.

## Data/commands mapping (all existing backend APIs)

| UI action | Existing API |
|---|---|
| Connect / disconnect | `StatusBarViewModel.SystemProxySetCmd` / `SystemProxyClearCmd` |
| Import clipboard | `MainWindowViewModel.AddServerViaClipboardCmd` |
| Import local file | OpenFileDialog + `MainWindowViewModel.AddServerViaClipboardAsync(text)` |
| QR from screen / image | `AddServerViaScanCmd` / `AddServerViaImageCmd` |
| Manual add | `AddVmessServerCmd` ... `AddNaiveServerCmd` |
| Custom config submenu | `AddCustomServerCmd`, `AddPolicyGroupServerCmd`, `AddProxyChainServerCmd`, `AddCustomOutboundServerCmd` |
| Add subscription | `ProfilesViewModel.AddSubCmd` |
| Service restart | `MainWindowViewModel.ReloadCmd` |
| Delete all / duplicates / invalid | select all + `RemoveServerCmd`; `RemoveDuplicateServerCmd`; `RemoveInvalidServerResultCmd` |
| Export non-custom configs | select all + `Export2ShareUrlBase64Cmd` |
| TCP ping / Real delay all | select all + `TcpingServerCmd` / `RealPingServerCmd` |
| Sort by test results | `SortServerResultCmd` |
| Clear test results | `ProfileExManager.Instance.ClearAll()` + `ProfilesViewModel.RefreshServers()` |
| Update subscriptions | `MainWindowViewModel.SubUpdateCmd` |

## Theme

Black background (#09090A), cards (#161618 / #1C1C1E), accent blue (#2F7DF6),
green connect button (#3DDC63), green latency (#7CE38B). MaterialDesign base theme is
switched to Dark so legacy dialogs stay coherent.
