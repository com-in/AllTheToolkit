using AllTheToolkit.Core.Tools.Text;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Text;

/// <summary>
/// Sorts, deduplicates, reverses, trims and numbers lines of text.
/// 对文本行执行排序、去重、反转、去空行与加行号操作。
/// </summary>
public sealed partial class LineToolsPage : Page
{
    public LineToolsPage()
    {
        InitializeComponent();
        TextInput.Text = "banana\napple\ncherry\napple\n\ndate";
    }

    private void Op_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string op }) return;

        TextInput.Text = op switch
        {
            "SortAsc" => LineTools.SortAsc(TextInput.Text),
            "SortDesc" => LineTools.SortDesc(TextInput.Text),
            "SortLen" => LineTools.SortByLength(TextInput.Text),
            "Dedupe" => LineTools.Deduplicate(TextInput.Text),
            "RemoveEmpty" => LineTools.RemoveEmpty(TextInput.Text),
            "Trim" => LineTools.TrimLines(TextInput.Text),
            "Reverse" => LineTools.Reverse(TextInput.Text),
            "Number" => LineTools.NumberLines(TextInput.Text),
            "Shuffle" => LineTools.Shuffle(TextInput.Text),
            _ => TextInput.Text
        };
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(TextInput.Text, sender as FrameworkElement);
    // Clear input, output and status messages.
    // 清空输入、输出与状态提示。
    private void Clear_Click(object sender, RoutedEventArgs e) => TextInput.Text = "";
}
