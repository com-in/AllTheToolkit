namespace AllTheToolkit.Core.Tools;

/// <summary>
/// Central catalog of genuinely distinct, non-overlapping dynamic tools.
/// 集中目录：仅包含真正独立、不重复的动态工具。
/// </summary>
public static partial class DynamicToolCatalog
{
    /// <summary>
    /// All registered data-driven tools.
    /// 所有已注册的数据驱动工具。
    /// </summary>
    public static IReadOnlyList<DynamicToolSpec> All { get; } = BuildAll();

    // Assemble every category builder into a single read-only list.
    // 将各个分类的工具构建器汇总为单一只读列表。
    private static IReadOnlyList<DynamicToolSpec> BuildAll()
    {
        var list = new List<DynamicToolSpec>();
        AddTextAndCipherTools(list);
        AddMathScienceFinanceTools(list);
        AddDevAndNetworkTools(list);
        AddBatchDevTools(list);
        AddBatchTextMathNetTools(list);
        AddBatch100A(list);
        AddBatch100B(list);
        AddBatch100C(list);
        AddBatch100D(list);

        // Explicit module registration works with trimming, without reflection or startup scanning.
        // 显式注册领域模块，兼容裁剪，不需要反射或启动时扫描程序集。
        Catalog.Modules.Register(list);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var spec in list)
        {
            bool runnable = spec.Kind switch
            {
                DynamicToolKind.TextTransform => spec.TextFunc != null,
                DynamicToolKind.BidirectionalText => spec.TextFunc != null && spec.ReverseTextFunc != null,
                DynamicToolKind.TwoTextInput => spec.TwoTextFunc != null,
                DynamicToolKind.NumericConverter => spec.ForwardNumFunc != null && spec.ReverseNumFunc != null,
                DynamicToolKind.FormulaCalculator => spec.FormulaFunc != null && spec.Fields is { Length: > 0 },
                DynamicToolKind.Generator => spec.GenerateFunc != null,
                _ => false
            };
            if (!runnable || string.IsNullOrWhiteSpace(spec.Id) || !ids.Add(spec.Id) ||
                ToolIds.Canonical(spec.Id) != spec.Id)
                throw new InvalidOperationException($"Invalid or duplicate tool / 工具无效或重复: {spec.Id}");
        }
        return list.AsReadOnly();
    }
}
