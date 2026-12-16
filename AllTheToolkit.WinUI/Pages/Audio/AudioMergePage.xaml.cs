using System.Diagnostics;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Audio;

/// <summary>
/// Concatenates multiple local audio files sequentially via FFmpeg.
/// 使用本地 FFmpeg 将多个音频文件按顺序拼接合并为一个文件。
/// </summary>
public sealed partial class AudioMergePage : Page
{
    private readonly List<string> _files = new();
    private string? _lastOutputPath;

    public AudioMergePage()
    {
        InitializeComponent();
        Loaded += (_, _) => CheckReady();
    }

    private void CheckReady()
    {
        bool ok = DependencyService.FindExecutable("ffmpeg") is not null;
        MissingBar.IsOpen = !ok;
        MergeButton.IsEnabled = ok && _files.Count >= 2;
    }

    private async void AddFiles_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".mp3", ".wav", ".flac", ".m4a", ".aac", ".ogg" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var picked = await picker.PickMultipleFilesAsync();
        if (picked is null || picked.Count == 0) return;

        foreach (var f in picked) _files.Add(f.Path);
        FilesList.ItemsSource = _files.ToArray();
        CheckReady();
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        _files.Clear();
        FilesList.ItemsSource = null;
        CheckReady();
    }

    // Build FFmpeg filter_complex concat command and execute.
    // 构建 FFmpeg concat 滤镜命令并执行合并。
    private async void Merge_Click(object sender, RoutedEventArgs e)
    {
        string? ffmpeg = DependencyService.FindExecutable("ffmpeg");
        if (ffmpeg is null || _files.Count < 2) return;

        string dir = Path.GetDirectoryName(_files[0])!;
        string outPath = Path.Combine(dir, $"merged_{DateTime.Now:yyyyMMdd_HHmmss}.mp3");

        string inputs = string.Join(' ', _files.Select(f => $"-i \"{f}\""));
        string streams = string.Concat(Enumerable.Range(0, _files.Count).Select(i => $"[{i}:a]"));
        string args = $"-y {inputs} -filter_complex \"{streams}concat=n={_files.Count}:v=0:a=1[out]\" -map \"[out]\" \"{outPath}\"";

        MergeButton.IsEnabled = false;
        BusyBar.Visibility = Visibility.Visible;
        StatusBar.IsOpen = false;

        try
        {
            int code = await Task.Run(() =>
            {
                using var proc = Process.Start(new ProcessStartInfo
                {
                    FileName = ffmpeg,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                })!;
                proc.WaitForExit();
                return proc.ExitCode;
            });

            if (code == 0)
            {
                _lastOutputPath = outPath;
                OpenFolderButton.Visibility = Visibility.Visible;
                StatusBar.Severity = InfoBarSeverity.Success;
                StatusBar.Message = Loc.Format("Media.Done", outPath);
            }
            else
            {
                StatusBar.Severity = InfoBarSeverity.Error;
                StatusBar.Message = $"FFmpeg exited with code {code}.";
            }
            StatusBar.IsOpen = true;
        }
        catch (Exception ex)
        {
            StatusBar.Severity = InfoBarSeverity.Error;
            StatusBar.Message = ex.Message;
            StatusBar.IsOpen = true;
        }
        finally
        {
            BusyBar.Visibility = Visibility.Collapsed;
            CheckReady();
        }
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_lastOutputPath is not null)
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{_lastOutputPath}\"") { UseShellExecute = true });
    }
}
