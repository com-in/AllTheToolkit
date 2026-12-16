using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AllTheToolkit.Core.Tools.Documents;

/// <summary>
/// Lightweight local Markdown to HTML converter.
/// 轻量级本地 Markdown 转 HTML 转换器。
/// </summary>
public static partial class MarkdownConverter
{
    [GeneratedRegex(@"`([^`]+)`")]
    private static partial Regex InlineCodeRegex();

    [GeneratedRegex(@"\*\*([^*]+)\*\*")]
    private static partial Regex BoldRegex();

    [GeneratedRegex(@"\*([^*]+)\*")]
    private static partial Regex ItalicRegex();

    [GeneratedRegex(@"\[([^\]]+)\]\(([^)]+)\)")]
    private static partial Regex LinkRegex();

    public static string ToHtml(string markdown)
    {
        var lines = (markdown ?? "").Replace("\r\n", "\n").Split('\n');
        var sb = new StringBuilder();
        bool inCode = false;
        bool inList = false;

        foreach (string raw in lines)
        {
            if (raw.StartsWith("```"))
            {
                if (inList) { sb.AppendLine("</ul>"); inList = false; }
                sb.AppendLine(inCode ? "</code></pre>" : "<pre><code>");
                inCode = !inCode;
                continue;
            }

            if (inCode)
            {
                sb.AppendLine(WebUtility.HtmlEncode(raw));
                continue;
            }

            string trimmed = raw.Trim();
            if (trimmed.Length == 0)
            {
                if (inList) { sb.AppendLine("</ul>"); inList = false; }
                continue;
            }

            if (trimmed.StartsWith("- ") || trimmed.StartsWith("* "))
            {
                if (!inList) { sb.AppendLine("<ul>"); inList = true; }
                sb.AppendLine($"  <li>{FormatInline(trimmed[2..])}</li>");
                continue;
            }

            if (inList) { sb.AppendLine("</ul>"); inList = false; }

            if (trimmed.StartsWith("### "))
                sb.AppendLine($"<h3>{FormatInline(trimmed[4..])}</h3>");
            else if (trimmed.StartsWith("## "))
                sb.AppendLine($"<h2>{FormatInline(trimmed[3..])}</h2>");
            else if (trimmed.StartsWith("# "))
                sb.AppendLine($"<h1>{FormatInline(trimmed[2..])}</h1>");
            else if (trimmed.StartsWith("> "))
                sb.AppendLine($"<blockquote>{FormatInline(trimmed[2..])}</blockquote>");
            else if (trimmed is "---" or "***")
                sb.AppendLine("<hr />");
            else
                sb.AppendLine($"<p>{FormatInline(trimmed)}</p>");
        }

        if (inList) sb.AppendLine("</ul>");
        if (inCode) sb.AppendLine("</code></pre>");
        return sb.ToString().TrimEnd();
    }

    private static string FormatInline(string text)
    {
        string s = WebUtility.HtmlEncode(text);
        s = InlineCodeRegex().Replace(s, "<code>$1</code>");
        s = BoldRegex().Replace(s, "<strong>$1</strong>");
        s = ItalicRegex().Replace(s, "<em>$1</em>");
        s = LinkRegex().Replace(s, "<a href=\"$2\">$1</a>");
        return s;
    }
}
