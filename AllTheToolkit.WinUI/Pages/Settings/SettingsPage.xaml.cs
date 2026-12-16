using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Settings;

public sealed partial class SettingsPage : Page
{
    // Suppress change handlers while loading values.
    // 加载数值期间屏蔽变更事件。
    private bool _loading = true;
    private readonly ObservableCollection<DependencyItem> _dependencies = new();

    public SettingsPage()
    {
        InitializeComponent();
        LoadValues();
        LoadDependencies();
    }

    private void LoadDependencies()
    {
        _dependencies.Clear();
        foreach (var dep in DependencyService.All)
            _dependencies.Add(new DependencyItem(dep));

        DependenciesList.ItemsSource = _dependencies;
        DepsFolderText.Text = DependencyService.DependenciesFolder;
    }

    private void LoadValues()
    {
        _loading = true;

        var s = SettingsService.Current;
        SelectByTag(ThemeBox, s.Theme);
        SelectByTag(BackdropBox, s.Backdrop);
        SelectByTag(NavPaneBox, s.NavPane);
        SelectByTag(LanguageBox, s.Language);
        SelectByTag(RecentBox, s.MaxRecent.ToString());
        BannerToggle.IsOn = s.ShowWelcomeBanner;
        CopyToggle.IsOn = s.ShowCopyNotification;

        FolderText.Text = SettingsService.Folder;

        var version = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0);
        VersionText.Text = Loc.Format("Settings.Version", version.ToString(3));

        _loading = false;
    }

    private static void SelectByTag(ComboBox box, string tag)
    {
        box.SelectedItem = box.Items
            .OfType<ComboBoxItem>()
            .FirstOrDefault(i => (string)i.Tag == tag) ?? box.Items[0];
    }

    private static string? TagOf(ComboBox box) => (box.SelectedItem as ComboBoxItem)?.Tag as string;

    // Saves a change unless values are being loaded.
    // 保存修改（加载期间除外）。
    private bool Update(Action<AppSettings> change)
    {
        if (_loading)
            return false;

        change(SettingsService.Current);
        SettingsService.Save();
        return true;
    }

    private void Theme_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (Update(s => s.Theme = TagOf(ThemeBox) ?? "system"))
            App.MainAppWindow.ApplyAppearance();
    }

    private void Backdrop_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (Update(s => s.Backdrop = TagOf(BackdropBox) ?? "mica"))
            App.MainAppWindow.ApplyAppearance();
    }

    private void NavPane_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (Update(s => s.NavPane = TagOf(NavPaneBox) ?? "left") &&
            App.MainAppWindow.Content is MainPage page)
            page.ApplyNavPaneMode();
    }

    private void Language_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!Update(s => s.Language = TagOf(LanguageBox) ?? Loc.System))
            return;

        // Rebuild the whole UI so every string is re-evaluated.
        // 重建整个界面，使所有字符串重新求值。
        Loc.Initialize(SettingsService.Current.Language);
        DispatcherQueue.TryEnqueue(() => App.MainAppWindow.Reload(openSettings: true));
    }

    private void Banner_Toggled(object sender, RoutedEventArgs e)
        => Update(s => s.ShowWelcomeBanner = BannerToggle.IsOn);

    private void Copy_Toggled(object sender, RoutedEventArgs e)
        => Update(s => s.ShowCopyNotification = CopyToggle.IsOn);

    private void Recent_Changed(object sender, SelectionChangedEventArgs e)
    {
        Update(s =>
        {
            s.MaxRecent = int.TryParse(TagOf(RecentBox), out int n) ? n : 8;

            if (s.Recent.Count > s.MaxRecent)
                s.Recent.RemoveRange(s.MaxRecent, s.Recent.Count - s.MaxRecent);
        });
    }

    private void ClearRecent_Click(object sender, RoutedEventArgs e)
    {
        Update(s => s.Recent.Clear());
        ShowDone(ClearRecentButton);
    }

    private void ClearFavorites_Click(object sender, RoutedEventArgs e)
    {
        Update(s => s.Favorites.Clear());
        ShowDone(ClearFavoritesButton);
    }

    private static void ShowDone(FrameworkElement target)
    {
        new Flyout { Content = new TextBlock { Text = Loc.Get("Settings.Done") } }.ShowAt(target);
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(SettingsService.Folder);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{SettingsService.Folder}\"") { UseShellExecute = true });
    }

    private void OpenDepsFolder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(DependencyService.DependenciesFolder);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{DependencyService.DependenciesFolder}\"") { UseShellExecute = true });
    }

    private async void DownloadDependency_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: DependencyItem item } || item.IsBusy)
            return;

        item.BeginDownload();

        var progress = new Progress<DownloadProgress>(p => item.ReportProgress(p));

        try
        {
            await DependencyService.DownloadAsync(item.Info, progress, item.CancellationToken);
            item.EndDownload(error: null, cancelled: false);
        }
        catch (OperationCanceledException)
        {
            item.EndDownload(error: null, cancelled: true);
        }
        catch (Exception ex)
        {
            item.EndDownload(error: ex.Message, cancelled: false);
        }
    }

    private void CancelDependency_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: DependencyItem item })
            item.Cancel();
    }

    private void RemoveDependency_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: DependencyItem item } || item.IsBusy)
            return;

        DependencyService.Remove(item.Info);
        item.RefreshState();
    }

    private async void Reset_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            Title = Loc.Get("Settings.Reset"),
            Content = Loc.Get("Settings.ResetConfirm"),
            PrimaryButtonText = Loc.Get("Settings.ResetButton"),
            CloseButtonText = Loc.Get("Common.Cancel"),
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot,
            RequestedTheme = ActualTheme
        };

        if (await dialog.ShowAsync() != ContentDialogResult.Primary)
            return;

        SettingsService.Reset();
        Loc.Initialize(SettingsService.Current.Language);
        App.MainAppWindow.Reload(openSettings: true);
    }
}

/// <summary>
/// View model for one dependency row in Settings.
/// 设置页中单个依赖项的视图模型。
/// </summary>
public sealed class DependencyItem : INotifyPropertyChanged
{
    private CancellationTokenSource? _cts;
    private bool _isInstalled;
    private bool _isBusy;
    private bool _isIndeterminate;
    private double _progressValue;
    private string _statusText = "";

    public DependencyInfo Info { get; }
    public string Name => Info.Name;
    public string Description => Info.Description;

    public bool IsBusy => _isBusy;
    public double ProgressValue => _progressValue;
    public bool IsIndeterminate => _isIndeterminate;
    public string StatusText => _statusText;

    public string DownloadButtonText => Loc.Get(_isInstalled ? "Dep.Reinstall" : "Dep.Download");
    public Visibility DownloadButtonVisibility => _isBusy ? Visibility.Collapsed : Visibility.Visible;
    public Visibility CancelButtonVisibility => _isBusy ? Visibility.Visible : Visibility.Collapsed;
    public Visibility RemoveButtonVisibility => (!_isBusy && _isInstalled) ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ProgressVisibility => _isBusy ? Visibility.Visible : Visibility.Collapsed;

    public CancellationToken CancellationToken => _cts?.Token ?? CancellationToken.None;

    public event PropertyChangedEventHandler? PropertyChanged;

    public DependencyItem(DependencyInfo info)
    {
        Info = info;
        RefreshState();
    }

    public void RefreshState()
    {
        _isInstalled = DependencyService.IsInstalled(Info);
        _statusText = Loc.Get(_isInstalled ? "Dep.Installed" : "Dep.NotInstalled");
        NotifyAll();
    }

    public void BeginDownload()
    {
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        _isBusy = true;
        _isIndeterminate = true;
        _progressValue = 0;
        _statusText = Loc.Format("Dep.DownloadingBytes", DependencyService.FormatBytes(0));
        NotifyAll();
    }

    public void ReportProgress(DownloadProgress progress)
    {
        if (progress.Phase == DependencyPhase.Extracting)
        {
            _isIndeterminate = true;
            _statusText = Loc.Get("Dep.Extracting");
        }
        else if (progress.Percentage is double pct && progress.TotalBytes is long total)
        {
            _isIndeterminate = false;
            _progressValue = pct;
            _statusText = Loc.Format(
                "Dep.Downloading",
                pct,
                DependencyService.FormatBytes(progress.BytesReceived),
                DependencyService.FormatBytes(total));
        }
        else
        {
            _isIndeterminate = true;
            _statusText = Loc.Format("Dep.DownloadingBytes", DependencyService.FormatBytes(progress.BytesReceived));
        }

        OnPropertyChanged(nameof(ProgressValue));
        OnPropertyChanged(nameof(IsIndeterminate));
        OnPropertyChanged(nameof(StatusText));
    }

    public void Cancel() => _cts?.Cancel();

    public void EndDownload(string? error, bool cancelled)
    {
        _isBusy = false;
        _isIndeterminate = false;
        _progressValue = 0;
        _isInstalled = DependencyService.IsInstalled(Info);

        if (cancelled)
            _statusText = Loc.Get("Dep.Cancelled");
        else if (error is not null)
            _statusText = Loc.Format("Dep.Failed", error);
        else
            _statusText = Loc.Get(_isInstalled ? "Dep.Installed" : "Dep.NotInstalled");

        NotifyAll();
    }

    private void NotifyAll()
    {
        OnPropertyChanged(nameof(StatusText));
        OnPropertyChanged(nameof(ProgressValue));
        OnPropertyChanged(nameof(IsIndeterminate));
        OnPropertyChanged(nameof(DownloadButtonText));
        OnPropertyChanged(nameof(DownloadButtonVisibility));
        OnPropertyChanged(nameof(CancelButtonVisibility));
        OnPropertyChanged(nameof(RemoveButtonVisibility));
        OnPropertyChanged(nameof(ProgressVisibility));
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
