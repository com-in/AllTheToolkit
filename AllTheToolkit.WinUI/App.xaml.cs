using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;

namespace AllTheToolkit
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// The main window instance.
        /// 主窗口实例。
        /// </summary>
        public static MainWindow MainAppWindow { get; private set; } = null!;

        public App()
        {
            InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            Loc.Initialize(SettingsService.Current.Language);

            MainAppWindow = new MainWindow();
            MainAppWindow.Activate();
        }
    }
}
