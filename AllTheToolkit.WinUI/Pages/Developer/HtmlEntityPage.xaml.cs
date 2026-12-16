using System.Net;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Encodes special characters into HTML entities or decodes them back.
/// 将特殊字符编码为 HTML 实体或解码还原。
/// </summary>
public sealed partial class HtmlEntityPage : Page
{
    private bool _initialized;

    public HtmlEntityPage()
    {
        InitializeComponent();
        InputBox.Text = "<div class=\"card\">AllTheToolkit &amp; Friends</div>";
        _initialized = true;
        Update();
    }

    private void Changed(object sender, SelectionChangedEventArgs e) => Update();
    private void Input_Changed(object sender, TextChangedEventArgs e) => Update();

    private void Update()
    {
        if (!_initialized) return;
        OutputBox.Text = ModeSelector.SelectedIndex == 0
            ? WebUtility.HtmlEncode(InputBox.Text)
            : WebUtility.HtmlDecode(InputBox.Text);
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
    private void Clear_Click(object sender, RoutedEventArgs e) { InputBox.Text = ""; OutputBox.Text = ""; }
}
