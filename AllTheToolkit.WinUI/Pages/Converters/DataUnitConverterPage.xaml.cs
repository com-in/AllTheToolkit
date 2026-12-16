using System;
using System.Linq;
using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Converters;

/// <summary>
/// Converts data sizes and transfer rates across SI and IEC units.
/// 在 SI 与 IEC 单位之间换算数据大小和传输速率。
/// </summary>
public sealed partial class DataUnitConverterPage : Page
{
    private bool _initialized;

    public DataUnitConverterPage()
    {
        InitializeComponent();

        UpdateUnits();

        _initialized = true;

        UpdateResults();
    }

    public sealed record ConversionResult(string Unit, string Value);

    private void UpdateUnits()
    {
        bool isRate = ModeSelector.SelectedIndex == 0;

        UnitSelector.ItemsSource = isRate
            ? DataUnitConverter.GetRateUnits()
            : DataUnitConverter.GetSizeUnits();

        UnitSelector.SelectedItem = isRate ? "Mbps" : "GiB";
    }

    private void UpdateResults()
    {
        if (!_initialized)
            return;

        ErrorBar.IsOpen = false;

        if (string.IsNullOrWhiteSpace(ValueInput.Text))
        {
            ResultsList.ItemsSource = null;
            return;
        }

        if (!double.TryParse(ValueInput.Text, out double value)
            || !double.IsFinite(value)
            || value < 0)
        {
            ShowError(Loc.Get("DataUnit.Invalid"));
            return;
        }

        if (UnitSelector.SelectedItem is not string unit)
        {
            ResultsList.ItemsSource = null;
            return;
        }

        try
        {
            var results = ModeSelector.SelectedIndex == 0
                ? DataUnitConverter.ConvertAllRates(value, unit)
                : DataUnitConverter.ConvertAllSizes(value, unit);

            ResultsList.ItemsSource = results
                .Select(item => new ConversionResult(
                    item.Key,
                    item.Value.ToString("G15", Loc.Culture)))
                .ToArray();
        }
        catch (OverflowException)
        {
            ShowError(Loc.Get("DataUnit.Overflow"));
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void ShowError(string message)
    {
        ResultsList.ItemsSource = null;
        ErrorBar.Message = message;
        ErrorBar.IsOpen = true;
    }

    private void ModeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_initialized)
            return;

        _initialized = false;
        UpdateUnits();
        _initialized = true;
        UpdateResults();
    }

    private void ValueInput_TextChanged(object sender, TextChangedEventArgs e) => UpdateResults();

    private void UnitSelector_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateResults();

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string value)
            UiHelpers.Copy(value, button);
    }
}
