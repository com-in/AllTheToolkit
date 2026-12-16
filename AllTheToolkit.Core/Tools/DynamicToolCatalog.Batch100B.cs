using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AllTheToolkit.Core.Tools;

/// <summary>
/// Batch B of 100: 25 distinct text, encoding, cipher and document processing tools.
/// 100 工具批次 B：25 个独立的文本、编码、古典密码与文档处理工具。
/// </summary>
public static partial class DynamicToolCatalog
{
    private static void AddBatch100B(List<DynamicToolSpec> list)
    {
        // 26. Punycode (IDN) Codec / 国际化域名 Punycode 编解码
        list.Add(new DynamicToolSpec
        {
            Id = "text-punycode",
            Category = "Network",
            Glyph = "\uE774",
            NameEn = "Punycode (IDN) Codec",
            NameZh = "Punycode 域名编解码",
            DescEn = "Convert internationalized domain names (e.g. 中文.com ⇄ xn--...)",
            DescZh = "在国际化中文域名与 Punycode (xn--) 之间双向转换",
            Kind = DynamicToolKind.BidirectionalText,
            DefaultInput = "中文测试.com",
            TextFunc = s => new IdnMapping().GetAscii((s ?? "").Trim()),
            ReverseTextFunc = s => new IdnMapping().GetUnicode((s ?? "").Trim())
        });

        // 27. Polybius Tap Code / 波利比奥斯敲击密码
        list.Add(new DynamicToolSpec
        {
            Id = "text-tap-code",
            Category = "Text",
            Glyph = "\uE8BD",
            NameEn = "Tap Code (Polybius)",
            NameZh = "波利比奥斯敲击密码",
            DescEn = "Classic 5×5 Polybius grid tap code encoder and decoder",
            DescZh = "经典 5×5 波利比奥斯方阵敲击密码编解码",
            Kind = DynamicToolKind.BidirectionalText,
            DefaultInput = "WATER",
            TextFunc = TapCodeEncode,
            ReverseTextFunc = TapCodeDecode
        });

        // 28. Bacon's Cipher / 培根密码
        list.Add(new DynamicToolSpec
        {
            Id = "text-bacon",
            Category = "Text",
            Glyph = "\uE72E",
            NameEn = "Bacon's Cipher",
            NameZh = "培根密码 (A/B)",
            DescEn = "5-bit A/B steganographic Baconian cipher encoder & decoder",
            DescZh = "5 位 A/B 字符隐写培根密码编解码",
            Kind = DynamicToolKind.BidirectionalText,
            DefaultInput = "HELLO",
            TextFunc = BaconEncode,
            ReverseTextFunc = BaconDecode
        });

        // 29. Unicode Braille Converter / Unicode 盲文转换
        list.Add(new DynamicToolSpec
        {
            Id = "text-braille",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "Unicode Braille",
            NameZh = "Unicode 盲文转换",
            DescEn = "Convert ASCII letters and digits into Unicode Braille patterns",
            DescZh = "将英文字母和数字转换为 Unicode 盲文点阵字符",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Hello 2026",
            TextFunc = ToBraille
        });

        // 30. Zalgo / Glitch Text Generator / Zalgo 故障艺术文字
        list.Add(new DynamicToolSpec
        {
            Id = "text-zalgo",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "Zalgo Glitch Text",
            NameZh = "Zalgo 故障艺术文字",
            DescEn = "Add combining diacritical marks to create glitchy Zalgo text",
            DescZh = "为文本添加 Unicode 组合变音符号生成故障艺术文字",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit",
            TextFunc = ToZalgo
        });

        // 31. Fancy Unicode Styles / 花体与小型大写 Unicode 转换
        list.Add(new DynamicToolSpec
        {
            Id = "text-fancy-unicode",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "Fancy Unicode Fonts",
            NameZh = "花体 / 小型大写字体转换",
            DescEn = "Convert text to Bold, Italic, Monospace, Circled and Small Caps Unicode",
            DescZh = "将英文转换为粗体、斜体、等宽、圆圈与小型大写 Unicode 样式",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit 2026",
            TextFunc = ToFancyUnicode
        });

        // 32. Strip Accents / Diacritics / 去除拉丁重音与变音符
        list.Add(new DynamicToolSpec
        {
            Id = "text-strip-diacritics",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "Remove Accents / Diacritics",
            NameZh = "去除重音与变音符号",
            DescEn = "Normalize accented letters (café, naïve, résumé → cafe, naive, resume)",
            DescZh = "移除拉丁字符上的重音与变音符号（如 café → cafe）",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Café naïve résumé über Crème brûlée",
            TextFunc = StripDiacritics
        });

        // 33. Whitespace & Invisible Char Visualizer / 空白符与不可见字符可视化
        list.Add(new DynamicToolSpec
        {
            Id = "text-whitespace-viz",
            Category = "Developer",
            Glyph = "\uE8D2",
            NameEn = "Whitespace Visualizer",
            NameZh = "空白与不可见字符可视化",
            DescEn = "Reveal spaces (·), tabs (→), CRLF, NBSP and zero-width characters",
            DescZh = "高亮揭示空格、制表符、换行符、不间断空格与零宽字符",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Hello\tWorld  \r\nLine\u00A0Two\u200B!",
            TextFunc = VisualizeWhitespace
        });

        // 34. Whitespace & Blank Line Normalizer / 空白与多余空行规范化
        list.Add(new DynamicToolSpec
        {
            Id = "text-normalize-space",
            Category = "Text",
            Glyph = "\uE8FD",
            NameEn = "Normalize Whitespace",
            NameZh = "规范化空白与空行",
            DescEn = "Collapse repeated spaces/tabs and trim excessive blank lines",
            DescZh = "合并连续空格/制表符并压缩多余空行",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Hello    world\t\t!\n\n\n\nSecond   paragraph   here.",
            TextFunc = s => Regex.Replace(Regex.Replace((s ?? "").Replace("\r\n", "\n"), @"[ \t]+", " "), @"\n{3,}", "\n\n").Trim()
        });

        // 35. Extract Hashtags & @Mentions / 提取标签 (#) 与提及 (@)
        list.Add(new DynamicToolSpec
        {
            Id = "text-extract-tags",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "Extract #Tags & @Mentions",
            NameZh = "提取 #标签 与 @提及",
            DescEn = "Extract all unique #hashtags and @mentions from text",
            DescZh = "从文本中批量提取去重后的 #话题标签 与 @用户提及",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Launching #AllTheToolkit v2 with @alice and @bob! #WinUI #Offline",
            TextFunc = t =>
            {
                var tags = Regex.Matches(t ?? "", @"#[\p{L}\p{N}_]+").Select(m => m.Value).Distinct();
                var mentions = Regex.Matches(t ?? "", @"@[\p{L}\p{N}_]+").Select(m => m.Value).Distinct();
                return $"Hashtags:\n{string.Join(", ", tags)}\n\nMentions:\n{string.Join(", ", mentions)}";
            }
        });

        // 36. Log Line Embedded JSON Extractor / 日志行内嵌 JSON 提取器
        list.Add(new DynamicToolSpec
        {
            Id = "text-extract-json",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "Log JSON Extractor",
            NameZh = "日志内嵌 JSON 提取",
            DescEn = "Find and pretty-print JSON objects embedded inside log lines",
            DescZh = "从杂乱的日志文本中自动定位并格式化内嵌 JSON 对象",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "2026-12-16 INFO Request payload={\"user\":\"alice\",\"status\":200,\"ms\":14} done",
            TextFunc = ExtractEmbeddedJson
        });

        // 37. CSV Column Extractor / CSV 指定列提取器
        list.Add(new DynamicToolSpec
        {
            Id = "doc-csv-column",
            Category = "Documents",
            Glyph = "\uE8A5",
            NameEn = "CSV Column Extractor",
            NameZh = "CSV 指定列提取",
            DescEn = "Extract column N (1-based) from CSV or TSV rows",
            DescZh = "从 CSV 或制表符表格中提取第 N 列（从 1 开始计数）",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "CSV / TSV Text",
            InputLabelZh = "CSV / TSV 表格内容",
            Input2LabelEn = "Column Index (1-based)",
            Input2LabelZh = "列号（从 1 开始）",
            DefaultInput = "id,name,city\n1,Alice,Beijing\n2,Bob,Tokyo\n3,Carol,London",
            DefaultInput2 = "2",
            TwoTextFunc = ExtractCsvColumn
        });

        // 38. CSV / Table Quick Inspector / CSV 表格快速统计
        list.Add(new DynamicToolSpec
        {
            Id = "doc-csv-stats",
            Category = "Documents",
            Glyph = "\uE8A5",
            NameEn = "CSV Table Inspector",
            NameZh = "CSV 表格结构统计",
            DescEn = "Inspect row count, column count, header names and empty cells",
            DescZh = "快速统计 CSV 数据的行数、列数、表头字段与空单元格数量",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "id,name,email\n1,Alice,a@example.com\n2,Bob,\n3,Carol,c@example.com",
            TextFunc = InspectCsvTable
        });

        // 39. Markdown TOC Generator / Markdown 目录生成器
        list.Add(new DynamicToolSpec
        {
            Id = "doc-md-toc",
            Category = "Documents",
            Glyph = "\uE8A5",
            NameEn = "Markdown TOC Generator",
            NameZh = "Markdown 目录生成",
            DescEn = "Extract Markdown headings into a nested Table of Contents with anchor links",
            DescZh = "扫描 Markdown 标题并生成带锚点链接的嵌套目录树",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "# AllTheToolkit\n## Features\n### Offline Mode\n### Bilingual UI\n## Installation",
            TextFunc = GenerateMarkdownToc
        });

        // 40. Markdown to Plain Text / Markdown 去格式转纯文本
        list.Add(new DynamicToolSpec
        {
            Id = "doc-md-strip",
            Category = "Documents",
            Glyph = "\uE8A5",
            NameEn = "Markdown → Plain Text",
            NameZh = "Markdown 转纯文本",
            DescEn = "Strip Markdown formatting syntax into clean readable prose",
            DescZh = "移除 Markdown 标题、加粗、链接与代码标记，保留纯净文本",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "# Title\nThis is **bold**, *italic*, `code`, and a [link](https://example.com).",
            TextFunc = StripMarkdown
        });

        // 41. ASCII Box & Code Banner / ASCII 边框与代码注释横幅
        list.Add(new DynamicToolSpec
        {
            Id = "text-ascii-box",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "ASCII Box & Code Banner",
            NameZh = "ASCII 边框与注释横幅",
            DescEn = "Wrap text in Unicode box borders and C-style section comment headers",
            DescZh = "为文本生成整齐的 Unicode 方框边框与代码注释横幅",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit\nLocal Desktop Utilities",
            TextFunc = BuildAsciiBox
        });

        // 42. Paragraph Indenter / 多行文本缩进调整
        list.Add(new DynamicToolSpec
        {
            Id = "text-indent",
            Category = "Text",
            Glyph = "\uE8FD",
            NameEn = "Block Indenter / Dedenter",
            NameZh = "代码块缩进 / 反缩进",
            DescEn = "Indent or dedent every line by N spaces",
            DescZh = "对多行代码或文本统一增加或减少指定空格缩进",
            Kind = DynamicToolKind.TwoTextInput,
            ForwardModeEn = "Indent",
            ForwardModeZh = "增加缩进",
            ReverseModeEn = "Dedent",
            ReverseModeZh = "减少缩进",
            InputLabelEn = "Text",
            InputLabelZh = "多行文本",
            Input2LabelEn = "Spaces",
            Input2LabelZh = "空格数",
            DefaultInput = "public void Hello()\n{\n    Console.WriteLine(\"Hi\");\n}",
            DefaultInput2 = "4",
            TwoTextFunc = (t, n) => IndentLines(t, Math.Clamp(int.TryParse(n.Trim(), out int s) ? s : 4, 1, 16)),
            TwoTextReverseFunc = (t, n) => DedentLines(t, Math.Clamp(int.TryParse(n.Trim(), out int s) ? s : 4, 1, 16))
        });

        // 43. List Set Operations / 双列表集合运算（交集/并集/差集）
        list.Add(new DynamicToolSpec
        {
            Id = "text-list-sets",
            Category = "Text",
            Glyph = "\uE8FD",
            NameEn = "List Set Operations",
            NameZh = "列表交集 / 并集 / 差集",
            DescEn = "Compute Intersection (A∩B), Union (A∪B), A−B and B−A on two lists",
            DescZh = "对两份多行列表计算交集（A∩B）、并集（A∪B）与差集（A−B / B−A）",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "List A (one item per line)",
            InputLabelZh = "列表 A（每行一项）",
            Input2LabelEn = "List B (one item per line)",
            Input2LabelZh = "列表 B（每行一项）",
            DefaultInput = "apple\nbanana\ncherry\ndate",
            DefaultInput2 = "banana\ndate\nelderberry",
            TwoTextFunc = ComputeListSets
        });

        // 44. Bulk Find & Replace / 批量查找与替换
        list.Add(new DynamicToolSpec
        {
            Id = "text-find-replace",
            Category = "Text",
            Glyph = "\uE721",
            NameEn = "Find & Replace",
            NameZh = "批量查找替换",
            DescEn = "Replace all occurrences using 'find=>replace' syntax",
            DescZh = "使用「查找=>替换」规则一键批量替换文本中的所有匹配项",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Source Text",
            InputLabelZh = "原始文本",
            Input2LabelEn = "Rule (find=>replace)",
            Input2LabelZh = "替换规则（查找=>替换）",
            DefaultInput = "foo bar foo baz foo",
            DefaultInput2 = "foo=>qux",
            TwoTextFunc = (text, rule) =>
            {
                string[] parts = (rule ?? "").Split("=>", 2, StringSplitOptions.None);
                if (parts[0].Length == 0) return text;
                return (text ?? "").Replace(parts[0], parts.Length > 1 ? parts[1] : "");
            }
        });

        // 45. Number to English Words / 数字转英文拼写
        list.Add(new DynamicToolSpec
        {
            Id = "conv-number-words",
            Category = "Converters",
            Glyph = "\uE8D2",
            NameEn = "Number → English Words",
            NameZh = "数字转英文单词",
            DescEn = "Spell integers out in English words (e.g. 2026 → two thousand twenty-six)",
            DescZh = "将整数转换为标准英文数字拼写",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "123456",
            TextFunc = NumberToEnglishWords
        });

        // 46. Amount to Chinese Capital RMB / 金额转人民币大写
        list.Add(new DynamicToolSpec
        {
            Id = "conv-rmb-upper",
            Category = "Converters",
            Glyph = "\uE8D2",
            NameEn = "Chinese RMB Uppercase",
            NameZh = "人民币金额大写转换",
            DescEn = "Convert numeric amount into formal Chinese financial RMB words",
            DescZh = "将阿拉伯数字金额转换为财务规范的中文大写人民币（元角分整）",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "12345.67",
            TextFunc = ToChineseRmb
        });

        // 47. Arabic to Chinese Numerals / 数字转中文数字
        list.Add(new DynamicToolSpec
        {
            Id = "conv-zh-numerals",
            Category = "Converters",
            Glyph = "\uE8D2",
            NameEn = "Arabic → Chinese Numerals",
            NameZh = "数字转中文大小写数字",
            DescEn = "Convert integers to standard (一二三) and financial (壹贰叁) Chinese numerals",
            DescZh = "将整数转换为常用中文数字与财务大写数字",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "202608",
            TextFunc = ToChineseNumerals
        });

        // 48. CJK Character Block & Encoding Inspector / 汉字编码与区段解析
        list.Add(new DynamicToolSpec
        {
            Id = "text-cjk-info",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "CJK & Script Classifier",
            NameZh = "中英日韩字符分类统计",
            DescEn = "Count CJK ideographs, Hiragana/Katakana, Hangul, Latin, digits and punctuation",
            DescZh = "统计文本中的汉字、拉丁字母、日文假名、韩文、数字与标点分布",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit 本地工具箱 2026 テスト 한글!",
            TextFunc = ClassifyScripts
        });

        // 49. String Encoding Byte Counter / 多编码字节长度对比
        list.Add(new DynamicToolSpec
        {
            Id = "dev-byte-counter",
            Category = "Developer",
            Glyph = "\uE8EF",
            NameEn = "String Byte Length Counter",
            NameZh = "多编码字节长度对比",
            DescEn = "Compare exact byte lengths in UTF-8, UTF-16, UTF-32 and Base64",
            DescZh = "对比同一段文本在 UTF-8、UTF-16、UTF-32 与 Base64 下的精确字节数",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Hello 你好 🚀",
            TextFunc = s =>
            {
                s ??= "";
                int utf8 = Encoding.UTF8.GetByteCount(s);
                int utf16 = Encoding.Unicode.GetByteCount(s);
                int utf32 = Encoding.UTF32.GetByteCount(s);
                int b64 = ((utf8 + 2) / 3) * 4;
                return $"C# String.Length (UTF-16 units): {s.Length}\nUnicode Scalar Runes:            {s.EnumerateRunes().Count()}\nUTF-8 bytes:                     {utf8}\nUTF-16 LE bytes:                 {utf16}\nUTF-32 bytes:                    {utf32}\nBase64 length:                   {b64} chars";
            }
        });

        // 50. Regex Syntax Cheat Sheet / 正则表达式速查表
        list.Add(new DynamicToolSpec
        {
            Id = "text-regex-ref",
            Category = "Text",
            Glyph = "\uE946",
            NameEn = "Regex Cheat Sheet",
            NameZh = "正则表达式速查表",
            DescEn = "Searchable offline reference for regex tokens, quantifiers and lookarounds",
            DescZh = "离线搜索常用正则表达式语法、量词、字符类与前后瞻断言",
            Kind = DynamicToolKind.TextTransform,
            InputLabelEn = "Filter keyword (leave empty for all)",
            InputLabelZh = "筛选关键词（留空显示全部）",
            DefaultInput = "",
            TextFunc = FilterRegexCheatSheet
        });
    }

    // ── Batch B algorithm helpers / 批次 B 算法辅助实现 ──

    private static string TapCodeEncode(string text)
    {
        const string grid = "ABCDEFGHIJLMNOPQRSTUVWXYZ"; // K maps to C
        var tokens = new List<string>();
        foreach (char raw in (text ?? "").ToUpperInvariant())
        {
            char c = raw == 'K' ? 'C' : raw;
            int idx = grid.IndexOf(c);
            if (idx >= 0) tokens.Add($"{idx / 5 + 1}{idx % 5 + 1}");
        }
        return string.Join(' ', tokens);
    }

    private static string TapCodeDecode(string input)
    {
        const string grid = "ABCDEFGHIJLMNOPQRSTUVWXYZ";
        var sb = new StringBuilder();
        foreach (Match m in Regex.Matches(input ?? "", @"[1-5]{2}"))
        {
            int r = m.Value[0] - '1', c = m.Value[1] - '1';
            sb.Append(grid[r * 5 + c]);
        }
        return sb.ToString();
    }

    private static string BaconEncode(string text)
    {
        var tokens = new List<string>();
        foreach (char c in (text ?? "").ToUpperInvariant())
        {
            if (c is < 'A' or > 'Z') continue;
            int n = c - 'A';
            char[] bits = new char[5];
            for (int i = 4; i >= 0; i--) { bits[i] = (n & 1) == 1 ? 'B' : 'A'; n >>= 1; }
            tokens.Add(new string(bits));
        }
        return string.Join(' ', tokens);
    }

    private static string BaconDecode(string input)
    {
        string clean = Regex.Replace((input ?? "").ToUpperInvariant(), @"[^AB]", "");
        var sb = new StringBuilder();
        for (int i = 0; i + 5 <= clean.Length; i += 5)
        {
            int val = 0;
            for (int j = 0; j < 5; j++) val = (val << 1) | (clean[i + j] == 'B' ? 1 : 0);
            if (val < 26) sb.Append((char)('A' + val));
        }
        return sb.ToString();
    }

    private static string ToBraille(string text)
    {
        const string letters = "⠁⠃⠉⠙⠑⠋⠛⠓⠊⠚⠅⠇⠍⠝⠕⠏⠟⠗⠎⠞⠥⠧⠺⠭⠽⠵";
        const string digits = "⠚⠁⠃⠉⠙⠑⠋⠛⠓⠊";
        var sb = new StringBuilder();
        foreach (char c in (text ?? "").ToLowerInvariant())
        {
            if (c is >= 'a' and <= 'z') sb.Append(letters[c - 'a']);
            else if (c is >= '0' and <= '9') sb.Append('⠼').Append(digits[c - '0']);
            else if (c == ' ') sb.Append('⠀');
            else sb.Append(c);
        }
        return sb.ToString();
    }

    private static string ToZalgo(string text)
    {
        char[] marks = { '\u0300', '\u0301', '\u0302', '\u0303', '\u0308', '\u030A', '\u0311', '\u0323', '\u0327', '\u0336' };
        var sb = new StringBuilder();
        int seed = 17;
        foreach (char c in text ?? "")
        {
            sb.Append(c);
            if (!char.IsWhiteSpace(c))
            {
                for (int i = 0; i < 3; i++)
                {
                    seed = (seed * 31 + c + i) & 0x7FFFFFFF;
                    sb.Append(marks[seed % marks.Length]);
                }
            }
        }
        return sb.ToString();
    }

    private static string ToFancyUnicode(string text)
    {
        static string MapMath(string s, int upperStart, int lowerStart)
        {
            var sb = new StringBuilder();
            foreach (char c in s)
            {
                if (c is >= 'A' and <= 'Z') sb.Append(char.ConvertFromUtf32(upperStart + (c - 'A')));
                else if (c is >= 'a' and <= 'z') sb.Append(char.ConvertFromUtf32(lowerStart + (c - 'a')));
                else sb.Append(c);
            }
            return sb.ToString();
        }
        const string smallCaps = "ᴀʙᴄᴅᴇꜰɢʜɪᴊᴋʟᴍɴᴏᴘǫʀꜱᴛᴜᴠᴡxʏᴢ";
        string sc = new((text ?? "").Select(c => c is >= 'a' and <= 'z' ? smallCaps[c - 'a'] : c).ToArray());
        string circled = new((text ?? "").Select(c => c is >= 'A' and <= 'Z' ? (char)(0x24B6 + c - 'A') : c is >= 'a' and <= 'z' ? (char)(0x24D0 + c - 'a') : c).ToArray());

        return $"Bold:       {MapMath(text ?? "", 0x1D400, 0x1D41A)}\nItalic:     {MapMath(text ?? "", 0x1D434, 0x1D44E)}\nMonospace:  {MapMath(text ?? "", 0x1D670, 0x1D68A)}\nSmall Caps: {sc}\nCircled:    {circled}";
    }

    private static string StripDiacritics(string text)
    {
        string norm = (text ?? "").Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();
        foreach (char c in norm)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        return sb.ToString().Normalize(NormalizationForm.FormC);
    }

    private static string VisualizeWhitespace(string text)
    {
        var sb = new StringBuilder();
        foreach (char c in text ?? "")
        {
            sb.Append(c switch
            {
                ' ' => "·",
                '\t' => "→\t",
                '\r' => "␍",
                '\n' => "↵\n",
                '\u00A0' => "[NBSP]",
                '\u200B' => "[ZWSP]",
                '\uFEFF' => "[BOM]",
                _ => c.ToString()
            });
        }
        return sb.ToString();
    }

    private static string ExtractEmbeddedJson(string input)
    {
        var results = new List<string>();
        string s = input ?? "";
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] != '{') continue;
            int depth = 0;
            for (int j = i; j < s.Length; j++)
            {
                if (s[j] == '{') depth++;
                else if (s[j] == '}') depth--;
                if (depth == 0)
                {
                    string candidate = s[i..(j + 1)];
                    try
                    {
                        using var doc = JsonDocument.Parse(candidate);
                        results.Add(JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions { WriteIndented = true }));
                        i = j;
                    }
                    catch { /* Not valid JSON; keep scanning */ }
                    break;
                }
            }
        }
        return results.Count > 0 ? string.Join("\n\n", results) : "No valid JSON object found.";
    }

    private static string ExtractCsvColumn(string text, string colSpec)
    {
        int col = Math.Max(1, int.TryParse(colSpec.Trim(), out int n) ? n : 1) - 1;
        var lines = (text ?? "").Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length == 0) return "";
        char sep = lines[0].Contains('\t') ? '\t' : ',';
        return string.Join(Environment.NewLine, lines.Select(l => { var p = l.Split(sep); return col < p.Length ? p[col].Trim() : ""; }));
    }

    private static string InspectCsvTable(string text)
    {
        var lines = (text ?? "").Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length == 0) return "Empty table.";
        char sep = lines[0].Contains('\t') ? '\t' : ',';
        var headers = lines[0].Split(sep).Select(s => s.Trim()).ToArray();
        int emptyCells = 0;
        for (int r = 1; r < lines.Length; r++)
        {
            var cells = lines[r].Split(sep);
            for (int c = 0; c < headers.Length; c++)
                if (c >= cells.Length || string.IsNullOrWhiteSpace(cells[c])) emptyCells++;
        }
        return $"Delimiter:    {(sep == '\t' ? "Tab" : "Comma")}\nColumns:      {headers.Length}\nData Rows:    {lines.Length - 1}\nEmpty Cells:  {emptyCells}\nHeaders:      {string.Join(", ", headers)}";
    }

    private static string GenerateMarkdownToc(string md)
    {
        var sb = new StringBuilder();
        foreach (string line in (md ?? "").Replace("\r\n", "\n").Split('\n'))
        {
            var m = Regex.Match(line, @"^(#{1,6})\s+(.+)$");
            if (!m.Success) continue;
            int level = m.Groups[1].Value.Length;
            string title = m.Groups[2].Value.Trim();
            string anchor = Regex.Replace(title.ToLowerInvariant(), @"[^\p{L}\p{N}\s-]", "").Replace(' ', '-');
            sb.AppendLine($"{new string(' ', (level - 1) * 2)}- [{title}](#{anchor})");
        }
        return sb.ToString().TrimEnd();
    }

    private static string StripMarkdown(string md)
    {
        string s = Regex.Replace(md ?? "", @"!\[([^\]]*)\]\([^)]+\)", "$1");
        s = Regex.Replace(s, @"\[([^\]]+)\]\([^)]+\)", "$1");
        s = Regex.Replace(s, @"(?m)^#{1,6}\s+", "");
        s = Regex.Replace(s, @"[*_~`>]", "");
        return s.Trim();
    }

    private static string BuildAsciiBox(string text)
    {
        var lines = (text ?? "").Replace("\r\n", "\n").Split('\n');
        int max = Math.Max(1, lines.Max(l => l.Length));
        string top = "┌" + new string('─', max + 2) + "┐";
        string bot = "└" + new string('─', max + 2) + "┘";
        var box = new StringBuilder();
        box.AppendLine(top);
        foreach (string l in lines) box.AppendLine($"│ {l.PadRight(max)} │");
        box.AppendLine(bot);
        box.AppendLine();
        box.AppendLine("/* " + new string('=', max + 2) + " */");
        foreach (string l in lines) box.AppendLine($"/*  {l.PadRight(max)}  */");
        box.Append("/* " + new string('=', max + 2) + " */");
        return box.ToString();
    }

    private static string IndentLines(string text, int spaces)
    {
        string pad = new(' ', spaces);
        return string.Join(Environment.NewLine, (text ?? "").Replace("\r\n", "\n").Split('\n').Select(l => pad + l));
    }

    private static string DedentLines(string text, int spaces)
    {
        return string.Join(Environment.NewLine, (text ?? "").Replace("\r\n", "\n").Split('\n').Select(l =>
        {
            int remove = 0;
            while (remove < spaces && remove < l.Length && l[remove] == ' ') remove++;
            return l[remove..];
        }));
    }

    private static string ComputeListSets(string aText, string bText)
    {
        var a = new HashSet<string>((aText ?? "").Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()));
        var b = new HashSet<string>((bText ?? "").Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()));
        return $"Intersection (A ∩ B) [{a.Intersect(b).Count()}]:\n{string.Join(", ", a.Intersect(b))}\n\n" +
               $"Only in A (A − B) [{a.Except(b).Count()}]:\n{string.Join(", ", a.Except(b))}\n\n" +
               $"Only in B (B − A) [{b.Except(a).Count()}]:\n{string.Join(", ", b.Except(a))}\n\n" +
               $"Union (A ∪ B) [{a.Union(b).Count()}]:\n{string.Join(", ", a.Union(b))}";
    }

    private static string NumberToEnglishWords(string input)
    {
        if (!long.TryParse((input ?? "").Trim(), out long n))
            throw new FormatException("Enter a valid integer.");
        if (n == 0) return "zero";
        if (n < 0) return "minus " + NumberToEnglishWords((-n).ToString());

        string[] ones = { "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
        string[] tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
        string[] scales = { "", "thousand", "million", "billion", "trillion" };

        string Chunk(long num)
        {
            var p = new List<string>();
            if (num >= 100) { p.Add(ones[num / 100] + " hundred"); num %= 100; }
            if (num >= 20) { p.Add(tens[num / 10] + (num % 10 > 0 ? "-" + ones[num % 10] : "")); }
            else if (num > 0) p.Add(ones[num]);
            return string.Join(' ', p);
        }

        var parts = new List<string>();
        int idx = 0;
        while (n > 0)
        {
            long rem = n % 1000;
            if (rem > 0) parts.Insert(0, (Chunk(rem) + " " + scales[idx]).Trim());
            n /= 1000;
            idx++;
        }
        return string.Join(' ', parts);
    }

    private static string ToChineseRmb(string input)
    {
        if (!decimal.TryParse((input ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount < 0 || amount >= 1_000_000_000_000m)
            throw new FormatException("Enter a non-negative amount under 1 trillion.");

        const string digits = "零壹贰叁肆伍陆柒捌玖";
        string[] units = { "", "拾", "佰", "仟" };
        string[] bigUnits = { "", "万", "亿" };

        long totalCents = (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);
        long yuan = totalCents / 100;
        int jiao = (int)((totalCents / 10) % 10);
        int fen = (int)(totalCents % 10);

        string intPart = yuan == 0 ? "零" : ConvertChineseInt(yuan, digits, units, bigUnits);
        string decPart = (jiao, fen) switch
        {
            (0, 0) => "整",
            (_, 0) => $"{digits[jiao]}角整",
            (0, _) => $"零{digits[fen]}分",
            _ => $"{digits[jiao]}角{digits[fen]}分"
        };
        return $"{intPart}元{decPart}";
    }

    private static string ToChineseNumerals(string input)
    {
        if (!long.TryParse((input ?? "").Trim(), out long n) || n < 0 || n >= 1_000_000_000_000L)
            throw new FormatException("Enter a non-negative integer under 1 trillion.");
        string lower = n == 0 ? "零" : ConvertChineseInt(n, "零一二三四五六七八九", new[] { "", "十", "百", "千" }, new[] { "", "万", "亿" });
        string upper = n == 0 ? "零" : ConvertChineseInt(n, "零壹贰叁肆伍陆柒捌玖", new[] { "", "拾", "佰", "仟" }, new[] { "", "万", "亿" });
        return $"小写: {lower}\n大写: {upper}";
    }

    private static string ConvertChineseInt(long n, string digits, string[] units, string[] bigUnits)
    {
        var sb = new StringBuilder();
        int groupIdx = 0;
        bool needZero = false;
        while (n > 0)
        {
            int grp = (int)(n % 10000);
            if (grp > 0)
            {
                var gsb = new StringBuilder();
                bool innerZero = false;
                for (int i = 0; i < 4 && grp > 0; i++)
                {
                    int d = grp % 10;
                    if (d == 0) { if (gsb.Length > 0) innerZero = true; }
                    else
                    {
                        if (innerZero) { gsb.Insert(0, digits[0]); innerZero = false; }
                        gsb.Insert(0, digits[d] + units[i]);
                    }
                    grp /= 10;
                }
                if (needZero) { sb.Insert(0, digits[0]); needZero = false; }
                sb.Insert(0, gsb.ToString() + bigUnits[groupIdx]);
                if ((n % 10000) < 1000 && n >= 10000) needZero = true;
            }
            else if (sb.Length > 0) needZero = true;

            n /= 10000;
            groupIdx++;
        }
        return sb.ToString();
    }

    private static string ClassifyScripts(string text)
    {
        int cjk = 0, latin = 0, kana = 0, hangul = 0, digits = 0, spaces = 0, other = 0;
        foreach (char c in text ?? "")
        {
            if (c is >= '\u4E00' and <= '\u9FFF') cjk++;
            else if (c is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z')) latin++;
            else if (c is >= '\u3040' and <= '\u30FF') kana++;
            else if (c is >= '\uAC00' and <= '\uD7AF') hangul++;
            else if (char.IsDigit(c)) digits++;
            else if (char.IsWhiteSpace(c)) spaces++;
            else other++;
        }
        return $"CJK Ideographs (汉字): {cjk}\nLatin Letters (英文):  {latin}\nJapanese Kana (假名):  {kana}\nKorean Hangul (韩文):  {hangul}\nDigits (数字):         {digits}\nWhitespace (空白):     {spaces}\nPunctuation/Other:     {other}";
    }

    private static string FilterRegexCheatSheet(string query)
    {
        var items = new (string Token, string Desc)[]
        {
            (".", "Any character except newline / 任意非换行字符"),
            ("\\d / \\D", "Digit [0-9] / Non-digit / 数字 / 非数字"),
            ("\\w / \\W", "Word char [A-Za-z0-9_] / Non-word / 单词字符"),
            ("\\s / \\S", "Whitespace / Non-whitespace / 空白字符"),
            ("^ / $", "Start / End of line / 行首 / 行尾"),
            ("\\b / \\B", "Word boundary / Non-boundary / 单词边界"),
            ("* / + / ?", "0 or more / 1 or more / 0 or 1 / 量词"),
            ("{n,m}", "Between n and m repetitions / 重复 n 到 m 次"),
            ("*? / +?", "Lazy (non-greedy) quantifier / 非贪婪匹配"),
            ("(?:...)", "Non-capturing group / 非捕获分组"),
            ("(?<name>...)", "Named capturing group / 命名捕获组"),
            ("(?=...) / (?!...)", "Positive / Negative lookahead / 正向与负向前瞻"),
            ("(?<=...) / (?<!...)", "Positive / Negative lookbehind / 正向与负向后顾")
        };
        string q = (query ?? "").Trim();
        return string.Join(Environment.NewLine, items
            .Where(i => q.Length == 0 || i.Token.Contains(q, StringComparison.OrdinalIgnoreCase) || i.Desc.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(i => $"{i.Token,-20} {i.Desc}"));
    }
}
