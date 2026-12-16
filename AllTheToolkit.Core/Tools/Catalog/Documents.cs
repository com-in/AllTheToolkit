using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Offline document operations: parse small formats locally, never dereference external links.
// 文档工具仅在本地解析小型文本格式，绝不访问外部链接。
internal static class Documents
{
    public static void Register(ToolSet tools)
    {
        tools.Text("doc-md-tasks", "Markdown checklist report", "Markdown 清单进度",
            "Count completed checklist items and extract pending tasks", "统计已完成项并提取待办事项",
            "- [x] Draft\n- [ ] Review\n- [ ] Publish",
            Checklist);

        tools.Pair("doc-md-shift", "Markdown heading shift", "Markdown 标题升降级",
            "Offset ATX heading levels outside fenced code; enforce levels 1–6", "批量调整围栏代码之外的井号标题，限制在 1–6 级",
            "# Intro\n## Chapter", "Level adjustment", "级别偏移", "1",
            Headings);

        tools.Text("doc-md-refs", "Markdown reference audit", "Markdown 引用检查",
            "Locate missing, duplicate and unused explicit reference links", "定位显式引用式链接缺失、重复或未用的定义",
            "[text][home] and [image][pic]\n[home]: https://example.org\n[old]: notes.md",
            References);

        tools.Text("doc-md-fences", "Fenced code extractor", "围栏代码提取",
            "Collect top-level code blocks and their language tags", "按顺序提取顶层代码块及语言标记",
            "Example\n~~~cs\nint n = 42;\n~~~",
            Fences);

        tools.Text("doc-md-footnotes", "Renumber footnotes", "脚注重新编号",
            "Renumber Markdown footnote references and definitions in citation order", "按引文出现顺序为 Markdown 脚注及定义重新编号",
            "First[^b], next[^a].\n[^a]: note A\n[^b]: note B",
            Footnotes);

        tools.Text("doc-outline-number", "Outline numbering", "大纲分级编号",
            "Create hierarchical section numbers; use two spaces per level", "按每级两个空格的缩进生成分层章节号",
            "Setup\n  Windows\n  Linux\nUsage\n  Tips",
            NumberOutline);

        tools.Codec("doc-sub-format", "SRT ⇄ WebVTT", "SRT 与 WebVTT 互转",
            "Convert simple caption blocks and preserve multiline text", "转换基础字幕块并保留多行字幕",
            "1\n00:00:01,500 --> 00:00:03,000\nHello\n\n2\n00:00:04,000 --> 00:00:05,400\nWorld",
            s => Captions(s, true), s => Captions(s, false), "SRT → WebVTT", "SRT → WebVTT", "WebVTT → SRT", "WebVTT → SRT");

        tools.Pair("doc-lrc", "Timed lyrics to captions", "LRC 歌词转字幕",
            "Turn minute:second lyric timestamps into SRT cues with an adjustable final duration", "按歌词时间生成 SRT 字幕，可指定末行持续秒数",
            "[00:01.00]Morning\n[00:03.50]Sunrise", "Final duration (s)", "末行时长（秒）", "3",
            Lyrics);

        tools.Pair("doc-page-range", "Page selector", "页码选择器",
            "Expand ranges and subtract exclusions, such as 2-9,!4", "展开页码区间并移除排除项，例如 2-9,!4",
            "1-4,7,10-,!12", "Page count", "文档总页数", "16",
            Pages);

        tools.Pair("doc-page-split", "Document split planner", "文档分册规划",
            "Partition pages by chapter starts with optional front matter", "根据章节起始页划分分册，自动处理前言部分",
            "3,12,28", "Total pages", "总页数", "36",
            Chapters);

        tools.Text("doc-rtf", "Unicode text to RTF", "Unicode 文本转 RTF",
            "Generate a self-contained RTF document with Unicode escapes", "将文本生成为带 Unicode 转义的独立 RTF 文档",
            "Hello 世界\nA {small} test.",
            Rtf);

        tools.Text("doc-vcard", "vCard contact builder", "vCard 名片生成",
            "Build a vCard 3.0 from name, telephone and email on three lines", "三行依次填写姓名、电话、邮箱，输出 vCard 3.0",
            "Alex Example\n+1 555 0100\nalex@example.com",
            Contact);

        tools.Text("doc-xml-outline", "XML structure profiler", "XML 结构统计",
            "Inventory element paths and their occurrence counts", "按节点路径统计元素出现次数",
            "<root><item><x/></item><item/></root>",
            XmlOutline);

        tools.Text("doc-xml-namespaces", "XML namespace map", "XML 命名空间映射",
            "List namespace bindings and local prefix redefinitions", "列出命名空间绑定和局部前缀重新定义",
            "<root xmlns=\"urn:doc\" xmlns:a=\"urn:a\"><a:x xmlns:a=\"urn:b\"/></root>",
            Namespaces);

        tools.Text("doc-sitemap", "XML sitemap reader", "站点地图读取",
            "Extract locations and modification dates from pasted sitemaps or sitemap indexes", "从粘贴的站点地图或索引中读取地址和更新时间",
            "<urlset><url><loc>https://example.org/</loc><lastmod>2026-09-01</lastmod></url></urlset>",
            Sitemap);

        tools.Text("doc-resx", "RESX resource audit", "RESX 资源检查",
            "Check missing names, duplicate keys and empty text resources", "检测未命名、重名及空字符串资源",
            "<root><data name=\"Title\"><value>Test</value></data><data name=\"Hint\"><value/></data></root>",
            Resources);

        tools.Text("doc-xliff", "XLIFF progress report", "XLIFF 翻译进度",
            "Count translated segments and list untranslated source text for XLIFF 1.2/2.0", "统计已有目标文本的段落，列出未翻译原文，支持 XLIFF 1.2 和 2.0",
            "<xliff><file><unit><segment><source>Home</source></segment></unit></file></xliff>",
            Xliff);

        tools.Text("doc-feed", "RSS and Atom digest", "RSS 与 Atom 摘要",
            "Produce a title and link reading list from pasted feed XML", "将粘贴的订阅源 XML 整理为标题和链接列表",
            "<rss><channel><item><title>News</title><link>https://example.org/item</link></item></channel></rss>",
            Feed);

        tools.Text("doc-opml", "OPML subscription list", "OPML 订阅清单",
            "Extract feed addresses and their folder paths from OPML", "从 OPML 提取订阅地址和所属文件夹路径",
            "<opml><body><outline text=\"Tech\"><outline text=\"Blog\" xmlUrl=\"https://example.org/rss\"/></outline></body></opml>",
            Opml);

        tools.Pair("doc-resume-time", "Speaking cue sheet", "演讲分段提词计时",
            "Estimate paragraph start times using words and CJK characters per minute", "按每分钟词数及汉字数预估各段发言起点",
            "Good morning everyone\n今天我们从这里开始", "Words or characters per minute", "每分钟词或字数", "150",
            Speaking);
    }

    private static readonly Regex Marker = new(@"^ {0,3}(\x60{3,}|~{3,})(.*)$", RegexOptions.NonBacktracking);

    // Share the same fence state across heading, checklist and code operations.
    // 让标题、清单与代码提取使用相同的围栏状态，避免将示例代码当作正文。
    private static IEnumerable<(string line, bool code, bool boundary, string language)> Markdown(string s)
    {
        bool code = false;
        string delimiter = "", language = "";
        foreach (string line in s.ReplaceLineEndings("\n").Split('\n'))
        {
            var m = Marker.Match(line);
            string chars = m.Groups[1].Value;
            bool boundary = m.Success && (!code || (chars.StartsWith(delimiter, StringComparison.Ordinal)
                && string.IsNullOrWhiteSpace(m.Groups[2].Value)));
            if (boundary)
            {
                if (!code) { delimiter = chars; language = m.Groups[2].Value.Trim(); }
                code = !code;
            }
            yield return (line, code, boundary, language);
        }
        Require(!code, "Unclosed code fence / 代码围栏未闭合");
    }

    private static string Checklist(string s)
    {
        int count = 0;
        List<string> todo = [];
        foreach (var (line, code, boundary, _) in Markdown(s))
        {
            if (code || boundary) continue;
            var match = Regex.Match(line, @"^\s*(?:[-*+]|\d+\.)\s+\[([ xX])\]\s+(.+)$", RegexOptions.NonBacktracking);
            if (!match.Success) continue;
            count++;
            if (match.Groups[1].Value == " ") todo.Add(match.Groups[2].Value);
        }
        Require(count > 0, "No checklist found / 未发现任务清单");
        return $"Done / 完成: {count - todo.Count}/{count} ({N(100d * (count - todo.Count) / count)}%)\n" + Lines(todo);
    }

    private static string Headings(string s, string offset)
    {
        int delta = Int(offset, -5, 5);
        return Lines(Markdown(s).Select(item =>
        {
            var match = Regex.Match(item.line, @"^( {0,3})(#{1,6})(\s.*|$)");
            if (item.code || item.boundary || !match.Success) return item.line;
            int level = match.Groups[2].Length + delta;
            Require(level is >= 1 and <= 6, "Heading outside levels 1–6 / 标题超出 1–6 级");
            return match.Groups[1].Value + new string('#', level) + match.Groups[3].Value;
        }));
    }

    private static string References(string s)
    {
        HashSet<string> defined = new(StringComparer.OrdinalIgnoreCase), used = new(StringComparer.OrdinalIgnoreCase);
        List<string> errors = [];
        foreach (var (line, code, boundary, _) in Markdown(s))
        {
            if (code || boundary) continue;
            var definition = Regex.Match(line, @"^ {0,3}\[([^\]^]+)\]:\s*\S", RegexOptions.NonBacktracking);
            if (definition.Success && !defined.Add(definition.Groups[1].Value)) errors.Add("Duplicate / 重复: " + definition.Groups[1].Value);
            foreach (Match m in Regex.Matches(line, @"\[[^\]]*\]\[([^\]^]+)\]", RegexOptions.NonBacktracking))
                used.Add(m.Groups[1].Value);
        }
        errors.AddRange(used.Where(k => !defined.Contains(k)).Select(k => "Missing / 缺失: " + k));
        errors.AddRange(defined.Where(k => !used.Contains(k)).Select(k => "Unused / 未用: " + k));
        return errors.Count == 0 ? $"OK: {defined.Count}" : Lines(errors);
    }

    private static string Fences(string s)
    {
        List<string> lines = [];
        int i = 0;
        foreach (var (line, code, boundary, language) in Markdown(s))
        {
            if (boundary && code) lines.Add($"[{++i}] {language}");
            else if (code) lines.Add(line);
        }
        return i == 0 ? "No blocks found / 未找到代码块" : Lines(lines);
    }

    private static string Footnotes(string s)
    {
        var text = Markdown(s).ToArray();
        var note = new Regex(@"\[\^([^\]\s]+)\]", RegexOptions.NonBacktracking);
        Dictionary<string, int> ids = [];
        foreach (var row in text.Where(r => !r.code && !r.boundary))
            foreach (Match m in note.Matches(row.line))
                if (m.Index + m.Length == row.line.Length || row.line[m.Index + m.Length] != ':') ids.TryAdd(m.Value, ids.Count + 1);
        return Lines(text.Select(r => r.code || r.boundary ? r.line :
            note.Replace(r.line, m => ids.TryGetValue(m.Value, out int n) ? $"[^{n}]" : m.Value)));
    }

    private static string NumberOutline(string s)
    {
        List<int> parts = [];
        List<string> result = [];
        foreach (string line in s.ReplaceLineEndings("\n").Split('\n').Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            int indent = line.Length - line.TrimStart(' ').Length;
            int depth = indent / 2;
            Require(indent % 2 == 0 && depth <= parts.Count && depth < 32, "Use two spaces per level; no skipped levels / 每级两个空格，不能跳级");
            while (parts.Count > depth + 1) parts.RemoveAt(parts.Count - 1);
            if (parts.Count == depth) parts.Add(1); else parts[depth]++;
            result.Add(string.Join('.', parts) + " " + line.Trim());
        }
        return Lines(result);
    }

    private static string Stamp(long millis, char sep = ',') =>
        FormattableString.Invariant($"{millis / 3600000:00}:{millis / 60000 % 60:00}:{millis / 1000 % 60:00}{sep}{millis % 1000:000}");
    private static string Captions(string s, bool toWeb)
    {
        string[] blocks = Regex.Split(s.Trim().ReplaceLineEndings("\n"), @"\n[ \t]*\n+", RegexOptions.NonBacktracking);
        int first = 0;
        if (!toWeb)
        {
            Require(blocks[0].Trim() == "WEBVTT", "Expected WEBVTT header / 缺少 WEBVTT 文件头");
            first = 1;
        }
        List<string> cues = [];
        foreach (string block in blocks.Skip(first))
        {
            string[] lines = block.Split('\n');
            int i = lines[0].Contains("-->") ? 0 : 1;
            Require(lines.Length >= i + 2, "Need timestamp and caption / 需要时间戳和字幕文本");
            var pair = lines[i].Split(" --> ");
            Require(pair.Length == 2, "Expected start --> end / 需要 开始 --> 结束");
            long ParseTime(string text)
            {
                var m = Regex.Match(text, @"^(?:(\d{2,6}):)?([0-5]\d):([0-5]\d)([.,])(\d{3})$");
                Require(m.Success && m.Groups[4].Value == (toWeb ? "," : ".") && (!toWeb || m.Groups[1].Success),
                    "Bad timestamp / 时间戳格式错误: " + text);
                int h = m.Groups[1].Success ? Int(m.Groups[1].Value, 0, 999999) : 0;
                return (h * 3600L + Int(m.Groups[2].Value, 0, 59) * 60 + Int(m.Groups[3].Value, 0, 59)) * 1000 + Int(m.Groups[5].Value, 0, 999);
            }
            long start = ParseTime(pair[0]), end = ParseTime(pair[1]);
            Require(end > start, "End must follow start / 结束时间必须晚于开始");
            char sep = toWeb ? '.' : ',';
            cues.Add((toWeb ? "" : (cues.Count + 1) + "\n") + Stamp(start, sep) + " --> " + Stamp(end, sep) + "\n" + string.Join('\n', lines.Skip(i + 1)));
        }
        Require(cues.Count > 0, "No cues / 缺少字幕块");
        return (toWeb ? "WEBVTT\n\n" : "") + string.Join("\n\n", cues);
    }

    private static string Lyrics(string s, string duration)
    {
        long tail = (long)Round(1000 * Scalar(duration));
        Require(tail is >= 1 and <= 3600000, "Last duration must be 0.001–3600 s / 末句时长须为 0.001–3600 秒");
        var cues = Rows(s).Select(line =>
        {
            var m = Regex.Match(line, @"^\[(\d{1,5}):([0-5]\d)(?:\.(\d{1,3}))?\]([^\[].*)$");
            Require(m.Success, "Use one [mm:ss.xx] timestamp per line / 每行一个 [分:秒.小数] 时间戳");
            long time = Int(m.Groups[1].Value, 0, 99999) * 60000L + Int(m.Groups[2].Value, 0, 59) * 1000 + Int(m.Groups[3].Value.PadRight(3, '0'), 0, 999);
            return (time, text: m.Groups[4].Value);
        }).OrderBy(c => c.time).ToArray();
        Require(cues.DistinctBy(c => c.time).Count() == cues.Length, "Duplicate timestamp / 时间戳重复");
        return string.Join("\n\n", cues.Select((cue, i) =>
            $"{i + 1}\n{Stamp(cue.time)} --> {Stamp(i + 1 < cues.Length ? cues[i + 1].time : cue.time + tail)}\n{cue.text}"));
    }

    private static string Pages(string s, string total)
    {
        int last = Int(total, 1, 10000);
        SortedSet<int> included = [], excluded = [];
        int count = 0;
        foreach (string token in s.Split(',', StringSplitOptions.TrimEntries))
        {
            bool negate = token.StartsWith('!');
            string[] range = (negate ? token[1..] : token).Split('-');
            Require(range.Length <= 2 && range.Any(t => t.Length > 0), "Bad page range / 页码区间无效");
            int start = range[0].Length == 0 ? 1 : Int(range[0], 1, last);
            int end = range.Length == 1 ? start : range[1].Length == 0 ? last : Int(range[1], start, last);
            count += end - start + 1;
            Require(count <= 100000, "Too many repeated ranges / 重复区间太多");
            (negate ? excluded : included).UnionWith(Enumerable.Range(start, end - start + 1));
        }
        if (included.Count == 0) included.UnionWith(Enumerable.Range(1, last));
        included.ExceptWith(excluded);
        return $"Pages / 页数: {included.Count}\n" + string.Join(",", included);
    }

    private static string Chapters(string s, string total)
    {
        int last = Int(total, 1, 1000000);
        int[] starts = s.Split(',').Select(x => Int(x, 1, last)).Distinct().Order().ToArray();
        List<string> result = [];
        if (starts[0] > 1) result.Add("Front matter / 前言: 1–" + (starts[0] - 1));
        for (int i = 0; i < starts.Length; i++)
        {
            int end = i + 1 < starts.Length ? starts[i + 1] - 1 : last;
            result.Add($"{i + 1}: {starts[i]}–{end} ({end - starts[i] + 1})");
        }
        return Lines(result);
    }

    // RTF Unicode escapes use signed 16-bit code units, including each half of a surrogate pair.
    // RTF 的 Unicode 转义使用有符号 16 位编码单元，代理对的两部分分别输出。
    private static string Rtf(string s)
    {
        StringBuilder text = new(@"{\rtf1\ansi\uc1 ");
        foreach (char ch in s.ReplaceLineEndings("\n"))
            text.Append(ch switch
            {
                '\n' => @"\par ",
                '\t' => @"\tab ",
                '\\' or '{' or '}' => "\\" + ch,
                >= ' ' and <= '~' => ch.ToString(),
                _ => @"\u" + unchecked((short)ch).ToString(CultureInfo.InvariantCulture) + "?"
            });
        return text.Append('}').ToString();
    }

    private static string Contact(string s)
    {
        static string Escape(string v) => v.Replace("\\", "\\\\").Replace(",", "\\,").Replace(";", "\\;");
        var fields = Rows(s);
        Require(fields.Length == 3, "Use name, phone, email on three lines / 请分三行输入姓名、电话、邮箱");
        string name = Escape(fields[0]);
        return "BEGIN:VCARD\r\nVERSION:3.0\r\nFN:" + name + "\r\nN:" + name + ";;;;\r\nTEL:" + Escape(fields[1]) +
            "\r\nEMAIL:" + Escape(fields[2]) + "\r\nEND:VCARD\r\n";
    }

    // Forbid DTDs and resolvers even for local previews. Limit tree depth before walking paths.
    // 即使本地预览也禁止 DTD 和外部解析器；遍历路径前限制树深度。
    private static XElement Xml(string s)
    {
        using var reader = XmlReader.Create(new StringReader(s), new XmlReaderSettings
        { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 65536 });
        var root = XElement.Load(reader);
        var deep = root.Descendants().Any(x => x.Ancestors().Take(65).Count() > 64);
        Require(!deep, "XML depth exceeds 64 / XML 嵌套超过 64 层");
        return root;
    }

    private static string Field(XElement el, string key) => el.Elements().FirstOrDefault(x => x.Name.LocalName == key)?.Value.Trim() ?? "";
    private static string XmlOutline(string s)
    {
        int length = 0;
        var paths = Xml(s).DescendantsAndSelf().Select(n =>
        {
            string path = "/" + string.Join('/', n.AncestorsAndSelf().Reverse().Select(p => p.Name.LocalName));
            length += path.Length;
            Require(length <= 500000, "Paths too large / 路径总长度超限");
            return path;
        });
        return Lines(paths.CountBy(p => p).Select(p => $"{p.Value}\t{p.Key}"));
    }

    private static string Namespaces(string s)
    {
        var ns = Xml(s).DescendantsAndSelf().SelectMany(e => e.Attributes().Where(a => a.IsNamespaceDeclaration)
            .Select(a => $"{e.Name.LocalName} | {a.Name.LocalName} = {a.Value}")).ToArray();
        return ns.Length == 0 ? "No namespace declarations / 无命名空间声明" : Lines(ns);
    }

    private static string Sitemap(string s)
    {
        var root = Xml(s);
        Require(root.Name.LocalName is "urlset" or "sitemapindex", "Expected a sitemap or index / 需要站点地图或索引");
        return Lines(root.Elements().Where(x => x.Name.LocalName is "url" or "sitemap").Select(x => Field(x, "loc") + "\t" + Field(x, "lastmod")));
    }

    private static string Resources(string s)
    {
        HashSet<string> seen = [];
        List<string> errors = [];
        foreach (var data in Xml(s).Elements().Where(n => n.Name.LocalName == "data"))
        {
            string key = (string?)data.Attribute("name") ?? "";
            if (string.IsNullOrWhiteSpace(key)) errors.Add("Unnamed / 无名称");
            else if (!seen.Add(key)) errors.Add("Duplicate / 重名: " + key);
            if (Field(data, "value") == "") errors.Add("Empty / 空值: " + key);
        }
        return $"Keys / 键数: {seen.Count}\n" + Lines(errors);
    }

    private static string Xliff(string s)
    {
        var segments = Xml(s).Descendants().Where(x => x.Name.LocalName is "trans-unit" or "segment").ToArray();
        Require(segments.Length > 0, "No segments / 无翻译段落");
        var todo = segments.Where(x => Field(x, "target") == "").ToArray();
        return $"Translated / 已翻译: {segments.Length - todo.Length}/{segments.Length}\n" + Lines(todo.Select(x => Field(x, "source")));
    }

    private static string Feed(string s)
    {
        var items = Xml(s).Descendants().Where(x => x.Name.LocalName is "entry" or "item");
        return Lines(items.Select(x => Field(x, "title") + "\t" + ((string?)x.Elements().FirstOrDefault(l => l.Name.LocalName == "link" &&
            (l.Attribute("rel") == null || l.Attribute("rel")?.Value == "alternate"))?.Attribute("href") ?? Field(x, "link"))));
    }

    private static string Opml(string s)
    {
        int length = 0;
        return Lines(Xml(s).Descendants().Where(x => x.Name.LocalName == "outline" && x.Attribute("xmlUrl") != null).Select(x =>
        {
            var path = string.Join(" / ", x.AncestorsAndSelf().Reverse().Where(y => y.Name.LocalName == "outline")
                .Select(y => y.Attribute("text")?.Value ?? y.Attribute("title")?.Value ?? ""));
            length += path.Length;
            Require(length <= 500000, "Paths too long / 路径总长度超限");
            return path + "\t" + x.Attribute("xmlUrl")!.Value;
        }));
    }

    private static string Speaking(string s, string rate)
    {
        int speed = Int(rate, 1, 3000), total = 0;
        var result = new List<string>();
        foreach (string line in Rows(s))
        {
            result.Add(Stamp((long)Round(total * 60000d / speed), '.') + "  " + line);
            total += Regex.Matches(line, @"[\u3400-\u9fff\u3040-\u30ff\uac00-\ud7af]|[a-zA-Z0-9À-ž]+", RegexOptions.NonBacktracking).Count;
        }
        return Lines(result.Append("End / 结束: " + Stamp((long)Round(total * 60000d / speed), '.')));
    }
}
