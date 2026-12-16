using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Converters;

/// <summary>
/// Converts between Arabic integers (1–3999) and Roman numerals.
/// 在阿拉伯数字（1–3999）与罗马数字之间双向转换。
/// </summary>
public sealed partial class RomanNumeralPage : Page
{
    private bool _updating;

    public RomanNumeralPage()
    {
        InitializeComponent();
        ArabicBox.Text = "2026";
    }

    private void Arabic_Changed(object sender, TextChangedEventArgs e)
    {
        if (_updating) return;
        _updating = true;
        ErrorBar.IsOpen = false;
        try
        {
            if (string.IsNullOrWhiteSpace(ArabicBox.Text))
                RomanBox.Text = "";
            else if (int.TryParse(ArabicBox.Text.Trim(), out int n))
                RomanBox.Text = RomanNumeralConverter.ToRoman(n);
            else
                throw new FormatException("Enter an integer between 1 and 3999.");
        }
        catch (Exception ex)
        {
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
        finally { _updating = false; }
    }

    private void Roman_Changed(object sender, TextChangedEventArgs e)
    {
        if (_updating) return;
        _updating = true;
        ErrorBar.IsOpen = false;
        try
        {
            if (string.IsNullOrWhiteSpace(RomanBox.Text))
                ArabicBox.Text = "";
            else
                ArabicBox.Text = RomanNumeralConverter.FromRoman(RomanBox.Text).ToString();
        }
        catch (Exception ex)
        {
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
        finally { _updating = false; }
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void CopyArabic_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(ArabicBox.Text, sender as FrameworkElement);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void CopyRoman_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(RomanBox.Text, sender as FrameworkElement);
}
