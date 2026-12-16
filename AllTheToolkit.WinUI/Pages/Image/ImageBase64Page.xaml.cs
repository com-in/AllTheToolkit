using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Image;

/// <summary>
/// Converts a local image file to raw Base64 or an HTML/CSS Data URI.
/// 将本地图像文件转换为纯 Base64 或 HTML/CSS Data URI。
/// </summary>
public sealed partial class ImageBase64Page : Page
{
    private string? _rawBase64;
    private string _mime = "image/png";

    public ImageBase64Page()
    {
        InitializeComponent();
    }

    // Pick an image file and encode its bytes in Base64.
    // 选择图像文件并将其字节编码为 Base64。
    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        foreach (string ext in new[] { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".svg", ".ico", ".bmp" })
            picker.FileTypeFilter.Add(ext);

        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);
        var file = await picker.PickSingleFileAsync();
        if (file is null) return;

        byte[] bytes = await File.ReadAllBytesAsync(file.Path);
        _mime = Path.GetExtension(file.Path).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".svg" => "image/svg+xml",
            ".ico" => "image/x-icon",
            ".bmp" => "image/bmp",
            _ => "image/png"
        };
        _rawBase64 = Convert.ToBase64String(bytes);
        MetaText.Text = $"{file.Name} · {DependencyService.FormatBytes(bytes.Length)}";
        RenderOutput();
    }

    private void Option_Changed(object sender, RoutedEventArgs e) => RenderOutput();

    private void RenderOutput()
    {
        if (_rawBase64 is null) return;
        OutputBox.Text = DataUriBox.IsChecked == true
            ? $"data:{_mime};base64,{_rawBase64}"
            : _rawBase64;
    }

    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
}
