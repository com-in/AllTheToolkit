namespace AllTheToolkit.Core.Tools.Developer;

/// <summary>
/// Generates GUIDs / UUIDs in various formats.
/// 生成多种格式的 GUID / UUID。
/// </summary>
public static class GuidGenerator
{
    /// <summary>
    /// Generates <paramref name="count"/> GUIDs.
    /// 生成指定数量的 GUID。
    /// </summary>
    /// <param name="version7">Use time-ordered UUID v7 instead of random v4. / 使用按时间排序的 UUID v7 代替随机 v4。</param>
    public static IReadOnlyList<string> Generate(
        int count,
        bool upperCase = false,
        bool hyphens = true,
        bool braces = false,
        bool version7 = false)
    {
        if (count is < 1 or > 10_000)
            throw new ArgumentOutOfRangeException(nameof(count));

        string format = hyphens ? (braces ? "B" : "D") : "N";
        var list = new List<string>(count);

        for (int i = 0; i < count; i++)
        {
            Guid guid = version7 ? Guid.CreateVersion7() : Guid.NewGuid();
            string text = guid.ToString(format);

            // "N" has no braces option; add them manually.
            // "N" 格式不支持花括号，手动添加。
            if (braces && !hyphens)
                text = "{" + text + "}";

            list.Add(upperCase ? text.ToUpperInvariant() : text);
        }

        return list;
    }
}
