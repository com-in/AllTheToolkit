using System.Diagnostics;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Audio;

/// <summary>
/// Converts local audio files between formats using FFmpeg.
/// 使用本地 FFmpeg 在不同格式之间转换音频文件。
/// </summary>
public sealed partial class AudioConverterPage : Page
{
    private string? _inputPath;
    private string? _lastOutputPath;

    public AudioConverterPage()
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
        foreach (string ext in new[] { ".mp3", ".wav", ".flac", ".m4a", ".aac", ".ogg", ".wma", ".opus", ".mp4", ".mkv" })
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

        string ext = (FormatBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "mp3";
        string bitrate = (BitrateBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "192k";
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputPath)!,
            $"{Path.GetFileNameWithoutExtension(_inputPath)}_converted.{ext}");

        string args = ext is "wav" or "flac"
            ? $"-y -i \"{_inputPath}\" -vn \"{outPath}\""
            : $"-y -i \"{_inputPath}\" -vn -b:a {bitrate} \"{outPath}\"";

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
