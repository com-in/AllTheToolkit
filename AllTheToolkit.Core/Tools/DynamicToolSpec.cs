namespace AllTheToolkit.Core.Tools;

/// <summary>
/// Interaction template used to render a data-driven tool.
/// 用于渲染数据驱动工具的交互模板类型。
/// </summary>
public enum DynamicToolKind
{
    /// <summary>Single text input transformed into text output. / 单文本输入转文本输出。</summary>
    TextTransform,

    /// <summary>Encode / Decode bidirectional text tool with Swap support. / 支持编解码切换与交换的双向文本工具。</summary>
    BidirectionalText,

    /// <summary>Two text inputs (e.g. text + key, two strings, two dates) producing output. / 双文本输入（如明文+密钥、两段文本等）生成输出。</summary>
    TwoTextInput,

    /// <summary>Bidirectional numeric unit converter. / 双向数值换算器。</summary>
    NumericConverter,

    /// <summary>Multi-field numeric formula calculator. / 多参数数值公式计算器。</summary>
    FormulaCalculator,

    /// <summary>On-demand random / content generator. / 按需生成器。</summary>
    Generator
}

/// <summary>
/// Describes one numeric input field for a formula calculator.
/// 描述公式计算器中的一个数值输入字段。
/// </summary>
public sealed record FormulaField(string LabelEn, string LabelZh, double DefaultValue);

/// <summary>
/// Definition of a data-driven local tool.
/// 数据驱动本地工具的完整定义。
/// </summary>
public sealed record DynamicToolSpec
{
    public required string Id { get; init; }
    public required string Category { get; init; }
    public required string Glyph { get; init; }
    public required string NameEn { get; init; }
    public required string NameZh { get; init; }
    public required string DescEn { get; init; }
    public required string DescZh { get; init; }
    public required DynamicToolKind Kind { get; init; }

    public string DefaultInput { get; init; } = "";
    public string DefaultInput2 { get; init; } = "";
    public string InputLabelEn { get; init; } = "Input";
    public string InputLabelZh { get; init; } = "输入";
    public string Input2LabelEn { get; init; } = "Parameter";
    public string Input2LabelZh { get; init; } = "参数";
    public string ForwardModeEn { get; init; } = "Encode";
    public string ForwardModeZh { get; init; } = "编码";
    public string ReverseModeEn { get; init; } = "Decode";
    public string ReverseModeZh { get; init; } = "解码";

    public string InputUnit { get; init; } = "";
    public string OutputUnit { get; init; } = "";

    public Func<string, string>? TextFunc { get; init; }
    public Func<string, string>? ReverseTextFunc { get; init; }
    public Func<string, string, string>? TwoTextFunc { get; init; }
    public Func<string, string, string>? TwoTextReverseFunc { get; init; }
    public Func<double, double>? ForwardNumFunc { get; init; }
    public Func<double, double>? ReverseNumFunc { get; init; }
    public FormulaField[]? Fields { get; init; }
    public Func<double[], string>? FormulaFunc { get; init; }
    public Func<string>? GenerateFunc { get; init; }
}
