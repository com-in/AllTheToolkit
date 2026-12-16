using System.Diagnostics;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Video;

/// <summary>
/// Inspects media container and stream metadata (codecs, resolution, bitrate, FPS) using local ffprobe.
/// 使用本地 ffprobe 探测音视频封装与流元数据（编码格式、分辨率、码率、帧率等）。
/// </summary>
public sealed partial class VideoInfoPage : Page
{
    public VideoInfoPage()
    {
        InitializeComponent();
        Loaded += (_, _) => CheckFfprobe();
    }

    private string? FindFfprobe()
    {
        string? ffmpeg = DependencyService.FindExecutable("ffmpeg");
        if (ffmpeg is null) return null;
        string probe = Path.Combine(Path.GetDirectoryName(ffmpeg)!, "ffprobe.exe");
        return File.Exists(probe) ? probe : null;
    }

    private void CheckFfprobe()
    {
        bool ok = FindFfprobe() is not null;
        MissingBar.IsOpen = !ok;
        PickButton.IsEnabled = ok;
    }

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        string? probe = FindFfprobe();
        if (probe is null) { CheckFfprobe(); return; }

        var picker = new FileOpenPicker();
        picker.FileTypeFilter.Add("*");
        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        FilePathText.Text = file.Path;
        PickButton.IsEnabled = false;

        try
        {
            OutputBox.Text = await Task.Run(() =>
            {
                using var proc = Process.Start(new ProcessStartInfo
                {
                    FileName = probe,
                    Arguments = $"-v quiet -print_format json -show_format -show_streams \"{file.Path}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                })!;
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();
                return output;
            });
        }
        catch (Exception ex)
        {
            OutputBox.Text = ex.Message;
        }
        finally
        {
            PickButton.IsEnabled = true;
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
}
