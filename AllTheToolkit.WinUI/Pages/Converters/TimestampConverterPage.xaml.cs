using System.Globalization;
using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Converters;

/// <summary>
/// Converts between Unix timestamps and readable local/UTC dates.
/// 在 Unix 时间戳与可读的本地/UTC 日期之间转换。
/// </summary>
public sealed partial class TimestampConverterPage : Page
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private bool _initialized;

    public sealed record ResultRow(string Label, string Value);

    public TimestampConverterPage()
    {
        InitializeComponent();

        _timer.Tick += (_, _) => UpdateLive();
        Loaded += (_, _) => _timer.Start();
        Unloaded += (_, _) => _timer.Stop();

        UpdateLive();
        MainInput.Text = DateTimeOffset.Now.ToUnixTimeSeconds().ToString();
        _initialized = true;
        Convert();
    }

    private void UpdateLive()
    {
        var now = DateTimeOffset.Now;
        LiveSecondsText.Text = now.ToUnixTimeSeconds().ToString();
        LiveDateText.Text = now.ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture);
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void CopyLive_Click(object sender, RoutedEventArgs e)
    {
        UiHelpers.Copy(LiveSecondsText.Text, sender as FrameworkElement);
    }

    private void UseNow_Click(object sender, RoutedEventArgs e)
    {
        var now = DateTimeOffset.Now;
        MainInput.Text = ModeSelector.SelectedIndex == 0
            ? now.ToUnixTimeSeconds().ToString()
            : now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }

    private void Mode_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_initialized)
            return;

        bool toDate = ModeSelector.SelectedIndex == 0;
        MainInput.Header = Loc.Get(toDate ? "Timestamp.Timestamp" : "Timestamp.Date");
        UnitSelector.Visibility = toDate ? Visibility.Visible : Visibility.Collapsed;

        var now = DateTimeOffset.Now;
        MainInput.Text = toDate
            ? now.ToUnixTimeSeconds().ToString()
            : now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }

    private void Input_Changed(object sender, TextChangedEventArgs e) => Convert();
    private void Unit_Changed(object sender, SelectionChangedEventArgs e) => Convert();

    private void Convert()
    {
        if (!_initialized)
            return;

        ErrorBar.IsOpen = false;
        string text = MainInput.Text.Trim();

        if (string.IsNullOrEmpty(text))
        {
            ResultsList.ItemsSource = null;
            return;
        }

        if (ModeSelector.SelectedIndex == 0)
            ConvertFromUnix(text);
        else
            ConvertToUnix(text);
    }

    private void ConvertFromUnix(string text)
    {
        if (!long.TryParse(text, out long value))
        {
            ShowError(Loc.Get("Timestamp.InvalidNumber"));
            return;
        }

        string tag = (UnitSelector.SelectedItem as ComboBoxItem)?.Tag as string ?? "auto";
        TimestampUnit unit = tag switch
        {
            "s" => TimestampUnit.Seconds,
            "ms" => TimestampUnit.Milliseconds,
            _ => TimestampConverter.GuessUnit(value)
        };

        try
        {
            DateTimeOffset utc = TimestampConverter.FromUnix(value, unit);
            DateTimeOffset local = utc.ToLocalTime();

            ResultsList.ItemsSource = new ResultRow[]
            {
                new(Loc.Get("Timestamp.Local"), local.ToString("yyyy-MM-dd HH:mm:ss.fff zzz", CultureInfo.InvariantCulture)),
                new(Loc.Get("Timestamp.Utc"), utc.ToString("yyyy-MM-dd HH:mm:ss.fff 'UTC'", CultureInfo.InvariantCulture)),
                new(Loc.Get("Timestamp.Iso"), utc.ToString("O", CultureInfo.InvariantCulture)),
                new(Loc.Get("Timestamp.Relative"), FormatRelative(utc - DateTimeOffset.UtcNow)),
            };
        }
        catch (ArgumentOutOfRangeException)
        {
            ShowError(Loc.Get("Timestamp.OutOfRange"));
        }
    }

    private void ConvertToUnix(string text)
    {
        if (!DateTimeOffset.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.AssumeLocal, out var date) &&
            !DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out date))
        {
            ShowError(Loc.Get("Timestamp.InvalidDate"));
            return;
        }

        ResultsList.ItemsSource = new ResultRow[]
        {
            new(Loc.Get("Timestamp.Seconds"), TimestampConverter.ToUnix(date, TimestampUnit.Seconds).ToString()),
            new(Loc.Get("Timestamp.Milliseconds"), TimestampConverter.ToUnix(date, TimestampUnit.Milliseconds).ToString()),
            new(Loc.Get("Timestamp.Iso"), date.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture)),
        };
    }

    private static string FormatRelative(TimeSpan diff)
    {
        double absSeconds = Math.Abs(diff.TotalSeconds);
        if (absSeconds < 5)
            return Loc.Get("Relative.Now");

        string amount = absSeconds switch
        {
            < 60 => Loc.Format("Relative.Seconds", (int)absSeconds),
            < 3600 => Loc.Format("Relative.Minutes", (int)(absSeconds / 60)),
            < 86400 => Loc.Format("Relative.Hours", (int)(absSeconds / 3600)),
            < 86400 * 365 => Loc.Format("Relative.Days", (int)(absSeconds / 86400)),
            _ => Loc.Format("Relative.Years", (int)(absSeconds / (86400 * 365)))
        };

        return Loc.Format(diff.TotalSeconds < 0 ? "Relative.Past" : "Relative.Future", amount);
    }

    private void ShowError(string message)
    {
        ResultsList.ItemsSource = null;
        ErrorBar.Message = message;
        ErrorBar.IsOpen = true;
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void CopyResult_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string value)
            UiHelpers.Copy(value, button);
    }
}
