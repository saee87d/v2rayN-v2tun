using DialogHostAvalonia;
using v2rayN.Desktop.ViewModels;

namespace v2rayN.Desktop.Views;

public partial class V2AppearanceDialog : UserControl
{
    private readonly ThemeSettingViewModel _vm;
    private bool _initializing = true;

    public V2AppearanceDialog()
    {
        InitializeComponent();
        _vm = new ThemeSettingViewModel();

        var themes = Utils.GetEnumNames<ETheme>();
        cmbCurrentTheme.ItemsSource = themes;
        cmbCurrentTheme.SelectedItem = themes.Contains(_vm.CurrentTheme) ? _vm.CurrentTheme : nameof(ETheme.Dark);

        var fontSizes = Enumerable.Range(Global.MinFontSize, Global.MinFontSizeCount).ToList();
        cmbCurrentFontSize.ItemsSource = fontSizes;
        cmbCurrentFontSize.SelectedItem = fontSizes.Contains(_vm.CurrentFontSize) ? _vm.CurrentFontSize : 13;

        cmbCurrentLanguage.ItemsSource = Global.LanguageOptions;
        cmbCurrentLanguage.DisplayMemberBinding = new Avalonia.Data.Binding(nameof(LanguageOption.Display));
        cmbCurrentLanguage.SelectedItem = Global.LanguageOptions.FirstOrDefault(t => t.Value == _vm.CurrentLanguage) ?? Global.LanguageOptions.FirstOrDefault();

        _initializing = false;

        cmbCurrentTheme.SelectionChanged += (_, _) =>
        {
            if (!_initializing && cmbCurrentTheme.SelectedItem is string theme && theme != _vm.CurrentTheme)
            {
                _vm.CurrentTheme = theme;
            }
        };
        cmbCurrentFontSize.SelectionChanged += (_, _) =>
        {
            if (!_initializing && cmbCurrentFontSize.SelectedItem is int size && size != _vm.CurrentFontSize)
            {
                _vm.CurrentFontSize = size;
            }
        };
        cmbCurrentLanguage.SelectionChanged += (_, _) =>
        {
            if (!_initializing && cmbCurrentLanguage.SelectedItem is LanguageOption language && language.Value != _vm.CurrentLanguage)
            {
                _vm.CurrentLanguage = language.Value;
            }
        };
    }

    private void BtnClose_Click(object? sender, RoutedEventArgs e)
    {
        DialogHost.Close(null);
    }
}
