using System.Diagnostics;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Image;

/// <summary>
/// Rotates or flips a local image and exports a transformed copy.
/// 对本地图像执行旋转或翻转并另存副本。
/// </summary>
public sealed partial class ImageRotatePage : Page
{
    private StorageFile? _inputFile;
    private string? _lastOutputPath;

    public ImageRotatePage()
    {
        InitializeComponent();
    }

    // Open file picker to choose an input file.

    // 打开文件选择器以选取输入文件。

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tiff" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        _inputFile = file;
        FilePathText.Text = file.Path;
        SaveButton.IsEnabled = true;
        StatusBar.IsOpen = false;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (_inputFile is null) return;

        string ext = Path.GetExtension(_inputFile.Path).ToLowerInvariant();
        Guid encoderId = ext switch
        {
            ".jpg" or ".jpeg" => BitmapEncoder.JpegEncoderId,
            ".bmp" => BitmapEncoder.BmpEncoderId,
            ".gif" => BitmapEncoder.GifEncoderId,
            ".tiff" => BitmapEncoder.TiffEncoderId,
            _ => BitmapEncoder.PngEncoderId
        };

        string outExt = encoderId == BitmapEncoder.PngEncoderId ? ".png" : ext;
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputFile.Path)!,
            $"{Path.GetFileNameWithoutExtension(_inputFile.Path)}_transformed{outExt}");

        BitmapRotation rotation = ((AngleBox.SelectedItem as ComboBoxItem)?.Tag as string) switch
        {
            "90" => BitmapRotation.Clockwise90Degrees,
            "180" => BitmapRotation.Clockwise180Degrees,
            "270" => BitmapRotation.Clockwise270Degrees,
            _ => BitmapRotation.None
        };

        BitmapFlip flip = (FlipHBox.IsChecked == true, FlipVBox.IsChecked == true) switch
        {
            (true, true) => BitmapFlip.Horizontal,
            (true, false) => BitmapFlip.Horizontal,
            (false, true) => BitmapFlip.Vertical,
            _ => BitmapFlip.None
        };

        if (FlipHBox.IsChecked == true && FlipVBox.IsChecked == true)
        {
            // Flip H + Flip V == 180° rotation
            rotation = (BitmapRotation)(((int)rotation + 2) % 4);
            flip = BitmapFlip.None;
        }

        SaveButton.IsEnabled = false;
        BusyBar.Visibility = Visibility.Visible;
        StatusBar.IsOpen = false;

        try
        {
            using var inStream = await _inputFile.OpenAsync(FileAccessMode.Read);
            var decoder = await BitmapDecoder.CreateAsync(inStream);

            using var outFs = File.Create(outPath);
            using var outStream = outFs.AsRandomAccessStream();
            var encoder = await BitmapEncoder.CreateForTranscodingAsync(outStream, decoder);
            encoder.BitmapTransform.Rotation = rotation;
            encoder.BitmapTransform.Flip = flip;
            await encoder.FlushAsync();

            _lastOutputPath = outPath;
            OpenFolderButton.Visibility = Visibility.Visible;
            StatusBar.Severity = InfoBarSeverity.Success;
            StatusBar.Message = Loc.Format("Media.Done", outPath);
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
            SaveButton.IsEnabled = true;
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
