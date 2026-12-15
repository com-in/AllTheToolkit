using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AllTheToolkit.Core.Tools.Text;

/// <summary>
/// Supported case conversions.
/// 支持的大小写转换方式。
/// </summary>
public enum TextCase
{
    Upper,
    Lower,
    Title,
    Camel,
    Pascal,
    Snake,
    Kebab,
    Constant
}

/// <summary>
/// Basic statistics for a piece of text.
/// 文本的基础统计信息。
/// </summary>
public sealed record TextStatistics(
    int Characters,
    int CharactersNoSpaces,
    int Words,
    int Lines);

/// <summary>
/// Text case conversion and statistics.
/// 文本大小写转换与统计。
/// </summary>
public static partial class TextTools
{
    // Latin words / numbers, or single CJK characters.
    // 拉丁单词 / 数字，或单个中日韩字符。
    [GeneratedRegex(@"[\p{IsCJKUnifiedIdeographs}\p{IsHiragana}\p{IsKatakana}\p{IsHangulSyllables}]|[\p{L}\p{N}]+(?:['’][\p{L}]+)*")]
    private static partial Regex WordRegex();

    // Splits identifiers like "fooBar_baz-qux" into parts.
    // 将 "fooBar_baz-qux" 之类的标识符拆分为单词。
    [GeneratedRegex(@"\p{Lu}?\p{Ll}+|\p{Lu}+(?!\p{Ll})|\p{N}+|[^\p{L}\p{N}\s_\-.]+")]
    private static partial Regex IdentifierPartRegex();

    /// <summary>
    /// Converts text to the specified case.
    /// 将文本转换为指定的大小写格式。
    /// </summary>
    public static string ConvertCase(string text, TextCase textCase)
    {
        text ??= "";
        TextInfo info = CultureInfo.CurrentCulture.TextInfo;

        switch (textCase)
        {
            case TextCase.Upper:
                return text.ToUpper(CultureInfo.CurrentCulture);
            case TextCase.Lower:
                return text.ToLower(CultureInfo.CurrentCulture);
            case TextCase.Title:
                return info.ToTitleCase(text.ToLower(CultureInfo.CurrentCulture));
        }

        // Identifier styles work line by line.
        // 标识符风格按行处理。
        var lines = text.Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            var parts = IdentifierPartRegex()
                .Matches(lines[i])
                .Select(m => m.Value.ToLowerInvariant())
                .ToList();

            lines[i] = textCase switch
            {
                TextCase.Snake => string.Join('_', parts),
                TextCase.Kebab => string.Join('-', parts),
                TextCase.Constant => string.Join('_', parts).ToUpperInvariant(),
                TextCase.Pascal => string.Concat(parts.Select(Capitalize)),
                TextCase.Camel => string.Concat(parts.Select((p, idx) => idx == 0 ? p : Capitalize(p))),
                _ => lines[i]
            };
        }

        return string.Join('\n', lines);
    }

    /// <summary>
    /// Counts characters, words and lines.
    /// 统计字符数、单词数和行数。
    /// </summary>
    public static TextStatistics GetStatistics(string text)
    {
        text ??= "";

        // Count text elements so emoji / combined characters count once.
        // 按文本元素计数，使表情和组合字符只算一个。
        int chars = new StringInfo(text.Replace("\r\n", "\n")).LengthInTextElements;
        int noSpaces = new StringInfo(new string(text.Where(c => !char.IsWhiteSpace(c)).ToArray())).LengthInTextElements;
        int words = WordRegex().Count(text);
        int lines = text.Length == 0 ? 0 : text.Split('\n').Length;

        return new TextStatistics(chars, noSpaces, words, lines);
    }

    private static string Capitalize(string s)
    {
        if (s.Length == 0)
            return s;

        var sb = new StringBuilder(s);
        sb[0] = char.ToUpperInvariant(sb[0]);
        return sb.ToString();
    }
}
