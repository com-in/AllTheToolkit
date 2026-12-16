using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Converters;

/// <summary>
/// Converts physical units across length, weight, temperature and more.
/// 换算长度、重量、温度、体积、压强等常用物理单位。
/// </summary>
public sealed partial class UnitConverterPage : Page
{
    private bool _initialized;

    public sealed record UnitRow(string Unit, string Value);

    public UnitConverterPage()
    {
        InitializeComponent();
        LoadUnits();
        _initialized = true;
        UpdateResults();
    }

    private string CurrentCategory => (CategoryBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "Length";

    private void LoadUnits()
    {
        string cat = CurrentCategory;
        IEnumerable<string> units = cat == "Temperature"
            ? UnitConverter.TemperatureUnits
            : UnitConverter.LinearCategories[cat].Keys;

        UnitBox.ItemsSource = units.ToArray();
        UnitBox.SelectedIndex = 0;
    }

    private void Category_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_initialized) return;
        _initialized = false;
        LoadUnits();
        _initialized = true;
        UpdateResults();
    }

    private void Unit_Changed(object sender, SelectionChangedEventArgs e) => UpdateResults();
    private void Changed(object sender, TextChangedEventArgs e) => UpdateResults();

    private void UpdateResults()
    {
        if (!_initialized || UnitBox.SelectedItem is not string unit)
            return;

        if (!double.TryParse(ValueInput.Text, out double value) || !double.IsFinite(value))
        {
            ResultsList.ItemsSource = null;
            return;
        }

        var results = UnitConverter.ConvertAll(CurrentCategory, value, unit);
        ResultsList.ItemsSource = results
            .Select(kv => new UnitRow(kv.Key, kv.Value.ToString("G12", Loc.Culture)))
            .ToArray();
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string v } btn)
            UiHelpers.Copy(v, btn);
    }
}
