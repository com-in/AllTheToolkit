using AllTheToolkit.Core.Tools.Documents;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Documents;

/// <summary>
/// Converts Markdown text into clean HTML locally.
/// 在本地将 Markdown 文本实时转换为干净的 HTML。
/// </summary>
public sealed partial class MarkdownHtmlPage : Page
{
    public MarkdownHtmlPage()
    {
        InitializeComponent();
        InputBox.Text = "# AllTheToolkit\n\nAll your tools, **all local**.\n\n- Fast\n- Offline\n- `Open Source`";
    }

    private void Changed(object sender, TextChangedEventArgs e) => OutputBox.Text = MarkdownConverter.ToHtml(InputBox.Text);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    // Clear input, output and status messages.
    // 清空输入、输出与状态提示。
    private void Clear_Click(object sender, RoutedEventArgs e) { InputBox.Text = ""; OutputBox.Text = ""; }
}
