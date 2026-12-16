using System.Diagnostics;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Image;

/// <summary>
/// Converts local images between formats with optional resize and quality.
/// 在本地转换图像格式，支持尺寸缩放与 JPEG 质量调节。
/// </summary>
public sealed partial class ImageConverterPage : Page
{
    private StorageFile? _inputFile;
    private string? _lastOutputPath;

    public ImageConverterPage()
    {
        InitializeComponent();
        QualityLabel.Text = Loc.Format("Image.Quality", (int)QualitySlider.Value);
    }

    // Open file picker to choose an input file.

    // 打开文件选择器以选取输入文件。

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tiff", ".webp" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null)
            return;

        _inputFile = file;
        FilePathText.Text = file.Path;
        ConvertButton.IsEnabled = true;
        StatusBar.IsOpen = false;
    }

    private void Format_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (QualityPanel is null)
            return;

        string tag = (FormatBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "png";
        QualityPanel.Visibility = tag == "jpg" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Quality_Changed(object sender, RangeBaseValueChangedEventArgs e)
    {
        if (QualityLabel is not null)
            QualityLabel.Text = Loc.Format("Image.Quality", (int)e.NewValue);
    }

    private async void Convert_Click(object sender, RoutedEventArgs e)
    {
        if (_inputFile is null)
            return;

        string ext = (FormatBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "png";
        Guid encoderId = ext switch
        {
            "jpg" => BitmapEncoder.JpegEncoderId,
            "bmp" => BitmapEncoder.BmpEncoderId,
            "gif" => BitmapEncoder.GifEncoderId,
            "tiff" => BitmapEncoder.TiffEncoderId,
            _ => BitmapEncoder.PngEncoderId
        };

        string dir = Path.GetDirectoryName(_inputFile.Path)!;
        string name = Path.GetFileNameWithoutExtension(_inputFile.Path);
        string outPath = Path.Combine(dir, $"{name}_converted.{ext}");

        ConvertButton.IsEnabled = false;
        BusyBar.Visibility = Visibility.Visible;
        StatusBar.IsOpen = false;

        try
        {
            using var inStream = await _inputFile.OpenAsync(FileAccessMode.Read);
            var decoder = await BitmapDecoder.CreateAsync(inStream);

            using var outFs = File.Create(outPath);
            using var outStream = outFs.AsRandomAccessStream();

            var props = new BitmapPropertySet();
            if (ext == "jpg")
                props.Add("ImageQuality", new BitmapTypedValue((float)(QualitySlider.Value / 100.0), Windows.Foundation.PropertyType.Single));

            var encoder = props.Count > 0
                ? await BitmapEncoder.CreateAsync(encoderId, outStream, props)
                : await BitmapEncoder.CreateAsync(encoderId, outStream);

            uint targetWidth = decoder.PixelWidth;
            uint targetHeight = decoder.PixelHeight;
            uint maxW = double.IsNaN(MaxWidthBox.Value) ? 0 : (uint)Math.Max(0, MaxWidthBox.Value);

            if (maxW > 0 && targetWidth > maxW)
            {
                targetHeight = (uint)Math.Max(1, Math.Round(targetHeight * ((double)maxW / targetWidth)));
                targetWidth = maxW;
            }

            var transform = new BitmapTransform
            {
                ScaledWidth = targetWidth,
                ScaledHeight = targetHeight,
                InterpolationMode = BitmapInterpolationMode.Fant
            };

            var pixelData = await decoder.GetPixelDataAsync(
                BitmapPixelFormat.Bgra8,
                BitmapAlphaMode.Premultiplied,
                transform,
                ExifOrientationMode.RespectExifOrientation,
                ColorManagementMode.DoNotColorManage);

            encoder.SetPixelData(
                BitmapPixelFormat.Bgra8,
                BitmapAlphaMode.Premultiplied,
                targetWidth,
                targetHeight,
                decoder.DpiX,
                decoder.DpiY,
                pixelData.DetachPixelData());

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
            ConvertButton.IsEnabled = true;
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
