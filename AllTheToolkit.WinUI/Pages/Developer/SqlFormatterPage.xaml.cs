using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Formats or minifies SQL queries locally.
/// 在本地格式化或压缩 SQL 查询语句。
/// </summary>
public sealed partial class SqlFormatterPage : Page
{
    public SqlFormatterPage()
    {
        InitializeComponent();
        InputBox.Text = "select u.id, u.name from users u inner join orders o on u.id = o.user_id where o.status = 'paid' and o.total > 100 order by o.created_at desc limit 20";
    }

    private void Format_Click(object sender, RoutedEventArgs e) => OutputBox.Text = SqlFormatter.Format(InputBox.Text);
    private void Minify_Click(object sender, RoutedEventArgs e) => OutputBox.Text = SqlFormatter.Minify(InputBox.Text);
    // Copy the result text to the clipboard.
    // 将结果文本复制到剪贴板。
    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    // Clear input, output and status messages.
    // 清空输入、输出与状态提示。
    private void Clear_Click(object sender, RoutedEventArgs e) { InputBox.Text = ""; OutputBox.Text = ""; }
}
