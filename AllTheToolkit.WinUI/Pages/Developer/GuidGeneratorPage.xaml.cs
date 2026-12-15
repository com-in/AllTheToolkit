using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

public sealed partial class GuidGeneratorPage : Page
{
    public GuidGeneratorPage()
    {
        InitializeComponent();
        Generate();
    }

    private void Generate()
    {
        int count = double.IsNaN(CountBox.Value) ? 1 : Math.Clamp((int)CountBox.Value, 1, 1000);
        var list = GuidGenerator.Generate(
            count,
            UpperBox.IsChecked == true,
            HyphensBox.IsChecked == true,
            BracesBox.IsChecked == true,
            V7Box.IsChecked == true);

        OutputBox.Text = string.Join(Environment.NewLine, list);
    }

    private void Generate_Click(object sender, RoutedEventArgs e) => Generate();
    private void Option_Changed(object sender, RoutedEventArgs e) => Generate();

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    }
}
