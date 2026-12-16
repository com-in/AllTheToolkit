using System.Xml.Linq;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Documents;

/// <summary>
/// Formats, minifies and validates XML documents locally via XDocument.
/// 使用 XDocument 在本地格式化、压缩并校验 XML 文档。
/// </summary>
public sealed partial class XmlFormatterPage : Page
{
    public XmlFormatterPage()
    {
        InitializeComponent();
        InputBox.Text = "<toolkit><name>AllTheToolkit</name><offline>true</offline><tools><item>XML</item><item>JSON</item></tools></toolkit>";
    }

    private void Format_Click(object sender, RoutedEventArgs e) => Run(SaveOptions.None);
    private void Minify_Click(object sender, RoutedEventArgs e) => Run(SaveOptions.DisableFormatting);

    private void Run(SaveOptions options)
    {
        if (string.IsNullOrWhiteSpace(InputBox.Text))
        {
            OutputBox.Text = "";
            StatusBar.IsOpen = false;
            return;
        }

        try
        {
            var doc = XDocument.Parse(InputBox.Text);
            OutputBox.Text = doc.ToString(options);
            StatusBar.Severity = InfoBarSeverity.Success;
            StatusBar.Message = Loc.Get("Xml.Valid");
            StatusBar.IsOpen = true;
        }
        catch (Exception ex)
        {
            OutputBox.Text = "";
            StatusBar.Severity = InfoBarSeverity.Error;
            StatusBar.Message = ex.Message;
            StatusBar.IsOpen = true;
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    private void Clear_Click(object sender, RoutedEventArgs e) { InputBox.Text = ""; OutputBox.Text = ""; StatusBar.IsOpen = false; }
}
