using System.Diagnostics;
using System.Globalization;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Audio;

/// <summary>
/// Adjusts audio playback tempo and gain (dB) using local FFmpeg filters.
/// 使用本地 FFmpeg 滤镜调节音频倍速与增益（dB）。
/// </summary>
public sealed partial class AudioSpeedPage : Page
{
    private string? _inputPath;
    private string? _lastOutputPath;

    public AudioSpeedPage()
    {
        InitializeComponent();
        UpdateLabels();
        Loaded += (_, _) => CheckFfmpeg();
    }

    private bool CheckFfmpeg()
    {
        bool ok = DependencyService.FindExecutable("ffmpeg") is not null;
        MissingBar.IsOpen = !ok;
        RunButton.IsEnabled = ok && _inputPath is not null;
        return ok;
    }

    private void Slider_Changed(object sender, RangeBaseValueChangedEventArgs e) => UpdateLabels();

    private void UpdateLabels()
    {
        if (SpeedLabel is null || VolumeLabel is null) return;
        SpeedLabel.Text = Loc.Format("AudioSpeed.Speed", SpeedSlider.Value);
        VolumeLabel.Text = Loc.Format("AudioSpeed.Volume", VolumeSlider.Value);
    }

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".mp3", ".wav", ".flac", ".m4a", ".aac", ".ogg" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        _inputPath = file.Path;
        FilePathText.Text = file.Path;
        CheckFfmpeg();
    }

    // Run FFmpeg atempo + volume filter chain.
    // 调用 FFmpeg 的 atempo 与 volume 滤镜链处理音频。
    private async void Run_Click(object sender, RoutedEventArgs e)
    {
        string? ffmpeg = DependencyService.FindExecutable("ffmpeg");
        if (ffmpeg is null || _inputPath is null) return;

        string speed = SpeedSlider.Value.ToString("0.0", CultureInfo.InvariantCulture);
        string vol = VolumeSlider.Value.ToString("0", CultureInfo.InvariantCulture);
        string ext = Path.GetExtension(_inputPath);
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputPath)!,
            $"{Path.GetFileNameWithoutExtension(_inputPath)}_adjusted{ext}");

        string args = $"-y -i \"{_inputPath}\" -filter:a \"atempo={speed},volume={vol}dB\" \"{outPath}\"";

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
