using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Pages.Converters;
using AllTheToolkit.WinUI.Pages.Developer;
using AllTheToolkit.WinUI.Pages.Text;

namespace AllTheToolkit.WinUI.Services;

/// <summary>
/// Describes one tool. Name / Description are localized on access.
/// 描述一个工具。名称和描述在访问时本地化。
/// </summary>
public sealed record ToolInfo(string Id, string Category, string Glyph, Type? PageType)
{
    public string Name => Loc.Get($"Tool.{Id}.Name");

    public string Description => Loc.Get($"Tool.{Id}.Desc");
}

/// <summary>
/// Central list of all tools.
/// 所有工具的集中注册表。
/// </summary>
public static class ToolRegistry
{
    public static IReadOnlyList<ToolInfo> All { get; } = new ToolInfo[]
    {
        new("data-unit", "Converters", "\uE8EF", typeof(DataUnitConverterPage)),
        new("timestamp", "Converters", "\uEC92", typeof(TimestampConverterPage)),
        new("json", "Developer", "\uE943", typeof(JsonFormatterPage)),
        new("base64", "Developer", "\uE8C1", typeof(Base64Page)),
        new("hash", "Developer", "\uE72E", typeof(HashPage)),
        new("guid", "Developer", "\uE8EC", typeof(GuidGeneratorPage)),
        new("password", "Developer", "\uE8D7", typeof(PasswordGeneratorPage)),
        new("text-case", "Text", "\uE8D2", typeof(TextCasePage)),
        new("image-convert", "Image", "\uEB9F", null),
        new("audio-convert", "Audio", "\uE8D6", null),
        new("video-convert", "Video", "\uE714", null),
    };

    public static ToolInfo? Find(string id) => All.FirstOrDefault(t => t.Id == id);

    /// <summary>
    /// Matches id, or name/description in either language.
    /// 按 ID 或任一语言的名称 / 描述匹配。
    /// </summary>
    public static IEnumerable<ToolInfo> Search(string query)
    {
        query = query.Trim();

        if (query.Length == 0)
            return Enumerable.Empty<ToolInfo>();

        return All.Where(t =>
            Matches(t.Id) ||
            Matches(Strings.Table.GetValueOrDefault($"Tool.{t.Id}.Name").En) ||
            Matches(Strings.Table.GetValueOrDefault($"Tool.{t.Id}.Name").Zh) ||
            Matches(t.Description));

        bool Matches(string? s) => s?.Contains(query, StringComparison.CurrentCultureIgnoreCase) == true;
    }
}
