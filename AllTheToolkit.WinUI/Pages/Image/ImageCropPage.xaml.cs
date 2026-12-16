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
/// Crops a local image to a specified pixel rectangle using WIC.
/// 使用系统 WIC 引擎将本地图像裁剪为指定像素矩形。
/// </summary>
public sealed partial class ImageCropPage : Page
{
    private StorageFile? _inputFile;
    private uint _origW;
    private uint _origH;
    private string? _lastOutputPath;

    public ImageCropPage()
    {
        InitializeComponent();
    }

    // Open a file picker and inspect original image dimensions.
    // 打开文件选择器并读取原图尺寸。
    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tiff" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        using var stream = await file.OpenAsync(FileAccessMode.Read);
        var decoder = await BitmapDecoder.CreateAsync(stream);
        _inputFile = file;
        _origW = decoder.PixelWidth;
        _origH = decoder.PixelHeight;

        FileInfoText.Text = $"{file.Name} ({_origW} × {_origH} px)";
        XBox.Value = 0;
        YBox.Value = 0;
        WBox.Value = _origW;
        HBox.Value = _origH;
        CropButton.IsEnabled = true;
        StatusBar.IsOpen = false;
    }

    // Crop and export the image as PNG.
    // 裁剪并导出为 PNG 图像。
    private async void Crop_Click(object sender, RoutedEventArgs e)
    {
        if (_inputFile is null) return;

        uint x = (uint)Math.Clamp(double.IsNaN(XBox.Value) ? 0 : XBox.Value, 0, Math.Max(0, (int)_origW - 1));
        uint y = (uint)Math.Clamp(double.IsNaN(YBox.Value) ? 0 : YBox.Value, 0, Math.Max(0, (int)_origH - 1));
        uint w = (uint)Math.Clamp(double.IsNaN(WBox.Value) ? 1 : WBox.Value, 1, _origW - x);
        uint h = (uint)Math.Clamp(double.IsNaN(HBox.Value) ? 1 : HBox.Value, 1, _origH - y);

        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputFile.Path)!,
            $"{Path.GetFileNameWithoutExtension(_inputFile.Path)}_cropped.png");

        CropButton.IsEnabled = false;
        BusyBar.Visibility = Visibility.Visible;
        StatusBar.IsOpen = false;

        try
        {
            using var inStream = await _inputFile.OpenAsync(FileAccessMode.Read);
            var decoder = await BitmapDecoder.CreateAsync(inStream);

            var transform = new BitmapTransform
            {
                Bounds = new BitmapBounds { X = x, Y = y, Width = w, Height = h }
            };

            var pixelData = await decoder.GetPixelDataAsync(
                BitmapPixelFormat.Bgra8,
                BitmapAlphaMode.Premultiplied,
                transform,
                ExifOrientationMode.RespectExifOrientation,
                ColorManagementMode.DoNotColorManage);

            using var outFs = File.Create(outPath);
            using var outStream = outFs.AsRandomAccessStream();
            var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, outStream);
            encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied, w, h, decoder.DpiX, decoder.DpiY, pixelData.DetachPixelData());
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
            CropButton.IsEnabled = true;
        }
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_lastOutputPath is not null)
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{_lastOutputPath}\"") { UseShellExecute = true });
    }
}
