using static AllTheToolkit.Core.Tools.Catalog.Values;

namespace AllTheToolkit.Core.Tools.Catalog;

// A module supplies only domain data and pure functions; WinUI owns the controls.
// 模块只提供领域数据和纯函数；控件由 WinUI 负责。
internal sealed class ToolSet(List<DynamicToolSpec> target, string category, string glyph)
{
    private DynamicToolSpec Spec(string id, string en, string zh, string detail, string detailZh, DynamicToolKind kind) =>
        new()
        {
            Id = id,
            Category = category,
            Glyph = glyph,
            Kind = kind,
            NameEn = en,
            NameZh = zh,
            DescEn = detail,
            DescZh = detailZh
        };

    // The UI recomputes while typing. Bound work before parsing, not after rendering.
    // 输入时会实时计算，因此要在解析前限制输入，不能等到渲染时才检查。
    private static string Input(string text)
    {
        Require(text.Length <= 65_536, "Input exceeds 65,536 characters / 输入超过 65,536 字符");
        return text;
    }

    // Do not send unbounded generated text into WinUI during an edit.
    // 输入过程中限制生成结果长度，避免向 WinUI 传入过大的文本。
    private static string Output(string text)
    {
        Require(text.Length <= 524_288, "Result exceeds 524,288 characters / 结果超过 524,288 字符");
        return text;
    }

    public void Text(string id, string en, string zh, string detail, string detailZh,
        string sample, Func<string, string> apply) =>
        target.Add(Spec(id, en, zh, detail, detailZh, DynamicToolKind.TextTransform) with
        {
            DefaultInput = sample,
            TextFunc = text => Output(apply(Input(text)))
        });

    public void Pair(string id, string en, string zh, string detail, string detailZh,
        string sample, string parameter, string parameterZh, string second, Func<string, string, string> apply) =>
        target.Add(Spec(id, en, zh, detail, detailZh, DynamicToolKind.TwoTextInput) with
        {
            DefaultInput = sample,
            Input2LabelEn = parameter,
            Input2LabelZh = parameterZh,
            DefaultInput2 = second,
            TwoTextFunc = (a, b) => Output(apply(Input(a), Input(b)))
        });

    public void Codec(string id, string en, string zh, string detail, string detailZh, string sample,
        Func<string, string> forward, Func<string, string> reverse,
        string from = "Encode", string fromZh = "编码", string to = "Decode", string toZh = "解码") =>
        target.Add(Spec(id, en, zh, detail, detailZh, DynamicToolKind.BidirectionalText) with
        {
            DefaultInput = sample,
            TextFunc = text => Output(forward(Input(text))),
            ReverseTextFunc = text => Output(reverse(Input(text))),
            ForwardModeEn = from,
            ForwardModeZh = fromZh,
            ReverseModeEn = to,
            ReverseModeZh = toZh
        });

    // Matching delegate arity prevents silently swapping or dropping declared inputs.
    // 形参数量必须与界面字段数量一致，避免漏读参数。
    private void Register(string id, string en, string zh, string detail, string detailZh,
        Number[] arguments, Func<double[], string> apply) =>
        target.Add(Spec(id, en, zh, detail, detailZh, DynamicToolKind.FormulaCalculator) with
        {
            Fields = arguments.Select(a => a.Field).ToArray(),
            FormulaFunc = values =>
            {
                Require(values.Length == arguments.Length, "Missing fields / 参数数量不匹配");
                for (var i = 0; i < arguments.Length; ++i)
                    arguments[i].Check(values[i]);
                return Output(apply(values));
            }
        });

    public void Formula(string id, string en, string zh, string detail, string detailZh,
        Number a,
        Func<double, string> apply) =>
        Register(id, en, zh, detail, detailZh, [a], v => apply(v[0]));

    public void Formula(string id, string en, string zh, string detail, string detailZh,
        Number a, Number b,
        Func<double, double, string> apply) =>
        Register(id, en, zh, detail, detailZh, [a, b], v => apply(v[0], v[1]));

    public void Formula(string id, string en, string zh, string detail, string detailZh,
        Number a, Number b, Number c,
        Func<double, double, double, string> apply) =>
        Register(id, en, zh, detail, detailZh, [a, b, c], v => apply(v[0], v[1], v[2]));

    public void Formula(string id, string en, string zh, string detail, string detailZh,
        Number a, Number b, Number c, Number d,
        Func<double, double, double, double, string> apply) =>
        Register(id, en, zh, detail, detailZh, [a, b, c, d], v => apply(v[0], v[1], v[2], v[3]));

    public void Formula(string id, string en, string zh, string detail, string detailZh,
        Number a, Number b, Number c, Number d, Number e,
        Func<double, double, double, double, double, string> apply) =>
        Register(id, en, zh, detail, detailZh, [a, b, c, d, e], v => apply(v[0], v[1], v[2], v[3], v[4]));

    public void Formula(string id, string en, string zh, string detail, string detailZh,
        Number a, Number b, Number c, Number d, Number e, Number f,
        Func<double, double, double, double, double, double, string> apply) =>
        Register(id, en, zh, detail, detailZh, [a, b, c, d, e, f], v => apply(v[0], v[1], v[2], v[3], v[4], v[5]));

    public void Formula(string id, string en, string zh, string detail, string detailZh,
        Number a, Number b, Number c, Number d, Number e, Number f, Number g,
        Func<double, double, double, double, double, double, double, string> apply) =>
        Register(id, en, zh, detail, detailZh, [a, b, c, d, e, f, g], v => apply(v[0], v[1], v[2], v[3], v[4], v[5], v[6]));
}
