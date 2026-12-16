using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Converters;

/// <summary>
/// Converts arbitrary-size integers between binary, octal, decimal and hex.
/// 在二、八、十、十六进制之间实时转换任意大小整数。
/// </summary>
public sealed partial class NumberBasePage : Page
{
    private bool _updating;

    public NumberBasePage()
    {
        InitializeComponent();
        DecBox.Text = "255";
    }

    private void Box_Changed(object sender, TextChangedEventArgs e)
    {
        if (_updating || sender is not TextBox source || source.Tag is not string tag || !int.TryParse(tag, out int fromBase))
            return;

        _updating = true;
        ErrorBar.IsOpen = false;

        try
        {
            if (string.IsNullOrWhiteSpace(source.Text))
            {
                DecBox.Text = HexBox.Text = OctBox.Text = BinBox.Text = "";
            }
            else
            {
                var value = NumberBaseConverter.Parse(source.Text, fromBase);
                if (fromBase != 10) DecBox.Text = NumberBaseConverter.Format(value, 10);
                if (fromBase != 16) HexBox.Text = NumberBaseConverter.Format(value, 16);
                if (fromBase != 8) OctBox.Text = NumberBaseConverter.Format(value, 8);
                if (fromBase != 2) BinBox.Text = NumberBaseConverter.Format(value, 2);
            }
        }
        catch (Exception ex)
        {
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
        finally
        {
            _updating = false;
        }
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void CopyDec_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(DecBox.Text, sender as FrameworkElement);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void CopyHex_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(HexBox.Text, sender as FrameworkElement);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void CopyOct_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OctBox.Text, sender as FrameworkElement);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void CopyBin_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(BinBox.Text, sender as FrameworkElement);
}
