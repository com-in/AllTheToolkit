using System.Text.Json;
using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Formats, minifies and validates JSON text locally.
/// 在本地格式化、压缩并校验 JSON 文本。
/// </summary>
public sealed partial class JsonFormatterPage : Page
{
    public JsonFormatterPage()
    {
        InitializeComponent();
        InputBox.Text = "{\"app\":\"AllTheToolkit\",\"offline\":true,\"tools\":[\"JSON\",\"Hash\",\"Base64\"]}";
    }

    private void Format_Click(object sender, RoutedEventArgs e)
    {
        Run(json =>
        {
            int indent = int.TryParse((IndentBox.SelectedItem as ComboBoxItem)?.Tag as string, out int n) ? n : 2;
            return JsonFormatter.Format(json, indent, SortKeysBox.IsChecked == true);
        });
    }

    private void Minify_Click(object sender, RoutedEventArgs e)
    {
        Run(JsonFormatter.Minify);
    }

    private void Run(Func<string, string> transform)
    {
        if (string.IsNullOrWhiteSpace(InputBox.Text))
        {
            OutputBox.Text = "";
            ShowStatus(InfoBarSeverity.Warning, Loc.Get("Json.Empty"));
            return;
        }

        try
        {
            OutputBox.Text = transform(InputBox.Text);
            ShowStatus(InfoBarSeverity.Success, Loc.Get("Json.Valid"));
        }
        catch (JsonException ex)
        {
            OutputBox.Text = "";
            long line = (ex.LineNumber ?? 0) + 1;
            long pos = (ex.BytePositionInLine ?? 0) + 1;
            ShowStatus(InfoBarSeverity.Error, Loc.Format("Json.Invalid", line, pos, ex.Message));
        }
    }

    private void ShowStatus(InfoBarSeverity severity, string message)
    {
        StatusBar.Severity = severity;
        StatusBar.Message = message;
        StatusBar.IsOpen = true;
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    }

    // Clear input, output and status messages.

    // 清空输入、输出与状态提示。

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        InputBox.Text = "";
        OutputBox.Text = "";
        StatusBar.IsOpen = false;
    }
}
