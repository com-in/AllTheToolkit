using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

public sealed partial class Base64Page : Page
{
    private bool _initialized;

    public Base64Page()
    {
        InitializeComponent();
        _initialized = true;
    }

    private void Changed(object sender, RoutedEventArgs e) => Update();
    private void Input_Changed(object sender, TextChangedEventArgs e) => Update();

    private void Update()
    {
        if (!_initialized)
            return;

        bool encode = ModeSelector.SelectedIndex == 0;
        UrlSafeBox.IsEnabled = encode;
        ErrorBar.IsOpen = false;

        if (string.IsNullOrEmpty(InputBox.Text))
        {
            OutputBox.Text = "";
            return;
        }

        try
        {
            OutputBox.Text = encode
                ? Base64Codec.Encode(InputBox.Text, UrlSafeBox.IsChecked == true)
                : Base64Codec.Decode(InputBox.Text);
        }
        catch (Exception)
        {
            OutputBox.Text = "";
            ErrorBar.Message = Loc.Get("Base64.Invalid");
            ErrorBar.IsOpen = true;
        }
    }

    private void Swap_Click(object sender, RoutedEventArgs e)
    {
        string output = OutputBox.Text;
        ModeSelector.SelectedIndex = ModeSelector.SelectedIndex == 0 ? 1 : 0;
        InputBox.Text = output;
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        InputBox.Text = "";
        OutputBox.Text = "";
        ErrorBar.IsOpen = false;
    }
}
