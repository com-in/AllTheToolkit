namespace AllTheToolkit.Core.Tools;

// Old bookmarks and recent items must remain usable without duplicate menu cards.
// 保留旧收藏和最近记录的可用性，但不将别名注册成额外卡片。
public static class ToolIds
{
    private static readonly Dictionary<string, string> Former = new(StringComparer.Ordinal)
    {
        ["text-from-hex"] = "text-to-hex",
        ["text-from-unicode"] = "text-to-unicode",
        ["text-from-binary"] = "text-to-binary",
        ["text-half-to-full"] = "text-full-to-half",
        ["cipher-rot13"] = "text-caesar",
        ["math-base-any"] = "number-base"
    };

    public static string Canonical(string id) => Former.GetValueOrDefault(id, id);
    public static IEnumerable<string> Aliases(string id) => Former.Where(p => p.Value == id).Select(p => p.Key);
}
