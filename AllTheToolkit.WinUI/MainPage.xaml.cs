
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        InitializeComponent();

        QuickTools.ItemsSource = new ToolItem[]
        {
            new("Image converter",
                "Convert image formats", "\uEB9F"),

            new("Audio converter",
                "Convert audio files", "\uE8D6"),

            new("Video converter",
                "Convert video formats", "\uE714"),

            new("JSON formatter",
                "Format and validate JSON", "\uE943"),

            new("File hash",
                "Calculate file checksums", "\uE72E"),

            new("Unit converter",
                "Convert common units", "\uE8AB")
        };
    }

    private void Navigation_SelectionChanged(
        NavigationView sender,
        NavigationViewSelectionChangedEventArgs args)
    {
        if (PageTitle is null ||
            HomeContent is null ||
            PlaceholderText is null)
            return;

        if (args.IsSettingsSelected)
        {
            PageTitle.Text = "Settings";
            HomeContent.Visibility = Visibility.Collapsed;
            PlaceholderText.Visibility = Visibility.Visible;
            return;
        }

        if (args.SelectedItem is not NavigationViewItem item)
            return;

        PageTitle.Text = item.Content?.ToString() ?? "";

        bool isHome = item.Tag?.ToString() == "Home";

        HomeContent.Visibility = isHome
            ? Visibility.Visible
            : Visibility.Collapsed;

        PlaceholderText.Visibility = isHome
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private async void QuickTools_ItemClick(
        object sender,
        ItemClickEventArgs e)
    {
        if (e.ClickedItem is not ToolItem tool)
            return;

        var dialog = new ContentDialog
        {
            Title = tool.Name,
            Content = "This tool is under development.",
            CloseButtonText = "OK",
            XamlRoot = XamlRoot
        };

        await dialog.ShowAsync();
    }
}

public sealed record ToolItem(
    string Name,
    string Description,
    string Glyph);
