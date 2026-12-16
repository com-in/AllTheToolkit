using System.Diagnostics;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Video;

/// <summary>
/// Converts local video formats or extracts audio via FFmpeg.
/// 使用本地 FFmpeg 转换视频格式或提取音频。
/// </summary>
public sealed partial class VideoConverterPage : Page
{
    private string? _inputPath;
    private string? _lastOutputPath;

    public VideoConverterPage()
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
        ConvertButton.IsEnabled = ok && _inputPath is not null;
        return ok;
    }

    // Open file picker to choose an input file.

    // 打开文件选择器以选取输入文件。

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".mp4", ".mkv", ".mov", ".avi", ".webm", ".flv", ".wmv", ".ts" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null)
            return;

        _inputPath = file.Path;
        FilePathText.Text = file.Path;
        CheckFfmpeg();
    }

    private async void Convert_Click(object sender, RoutedEventArgs e)
    {
        string? ffmpeg = DependencyService.FindExecutable("ffmpeg");
        if (ffmpeg is null || _inputPath is null)
        {
            CheckFfmpeg();
            return;
        }

        string ext = (FormatBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "mp4";
        string crf = (QualityBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "23";
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputPath)!,
            $"{Path.GetFileNameWithoutExtension(_inputPath)}_converted.{ext}");

        string args = ext switch
        {
            "mp3" => $"-y -i \"{_inputPath}\" -vn -b:a 192k \"{outPath}\"",
            "gif" => $"-y -i \"{_inputPath}\" -vf \"fps=12,scale=640:-1:flags=lanczos\" \"{outPath}\"",
            "webm" => $"-y -i \"{_inputPath}\" -c:v libvpx-vp9 -crf {crf} -b:v 0 \"{outPath}\"",
            _ => $"-y -i \"{_inputPath}\" -c:v libx264 -crf {crf} -c:a aac \"{outPath}\""
        };

        ConvertButton.IsEnabled = false;
        BusyBar.Visibility = Visibility.Visible;
        StatusBar.IsOpen = false;
        LogBox.Text = "";

        try
        {
            int exitCode = await RunFfmpegAsync(ffmpeg, args);
            if (exitCode == 0)
            {
                _lastOutputPath = outPath;
                OpenFolderButton.Visibility = Visibility.Visible;
                StatusBar.Severity = InfoBarSeverity.Success;
                StatusBar.Message = Loc.Format("Media.Done", outPath);
            }
            else
            {
                StatusBar.Severity = InfoBarSeverity.Error;
                StatusBar.Message = $"FFmpeg exited with code {exitCode}.";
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

    private Task<int> RunFfmpegAsync(string ffmpeg, string args)
    {
        return Task.Run(() =>
        {
            using var proc = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = ffmpeg,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardError = true,
                }
            };

            proc.ErrorDataReceived += (_, ev) =>
            {
                if (ev.Data is not null)
                    DispatcherQueue.TryEnqueue(() => LogBox.Text += ev.Data + Environment.NewLine);
            };

            proc.Start();
            proc.BeginErrorReadLine();
            proc.WaitForExit();
            return proc.ExitCode;
        });
    }

    // Reveal the output file in File Explorer.

    // 在资源管理器中定位输出文件。

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_lastOutputPath is not null)
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{_lastOutputPath}\"") { UseShellExecute = true });
    }
}
