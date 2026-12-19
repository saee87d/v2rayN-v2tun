using Avalonia.Controls.Primitives;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using DialogHostAvalonia;
using v2rayN.Desktop.Common;

namespace v2rayN.Desktop.Views;

public partial class ConnectionView : UserControl
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private MainWindowViewModel? _vm;
    private StatusBarViewModel? _statusBar;
    private DateTime? _connectedSince;
    private bool _attached;
    private bool _configsCollapsed;
    private bool _suppressAutoSelect;

    public ConnectionView()
    {
        InitializeComponent();
        SmoothScroll.Enable(mainScroll);
        SmoothScroll.Enable(groupsScroll);
        _timer.Tick += (_, _) => UpdateTimerText();
        Loaded += (_, _) => UpdateConnectionUi();
    }

    public void Attach(MainWindowViewModel vm)
    {
        if (_attached)
        {
            return;
        }
        _attached = true;
        _vm = vm;
        DataContext = vm;
        _statusBar = vm.StatusBarViewModel;
        _statusBar.PropertyChanged += StatusBar_PropertyChanged;
        RegisterInteractions(vm);
        UpdateConnectionUi();
    }

    private static void Run(ReactiveCommand<RxVoid, RxVoid>? command)
    {
        command?.Execute().Subscribe();
    }

    #region Interactions

    private void RegisterInteractions(MainWindowViewModel vm)
    {
        var pvm = vm.ProfilesViewModel;

        pvm.ShowYesNoInteraction.RegisterHandler(async interaction =>
        {
            var result = await UI.ShowYesNo(interaction.Input);
            interaction.SetOutput(result == ButtonResult.Yes);
        });

        pvm.SaveFileDialogInteraction.RegisterHandler(async interaction =>
        {
            var fileName = await UI.SaveFileDialog("");
            if (fileName.IsNullOrEmpty())
            {
                interaction.SetOutput(false);
                return;
            }
            await pvm.Export2ClientConfigResult(fileName, interaction.Input);
            interaction.SetOutput(true);
        });

        pvm.SetClipboardDataInteraction.RegisterHandler(async interaction =>
        {
            await AvaUtils.SetClipboardData(this, interaction.Input);
            interaction.SetOutput(RxVoid.Default);
        });

        pvm.ProfilesFocusInteraction.RegisterHandler(interaction =>
        {
            interaction.SetOutput(RxVoid.Default);
        });

        pvm.ShareServerInteraction.RegisterHandler(async interaction =>
        {
            var url = interaction.Input;
            if (!url.IsNullOrEmpty())
            {
                await ShowShareDialog(url);
            }
            interaction.SetOutput(RxVoid.Default);
        });

        pvm.DispatcherRefreshServersBizInteraction.RegisterHandler(interaction =>
        {
            interaction.SetOutput(RxVoid.Default);
        });

        pvm.AdjustMainLvColWidthInteraction.RegisterHandler(interaction =>
        {
            interaction.SetOutput(RxVoid.Default);
        });
    }

    private async Task ShowShareDialog(string url)
    {
        var dialog = new QrcodeView(url);
        await DialogHost.Show(dialog);
    }

    #endregion Interactions

    #region Connection state

    private void StatusBar_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(StatusBarViewModel.BlSystemProxySet)
            or nameof(StatusBarViewModel.BlSystemProxyClear)
            or nameof(StatusBarViewModel.SystemProxySelected)
            or nameof(StatusBarViewModel.EnableTun))
        {
            UpdateConnectionUi();
        }
    }

    private void UpdateConnectionUi()
    {
        if (_statusBar == null)
        {
            return;
        }

        var connected = _statusBar.BlSystemProxySet;
        iconPause.IsVisible = connected;
        iconPower.IsVisible = !connected;
        iconPillChevron.IsVisible = connected;
        txtConnectionState.Text = connected ? "Connected" : "Not connected";
        btnConnect.Background = (IBrush)this.FindResource(connected ? "V2GreenBrush" : "V2AccentBrush");

        if (connected && _connectedSince == null)
        {
            _connectedSince = DateTime.Now;
            _timer.Start();
        }
        else if (!connected)
        {
            _connectedSince = null;
            _timer.Stop();
            txtConnectionTime.Text = "00:00:00";
        }
        UpdateTimerText();
    }

    private void UpdateTimerText()
    {
        if (_connectedSince is not DateTime since)
        {
            return;
        }
        var elapsed = DateTime.Now - since;
        if (elapsed < TimeSpan.Zero)
        {
            elapsed = TimeSpan.Zero;
        }
        txtConnectionTime.Text = $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
    }

    private void BtnConnect_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm == null)
        {
            return;
        }
        if (_vm.StatusBarViewModel.BlSystemProxySet)
        {
            Run(_vm.StatusBarViewModel.SystemProxyClearCmd);
        }
        else
        {
            Run(_vm.StatusBarViewModel.SystemProxySetCmd);
        }
    }

    private void BtnConnectionPill_Click(object? sender, RoutedEventArgs e)
    {
        (TopLevel.GetTopLevel(this) as MainWindow)?.NavigateToSettings();
    }

    #endregion Connection state

    #region Top bar menus

    private void BtnPlus_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        popGroups.IsOpen = false;
        popPlus.IsOpen = !popPlus.IsOpen;
    }

    private void BtnMore_Click(object? sender, RoutedEventArgs e)
    {
        popPlus.IsOpen = false;
        popGroups.IsOpen = false;
        popMore.IsOpen = !popMore.IsOpen;
    }

    private void OpenSubPopup(Popup popup, Control target)
    {
        popManual.IsOpen = false;
        popQr.IsOpen = false;
        popCustom.IsOpen = false;
        popup.PlacementTarget = target;
        popup.Placement = PlacementMode.Right;
        popup.HorizontalOffset = 6;
        popup.VerticalOffset = 0;
        popup.IsOpen = true;
    }

    private void BtnManualSub_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Control control)
        {
            OpenSubPopup(popManual, control);
        }
    }

    private void BtnQrSub_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Control control)
        {
            OpenSubPopup(popQr, control);
        }
    }

    private void BtnCustomSub_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Control control)
        {
            OpenSubPopup(popCustom, control);
        }
    }

    private void MenuImportClipboard_Click(object? sender, RoutedEventArgs e)
    {
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.AddServerViaClipboardCmd);
        }
    }

    private void MenuAddSub_Click(object? sender, RoutedEventArgs e)
    {
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.ProfilesViewModel.AddSubCmd);
        }
    }

    private async void MenuImportLocal_Click(object? sender, RoutedEventArgs e)
    {
        popPlus.IsOpen = false;
        if (_vm == null)
        {
            return;
        }
        var filter = new FilePickerFileType("Configuration files")
        {
            Patterns = ["*.txt", "*.conf", "*.json", "*.yaml", "*.yml"]
        };
        var fileName = await UI.OpenFileDialog(filter);
        if (fileName.IsNullOrEmpty())
        {
            return;
        }
        try
        {
            var content = await File.ReadAllTextAsync(fileName);
            if (content.IsNotEmpty())
            {
                await _vm.AddServerViaClipboardAsync(content);
            }
        }
        catch (Exception ex)
        {
            Logging.SaveLog("ConnectionView", ex);
            NoticeManager.Instance.Enqueue(ex.Message);
        }
    }

    private void ManualProtocol_Click(object? sender, RoutedEventArgs e)
    {
        popManual.IsOpen = false;
        popPlus.IsOpen = false;
        if (_vm == null || sender is not Button button)
        {
            return;
        }
        var command = (button.CommandParameter as string) switch
        {
            "vmess" => _vm.AddVmessServerCmd,
            "vless" => _vm.AddVlessServerCmd,
            "shadowsocks" => _vm.AddShadowsocksServerCmd,
            "trojan" => _vm.AddTrojanServerCmd,
            "hysteria2" => _vm.AddHysteria2ServerCmd,
            "tuic" => _vm.AddTuicServerCmd,
            "wireguard" => _vm.AddWireguardServerCmd,
            "socks" => _vm.AddSocksServerCmd,
            "http" => _vm.AddHttpServerCmd,
            "anytls" => _vm.AddAnytlsServerCmd,
            "naive" => _vm.AddNaiveServerCmd,
            _ => null
        };
        Run(command);
    }

    private void BtnQrScreen_Click(object? sender, RoutedEventArgs e)
    {
        popQr.IsOpen = false;
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.AddServerViaScanCmd);
        }
    }

    private void BtnQrImage_Click(object? sender, RoutedEventArgs e)
    {
        popQr.IsOpen = false;
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.AddServerViaImageCmd);
        }
    }

    private void BtnCustomServer_Click(object? sender, RoutedEventArgs e)
    {
        popCustom.IsOpen = false;
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.AddCustomServerCmd);
        }
    }

    private void BtnCustomPolicy_Click(object? sender, RoutedEventArgs e)
    {
        popCustom.IsOpen = false;
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.AddPolicyGroupServerCmd);
        }
    }

    private void BtnCustomChain_Click(object? sender, RoutedEventArgs e)
    {
        popCustom.IsOpen = false;
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.AddProxyChainServerCmd);
        }
    }

    private void BtnCustomOutbound_Click(object? sender, RoutedEventArgs e)
    {
        popCustom.IsOpen = false;
        popPlus.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.AddCustomOutboundServerCmd);
        }
    }

    #endregion Top bar menus

    #region More menu actions

    private void SelectAllProfiles()
    {
        if (_vm == null)
        {
            return;
        }
        var pvm = _vm.ProfilesViewModel;
        pvm.SelectedProfiles = pvm.ProfileItems.ToList();
        if (pvm.SelectedProfile == null && pvm.ProfileItems.Count > 0)
        {
            pvm.SelectedProfile = pvm.ProfileItems[0];
        }
    }

    private void MenuRestart_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.ReloadCmd);
        }
    }

    private void MenuDeleteAll_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm == null)
        {
            return;
        }
        var pvm = _vm.ProfilesViewModel;
        if (pvm.ProfileItems.Count == 0)
        {
            return;
        }
        SelectAllProfiles();
        Run(pvm.RemoveServerCmd);
    }

    private void MenuDeleteDuplicate_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.ProfilesViewModel.RemoveDuplicateServerCmd);
        }
    }

    private void MenuDeleteInvalid_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.ProfilesViewModel.RemoveInvalidServerResultCmd);
        }
    }

    private void MenuExportClipboard_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm == null)
        {
            return;
        }
        SelectAllProfiles();
        Run(_vm.ProfilesViewModel.Export2ShareUrlBase64Cmd);
    }

    private void MenuTcpingAll_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm == null)
        {
            return;
        }
        SelectAllProfiles();
        Run(_vm.ProfilesViewModel.TcpingServerCmd);
    }

    private void MenuRealPingAll_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm == null)
        {
            return;
        }
        SelectAllProfiles();
        Run(_vm.ProfilesViewModel.RealPingServerCmd);
    }

    private void MenuSortByResult_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.ProfilesViewModel.SortServerResultCmd);
        }
    }

    private async void MenuClearTestResults_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm == null)
        {
            return;
        }
        try
        {
            await ProfileExManager.Instance.ClearAll();
            await _vm.ProfilesViewModel.RefreshServers();
            NoticeManager.Instance.Enqueue("Test results cleared");
        }
        catch (Exception ex)
        {
            Logging.SaveLog("ConnectionView", ex);
        }
    }

    private void MenuUpdateSubs_Click(object? sender, RoutedEventArgs e)
    {
        popMore.IsOpen = false;
        if (_vm != null)
        {
            Run(_vm.SubUpdateCmd);
        }
    }

    #endregion More menu actions

    #region Configurations list

    private void BtnToggleConfigs_Click(object? sender, RoutedEventArgs e)
    {
        _configsCollapsed = !_configsCollapsed;
        configListPanel.IsVisible = !_configsCollapsed;
        iconConfigChevron.Data = _configsCollapsed ? V2Icons.ChevronUp : V2Icons.ChevronDown;
    }

    private void LstProfiles_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_vm == null)
        {
            return;
        }
        var pvm = _vm.ProfilesViewModel;
        pvm.SelectedProfiles = lstProfiles.SelectedItems?.Cast<ProfileItemModel>().ToList() ?? [];

        if (!_suppressAutoSelect
            && e.AddedItems.Count == 1
            && e.AddedItems[0] is ProfileItemModel item
            && !item.IndexId.IsNullOrEmpty()
            && item.IndexId != AppManager.Instance.Config.IndexId)
        {
            pvm.SelectedProfile = item;
            Run(pvm.SetDefaultServerCmd);
        }
    }

    private void SelectProfileWithoutActivating(ProfileItemModel item)
    {
        if (_vm == null)
        {
            return;
        }
        _suppressAutoSelect = true;
        _vm.ProfilesViewModel.SelectedProfile = item;
        Dispatcher.UIThread.Post(() => _suppressAutoSelect = false, DispatcherPriority.Background);
    }

    private void BtnRowQr_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm == null || (sender as Control)?.DataContext is not ProfileItemModel item)
        {
            return;
        }
        SelectProfileWithoutActivating(item);
        Run(_vm.ProfilesViewModel.ShareServerCmd);
    }

    private void BtnRowInfo_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm == null || (sender as Control)?.DataContext is not ProfileItemModel item)
        {
            return;
        }
        SelectProfileWithoutActivating(item);
        Run(_vm.ProfilesViewModel.EditServerCmd);
    }

    private void BtnSubCard_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm == null)
        {
            return;
        }
        BuildGroupsMenu();
        popPlus.IsOpen = false;
        popMore.IsOpen = false;
        popGroups.IsOpen = !popGroups.IsOpen;
    }

    private Button CreateGroupRow(string content, Geometry? icon, Action onClick)
    {
        var iconControl = new PathIcon
        {
            Width = 20,
            Height = 20,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Data = icon,
            Foreground = (IBrush)this.FindResource("V2TextPrimaryBrush"),
        };
        var text = new TextBlock
        {
            Text = content,
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            FontSize = 15,
            Foreground = (IBrush)this.FindResource("V2TextPrimaryBrush"),
            TextTrimming = TextTrimming.CharacterEllipsis,
        };
        var grid = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("30,*"),
        };
        Grid.SetColumn(iconControl, 0);
        Grid.SetColumn(text, 1);
        grid.Children.Add(iconControl);
        grid.Children.Add(text);

        var button = new Button
        {
            Theme = (ControlTheme)this.FindResource("V2MenuRowTheme"),
            Content = grid,
        };
        button.Click += (_, _) => onClick();
        return button;
    }

    private void BuildGroupsMenu()
    {
        stackGroups.Children.Clear();
        if (_vm == null)
        {
            return;
        }
        var pvm = _vm.ProfilesViewModel;
        foreach (var sub in pvm.SubItems)
        {
            var isAll = sub.Id.IsNullOrEmpty();
            var captured = sub;
            var label = sub.Remarks.IsNotEmpty() ? sub.Remarks : (isAll ? "All servers" : sub.Id);
            var button = CreateGroupRow(label, isAll ? V2Icons.Earth : V2Icons.Server, () =>
            {
                popGroups.IsOpen = false;
                pvm.SelectedSub = captured;
            });
            stackGroups.Children.Add(button);
        }

        stackGroups.Children.Add(new Border
        {
            Height = 1,
            Margin = new Thickness(10, 4, 10, 4),
            Background = (IBrush)this.FindResource("V2DividerBrush"),
        });

        var manage = CreateGroupRow("Manage subscriptions", V2Icons.CogOutline, () =>
        {
            popGroups.IsOpen = false;
            Run(_vm.SubSettingCmd);
        });
        stackGroups.Children.Add(manage);
    }

    #endregion Configurations list
}
