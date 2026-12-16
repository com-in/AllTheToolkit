using AllTheToolkit.Core.Tools.Documents;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Documents;

/// <summary>
/// Converts between CSV tables and JSON arrays of objects.
/// 在 CSV 表格与 JSON 对象数组之间双向转换。
/// </summary>
public sealed partial class CsvJsonPage : Page
{
    private bool _initialized;

    public CsvJsonPage()
    {
        InitializeComponent();
        InputBox.Text = "name,role,offline\nAllTheToolkit,Desktop,true\nFFmpeg,Media,true";
        _initialized = true;
        Convert();
    }

    private void Changed(object sender, SelectionChangedEventArgs e) => Convert();
    private void Input_Changed(object sender, TextChangedEventArgs e) => Convert();

    private void Convert()
    {
        if (!_initialized)
            return;

        ErrorBar.IsOpen = false;
        if (string.IsNullOrWhiteSpace(InputBox.Text))
        {
            OutputBox.Text = "";
            return;
        }

        string tag = (DelimiterBox.SelectedItem as ComboBoxItem)?.Tag as string ?? ",";
        char delimiter = tag == "tab" ? '\t' : tag[0];

        try
        {
            OutputBox.Text = ModeSelector.SelectedIndex == 0
                ? CsvJsonConverter.CsvToJson(InputBox.Text, delimiter)
                : CsvJsonConverter.JsonToCsv(InputBox.Text, delimiter);
        }
        catch (Exception ex)
        {
            OutputBox.Text = "";
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    // Swap input and output and toggle conversion direction.

    // 交换输入输出并切换转换方向。

    private void Swap_Click(object sender, RoutedEventArgs e)
    {
        string output = OutputBox.Text;
        ModeSelector.SelectedIndex = ModeSelector.SelectedIndex == 0 ? 1 : 0;
        InputBox.Text = output;
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    // Clear input, output and status messages.
    // 清空输入、输出与状态提示。
    private void Clear_Click(object sender, RoutedEventArgs e) { InputBox.Text = ""; OutputBox.Text = ""; ErrorBar.IsOpen = false; }
}
