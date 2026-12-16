using System.Diagnostics;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Video;

/// <summary>
/// Performs quick video operations (mute, rotate 90°/180°/270°, 2x/0.5x speed) via FFmpeg.
/// 使用本地 FFmpeg 执行快捷视频处理（静音、旋转 90°/180°/270°、2倍速/0.5倍速）。
/// </summary>
public sealed partial class VideoEditPage : Page
{
    private string? _inputPath;
    private string? _lastOutputPath;

    public VideoEditPage()
    {
        InitializeComponent();
        Loaded += (_, _) => CheckFfmpeg();
    }

    private bool CheckFfmpeg()
    {
        bool ok = DependencyService.FindExecutable("ffmpeg") is not null;
        MissingBar.IsOpen = !ok;
        RunButton.IsEnabled = ok && _inputPath is not null;
        return ok;
    }

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".mp4", ".mkv", ".mov", ".avi", ".webm" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        _inputPath = file.Path;
        FilePathText.Text = file.Path;
        CheckFfmpeg();
    }

    private async void Run_Click(object sender, RoutedEventArgs e)
    {
        string? ffmpeg = DependencyService.FindExecutable("ffmpeg");
        if (ffmpeg is null || _inputPath is null) return;

        string action = (ActionBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "mute";
        string ext = Path.GetExtension(_inputPath);
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputPath)!,
            $"{Path.GetFileNameWithoutExtension(_inputPath)}_{action}{ext}");

        string args = action switch
        {
            "mute" => $"-y -i \"{_inputPath}\" -c:v copy -an \"{outPath}\"",
            "rot90" => $"-y -i \"{_inputPath}\" -vf \"transpose=1\" -c:a copy \"{outPath}\"",
            "rot180" => $"-y -i \"{_inputPath}\" -vf \"transpose=2,transpose=2\" -c:a copy \"{outPath}\"",
            "rot270" => $"-y -i \"{_inputPath}\" -vf \"transpose=2\" -c:a copy \"{outPath}\"",
            "speed2x" => $"-y -i \"{_inputPath}\" -filter_complex \"[0:v]setpts=0.5*PTS[v];[0:a]atempo=2.0[a]\" -map \"[v]\" -map \"[a]\" \"{outPath}\"",
            "speed05x" => $"-y -i \"{_inputPath}\" -filter_complex \"[0:v]setpts=2.0*PTS[v];[0:a]atempo=0.5[a]\" -map \"[v]\" -map \"[a]\" \"{outPath}\"",
            _ => $"-y -i \"{_inputPath}\" -c copy \"{outPath}\""
        };

        RunButton.IsEnabled = false;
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

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_lastOutputPath is not null)
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{_lastOutputPath}\"") { UseShellExecute = true });
    }
}
