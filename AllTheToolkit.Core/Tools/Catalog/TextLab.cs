using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Work with user-perceived characters where code units would split emoji.
// 需要保持表情及组合字符完整时，按字素而不是编码单元处理。
internal static class TextLab
{
    public static void Register(ToolSet tools)
    {
        tools.Text("text-palindrome", "Palindrome test", "回文检测",
            "Compare letters and digits after case folding and normalization", "规范化后忽略大小写和标点进行比较",
            "Never odd or even",
            Palindrome);

        tools.Pair("text-anagram", "Anagram checker", "变位词检查",
            "Compare normalized letter and digit multisets and report missing characters", "比较字母和数字的组成，列出缺失字符",
            "Dormitory", "Comparison text", "对照文本", "Dirty room",
            Anagram);

        tools.Text("text-pangram", "English pangram checker", "英文全字母句检查",
            "Show missing and repeated A–Z letters", "找出缺失及重复的英文字母",
            "The quick brown fox jumps over the lazy dog.",
            Pangram);

        tools.Text("text-acrostic", "Acrostic reader", "藏头藏尾提取",
            "Read first and last graphemes of each nonempty line", "按非空行提取首尾字素",
            "山色空蒙\n水声潺潺\n如诗如画",
            Acrostic);

        tools.Pair("text-concordance", "Keyword in context", "关键词上下文",
            "List literal matches with line numbers and nearby text", "显示匹配所在行号及前后文",
            "Red fox jumps\nBlue fox sleeps", "Keyword", "关键词", "fox",
            Concordance);

        tools.Pair("text-ngrams", "Phrase frequency", "连续短语频率",
            "Count sequences of 2–8 adjacent words", "统计连续 2–8 个词构成的短语",
            "one small step one small step forward", "Words per phrase", "短语词数", "2",
            Phrases);

        tools.Text("text-index", "Inverted word index", "词语倒排索引",
            "Build a case-insensitive word to line index", "建立忽略大小写的词到行号的索引",
            "a blue sky\nblue eyes\nbright sky",
            Inverted);

        tools.Text("text-sentences", "Sentence segmentation", "句子切分",
            "Split at terminal punctuation, preserving decimal points", "按句末标点分段并保留小数点",
            "Version 1.5 is ready. 好了吗？好了！",
            Sentences);

        tools.Pair("text-common-run", "Longest common substring", "最长公共子串",
            "Find the longest contiguous span shared by two texts, up to 2,000 graphemes", "查找两段文本共有的最长连续片段，最多 2000 个字素",
            "the quick fox", "Second text", "第二段文本", "a quick cat",
            Common);

        tools.Pair("text-segment-bytes", "UTF-8 chunker", "UTF-8 字节分块",
            "Partition under a byte limit without cutting a grapheme", "限制每块字节数，不切断字素",
            "你好世界🌞ABC", "Bytes per chunk", "每块字节数", "7",
            Chunks);

        tools.Text("text-normalization", "Unicode normalization forms", "Unicode 规范化形式",
            "Compare NFC, NFD, NFKC and NFKD with Unicode scalars", "对照四种标准化形式及码位",
            "Å ﬀ ① 猫",
            Forms);

        tools.Text("text-bracket-check", "Bracket balance", "括号配对检查",
            "Find the first mismatched punctuation pair in plain text", "定位纯文本中第一处不匹配的括号",
            "【目录】(A[1]+B[2])",
            Balance);

        tools.Text("text-cjk-spacing", "Mixed-script spacing", "中英混排空格",
            "Insert spaces between Han characters and ASCII words or digits", "在汉字和英文或数字之间补空格",
            "这台Windows电脑有32GB内存。",
            Mixed);

        tools.Text("text-keywords", "Document keywords", "多文档关键词",
            "Rank words with TF-IDF, one whitespace-tokenized document per line", "每行一篇以空格分词的文档，按 TF-IDF 提取关键词",
            "blue sky blue cloud\nblue train rail\nrail road train",
            Keywords);

        tools.Text("text-repeated", "Repeated words audit", "重复用词检查",
            "Locate consecutive identical words ignoring case", "找出连续重复的词并标明行号",
            "This is is a draft.\nNo errors here.",
            Repeated);

        tools.Text("text-shared-ends", "Shared prefix and suffix", "共同前后缀",
            "Find common boundaries across a list of names", "找出一组名称共同的前缀及后缀",
            "report-01.csv\nreport-02.csv\nreport-03.csv",
            Shared);

        tools.Text("text-natural-order", "Natural filename sort", "文件名自然排序",
            "Sort digit runs numerically without overflowing integers", "将连续数字视为整数排序，不受整数长度限制",
            "file20.png\nfile3.png\nfile0002.png\nfile1.png",
            s => Lines(Rows(s).Order(Comparer<string>.Create(Natural))));

        tools.Pair("text-redact", "Literal term redaction", "指定词脱敏",
            "Replace listed terms locally with blocks, longest match first", "局部替换每行指定的敏感词，优先匹配较长的词",
            "Project Atlas meets Sam.", "Terms, one per line", "每行一个词", "Sam\nAtlas",
            Redact);

        tools.Pair("text-splice", "Line interleaver", "双语交错排版",
            "Interleave two translations line by line with a length check", "将等行数的两段译文交替排列",
            "Hello\nGoodbye", "Parallel text", "第二种语言", "你好\n再见",
            Interleave);

        tools.Pair("text-tab-stop", "Tab stop expander", "制表位展开",
            "Expand tabs to configurable stops using grapheme columns", "按字素列和指定的制表位宽度展开制表符",
            "key\tvalue\nlonger\t12", "Tab width", "制表位宽度", "8",
            Tabs);
    }

    private static string[] Graphemes(string s)
    {
        var iter = StringInfo.GetTextElementEnumerator(s);
        List<string> result = [];
        while (iter.MoveNext()) result.Add(iter.GetTextElement());
        return result.ToArray();
    }

    private static Rune[] Letters(string text)
    {
        var runes = text.Normalize(NormalizationForm.FormKC).ToUpperInvariant().EnumerateRunes()
            .Where(Rune.IsLetterOrDigit).ToArray();
        Require(runes.Length > 0, "Enter letters or digits / 请输入字母、汉字或数字");
        return runes;
    }

    private static string Palindrome(string s)
    {
        var letters = Letters(s);
        for (int i = 0; i < letters.Length / 2; i++)
            if (letters[i] != letters[^(i + 1)])
                return $"Mismatch / 不匹配: {letters[i]} ≠ {letters[^(i + 1)]}";
        return $"Palindrome / 是回文 ({letters.Length})";
    }

    private static string Anagram(string a, string b)
    {
        Dictionary<Rune, int> delta = [];
        foreach (var ch in Letters(a)) delta[ch] = delta.GetValueOrDefault(ch) + 1;
        foreach (var ch in Letters(b)) delta[ch] = delta.GetValueOrDefault(ch) - 1;
        var diff = delta.Where(p => p.Value != 0).ToArray();
        return diff.Length == 0 ? "Anagrams / 字符组成相同" :
            "Difference (first − second) / 差值（前者减后者）:\n" + Lines(diff.Select(p => $"{p.Key}: {p.Value:+#;-#}"));
    }

    private static string Pangram(string s)
    {
        var counts = s.ToUpperInvariant().Where(char.IsAsciiLetter).CountBy(x => x).ToDictionary();
        var missing = Enumerable.Range('A', 26).Select(x => (char)x).Where(c => !counts.ContainsKey(c));
        return $"Missing / 缺少: {string.Concat(missing.DefaultIfEmpty('∅'))}\n" +
            "Repeated / 重复: " + string.Join(", ", counts.Where(p => p.Value > 1).Select(p => $"{p.Key}×{p.Value}"));
    }

    private static string Acrostic(string s)
    {
        var rows = Rows(s).Select(Graphemes).ToArray();
        return "First / 藏头: " + string.Concat(rows.Select(r => r[0])) + "\nLast / 藏尾: " + string.Concat(rows.Select(r => r[^1]));
    }

    private static string Concordance(string s, string query)
    {
        Require(query.Length is > 0 and <= 256, "Enter 1–256 characters / 请输入 1–256 个字符");
        List<string> hits = [];
        int number = 0;
        foreach (string line in s.ReplaceLineEndings("\n").Split('\n'))
        {
            number++;
            int start = 0;
            while (start < line.Length)
            {
                int i = line.IndexOf(query, start, StringComparison.OrdinalIgnoreCase);
                if (i < 0) break;
                start = i + query.Length;
                int left = Max(0, i - 24), right = Min(line.Length, start + 24);
                if (char.IsLowSurrogate(line[left]) && left > 0) left--;
                if (right < line.Length && char.IsLowSurrogate(line[right])) right++;
                hits.Add($"{number}: {line[left..i]}【{line[i..start]}】{line[start..right]}");
                if (hits.Count >= 1000) return Lines(hits.Append("First 1000 / 仅列前 1000 处"));
            }
        }
        return hits.Count == 0 ? "No matches / 无匹配" : Lines(hits);
    }

    private static string[] Words(string s) =>
        Regex.Matches(s.ToLowerInvariant(), @"[\p{L}\p{Nd}\p{M}]+", RegexOptions.NonBacktracking)
            .Select(m => m.Value).ToArray();

    private static string Phrases(string s, string count)
    {
        int n = Int(count, 2, 8);
        var words = Words(s);
        Require(words.Length >= n, "Too few words / 词数不足");
        var phrases = Enumerable.Range(0, words.Length - n + 1).Select(i => string.Join(" ", words, i, n));
        return Lines(phrases.CountBy(p => p).OrderByDescending(p => p.Value).Take(500).Select(p => $"{p.Value}\t{p.Key}"));
    }

    private static string Inverted(string s)
    {
        var pairs = s.ReplaceLineEndings("\n").Split('\n').SelectMany((line, i) => Words(line).Distinct()
            .Select(w => (word: w, line: i + 1)));
        return Lines(pairs.GroupBy(p => p.word).OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => g.Key + ": " + string.Join(", ", g.Select(p => p.line))));
    }

    private static string Sentences(string s)
    {
        StringBuilder output = new();
        int start = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (!"。！？.!?\n".Contains(s[i])) continue;
            if (s[i] == '.' && i > 0 && i + 1 < s.Length && char.IsDigit(s[i - 1]) && char.IsDigit(s[i + 1])) continue;
            while (i + 1 < s.Length && "。！？.!?\"'”’」』".Contains(s[i + 1])) i++;
            string line = s[start..(i + 1)].Trim();
            if (line.Length != 0) output.AppendLine(line);
            start = i + 1;
        }
        return output.Append(s[start..].Trim()).ToString().TrimEnd();
    }

    // Traverse backwards so a single row holds the previous diagonal of the DP table.
    // 倒序更新一行，保留动态规划所需的左上角旧值。
    private static string Common(string a, string b)
    {
        var x = Graphemes(a); var y = Graphemes(b);
        Require(x.Length <= 2000 && y.Length <= 2000, "Maximum 2000 graphemes / 最多 2000 个字素");
        int[] lengths = new int[y.Length + 1];
        int best = 0, end = 0;
        for (int i = 1; i <= x.Length; i++)
            for (int j = y.Length; j > 0; j--)
            {
                lengths[j] = x[i - 1] == y[j - 1] ? lengths[j - 1] + 1 : 0;
                if (lengths[j] > best) (best, end) = (lengths[j], i);
            }
        return $"Length / 长度: {best}\n" + string.Concat(x[(end - best)..end]);
    }

    // Measure entire grapheme clusters before splitting; a multi-code-point emoji must remain intact.
    // 切分前按完整字素计算字节数，不截断由多个码位构成的表情符号。
    private static string Chunks(string s, string limit)
    {
        int max = Int(limit, 1, 65536);
        int used = 0;
        StringBuilder result = new();
        foreach (string item in Graphemes(s))
        {
            int bytes = Encoding.UTF8.GetByteCount(item);
            Require(bytes <= max, "One grapheme exceeds limit / 单个字素超过字节限制");
            if (bytes + used > max)
            {
                result.AppendLine();
                used = 0;
            }
            result.Append(item);
            used += bytes;
        }
        return result.ToString();
    }

    private static string Forms(string s)
    {
        Require(s.Length <= 4096, "Limit 4096 characters / 限 4096 个字符");
        return Lines(Enum.GetValues<NormalizationForm>().Select(f =>
        {
            string normal = s.Normalize(f);
            return "NF" + f.ToString()[4..] + ": " + normal + "\n" + string.Join(" ", normal.EnumerateRunes().Select(r => $"U+{r.Value:X4}"));
        }));
    }

    private static string Balance(string s)
    {
        const string left = "([{（【《「『", right = ")]}）】》」』";
        Stack<(char expected, int position)> stack = new();
        for (int i = 0; i < s.Length; i++)
        {
            int k = left.IndexOf(s[i]);
            if (k >= 0) stack.Push((right[k], i + 1));
            else if (right.Contains(s[i]) && (stack.Count == 0 || stack.Pop().expected != s[i]))
                return $"Unexpected / 未匹配: {s[i]} @ {i + 1}";
        }
        return stack.TryPeek(out var missing) ? $"Expected / 缺少: {missing.expected} (opening / 左括号 @ {missing.position})" :
            "Balanced / 括号匹配";
    }

    private static string Mixed(string text)
    {
        static int Kind(Rune r) => r.Value switch
        {
            >= 0x3400 and <= 0x4dbf or >= 0x4e00 and <= 0x9fff or >= 0x20000 and <= 0x323af => 1,
            <= 127 when char.IsAsciiLetterOrDigit((char)r.Value) => 2,
            _ => 0
        };
        int prev = 0;
        StringBuilder result = new();
        foreach (var r in text.EnumerateRunes())
        {
            int kind = Kind(r);
            if (prev + kind == 3) result.Append(' ');
            result.Append(r.ToString());
            prev = kind;
        }
        return result.ToString();
    }

    private static string Keywords(string s)
    {
        var docs = Rows(s, 512).Select(Words).ToArray();
        var df = docs.SelectMany(d => d.Distinct()).CountBy(w => w).ToDictionary();
        return Lines(docs.Select((words, i) =>
        {
            var weights = words.CountBy(w => w).Select(p => (p.Key, score: p.Value * (Log((1d + docs.Length) / (1 + df[p.Key])) + 1) / words.Length));
            return $"{i + 1}: " + string.Join(", ", weights.OrderByDescending(p => p.score).Take(5).Select(p => $"{p.Key} ({N(p.score)})"));
        }));
    }

    private static string Repeated(string s)
    {
        var hits = s.ReplaceLineEndings("\n").Split('\n').SelectMany((line, i) =>
        {
            var words = Words(line);
            return words.Skip(1).Where((w, j) => w == words[j]).Select(w => $"{i + 1}: {w}");
        }).ToArray();
        return hits.Length == 0 ? "No adjacent repeats / 未发现连续重复词" : Lines(hits);
    }

    private static string Shared(string s)
    {
        var names = Rows(s).Select(Graphemes).ToArray();
        Require(names.Length >= 2, "Enter at least two names / 至少输入两行");
        int n = names.Min(x => x.Length), first = 0, last = 0;
        while (first < n && names.All(x => x[first] == names[0][first])) first++;
        while (last < n && names.All(x => x[^(last + 1)] == names[0][^(last + 1)])) last++;
        return "Prefix / 前缀: " + string.Concat(names[0][..first]) + "\nSuffix / 后缀: " + string.Concat(names[0][^last..]);
    }

    // Compare digit-run lengths before their text, avoiding overflow even for very long identifiers.
    // 先按有效数字长度再按字符比较，极长编号也不会产生整数溢出。
    private static int Natural(string? left, string? right)
    {
        var a = left.AsSpan(); var b = right.AsSpan();
        while (!a.IsEmpty && !b.IsEmpty)
        {
            if (char.IsAsciiDigit(a[0]) && char.IsAsciiDigit(b[0]))
            {
                int i = 0, j = 0;
                while (i < a.Length && char.IsAsciiDigit(a[i])) i++;
                while (j < b.Length && char.IsAsciiDigit(b[j])) j++;
                var x = a[..i].TrimStart('0'); var y = b[..j].TrimStart('0');
                if (x.Length != y.Length) return x.Length.CompareTo(y.Length);
                int compare = x.SequenceCompareTo(y);
                if (compare != 0) return compare;
                a = a[i..]; b = b[j..];
            }
            else
            {
                int compare = char.ToUpperInvariant(a[0]).CompareTo(char.ToUpperInvariant(b[0]));
                if (compare != 0) return compare;
                a = a[1..]; b = b[1..];
            }
        }
        return a.Length.CompareTo(b.Length);
    }

    private static string Redact(string s, string terms)
    {
        string[] keys = Rows(terms, 64).Distinct().OrderByDescending(t => t.Length).ToArray();
        Require(keys.Sum(t => t.Length) <= 1024, "Shorten the list / 请缩短词表");
        StringBuilder result = new();
        for (int i = 0; i < s.Length;)
        {
            string? match = null;
            foreach (string k in keys)
                if (s.AsSpan(i).StartsWith(k, StringComparison.OrdinalIgnoreCase)) { match = k; break; }
            if (match == null) result.Append(s[i++]);
            else
            {
                result.Append('█', match.Length);
                i += match.Length;
            }
        }
        return result.ToString();
    }

    private static string Interleave(string a, string b)
    {
        var x = a.ReplaceLineEndings("\n").Split('\n'); var y = b.ReplaceLineEndings("\n").Split('\n');
        Require(x.Length == y.Length, "Numbers of lines differ / 两段行数不同");
        return Lines(x.Zip(y, (p, q) => p + "\n" + q));
    }

    private static string Tabs(string s, string size)
    {
        int n = Int(size, 1, 16), col = 0;
        StringBuilder result = new();
        foreach (var g in Graphemes(s.ReplaceLineEndings("\n")))
        {
            if (g == "\t")
            {
                int width = n - col % n;
                result.Append(' ', width);
                col += width;
            }
            else
            {
                result.Append(g);
                col = g == "\n" ? 0 : col + 1;
            }
        }
        return result.ToString();
    }
}
