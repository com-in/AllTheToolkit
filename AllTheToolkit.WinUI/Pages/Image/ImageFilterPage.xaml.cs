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
/// Applies pixel-level filters (grayscale, sepia, invert, brightness) to local images.
/// 对本地图像应用像素级滤镜（灰度、怀旧、反色、提亮、压暗）。
/// </summary>
public sealed partial class ImageFilterPage : Page
{
    private StorageFile? _inputFile;
    private string? _lastOutputPath;

    public ImageFilterPage()
    {
        InitializeComponent();
    }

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
        ApplyButton.IsEnabled = true;
        StatusBar.IsOpen = false;
    }

    // Transform BGRA8 pixels on a background thread and export PNG.
    // 在后台线程处理 BGRA8 像素并保存为 PNG。
    private async void Apply_Click(object sender, RoutedEventArgs e)
    {
        if (_inputFile is null) return;

        string filter = (FilterBox.SelectedItem as ComboBoxItem)?.Tag as string ?? "grayscale";
        string outPath = Path.Combine(
            Path.GetDirectoryName(_inputFile.Path)!,
            $"{Path.GetFileNameWithoutExtension(_inputFile.Path)}_{filter}.png");

        ApplyButton.IsEnabled = false;
        BusyBar.Visibility = Visibility.Visible;
        StatusBar.IsOpen = false;

        try
        {
            using var inStream = await _inputFile.OpenAsync(FileAccessMode.Read);
            var decoder = await BitmapDecoder.CreateAsync(inStream);
            var pixelData = await decoder.GetPixelDataAsync(
                BitmapPixelFormat.Bgra8,
                BitmapAlphaMode.Straight,
                new BitmapTransform(),
                ExifOrientationMode.RespectExifOrientation,
                ColorManagementMode.DoNotColorManage);

            byte[] pixels = pixelData.DetachPixelData();
            await Task.Run(() => ApplyFilterToBgra(pixels, filter));

            using var outFs = File.Create(outPath);
            using var outStream = outFs.AsRandomAccessStream();
            var encoder = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, outStream);
            encoder.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Straight, decoder.PixelWidth, decoder.PixelHeight, decoder.DpiX, decoder.DpiY, pixels);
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
            ApplyButton.IsEnabled = true;
        }
    }

    private static void ApplyFilterToBgra(byte[] p, string filter)
    {
        for (int i = 0; i < p.Length; i += 4)
        {
            byte b = p[i], g = p[i + 1], r = p[i + 2];
            switch (filter)
            {
                case "grayscale":
                    byte gray = (byte)(0.299 * r + 0.587 * g + 0.114 * b);
                    p[i] = p[i + 1] = p[i + 2] = gray;
                    break;
                case "sepia":
                    p[i + 2] = (byte)Math.Min(255, 0.393 * r + 0.769 * g + 0.189 * b);
                    p[i + 1] = (byte)Math.Min(255, 0.349 * r + 0.686 * g + 0.168 * b);
                    p[i] = (byte)Math.Min(255, 0.272 * r + 0.534 * g + 0.131 * b);
                    break;
                case "invert":
                    p[i] = (byte)(255 - b);
                    p[i + 1] = (byte)(255 - g);
                    p[i + 2] = (byte)(255 - r);
                    break;
                case "bright":
                    p[i] = (byte)Math.Min(255, b + 35);
                    p[i + 1] = (byte)Math.Min(255, g + 35);
                    p[i + 2] = (byte)Math.Min(255, r + 35);
                    break;
                case "dark":
                    p[i] = (byte)Math.Max(0, b - 35);
                    p[i + 1] = (byte)Math.Max(0, g - 35);
                    p[i + 2] = (byte)Math.Max(0, r - 35);
                    break;
            }
        }
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_lastOutputPath is not null)
            Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{_lastOutputPath}\"") { UseShellExecute = true });
    }
}
