using AllTheToolkit.Core.Tools.Text;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Text;

public sealed partial class TextCasePage : Page
{
    public TextCasePage()
    {
        InitializeComponent();
        UpdateStats();
    }

    private void Case_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button &&
            button.Tag is string tag &&
            Enum.TryParse<TextCase>(tag, out var textCase))
        {
            TextInput.Text = TextTools.ConvertCase(TextInput.Text, textCase);
        }
    }

    private void Text_Changed(object sender, TextChangedEventArgs e) => UpdateStats();

    private void UpdateStats()
    {
        var s = TextTools.GetStatistics(TextInput.Text);
        StatsText.Text = Loc.Format("TextCase.Stats", s.Characters, s.CharactersNoSpaces, s.Words, s.Lines);
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        UiHelpers.Copy(TextInput.Text, sender as FrameworkElement);
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        TextInput.Text = "";
    }
}
