using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Pages.Settings;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace AllTheToolkit;

public sealed partial class MainPage : Page
{
    // Current shell section (nav tag), used to refresh after favorites change.
    // 当前主界面分区（导航标签），用于收藏变化后刷新。
    private string _section = "Home";

    public MainPage() : this(false)
    {
    }

    public MainPage(bool openSettings)
    {
        InitializeComponent();

        ApplyNavPaneMode();

        Loaded += (_, _) =>
        {
            if (RootNavigation.SettingsItem is NavigationViewItem settingsItem)
                settingsItem.Content = Loc.Get("Nav.Settings");

            if (openSettings)
            {
                RootNavigation.SelectedItem = RootNavigation.SettingsItem;
                OpenSettings();
            }
            else
            {
                RootNavigation.SelectedItem = HomeItem;
                ShowSection("Home");
            }
        };
    }

    /// <summary>
    /// Applies navigation pane style from settings.
    /// 根据设置应用导航栏样式。
    /// </summary>
    public void ApplyNavPaneMode()
    {
        RootNavigation.PaneDisplayMode = SettingsService.Current.NavPane switch
        {
            "top" => NavigationViewPaneDisplayMode.Top,
            "compact" => NavigationViewPaneDisplayMode.LeftCompact,
            _ => NavigationViewPaneDisplayMode.Left
        };
    }

    // ── Navigation / 导航 ──

    private void Navigation_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.IsSettingsInvoked)
        {
            OpenSettings();
            return;
        }

        if (args.InvokedItemContainer?.Tag is string tag)
            ShowSection(tag);
    }

    /// <summary>
    /// Shows a list of tools for a nav section.
    /// 显示某个导航分区的工具列表。
    /// </summary>
    private void ShowSection(string tag)
    {
        _section = tag;
        ShowShell();

        var settings = SettingsService.Current;
        bool isHome = tag == "Home";

        IEnumerable<ToolInfo> tools = tag switch
        {
            "Home" => ToolRegistry.All,
            "Favorites" => settings.Favorites.Select(ToolRegistry.Find).OfType<ToolInfo>(),
            "Recent" => settings.Recent.Select(ToolRegistry.Find).OfType<ToolInfo>(),
            _ => ToolRegistry.All.Where(t => t.Category == tag)
        };

        var recent = settings.Recent.Select(ToolRegistry.Find).OfType<ToolInfo>().ToList();

        PageTitle.Text = Loc.Get("Nav." + tag);
        WelcomeBanner.Visibility = Show(isHome && settings.ShowWelcomeBanner);
        RecentHeader.Visibility = RecentGrid.Visibility = Show(isHome && recent.Count > 0);
        RecentGrid.ItemsSource = isHome ? recent : null;
        SectionHeader.Visibility = Show(isHome);

        SetTools(tools.ToList(), tag switch
        {
            "Favorites" => "Empty.Favorites",
            "Recent" => "Empty.Recent",
            _ => "Empty.Category"
        });
    }

    private void ShowSearchResults(string query)
    {
        _section = "Search";
        ShowShell();

        PageTitle.Text = Loc.Format("Search.Results", query.Trim());
        WelcomeBanner.Visibility = Visibility.Collapsed;
        RecentHeader.Visibility = RecentGrid.Visibility = Visibility.Collapsed;
        SectionHeader.Visibility = Visibility.Collapsed;

        SetTools(ToolRegistry.Search(query).ToList(), "Empty.Search");
        RootNavigation.SelectedItem = null;
    }

    private void SetTools(List<ToolInfo> tools, string emptyKey)
    {
        ToolsGrid.ItemsSource = tools;
        EmptyText.Text = Loc.Get(emptyKey);
        EmptyText.Visibility = Show(tools.Count == 0);
    }

    private static Visibility Show(bool visible) => visible ? Visibility.Visible : Visibility.Collapsed;

    // ── Tool cards / 工具卡片 ──

    private void ToolGrid_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (e.ClickedItem is ToolInfo tool)
            OpenTool(tool);
    }

    // Context menu: open / toggle favorite.
    // 右键菜单：打开 / 切换收藏。
    private void ToolGrid_RightTapped(object sender, RightTappedRoutedEventArgs e)
    {
        if (e.OriginalSource is not FrameworkElement element ||
            element.DataContext is not ToolInfo tool)
            return;

        bool isFavorite = SettingsService.IsFavorite(tool.Id);

        var open = new MenuFlyoutItem
        {
            Text = Loc.Get("Menu.Open"),
            Icon = new SymbolIcon(Symbol.OpenWith)
        };
        open.Click += (_, _) => OpenTool(tool);

        var favorite = new MenuFlyoutItem
        {
            Text = Loc.Get(isFavorite ? "Menu.Unfavorite" : "Menu.Favorite"),
            Icon = new SymbolIcon(isFavorite ? Symbol.UnFavorite : Symbol.Favorite)
        };
        favorite.Click += (_, _) =>
        {
            SettingsService.ToggleFavorite(tool.Id);

            if (_section == "Favorites")
                ShowSection(_section);
        };

        var flyout = new MenuFlyout();
        flyout.Items.Add(open);
        flyout.Items.Add(favorite);
        flyout.ShowAt(element, e.GetPosition(element));
        e.Handled = true;
    }

    private async void OpenTool(ToolInfo tool)
    {
        if (tool.PageType is null)
        {
            var dialog = new ContentDialog
            {
                Title = tool.Name,
                Content = Loc.Get("Dialog.InDevelopment"),
                CloseButtonText = Loc.Get("Common.OK"),
                XamlRoot = XamlRoot,
                RequestedTheme = ActualTheme
            };

            await dialog.ShowAsync();
            return;
        }

        SettingsService.AddRecent(tool.Id);
        ShowInFrame(tool.PageType);
    }

    private void OpenSettings() => ShowInFrame(typeof(SettingsPage));

    // Show a page inside the shell.
    // 在主界面中显示页面。
    private void ShowInFrame(Type pageType)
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
        ToolFrame.Visibility = Visibility.Collapsed;
        ShellContent.Visibility = Visibility.Visible;
    }

    // ── Search / 搜索 ──

    private void SearchBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            sender.ItemsSource = ToolRegistry.Search(sender.Text).ToList();
    }

    private void SearchBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        if (args.ChosenSuggestion is ToolInfo tool)
        {
            OpenTool(tool);
            sender.Text = "";
        }
        else if (!string.IsNullOrWhiteSpace(args.QueryText))
        {
            ShowSearchResults(args.QueryText);
        }
    }
}
