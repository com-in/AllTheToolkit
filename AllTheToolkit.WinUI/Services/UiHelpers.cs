using AllTheToolkit.WinUI.Localization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;

namespace AllTheToolkit.WinUI.Services;

/// <summary>
/// Shared UI helpers.
/// 共享的界面辅助方法。
/// </summary>
public static class UiHelpers
{
    /// <summary>
    /// Copies text and optionally shows a short teaching tip near the source element.
    /// 复制文本，并可在来源控件旁显示简短提示。
    /// </summary>
    public static void Copy(string? text, FrameworkElement? source = null)
    {
        if (string.IsNullOrEmpty(text))
            return;

        var data = new DataPackage();
        data.SetText(text);
        Clipboard.SetContent(data);

        if (source is null || !SettingsService.Current.ShowCopyNotification || source.XamlRoot is null)
            return;

        var flyout = new Flyout
        {
            Content = new TextBlock { Text = Loc.Get("Common.Copied") }
        };

        flyout.ShowAt(source);

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.2) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            flyout.Hide();
        };
        timer.Start();
    }

    /// <summary>
    /// Window handle of the main window (needed by pickers in unpackaged apps).
    /// 主窗口句柄（非打包应用中使用选择器时需要）。
    /// </summary>
    public static nint MainWindowHandle =>
        WinRT.Interop.WindowNative.GetWindowHandle(App.MainAppWindow);
}
