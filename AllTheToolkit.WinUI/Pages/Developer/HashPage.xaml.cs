using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Computes MD5 and SHA checksums for text or local files with comparison.
/// 计算文本或本地文件的 MD5/SHA 系列校验值并支持比对。
/// </summary>
public sealed partial class HashPage : Page
{
    private bool _initialized;
    private string? _selectedFile;
    private CancellationTokenSource? _cts;
    private IReadOnlyDictionary<string, string>? _lastHashes;

    public sealed record HashRow(string Algorithm, string Value);

    public HashPage()
    {
        InitializeComponent();
        _initialized = true;
        ComputeText();
    }

    private void Mode_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_initialized)
            return;

        bool isText = ModeSelector.SelectedIndex == 0;
        TextInput.Visibility = isText ? Visibility.Visible : Visibility.Collapsed;
        FilePanel.Visibility = isText ? Visibility.Collapsed : Visibility.Visible;
        ErrorBar.IsOpen = false;

        if (isText)
            ComputeText();
        else if (_selectedFile is not null)
            _ = ComputeFileAsync(_selectedFile);
        else
            SetResults(null);
    }

    private void TextInput_Changed(object sender, TextChangedEventArgs e)
    {
        if (_initialized && ModeSelector.SelectedIndex == 0)
            ComputeText();
    }

    private void Option_Changed(object sender, RoutedEventArgs e)
    {
        if (!_initialized || _lastHashes is null)
            return;

        bool upper = UpperBox.IsChecked == true;
        var updated = _lastHashes.ToDictionary(
            kv => kv.Key,
            kv => upper ? kv.Value.ToUpperInvariant() : kv.Value.ToLowerInvariant());

        SetResults(updated);
    }

    private void ComputeText()
    {
        SetResults(HashCalculator.ComputeText(TextInput.Text, UpperBox.IsChecked == true));
    }

    // Open file picker to choose an input file.

    // 打开文件选择器以选取输入文件。

    private async void PickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        picker.FileTypeFilter.Add("*");
        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);

        var file = await picker.PickSingleFileAsync();
        if (file is null)
            return;

        _selectedFile = file.Path;
        FilePathText.Text = file.Path;
        await ComputeFileAsync(file.Path);
    }

    private async Task ComputeFileAsync(string path)
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        ErrorBar.IsOpen = false;
        FileProgress.Value = 0;
        FileProgress.Visibility = Visibility.Visible;
        PickFileButton.IsEnabled = false;

        try
        {
            bool upperCase = UpperBox.IsChecked == true;

            var progress = new Progress<double>(p => FileProgress.Value = p);

            var hashes = await Task.Run(async () =>
            {
                await using var stream = File.OpenRead(path);

                return await HashCalculator.ComputeAllAsync(
                    stream,
                    upperCase,
                    progress,
                    token);
            }, token);

            SetResults(hashes);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            SetResults(null);
            ErrorBar.Message = Loc.Format("Hash.Error", ex.Message);
            ErrorBar.IsOpen = true;
        }
        finally
        {
            FileProgress.Visibility = Visibility.Collapsed;
            PickFileButton.IsEnabled = true;
        }
    }

    private void SetResults(IReadOnlyDictionary<string, string>? hashes)
    {
        _lastHashes = hashes;
        ResultsList.ItemsSource = hashes?.Select(kv => new HashRow(kv.Key, kv.Value)).ToArray();
        UpdateCompare();
    }

    private void Compare_Changed(object sender, TextChangedEventArgs e) => UpdateCompare();

    private void UpdateCompare()
    {
        string expected = CompareInput.Text.Trim();

        if (string.IsNullOrEmpty(expected) || _lastHashes is null)
        {
            CompareBar.IsOpen = false;
            return;
        }

        var match = _lastHashes.FirstOrDefault(kv => kv.Value.Equals(expected, StringComparison.OrdinalIgnoreCase));

        if (match.Key is not null)
        {
            CompareBar.Severity = InfoBarSeverity.Success;
            CompareBar.Message = Loc.Format("Hash.Match", match.Key);
        }
        else
        {
            CompareBar.Severity = InfoBarSeverity.Error;
            CompareBar.Message = Loc.Get("Hash.NoMatch");
        }

        CompareBar.IsOpen = true;
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string value)
            UiHelpers.Copy(value, button);
    }
}
