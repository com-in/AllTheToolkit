namespace AllTheToolkit.Core.Tools.Catalog;

// Register each subject once. Keep algorithms in small domain-specific files.
// 每个主题只注册一次，具体算法按领域拆分到单独的文件。
internal static class Modules
{
    public static void Register(List<DynamicToolSpec> tools)
    {
        Geometry.Register(new(tools, "Math", "\uE8EF"));
        AudioLab.Register(new(tools, "Audio", "\uE8D6"));
        Studio.Register(new(tools, "Video", "\uE714"));
        Electronics.Register(new(tools, "Engineering", "\uE950"));
        Science.Register(new(tools, "Engineering", "\uE950"));
        Budgets.Register(new(tools, "Planning", "\uE8C7"));
        Operations.Register(new(tools, "Planning", "\uE8C7"));
        Everyday.Register(new(tools, "Daily", "\uE80F"));
        CalendarTools.Register(new(tools, "Time", "\uE823"));
        Statistics.Register(new(tools, "Statistics", "\uE9D9"));
        Probability.Register(new(tools, "Statistics", "\uE9D9"));
        Algebra.Register(new(tools, "Math", "\uE8EF"));
        DesignTools.Register(new(tools, "Image", "\uE790"));
        TableTools.Register(new(tools, "Tables", "\uE8FD"));
        TextLab.Register(new(tools, "Text", "\uE8D2"));
        JsonLab.Register(new(tools, "Developer", "\uE943"));
        Documents.Register(new(tools, "Documents", "\uE8A5"));
        DeveloperTools.Register(new(tools, "Developer", "\uE943"));
        Algorithms.Register(new(tools, "Math", "\uE8EF"));
    }
}
