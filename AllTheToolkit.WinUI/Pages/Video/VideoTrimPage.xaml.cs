using System.Diagnostics;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Video;

/// <summary>
/// Trims video clips or extracts a PNG frame at a timestamp via FFmpeg.
/// 使用本地 FFmpeg 裁剪视频片段或按时间点提取单帧 PNG。
/// </summary>
public sealed partial class VideoTrimPage : Page
{
    private string? _inputPath;
    private string? _lastOutputPath;

    public VideoTrimPage()
    {
        InitializeComponent();
        Loaded += (_, _) => CheckFfmpeg();
    }

    // Verify whether local FFmpeg is installed and update button states.

    // 检查本地 FFmpeg 是否已安装并更新按钮状态。

    private bool CheckFfmpeg()
    {
        bool ok = DependencyService.FindExecutable("ffmpeg") is not null;
        MissingBar.IsOpen = !ok;
        TrimButton.IsEnabled = FrameButton.IsEnabled = ok && _inputPath is not null;
        return ok;
    }

    // Open file picker to choose an input file.

    // 打开文件选择器以选取输入文件。

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".mp4", ".mkv", ".mov", ".avi", ".webm", ".ts" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        _inputPath = file.Path;
        FilePathText.Text = file.Path;
        CheckFfmpeg();
    }

    private async void Trim_Click(object sender, RoutedEventArgs e)
    {
        if (_inputPath is null) return;
        string ext = Path.GetExtension(_inputPath);
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputPath)!,
            $"{Path.GetFileNameWithoutExtension(_inputPath)}_trimmed{ext}");

        string args = $"-y -ss {StartBox.Text.Trim()} -to {EndBox.Text.Trim()} -i \"{_inputPath}\" -c copy \"{outPath}\"";
        await RunAsync(args, outPath);
    }

    private async void Frame_Click(object sender, RoutedEventArgs e)
    {
        if (_inputPath is null) return;
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputPath)!,
            $"{Path.GetFileNameWithoutExtension(_inputPath)}_frame.png");

        string args = $"-y -ss {StartBox.Text.Trim()} -i \"{_inputPath}\" -vframes 1 \"{outPath}\"";
        await RunAsync(args, outPath);
    }

    private async Task RunAsync(string args, string outPath)
    {
        string? ffmpeg = DependencyService.FindExecutable("ffmpeg");
        if (ffmpeg is null) return;

        TrimButton.IsEnabled = FrameButton.IsEnabled = false;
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
            CheckFfmpeg();
        }
    }

    // Reveal the output file in File Explorer.

    // 在资源管理器中定位输出文件。

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_lastOutputPath is not null)
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{_lastOutputPath}\"") { UseShellExecute = true });
    }
}
