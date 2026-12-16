using AllTheToolkit.Core.Tools.Text;
using AllTheToolkit.WinUI.Localization;
using Microsoft.UI;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace AllTheToolkit.WinUI.Pages.Text;

/// <summary>
/// Compares two texts line by line and highlights additions/removals.
/// 逐行对比两段文本并高亮显示增删差异。
/// </summary>
public sealed partial class TextDiffPage : Page
{
    private static readonly Brush AddedBrush = new SolidColorBrush(Color.FromArgb(45, 46, 204, 113));
    private static readonly Brush RemovedBrush = new SolidColorBrush(Color.FromArgb(45, 231, 76, 60));
    private static readonly Brush TransparentBrush = new SolidColorBrush(Colors.Transparent);

    private bool _initialized;

    public sealed record DiffRow(string Display, Brush Background);

    public TextDiffPage()
    {
        InitializeComponent();
        LeftBox.Text = "AllTheToolkit\nVersion 1.0\nOnline tools";
        RightBox.Text = "AllTheToolkit\nVersion 1.1\nLocal tools\nBilingual UI";
        _initialized = true;
        UpdateDiff();
    }

    private void Changed(object sender, TextChangedEventArgs e) => UpdateDiff();

    private void UpdateDiff()
    {
        if (!_initialized)
            return;

        var diff = TextDiff.Compare(LeftBox.Text, RightBox.Text);
        int added = 0, removed = 0, same = 0;

        var rows = new List<DiffRow>(diff.Count);
        foreach (var line in diff)
        {
            switch (line.Kind)
            {
                case DiffKind.Added:
                    added++;
                    rows.Add(new DiffRow("+ " + line.Text, AddedBrush));
                    break;
                case DiffKind.Removed:
                    removed++;
                    rows.Add(new DiffRow("- " + line.Text, RemovedBrush));
                    break;
                default:
                    same++;
                    rows.Add(new DiffRow("  " + line.Text, TransparentBrush));
                    break;
            }
        }

        SummaryText.Text = Loc.Format("Diff.Summary", added, removed, same);
        DiffList.ItemsSource = rows;
    }
}
