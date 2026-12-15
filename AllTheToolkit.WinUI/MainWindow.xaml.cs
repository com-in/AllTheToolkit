using Microsoft.UI.Xaml;

namespace AllTheToolkit;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        AppWindow.Resize(
            new Windows.Graphics.SizeInt32(1200, 800));
    }
}