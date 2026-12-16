using System.Text.RegularExpressions;
using AllTheToolkit.WinUI.Localization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Text;

/// <summary>
/// Tests regular expressions with flags, match listing and replacement.
/// 测试正则表达式、列出匹配项并执行文本替换。
/// </summary>
public sealed partial class RegexTesterPage : Page
{
    private bool _initialized;

    public sealed record MatchRow(string Position, string Value);

    public RegexTesterPage()
    {
        InitializeComponent();
        PatternBox.Text = @"\b\w+@\w+\.\w+\b";
        InputBox.Text = "Contact: alice@example.com or bob@allthetoolkit.dev";
        _initialized = true;
        Evaluate();
    }

    private void Changed(object sender, TextChangedEventArgs e) => Evaluate();
    private void Option_Changed(object sender, RoutedEventArgs e) => Evaluate();

    private void Evaluate()
    {
        if (!_initialized)
            return;

        ErrorBar.IsOpen = false;
        if (string.IsNullOrEmpty(PatternBox.Text))
        {
            MatchesHeader.Text = Loc.Format("Regex.Matches", 0);
            MatchesList.ItemsSource = null;
            ReplacedBox.Visibility = Visibility.Collapsed;
            return;
        }

        RegexOptions options = RegexOptions.None;
        if (IgnoreCaseBox.IsChecked == true) options |= RegexOptions.IgnoreCase;
        if (MultilineBox.IsChecked == true) options |= RegexOptions.Multiline;
        if (SinglelineBox.IsChecked == true) options |= RegexOptions.Singleline;

        try
        {
            var regex = new Regex(PatternBox.Text, options, TimeSpan.FromSeconds(1));
            var matches = regex.Matches(InputBox.Text);

            MatchesHeader.Text = Loc.Format("Regex.Matches", matches.Count);
            MatchesList.ItemsSource = matches
                .Take(200)
                .Select(m => new MatchRow($"[{m.Index}..{m.Index + m.Length}]", m.Value))
                .ToArray();

            if (!string.IsNullOrEmpty(ReplaceBox.Text))
            {
                ReplacedBox.Text = regex.Replace(InputBox.Text, ReplaceBox.Text);
                ReplacedBox.Visibility = Visibility.Visible;
            }
            else
            {
                ReplacedBox.Visibility = Visibility.Collapsed;
            }
        }
        catch (Exception ex)
        {
            MatchesHeader.Text = Loc.Format("Regex.Matches", 0);
            MatchesList.ItemsSource = null;
            ReplacedBox.Visibility = Visibility.Collapsed;
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }
}
