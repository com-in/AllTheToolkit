using AllTheToolkit.Core.Tools.Text;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Text;

/// <summary>
/// Generates Latin or Chinese placeholder text paragraphs.
/// 按指定段落数生成英文或中文占位文本。
/// </summary>
public sealed partial class LoremPage : Page
{
    public LoremPage()
    {
        InitializeComponent();
        Generate();
    }

    private void Generate()
    {
        int n = double.IsNaN(CountBox.Value) ? 3 : Math.Clamp((int)CountBox.Value, 1, 50);
        OutputBox.Text = LoremGenerator.Generate(n, ChineseBox.IsChecked == true);
    }

    private void Generate_Click(object sender, RoutedEventArgs e) => Generate();
    private void Option_Changed(object sender, RoutedEventArgs e) => Generate();
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
}
