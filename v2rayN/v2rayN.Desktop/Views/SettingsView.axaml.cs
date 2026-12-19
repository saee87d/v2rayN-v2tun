using DialogHostAvalonia;
using v2rayN.Desktop.Common;

namespace v2rayN.Desktop.Views;

public partial class SettingsView : UserControl
{
    private MainWindowViewModel? _vm;
    private bool _attached;
    private CheckUpdateView? _checkUpdateView;
    private BackupAndRestoreView? _backupAndRestoreView;

    public SettingsView()
    {
        InitializeComponent();
        SmoothScroll.Enable(settingsScroll);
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
    }

    private static void Run(ReactiveCommand<RxVoid, RxVoid>? command)
    {
        command?.Execute().Subscribe();
    }

    private void BtnSubSetting_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.SubSettingCmd);
        }
    }

    private void BtnRouting_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.RoutingSettingCmd);
        }
    }

    private void BtnDns_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.DNSSettingCmd);
        }
    }

    private void BtnOption_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.OptionSettingCmd);
        }
    }

    private void BtnFullConfig_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.FullConfigTemplateCmd);
        }
    }

    private void BtnHotkeys_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.GlobalHotkeySettingCmd);
        }
    }

    private async void BtnAppearance_Click(object? sender, RoutedEventArgs e)
    {
        var view = new V2AppearanceDialog();
        await DialogHost.Show(view);
    }

    private async void BtnBackup_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm == null)
        {
            return;
        }
        _backupAndRestoreView ??= new BackupAndRestoreView();
        _backupAndRestoreView.ViewModel = _vm.BackupAndRestoreViewModel;
        await DialogHost.Show(_backupAndRestoreView);
    }

    private async void BtnMessages_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm == null)
        {
            return;
        }
        var view = new MsgView { ViewModel = _vm.MsgViewModel };
        await DialogHost.Show(view);
    }

    private async void BtnCheckUpdate_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm == null)
        {
            return;
        }
        _checkUpdateView ??= new CheckUpdateView();
        _checkUpdateView.ViewModel = _vm.CheckUpdateViewModel;
        AppEvents.HasUpdateNotified.Publish(false);
        await DialogHost.Show(_checkUpdateView);
    }

    private void BtnOpenFolder_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.OpenTheFileLocationCmd);
        }
    }

    private void BtnClearStatistics_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.ClearServerStatisticsCmd);
        }
    }

    private void BtnRebootAdmin_Click(object? sender, RoutedEventArgs e)
    {
        if (_vm != null)
        {
            Run(_vm.RebootAsAdminCmd);
        }
    }

    private void BtnDeveloper_Click(object? sender, RoutedEventArgs e)
    {
        ProcUtils.ProcessStart("https://github.com/saee87d");
    }

    private async void BtnExit_Click(object? sender, RoutedEventArgs e)
    {
        if (TopLevel.GetTopLevel(this) is MainWindow mainWindow)
        {
            await mainWindow.ExitByUserAsync();
            return;
        }
        await AppManager.Instance.AppExitAsync(true);
    }
}
