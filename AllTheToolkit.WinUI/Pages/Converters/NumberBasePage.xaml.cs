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
        RadixA.ValueChanged += (_, _) => ChangeRadix(RadixA, CustomA);
        RadixB.ValueChanged += (_, _) => ChangeRadix(RadixB, CustomB);
        DecBox.Text = "255";
    }

    // Preserve the current integer when the user changes a display base.
    // 改变显示进制时保留当前整数值。
    private void ChangeRadix(NumberBox selector, TextBox target)
    {
        if (!double.IsFinite(selector.Value) || selector.Value != Math.Truncate(selector.Value))
        {
            selector.Value = int.Parse((string)target.Tag);
            return;
        }
        target.Tag = ((int)selector.Value).ToString();
        Synchronize(DecBox, 10);
    }

    private void CopyCustom_Click(object sender, RoutedEventArgs e) =>
        UiHelpers.Copy(sender is Button { Tag: "A" } ? CustomA.Text : CustomB.Text, sender as FrameworkElement);

    private void Box_Changed(object sender, TextChangedEventArgs e)
    {
        if (_updating || sender is not TextBox source || source.Tag is not string tag || !int.TryParse(tag, out int fromBase))
            return;

        Synchronize(source, fromBase);
    }

    private void Synchronize(TextBox source, int fromBase)
    {
        _updating = true;
        ErrorBar.IsOpen = false;

        try
        {
            var value = string.IsNullOrWhiteSpace(source.Text) ? (System.Numerics.BigInteger?)null
                : NumberBaseConverter.Parse(source.Text, fromBase);
            foreach (var box in new[] { DecBox, HexBox, OctBox, BinBox, CustomA, CustomB })
                if (box != source)
                    box.Text = value.HasValue ? NumberBaseConverter.Format(value.Value, int.Parse((string)box.Tag)) : "";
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
