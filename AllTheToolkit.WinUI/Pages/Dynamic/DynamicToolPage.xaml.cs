using System.Globalization;
using AllTheToolkit.Core.Tools;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace AllTheToolkit.WinUI.Pages.Dynamic;

/// <summary>
/// Renders any <see cref="DynamicToolSpec"/> using the matching interactive template.
/// 根据匹配的交互模板渲染任意 <see cref="DynamicToolSpec"/> 工具。
/// </summary>
public sealed partial class DynamicToolPage : Page
{
    private DynamicToolSpec? _spec;
    private bool _updating;
    private readonly List<TextBox> _formulaBoxes = new();

    public DynamicToolPage()
    {
        InitializeComponent();
    }

    // Receive the selected tool spec on navigation.
    // 导航到此页面时接收选中的工具定义。
    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is DynamicToolSpec spec)
            LoadSpec(spec);
    }

    // Configure UI visibility and initial values for the active spec.
    // 为当前工具定义配置界面可见性与初始值。
    private void LoadSpec(DynamicToolSpec spec)
    {
        _spec = spec;
        _updating = true;

        TitleText.Text = Loc.IsChinese ? spec.NameZh : spec.NameEn;
        DescText.Text = Loc.IsChinese ? spec.DescZh : spec.DescEn;
        ErrorBar.IsOpen = false;

        TextPanel.Visibility = Visibility.Collapsed;
        TwoTextPanel.Visibility = Visibility.Collapsed;
        NumericPanel.Visibility = Visibility.Collapsed;
        FormulaPanel.Visibility = Visibility.Collapsed;
        GeneratorPanel.Visibility = Visibility.Collapsed;

        switch (spec.Kind)
        {
            case DynamicToolKind.TextTransform:
            case DynamicToolKind.BidirectionalText:
                TextPanel.Visibility = Visibility.Visible;
                bool isBidi = spec.Kind == DynamicToolKind.BidirectionalText;
                DirectionSelector.Visibility = isBidi ? Visibility.Visible : Visibility.Collapsed;
                SwapTextButton.Visibility = isBidi ? Visibility.Visible : Visibility.Collapsed;
                if (isBidi)
                {
                    ForwardRadio.Content = Loc.IsChinese ? spec.ForwardModeZh : spec.ForwardModeEn;
                    ReverseRadio.Content = Loc.IsChinese ? spec.ReverseModeZh : spec.ReverseModeEn;
                    DirectionSelector.SelectedIndex = 0;
                }
                TextInputBox.Header = Loc.IsChinese ? spec.InputLabelZh : spec.InputLabelEn;
                TextInputBox.Text = spec.DefaultInput;
                _updating = false;
                RunText();
                break;

            case DynamicToolKind.TwoTextInput:
                TwoTextPanel.Visibility = Visibility.Visible;
                bool hasRev = spec.TwoTextReverseFunc is not null;
                TwoTextModeRow.Visibility = hasRev ? Visibility.Visible : Visibility.Collapsed;
                if (hasRev)
                {
                    TwoTextFwdRadio.Content = Loc.IsChinese ? spec.ForwardModeZh : spec.ForwardModeEn;
                    TwoTextRevRadio.Content = Loc.IsChinese ? spec.ReverseModeZh : spec.ReverseModeEn;
                    TwoTextDirSelector.SelectedIndex = 0;
                }
                TwoInput1Box.Header = Loc.IsChinese ? spec.InputLabelZh : spec.InputLabelEn;
                TwoInput2Box.Header = Loc.IsChinese ? spec.Input2LabelZh : spec.Input2LabelEn;
                TwoInput1Box.Text = spec.DefaultInput;
                TwoInput2Box.Text = spec.DefaultInput2;
                _updating = false;
                RunTwoText();
                break;

            case DynamicToolKind.NumericConverter:
                NumericPanel.Visibility = Visibility.Visible;
                NumFromBox.Header = spec.InputUnit;
                NumToBox.Header = spec.OutputUnit;
                NumFromBox.Text = spec.DefaultInput;
                _updating = false;
                RunNumForward();
                break;

            case DynamicToolKind.FormulaCalculator:
                FormulaPanel.Visibility = Visibility.Visible;
                BuildFormulaFields(spec);
                _updating = false;
                RunFormula();
                break;

            case DynamicToolKind.Generator:
                GeneratorPanel.Visibility = Visibility.Visible;
                _updating = false;
                RunGenerator();
                break;

            default:
                _updating = false;
                break;
        }
    }

    // ── TextTransform & BidirectionalText / 单文本与双向文本 ──

    private void TextInput_Changed(object sender, TextChangedEventArgs e)
    {
        if (!_updating) RunText();
    }

    private void Direction_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_updating) RunText();
    }

    private void SwapText_Click(object sender, RoutedEventArgs e)
    {
        string output = TextOutputBox.Text;
        _updating = true;
        DirectionSelector.SelectedIndex = DirectionSelector.SelectedIndex == 0 ? 1 : 0;
        TextInputBox.Text = output;
        _updating = false;
        RunText();
    }

    private void RunText()
    {
        if (_spec is null) return;
        ErrorBar.IsOpen = false;
        try
        {
            bool reverse = _spec.Kind == DynamicToolKind.BidirectionalText && DirectionSelector.SelectedIndex == 1;
            var fn = reverse ? _spec.ReverseTextFunc : _spec.TextFunc;
            TextOutputBox.Text = fn is not null ? fn(TextInputBox.Text) : "";
        }
        catch (Exception ex)
        {
            TextOutputBox.Text = "";
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    private void CopyTextOutput_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(TextOutputBox.Text, sender as FrameworkElement);
    private void ClearText_Click(object sender, RoutedEventArgs e) { TextInputBox.Text = ""; TextOutputBox.Text = ""; ErrorBar.IsOpen = false; }

    // ── TwoTextInput / 双文本输入 ──

    private void TwoText_Changed(object sender, TextChangedEventArgs e)
    {
        if (!_updating) RunTwoText();
    }

    private void TwoTextDir_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (!_updating) RunTwoText();
    }

    private void RunTwoText()
    {
        if (_spec is null) return;
        ErrorBar.IsOpen = false;
        try
        {
            bool reverse = _spec.TwoTextReverseFunc is not null && TwoTextDirSelector.SelectedIndex == 1;
            var fn = reverse ? _spec.TwoTextReverseFunc : _spec.TwoTextFunc;
            TwoOutputBox.Text = fn is not null ? fn(TwoInput1Box.Text, TwoInput2Box.Text) : "";
        }
        catch (Exception ex)
        {
            TwoOutputBox.Text = "";
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    private void CopyTwoOutput_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(TwoOutputBox.Text, sender as FrameworkElement);
    private void ClearTwoText_Click(object sender, RoutedEventArgs e) { TwoInput1Box.Text = ""; TwoInput2Box.Text = ""; TwoOutputBox.Text = ""; ErrorBar.IsOpen = false; }

    // ── NumericConverter / 双向数值换算 ──

    private void NumFrom_Changed(object sender, TextChangedEventArgs e) { if (!_updating) RunNumForward(); }
    private void NumTo_Changed(object sender, TextChangedEventArgs e) { if (!_updating) RunNumReverse(); }

    private void RunNumForward()
    {
        if (_spec?.ForwardNumFunc is null) return;
        _updating = true;
        ErrorBar.IsOpen = false;
        if (double.TryParse(NumFromBox.Text, NumberStyles.Float, Loc.Culture, out double v) && double.IsFinite(v))
            NumToBox.Text = _spec.ForwardNumFunc(v).ToString("G12", Loc.Culture);
        else
            NumToBox.Text = "";
        _updating = false;
    }

    private void RunNumReverse()
    {
        if (_spec?.ReverseNumFunc is null) return;
        _updating = true;
        ErrorBar.IsOpen = false;
        if (double.TryParse(NumToBox.Text, NumberStyles.Float, Loc.Culture, out double v) && double.IsFinite(v))
            NumFromBox.Text = _spec.ReverseNumFunc(v).ToString("G12", Loc.Culture);
        else
            NumFromBox.Text = "";
        _updating = false;
    }

    private void CopyNumFrom_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(NumFromBox.Text, sender as FrameworkElement);
    private void CopyNumTo_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(NumToBox.Text, sender as FrameworkElement);

    // ── FormulaCalculator / 公式计算 ──

    private void BuildFormulaFields(DynamicToolSpec spec)
    {
        FormulaFieldsHost.Children.Clear();
        _formulaBoxes.Clear();

        if (spec.Fields is null) return;

        foreach (var field in spec.Fields)
        {
            var box = new TextBox
            {
                Header = Loc.IsChinese ? field.LabelZh : field.LabelEn,
                Text = field.DefaultValue.ToString(Loc.Culture),
                FontFamily = (Microsoft.UI.Xaml.Media.FontFamily)Application.Current.Resources["MonoFont"]
            };
            box.TextChanged += (_, _) => RunFormula();
            _formulaBoxes.Add(box);
            FormulaFieldsHost.Children.Add(box);
        }
    }

    private void RunFormula()
    {
        if (_spec?.FormulaFunc is null) return;
        ErrorBar.IsOpen = false;
        double[] values = new double[_formulaBoxes.Count];
        for (int i = 0; i < _formulaBoxes.Count; i++)
        {
            if (!double.TryParse(_formulaBoxes[i].Text, NumberStyles.Float, Loc.Culture, out values[i]) || !double.IsFinite(values[i]))
            {
                FormulaResultText.Text = "";
                return;
            }
        }

        try
        {
            FormulaResultText.Text = _spec.FormulaFunc(values);
        }
        catch (Exception ex)
        {
            FormulaResultText.Text = "";
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    private void CopyFormula_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(FormulaResultText.Text, sender as FrameworkElement);

    // ── Generator / 生成器 ──

    private void Generate_Click(object sender, RoutedEventArgs e) => RunGenerator();

    private void RunGenerator()
    {
        if (_spec?.GenerateFunc is null) return;
        GenOutputBox.Text = _spec.GenerateFunc();
    }

    private void CopyGen_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(GenOutputBox.Text, sender as FrameworkElement);
}
