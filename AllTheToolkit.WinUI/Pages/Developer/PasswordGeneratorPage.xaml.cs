using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Generates cryptographically secure random passwords with entropy display.
/// 基于加密安全随机源生成高强度密码并估算熵强度。
/// </summary>
public sealed partial class PasswordGeneratorPage : Page
{
    private bool _initialized;

    public PasswordGeneratorPage()
    {
        InitializeComponent();
        _initialized = true;
        Generate();
    }

    private void Slider_Changed(object sender, RangeBaseValueChangedEventArgs e) => Generate();
    private void Option_Changed(object sender, RoutedEventArgs e) => Generate();
    private void Generate_Click(object sender, RoutedEventArgs e) => Generate();

    private void Generate()
    {
        if (!_initialized)
            return;

        int length = (int)LengthSlider.Value;
        LengthLabel.Text = Loc.Format("Password.Length", length);

        PasswordCharSets sets = PasswordCharSets.None;
        if (UpperBox.IsChecked == true) sets |= PasswordCharSets.Upper;
        if (LowerBox.IsChecked == true) sets |= PasswordCharSets.Lower;
        if (DigitsBox.IsChecked == true) sets |= PasswordCharSets.Digits;
        if (SymbolsBox.IsChecked == true) sets |= PasswordCharSets.Symbols;

        if (sets == PasswordCharSets.None)
        {
            PasswordText.Text = "";
            StrengthBar.Value = 0;
            EntropyText.Text = "";
            ErrorBar.Message = Loc.Get("Password.NoSets");
            ErrorBar.IsOpen = true;
            return;
        }

        ErrorBar.IsOpen = false;
        bool excludeAmbiguous = AmbiguousBox.IsChecked == true;

        PasswordText.Text = PasswordGenerator.Generate(length, sets, excludeAmbiguous);

        double bits = PasswordGenerator.EstimateEntropy(length, sets, excludeAmbiguous);
        StrengthBar.Value = Math.Min(bits, StrengthBar.Maximum);

        string level = bits switch
        {
            < 40 => Loc.Get("Password.Weak"),
            < 64 => Loc.Get("Password.Fair"),
            < 96 => Loc.Get("Password.Strong"),
            _ => Loc.Get("Password.VeryStrong")
        };

        EntropyText.Text = Loc.Format("Password.Entropy", level, bits);
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        UiHelpers.Copy(PasswordText.Text, sender as FrameworkElement);
    }
}
