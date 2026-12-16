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
    private static List<DynamicToolSpec> BuildAll()
    {
        var list = new List<DynamicToolSpec>(220);
        AddTextAndCipherTools(list);
        AddMathScienceFinanceTools(list);
        AddDevAndNetworkTools(list);
        AddBatchDevTools(list);
        AddBatchTextMathNetTools(list);
        AddBatch100A(list);
        AddBatch100B(list);
        AddBatch100C(list);
        AddBatch100D(list);
        return list;
    }
}
