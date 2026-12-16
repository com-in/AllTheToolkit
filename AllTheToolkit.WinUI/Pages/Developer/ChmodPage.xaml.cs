using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Calculates Unix file permissions in octal and symbolic notation.
/// 计算 Unix 文件权限的八进制与符号表示形式。
/// </summary>
public sealed partial class ChmodPage : Page
{
    public ChmodPage()
    {
        InitializeComponent();
        Update();
    }

    private void Check_Changed(object sender, RoutedEventArgs e) => Update();

    private void Update()
    {
        int o = Bits(OR, OW, OX);
        int g = Bits(GR, GW, GX);
        int t = Bits(TR, TW, TX);

        string octal = $"{o}{g}{t}";
        string sym = Sym(OR, OW, OX) + Sym(GR, GW, GX) + Sym(TR, TW, TX);

        OctalText.Text = octal;
        SymText.Text = sym;
        CmdText.Text = $"chmod {octal} filename";
    }

    private static int Bits(CheckBox r, CheckBox w, CheckBox x)
        => (r.IsChecked == true ? 4 : 0) + (w.IsChecked == true ? 2 : 0) + (x.IsChecked == true ? 1 : 0);

    private static string Sym(CheckBox r, CheckBox w, CheckBox x)
        => $"{(r.IsChecked == true ? 'r' : '-')}{(w.IsChecked == true ? 'w' : '-')}{(x.IsChecked == true ? 'x' : '-')}";

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void CopyOctal_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OctalText.Text, sender as FrameworkElement);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void CopySym_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(SymText.Text, sender as FrameworkElement);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void CopyCmd_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(CmdText.Text, sender as FrameworkElement);
}
