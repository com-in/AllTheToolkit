using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Encodes UTF-8 text to Base64 or decodes Base64 back to text.
/// 将 UTF-8 文本编码为 Base64 或解码还原为文本。
/// </summary>
public sealed partial class Base64Page : Page
{
    private bool _initialized;

    public Base64Page()
    {
        InitializeComponent();
        _initialized = true;
    }

    private void Changed(object sender, RoutedEventArgs e) => Update();
    private void Input_Changed(object sender, TextChangedEventArgs e) => Update();

    private void Update()
    {
        if (!_initialized)
            return;

        bool encode = ModeSelector.SelectedIndex == 0;
        UrlSafeBox.IsEnabled = encode;
        ErrorBar.IsOpen = false;

        if (string.IsNullOrEmpty(InputBox.Text))
        {
            OutputBox.Text = "";
            return;
        }

        try
        {
            OutputBox.Text = encode
                ? Base64Codec.Encode(InputBox.Text, UrlSafeBox.IsChecked == true)
                : Base64Codec.Decode(InputBox.Text);
        }
        catch (Exception)
        {
            OutputBox.Text = "";
            ErrorBar.Message = Loc.Get("Base64.Invalid");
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
        ErrorBar.IsOpen = false;
    }
}
