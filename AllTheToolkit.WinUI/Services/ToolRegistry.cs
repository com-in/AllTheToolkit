using AllTheToolkit.Core.Tools;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Pages.Audio;
using AllTheToolkit.WinUI.Pages.Converters;
using AllTheToolkit.WinUI.Pages.Developer;
using AllTheToolkit.WinUI.Pages.Documents;
using AllTheToolkit.WinUI.Pages.Dynamic;
using AllTheToolkit.WinUI.Pages.Image;
using AllTheToolkit.WinUI.Pages.Network;
using AllTheToolkit.WinUI.Pages.Text;
using AllTheToolkit.WinUI.Pages.Video;

namespace AllTheToolkit.WinUI.Services;

/// <summary>
/// Describes one tool. Name / Description are localized on access.
/// 描述一个工具。名称和描述在访问时本地化。
/// </summary>
public sealed record ToolInfo(string Id, string Category, string Glyph, Type? PageType, DynamicToolSpec? Spec = null)
{
    public string Name => Spec is not null
        ? (Loc.IsChinese ? Spec.NameZh : Spec.NameEn)
        : Loc.Get($"Tool.{Id}.Name");

    public string Description => Spec is not null
        ? (Loc.IsChinese ? Spec.DescZh : Spec.DescEn)
        : Loc.Get($"Tool.{Id}.Desc");
}

/// <summary>
/// Unified registry for native pages and domain modules.
/// 统一管理原生页面和领域工具模块。
/// </summary>
public static class ToolRegistry
{
    public static IReadOnlyList<ToolInfo> All { get; } = BuildAll();

    // Build once; favorites, recents and search need no per-keystroke table lookups.
    // 统一建立索引；收藏、最近记录和搜索无需重复遍历本地化字典。
    private static readonly Dictionary<string, ToolInfo> Index = All.ToDictionary(t => t.Id, StringComparer.Ordinal);
    private static readonly (ToolInfo Tool, string[] Terms)[] SearchIndex = All.Select(CreateSearchEntry).ToArray();

    private static IReadOnlyList<ToolInfo> BuildAll()
    {
        var list = new List<ToolInfo>()
        {
            // Converters / 转换器
            new("data-unit", "Converters", "\uE8EF", typeof(DataUnitConverterPage)),
            new("unit-convert", "Converters", "\uE8AB", typeof(UnitConverterPage)),
            new("timestamp", "Converters", "\uEC92", typeof(TimestampConverterPage)),
            new("color", "Converters", "\uE790", typeof(ColorConverterPage)),
            new("number-base", "Converters", "\uE8EF", typeof(NumberBasePage)),
            new("roman", "Converters", "\uE8D2", typeof(RomanNumeralPage)),

            // Developer / 开发
            new("json", "Developer", "\uE943", typeof(JsonFormatterPage)),
            new("sql-format", "Developer", "\uE943", typeof(SqlFormatterPage)),
            new("base64", "Developer", "\uE8C1", typeof(Base64Page)),
            new("url-codec", "Developer", "\uE71B", typeof(UrlCodecPage)),
            new("html-entity", "Developer", "\uE943", typeof(HtmlEntityPage)),
            new("jwt", "Developer", "\uE8D7", typeof(JwtDecoderPage)),
            new("hash", "Developer", "\uE72E", typeof(HashPage)),
            new("guid", "Developer", "\uE8EC", typeof(GuidGeneratorPage)),
            new("password", "Developer", "\uE72E", typeof(PasswordGeneratorPage)),
            new("cron", "Developer", "\uE823", typeof(CronParserPage)),
            new("chmod", "Developer", "\uE72E", typeof(ChmodPage)),

            // Text / 文本
            new("text-case", "Text", "\uE8D2", typeof(TextCasePage)),
            new("line-tools", "Text", "\uE8FD", typeof(LineToolsPage)),
            new("regex", "Text", "\uE721", typeof(RegexTesterPage)),
            new("text-diff", "Text", "\uE8D3", typeof(TextDiffPage)),
            new("morse", "Text", "\uE8BD", typeof(MorsePage)),
            new("lorem", "Text", "\uE8A5", typeof(LoremPage)),

            // Documents / 文档
            new("csv-json", "Documents", "\uE8A5", typeof(CsvJsonPage)),
            new("markdown-html", "Documents", "\uE8A5", typeof(MarkdownHtmlPage)),
            new("xml-format", "Documents", "\uE943", typeof(XmlFormatterPage)),
            new("env-json", "Documents", "\uE8A5", typeof(EnvJsonPage)),
            new("batch-rename", "Documents", "\uE8AC", typeof(BatchRenamePage)),

            // Image / Audio / Video
            new("image-convert", "Image", "\uEB9F", typeof(ImageConverterPage)),
            new("image-info", "Image", "\uE946", typeof(ImageInfoPage)),
            new("image-rotate", "Image", "\uE7AD", typeof(ImageRotatePage)),
            new("image-crop", "Image", "\uE7A8", typeof(ImageCropPage)),
            new("image-filter", "Image", "\uE790", typeof(ImageFilterPage)),
            new("image-base64", "Image", "\uE8C1", typeof(ImageBase64Page)),
            new("contrast", "Image", "\uE790", typeof(ContrastCheckerPage)),
            new("audio-convert", "Audio", "\uE8D6", typeof(AudioConverterPage)),
            new("audio-trim", "Audio", "\uE8C6", typeof(AudioTrimPage)),
            new("audio-speed", "Audio", "\uE767", typeof(AudioSpeedPage)),
            new("audio-merge", "Audio", "\uE8D6", typeof(AudioMergePage)),
            new("video-convert", "Video", "\uE714", typeof(VideoConverterPage)),
            new("video-trim", "Video", "\uE8C6", typeof(VideoTrimPage)),
            new("video-edit", "Video", "\uE714", typeof(VideoEditPage)),
            new("video-info", "Video", "\uE946", typeof(VideoInfoPage)),

            // Network / 网络
            new("subnet", "Network", "\uE968", typeof(SubnetCalculatorPage)),
            new("net-info", "Network", "\uE774", typeof(NetworkInfoPage)),
            new("ping-tool", "Network", "\uE701", typeof(PingPage)),
            new("dns-lookup", "Network", "\uE774", typeof(DnsLookupPage)),
            new("http-status", "Network", "\uE946", typeof(HttpStatusPage)),
        };

        foreach (var spec in DynamicToolCatalog.All)
            list.Add(new ToolInfo(spec.Id, spec.Category, spec.Glyph, typeof(DynamicToolPage), spec));

        return list.AsReadOnly();
    }

    public static ToolInfo? Find(string id) => Index.GetValueOrDefault(ToolIds.Canonical(id));

    private static (ToolInfo, string[]) CreateSearchEntry(ToolInfo tool)
    {
        var spec = tool.Spec;
        var name = Strings.Table.GetValueOrDefault($"Tool.{tool.Id}.Name");
        var description = Strings.Table.GetValueOrDefault($"Tool.{tool.Id}.Desc");
        return (tool, [tool.Id, .. ToolIds.Aliases(tool.Id),
            spec?.NameEn ?? name.En ?? "", spec?.NameZh ?? name.Zh ?? "",
            spec?.DescEn ?? description.En ?? "", spec?.DescZh ?? description.Zh ?? ""]);
    }

    // Match either language even when the shell is set to the other one.
    // 中英文均可搜索，与当前界面语言无关。
    public static IEnumerable<ToolInfo> Search(string query)
    {
        query = query.Trim();
        if (query.Length == 0) yield break;
        foreach (var entry in SearchIndex)
        {
            foreach (var term in entry.Terms)
            {
                if (!term.Contains(query, StringComparison.OrdinalIgnoreCase)) continue;
                yield return entry.Tool;
                break;
            }
        }
    }
}
