using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Graphics.Imaging;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Image;

/// <summary>
/// Inspects local image dimensions, DPI, format and EXIF metadata.
/// 查看本地图像的分辨率、DPI、像素格式与 EXIF 元数据。
/// </summary>
public sealed partial class ImageInfoPage : Page
{
    public sealed record InfoRow(string Label, string Value);

    public ImageInfoPage()
    {
        InitializeComponent();
    }

    // Open file picker to choose an input file.

    // 打开文件选择器以选取输入文件。

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tiff", ".webp", ".heic" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        FilePathText.Text = file.Path;
        ErrorBar.IsOpen = false;

        try
        {
            var props = await file.GetBasicPropertiesAsync();
            using var stream = await file.OpenAsync(FileAccessMode.Read);
            var decoder = await BitmapDecoder.CreateAsync(stream);

            var rows = new List<InfoRow>
            {
                new("File", file.Name),
                new("File Size", DependencyService.FormatBytes((long)props.Size)),
                new("Dimensions", $"{decoder.PixelWidth} × {decoder.PixelHeight} px"),
                new("DPI", $"{decoder.DpiX:0.##} × {decoder.DpiY:0.##}"),
                new("Pixel Format", decoder.BitmapPixelFormat.ToString()),
                new("Alpha Mode", decoder.BitmapAlphaMode.ToString()),
                new("Frame Count", decoder.FrameCount.ToString()),
            };

            string[] exifKeys =
            {
                "System.Photo.CameraManufacturer",
                "System.Photo.CameraModel",
                "System.Photo.DateTaken",
                "System.Photo.FNumber",
                "System.Photo.ExposureTime",
                "System.Photo.ISOSpeed",
                "System.Photo.FocalLength",
                "System.Photo.Orientation",
            };

            try
            {
                var meta = await decoder.BitmapProperties.GetPropertiesAsync(exifKeys);
                foreach (var kv in meta)
                {
                    if (kv.Value?.Value is not null)
                        rows.Add(new InfoRow(kv.Key.Replace("System.Photo.", "EXIF "), kv.Value.Value.ToString() ?? ""));
                }
            }
            catch
            {
                // Format without EXIF support (e.g. BMP/GIF).
            }

            InfoList.ItemsSource = rows;
        }
        catch (Exception ex)
        {
            InfoList.ItemsSource = null;
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string v } btn)
            UiHelpers.Copy(v, btn);
    }
}
