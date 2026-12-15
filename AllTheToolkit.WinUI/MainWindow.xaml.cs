using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace AllTheToolkit;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        AppWindow.Resize(new Windows.Graphics.SizeInt32(1200, 800));

        Reload(openSettings: false);
    }

    /// <summary>
    /// Recreates the UI (used after a language change).
    /// 重新创建界面（语言切换后使用）。
    /// </summary>
    public void Reload(bool openSettings)
    {
        Content = new MainPage(openSettings);
        ApplyAppearance();
    }

    /// <summary>
    /// Applies theme and backdrop from settings.
    /// 根据设置应用主题和背景材质。
    /// </summary>
    public void ApplyAppearance()
    {
        var settings = SettingsService.Current;

        SystemBackdrop = settings.Backdrop switch
        {
            "micaalt" => new MicaBackdrop { Kind = MicaKind.BaseAlt },
            "acrylic" => new DesktopAcrylicBackdrop(),
            "none" => null,
            _ => new MicaBackdrop()
        };

        if (Content is FrameworkElement root)
        {
            root.RequestedTheme = settings.Theme switch
            {
                "light" => ElementTheme.Light,
                "dark" => ElementTheme.Dark,
                _ => ElementTheme.Default
            };

            // Without a backdrop the page needs an opaque background.
            // 不使用背景材质时，页面需要不透明背景。
            if (root is Control control)
            {
                control.Background = settings.Backdrop == "none"
                    ? (Brush)Application.Current.Resources["ApplicationPageBackgroundThemeBrush"]
                    : null;
            }

            // Keep caption buttons readable in the chosen theme.
            // 让标题栏按钮在所选主题下保持清晰。
            AppWindow.TitleBar.PreferredTheme = root.RequestedTheme switch
            {
                ElementTheme.Light => TitleBarTheme.Light,
                ElementTheme.Dark => TitleBarTheme.Dark,
                _ => TitleBarTheme.UseDefaultAppMode
            };
        }
    }
}
