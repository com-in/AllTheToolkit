using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Encodes/decodes URL strings and parses query string parameters.
/// 编解码 URL 字符串并解析查询参数列表。
/// </summary>
public sealed partial class UrlCodecPage : Page
{
    private bool _initialized;

    public sealed record ParamRow(string Key, string Value);

    public UrlCodecPage()
    {
        InitializeComponent();
        InputBox.Text = "https://example.com/search?q=AllTheToolkit&lang=zh-CN";
        _initialized = true;
        Update();
    }

    private void Changed(object sender, SelectionChangedEventArgs e) => Update();
    private void Input_Changed(object sender, TextChangedEventArgs e) => Update();

    private void Update()
    {
        if (!_initialized)
            return;

        ErrorBar.IsOpen = false;
        string text = InputBox.Text;

        if (string.IsNullOrEmpty(text))
        {
            OutputBox.Text = "";
            ParamsHeader.Visibility = Visibility.Collapsed;
            ParamsList.ItemsSource = null;
            return;
        }

        try
        {
            OutputBox.Text = ModeSelector.SelectedIndex == 0
                ? Uri.EscapeDataString(text)
                : Uri.UnescapeDataString(text);
        }
        catch (Exception ex)
        {
            OutputBox.Text = "";
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }

        ParseQueryParams(text);
    }

    private void ParseQueryParams(string text)
    {
        int qIdx = text.IndexOf('?');
        string query = qIdx >= 0 ? text[(qIdx + 1)..] : "";
        int hashIdx = query.IndexOf('#');
        if (hashIdx >= 0) query = query[..hashIdx];

        if (string.IsNullOrWhiteSpace(query))
        {
            ParamsHeader.Visibility = Visibility.Collapsed;
            ParamsList.ItemsSource = null;
            return;
        }

        var rows = query
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair =>
            {
                int eq = pair.IndexOf('=');
                string k = eq >= 0 ? pair[..eq] : pair;
                string v = eq >= 0 ? pair[(eq + 1)..] : "";
                return new ParamRow(Uri.UnescapeDataString(k.Replace('+', ' ')), Uri.UnescapeDataString(v.Replace('+', ' ')));
            })
            .ToArray();

        ParamsHeader.Visibility = rows.Length > 0 ? Visibility.Visible : Visibility.Collapsed;
        ParamsList.ItemsSource = rows;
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
