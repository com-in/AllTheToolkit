using System.Globalization;
using AllTheToolkit.Core.Tools.Developer;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Parses 5-field cron expressions and previews upcoming run times.
/// 解析 5 段 Cron 表达式并预览未来触发时间。
/// </summary>
public sealed partial class CronParserPage : Page
{
    public CronParserPage()
    {
        InitializeComponent();
        ExprInput.Text = "0 9 * * 1-5";
    }

    private void Preset_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string expr })
            ExprInput.Text = expr;
    }

    private void Changed(object sender, TextChangedEventArgs e)
    {
        ErrorBar.IsOpen = false;
        if (string.IsNullOrWhiteSpace(ExprInput.Text))
        {
            RunsList.ItemsSource = null;
            return;
        }

        try
        {
            var runs = CronParser.GetNextOccurrences(ExprInput.Text, DateTime.Now, 10);
            RunsList.ItemsSource = runs
                .Select(d => d.ToString("yyyy-MM-dd HH:mm (ddd)", CultureInfo.CurrentCulture))
                .ToArray();
        }
        catch (Exception ex)
        {
            RunsList.ItemsSource = null;
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }
}
