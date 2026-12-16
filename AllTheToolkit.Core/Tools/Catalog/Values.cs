using System.Globalization;

namespace AllTheToolkit.Core.Tools.Catalog;

// Validate at the domain boundary, including programmatic calls outside WinUI.
// 在领域边界校验数据；不经 WinUI 的调用也遵守相同约束。
internal readonly record struct Number(FormulaField Field, double Min, double Max, bool Integer)
{
    public void Check(double value)
    {
        if (double.IsFinite(value) && value >= Min && value <= Max && (!Integer || value == Math.Truncate(value)))
            return;
        var range = (Min, Max) switch
        {
            (double.Epsilon, double.PositiveInfinity) => "> 0",
            (double.NegativeInfinity, double.PositiveInfinity) => "finite / 有限数",
            (_, double.PositiveInfinity) => $"≥ {Min}",
            _ => $"[{Min}, {Max}]"
        };
        throw new FormatException($"{Field.LabelEn} / {Field.LabelZh}: {range}" + (Integer ? " (integer / 整数)" : ""));
    }
}

internal static class Values
{
    public static Number Real(string en, string zh, double initial, double min = double.NegativeInfinity,
        double max = double.PositiveInfinity) => new(new(en, zh, initial), min, max, false);
    public static Number Pos(string en, string zh, double initial) => Real(en, zh, initial, double.Epsilon);
    public static Number NonNeg(string en, string zh, double initial) => Real(en, zh, initial, 0);
    public static Number Whole(string en, string zh, int initial, int min = 1, int max = 1_000_000) =>
        new(new(en, zh, initial), min, max, true);

    public static void Require(bool condition, string error)
    {
        if (!condition) throw new FormatException(error);
    }

    public static string N(double value)
    {
        Require(double.IsFinite(value), "Result undefined or out of range / 结果无定义或超出范围");
        return (value == 0 ? 0 : value).ToString("G12", CultureInfo.InvariantCulture);
    }

    public static string Report(params (string Label, double Value)[] items) =>
        string.Join(Environment.NewLine, items.Select(r => $"{r.Label}: {N(r.Value)}"));

    public static string Lines(IEnumerable<string> lines) => string.Join(Environment.NewLine, lines);
    public static string[] Rows(string s, int limit = 4096)
    {
        var rows = s.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Require(rows.Length > 0 && rows.Length <= limit, $"Expected 1–{limit} lines / 请输入 1–{limit} 行");
        return rows;
    }

    public static int Int(string text, int min, int max)
    {
        Require(int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
            && value >= min && value <= max, $"Expected integer / 请输入整数: [{min}, {max}]");
        return value;
    }

    public static double Scalar(string text)
    {
        Require(double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && double.IsFinite(d),
            "Use finite decimal values with a dot / 请输入有限数值，使用小数点");
        return d;
    }

    // Dot as decimal separator keeps comma-delimited datasets independent of OS culture.
    // 统一使用小数点，使逗号分隔的数据不依赖系统区域设置。
    public static double[] Numbers(string input, int min = 1, int max = 4096)
    {
        string[] parts = input.Split([' ', ',', '\t', '\r', '\n', '，', ';', '；'], StringSplitOptions.RemoveEmptyEntries);
        Require(parts.Length >= min && parts.Length <= max, $"Expected {min}–{max} values / 请输入 {min}–{max} 个数值");
        return parts.Select(Scalar).ToArray();
    }

    public static double Rad(double degrees) => degrees * Math.PI / 180;
    public static double Deg(double radians) => radians * 180 / Math.PI;
}
