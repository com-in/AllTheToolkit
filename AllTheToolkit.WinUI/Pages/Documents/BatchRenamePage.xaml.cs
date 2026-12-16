using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage.Pickers;

namespace AllTheToolkit.WinUI.Pages.Documents;

/// <summary>
/// Previews and applies batch file renaming rules inside a folder.
/// 预览并安全执行文件夹内的批量文件重命名规则。
/// </summary>
public sealed partial class BatchRenamePage : Page
{
    private string? _folder;
    private string[] _files = Array.Empty<string>();
    private List<RenamePreview> _previews = new();

    public sealed record RenamePreview(string FullPath, string OldName, string NewName);

    public BatchRenamePage()
    {
        InitializeComponent();
        ApplyButton.Content = Loc.Format("Rename.Apply", 0);
    }

    // Open folder picker to choose a target directory.

    // 打开文件夹选择器以选取目标目录。

    private async void PickFolder_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FolderPicker();
        picker.FileTypeFilter.Add("*");
        WinRT.Interop.InitializeWithWindow.Initialize(picker, UiHelpers.MainWindowHandle);

        var folder = await picker.PickSingleFolderAsync();
        if (folder is null) return;

        _folder = folder.Path;
        FolderText.Text = _folder;
        LoadFiles();
    }

    private void LoadFiles()
    {
        if (_folder is null || !Directory.Exists(_folder)) return;
        _files = Directory.GetFiles(_folder);
        UpdatePreview();
    }

    private void Rule_Changed(object sender, TextChangedEventArgs e) => UpdatePreview();

    private void UpdatePreview()
    {
        string prefix = PrefixBox.Text;
        string suffix = SuffixBox.Text;
        string find = FindBox.Text;
        string replace = ReplaceBox.Text;

        _previews = new List<RenamePreview>();
        foreach (string path in _files)
        {
            string oldName = Path.GetFileName(path);
            string stem = Path.GetFileNameWithoutExtension(path);
            string ext = Path.GetExtension(path);

            string newStem = stem;
            if (!string.IsNullOrEmpty(find))
                newStem = newStem.Replace(find, replace);

            string newName = $"{prefix}{newStem}{suffix}{ext}";
            if (newName != oldName)
                _previews.Add(new RenamePreview(path, oldName, newName));
        }

        PreviewList.ItemsSource = _previews;
        ApplyButton.Content = Loc.Format("Rename.Apply", _previews.Count);
        ApplyButton.IsEnabled = _previews.Count > 0;
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        if (_folder is null || _previews.Count == 0) return;

        int renamed = 0;
        try
        {
            foreach (var item in _previews)
            {
                string dest = Path.Combine(_folder, item.NewName);
                if (!File.Exists(dest))
                {
                    File.Move(item.FullPath, dest);
                    renamed++;
                }
            }

            StatusBar.Severity = InfoBarSeverity.Success;
            StatusBar.Message = Loc.Format("Rename.Done", renamed);
            StatusBar.IsOpen = true;
            LoadFiles();
        }
        catch (Exception ex)
        {
            StatusBar.Severity = InfoBarSeverity.Error;
            StatusBar.Message = ex.Message;
            StatusBar.IsOpen = true;
        }
    }
}
