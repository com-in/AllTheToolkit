
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using AllTheToolkit.WinUI.Pages.Converters;

namespace AllTheToolkit;

public sealed partial class MainPage : Page
{
    public MainPage()
    {
        InitializeComponent();

        QuickTools.ItemsSource = new ToolItem[]
        {
            new("Data unit converter",
                "Convert data sizes and rates", "\uE8EF",
                typeof(DataUnitConverterPage)),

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

        ShowShell();

        if (args.IsSettingsSelected)
        {
            PageTitle.Text = "Settings";
            HomeContent.Visibility = Visibility.Collapsed;
            PlaceholderText.Visibility = Visibility.Visible;
            return;
        }

        if (args.SelectedItem is not NavigationViewItem item)
            return;

        // Converters currently opens the data unit converter directly.
        // 转换器分类暂时直接打开数据单位转换工具。
        if (item.Tag?.ToString() == "Converters")
        {
            OpenTool(typeof(DataUnitConverterPage));
            return;
        }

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

        if (tool.PageType is not null)
        {
            OpenTool(tool.PageType);
            return;
        }

        var dialog = new ContentDialog
        {
            Title = tool.Name,
            Content = "This tool is under development.",
            CloseButtonText = "OK",
            XamlRoot = XamlRoot
        };

        await dialog.ShowAsync();
    }

    // Show a tool page inside the shell.
    // 在主界面中显示工具页面。
    private void OpenTool(Type pageType)
    {
        if (ToolFrame.Content?.GetType() != pageType)
            ToolFrame.Navigate(pageType);

        ShellContent.Visibility = Visibility.Collapsed;
        ToolFrame.Visibility = Visibility.Visible;
    }

    // Return to the built-in shell content.
    // 返回主界面内置内容。
    private void ShowShell()
    {
        if (ToolFrame is null || ShellContent is null)
            return;

        ToolFrame.Visibility = Visibility.Collapsed;
        ShellContent.Visibility = Visibility.Visible;
    }
}

public sealed record ToolItem(
    string Name,
    string Description,
    string Glyph,
    Type? PageType = null);
