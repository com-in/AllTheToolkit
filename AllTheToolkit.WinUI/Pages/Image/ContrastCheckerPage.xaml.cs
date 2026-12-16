using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.WinUI.Localization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AllTheToolkit.WinUI.Pages.Image;

/// <summary>
/// Evaluates WCAG 2.1 color contrast ratio with live text preview.
/// 带实时预览的 WCAG 2.1 文字与背景对比度检测页面。
/// </summary>
public sealed partial class ContrastCheckerPage : Page
{
    public sealed record BadgeRow(string Rule, string Result);

    public ContrastCheckerPage()
    {
        InitializeComponent();
        Update();
    }

    private void Changed(object sender, TextChangedEventArgs e) => Update();

    // Swap input and output and toggle conversion direction.

    // 交换输入输出并切换转换方向。

    private void Swap_Click(object sender, RoutedEventArgs e)
    {
        (FgBox.Text, BgBox.Text) = (BgBox.Text, FgBox.Text);
    }

    private void Update()
    {
        if (FgBox is null || BgBox is null) return;
        if (!ColorConverter.TryParseHex(FgBox.Text, out byte fr, out byte fg, out byte fb) ||
            !ColorConverter.TryParseHex(BgBox.Text, out byte br, out byte bg, out byte bb))
            return;

        var fgBrush = new SolidColorBrush(Color.FromArgb(255, fr, fg, fb));
        var bgBrush = new SolidColorBrush(Color.FromArgb(255, br, bg, bb));

        PreviewCard.Background = bgBrush;
        PreviewLarge.Foreground = fgBrush;
        PreviewNormal.Foreground = fgBrush;

        double l1 = RelativeLuminance(fr, fg, fb);
        double l2 = RelativeLuminance(br, bg, bb);
        double ratio = (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);

        RatioText.Text = Loc.Format("Contrast.Ratio", ratio);
        string pass = Loc.Get("Contrast.Pass");
        string fail = Loc.Get("Contrast.Fail");

        BadgesList.ItemsSource = new BadgeRow[]
        {
            new("WCAG AA — Normal text (≥ 4.5 : 1)", ratio >= 4.5 ? pass : fail),
            new("WCAG AA — Large text (≥ 3.0 : 1)", ratio >= 3.0 ? pass : fail),
            new("WCAG AAA — Normal text (≥ 7.0 : 1)", ratio >= 7.0 ? pass : fail),
            new("WCAG AAA — Large text (≥ 4.5 : 1)", ratio >= 4.5 ? pass : fail),
        };
    }

    private static double RelativeLuminance(byte r, byte g, byte b)
    {
        static double Lin(byte c)
        {
            double s = c / 255.0;
            return s <= 0.03928 ? s / 12.92 : Math.Pow((s + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Lin(r) + 0.7152 * Lin(g) + 0.0722 * Lin(b);
    }
}
