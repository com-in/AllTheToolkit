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
#if DEBUG
            // Opt-in diagnostic mode does not activate a window or write recent items.
            // 仅在显式请求的诊断模式下运行，不激活窗口，也不写入最近使用记录。
            if (Environment.GetCommandLineArgs().Contains("--verify-tools"))
            {
                VerifyTools();
                return;
            }
#endif
            Loc.Initialize(SettingsService.Current.Language);

            MainAppWindow = new MainWindow();
            MainAppWindow.Activate();
        }
    }
}
