using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AllTheToolkit.WinUI.Pages.Converters;

/// <summary>
/// Converts colors between HEX, RGB, HSL and CMYK with live preview.
/// 带实时预览的 HEX、RGB、HSL 与 CMYK 颜色转换页面。
/// </summary>
public sealed partial class ColorConverterPage : Page
{
    // Slider defaults raise ValueChanged while later XAML fields are still null.
    // XAML 载入默认滑块值时可能提前触发事件，此时后续控件尚未初始化。
    private bool _updating = true;

    public sealed record ColorRow(string Label, string Value);

    public ColorConverterPage()
    {
        InitializeComponent();
        ApplyRgb(0, 120, 212, updateHex: true);
    }

    private void Hex_Changed(object sender, TextChangedEventArgs e)
    {
        if (_updating)
            return;

        if (ColorConverter.TryParseHex(HexInput.Text, out byte r, out byte g, out byte b))
            ApplyRgb(r, g, b, updateHex: false);
    }

    private void Rgb_Changed(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (_updating)
            return;

        ApplyRgb((byte)RSlider.Value, (byte)GSlider.Value, (byte)BSlider.Value, updateHex: true);
    }

    private void ApplyRgb(byte r, byte g, byte b, bool updateHex)
    {
        _updating = true;

        RSlider.Value = r;
        GSlider.Value = g;
        BSlider.Value = b;
        RText.Text = r.ToString();
        GText.Text = g.ToString();
        BText.Text = b.ToString();

        string hex = ColorConverter.ToHex(r, g, b);
        if (updateHex)
            HexInput.Text = hex;

        PreviewSwatch.Background = new SolidColorBrush(Color.FromArgb(255, r, g, b));

        var (h, s, l) = ColorConverter.RgbToHsl(r, g, b);
        var (c, m, y, k) = ColorConverter.RgbToCmyk(r, g, b);

        ResultsList.ItemsSource = new ColorRow[]
        {
            new("HEX", hex),
            new("RGB", $"rgb({r}, {g}, {b})"),
            new("HSL", $"hsl({h:0}, {s:0}%, {l:0}%)"),
            new("CMYK", $"cmyk({c:0}%, {m:0}%, {y:0}%, {k:0}%)"),
        };

        _updating = false;
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string value } btn)
            UiHelpers.Copy(value, btn);
    }
}
