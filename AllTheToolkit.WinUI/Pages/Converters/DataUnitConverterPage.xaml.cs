
using System;
using System.Globalization;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using AllTheToolkit.Core.Tools.Converters;

namespace AllTheToolkit.WinUI.Pages.Converters;

public sealed partial class DataUnitConverterPage : Page
{
    // Prevent events from running before initialization.
    // 防止初始化完成前触发事件。
    private bool _initialized;

    public DataUnitConverterPage()
    {
        InitializeComponent();

        UpdateUnits();

        _initialized = true;

        UpdateResults();
    }

    // Represents a conversion result displayed in the UI.
    // 表示显示在界面中的一条转换结果。
    public sealed record ConversionResult(
        string Unit,
        string Value);

    // Update available units according to the selected mode.
    // 根据当前转换模式更新可用单位。
    private void UpdateUnits()
    {
        bool isRate = ModeSelector.SelectedIndex == 0;

        UnitSelector.ItemsSource = isRate
            ? DataUnitConverter.GetRateUnits()
            : DataUnitConverter.GetSizeUnits();

        UnitSelector.SelectedItem = isRate
            ? "Mbps"
            : "GiB";
    }

    // Calculate and display all conversion results.
    // 计算并显示所有单位的转换结果。
    private void UpdateResults()
    {
        if (!_initialized)
            return;

        ErrorBar.IsOpen = false;

        // Clear results when the input is empty.
        // 输入为空时清空转换结果。
        if (string.IsNullOrWhiteSpace(ValueInput.Text))
        {
            ResultsList.ItemsSource = null;
            return;
        }

        // Validate the input value.
        // 验证输入数值是否合法。
        if (!double.TryParse(ValueInput.Text, out double value)
            || !double.IsFinite(value)
            || value < 0)
        {
            ShowError("Please enter a valid non-negative number.");
            return;
        }

        // Get the selected source unit.
        // 获取当前选择的源单位。
        if (UnitSelector.SelectedItem is not string unit)
        {
            ResultsList.ItemsSource = null;
            return;
        }

        try
        {
            // Call the Core conversion methods.
            // 调用 Core 项目中的转换方法。
            var results = ModeSelector.SelectedIndex == 0
                ? DataUnitConverter.ConvertAllRates(value, unit)
                : DataUnitConverter.ConvertAllSizes(value, unit);

            // Convert results into UI-friendly objects.
            // 将转换结果转换为适合界面显示的对象。
            ResultsList.ItemsSource = results
                .Select(item => new ConversionResult(
                    item.Key,
                    item.Value.ToString(
                        "G15",
                        CultureInfo.CurrentCulture)))
                .ToArray();
        }
        catch (ArgumentException ex)
        {
            ShowError(ex.Message);
        }
        catch (OverflowException ex)
        {
            ShowError(ex.Message);
        }
    }

    // Display an error and clear invalid results.
    // 显示错误信息并清除无效结果。
    private void ShowError(string message)
    {
        ResultsList.ItemsSource = null;
        ErrorBar.Message = message;
        ErrorBar.IsOpen = true;
    }

    // Handle conversion mode changes.
    // 处理转换模式切换事件。
    private void ModeSelector_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (!_initialized)
            return;

        _initialized = false;

        UpdateUnits();

        _initialized = true;

        UpdateResults();
    }

    // Handle input value changes.
    // 处理输入数值变化事件。
    private void ValueInput_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        UpdateResults();
    }

    // Handle source unit changes.
    // 处理源单位切换事件。
    private void UnitSelector_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        UpdateResults();
    }

    // Copy the selected result to the clipboard.
    // 将选中的转换结果复制到剪贴板。
    private void CopyButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is Button button &&
            button.Tag is string value)
        {
            var data = new DataPackage();

            data.SetText(value);

            Clipboard.SetContent(data);
        }
    }
}
