using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using System.Numerics;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Static analysis only: paths, patches and project files are treated as text, never executed.
// 只做静态分析，路径、补丁和项目文件一律按文本处理，不会执行。
internal static class DeveloperTools
{
    public static void Register(ToolSet tools)
    {
        tools.Text("dev-conventional", "Conventional changelog", "规范提交变更日志",
            "Group conventional commit subjects and flag breaking changes", "按提交类型整理标题并标出不兼容变更",
            "feat(ui): add a theme\nfix: save settings\nrefactor(api)!: remove v1",
            Changelog);

        tools.Text("dev-patch-size", "Unified diff summary", "统一补丁统计",
            "Count added and removed lines per file inside unified hunks", "按文件统计统一补丁中实际增删行数",
            "--- a/app.cs\n+++ b/app.cs\n@@ -1 +1,2 @@\n-old\n+new\n+extra",
            DiffStats);

        tools.Text("dev-conflicts", "Merge conflict preview", "合并冲突预览",
            "Show both versions of ordinary two-way conflict blocks without writing files", "预览双边冲突块各自版本，不改写文件",
            "header\n<<<<<<< ours\nblue\n=======\ngreen\n>>>>>>> theirs",
            Conflicts);

        tools.Text("dev-win-path", "Windows filename audit", "Windows 文件名检查",
            "Inspect reserved device names, invalid characters, trailing dots and case collisions", "检查设备保留名、非法字符、尾随句点及大小写冲突",
            "README.md\naux.txt\nIcon.png\nicon.png",
            FileNames);

        tools.Pair("dev-relative", "Relative path planner", "相对路径规划",
            "Compute a lexical relative path between two absolute slash paths", "仅按文本计算两个绝对斜杠路径之间的相对路径",
            "/src/apps/demo", "Target path", "目标路径", "/src/shared/file.cs",
            Relative);

        tools.Pair("dev-glob", "Filename mask tester", "文件名通配符测试",
            "Filter pasted names using * and ? without accessing disk", "用 * 和 ? 匹配粘贴的名称，不读取磁盘",
            "test.cs\nREADME.md\nTest1.cs", "Filename pattern", "文件名模式", "test*.cs",
            Glob);

        tools.Text("dev-tree", "Directory tree printer", "目录树排版",
            "Render pasted relative paths as a compact text tree", "将粘贴的相对路径整理为紧凑文本树",
            "src/main.cs\nsrc/api/client.cs\ntests/demo.cs\nREADME.md",
            Tree);

        tools.Text("dev-css-weight", "CSS selector weight", "CSS 选择器优先级",
            "Score basic selectors with IDs, classes, attributes and simple pseudo-classes", "计算 ID、类、属性和简单伪类组成的选择器权重",
            "main#content .card:hover > a::before",
            Specificity);

        tools.Text("dev-css-box", "CSS side shorthand", "CSS 四边简写",
            "Expand and minimize one to four simple margin or padding tokens", "展开或压缩 1–4 个简单外边距或内边距值",
            "4px 8px 12px",
            Box);

        tools.Text("dev-package-manifest", "Package dependency audit", "软件包依赖检查",
            "Compare npm dependencies, devDependencies and peer ranges without installing", "比较三组 npm 依赖声明，不执行安装",
            "{\"dependencies\":{\"one\":\"^2\"},\"devDependencies\":{\"one\":\"^1\",\"two\":\"*\"}}",
            Packages);

        tools.Text("dev-msbuild", "MSBuild reference inventory", "MSBuild 引用清单",
            "Read declared project references and package versions without loading MSBuild", "只读取项目引用及包版本声明，不加载 MSBuild",
            "<Project><ItemGroup><PackageReference Include=\"Example\" Version=\"2.0\" /></ItemGroup></Project>",
            Project);

        tools.Pair("dev-ini", "Merge INI sections", "INI 配置合并",
            "Merge simple section/key pairs with right-hand overrides and stable ordering", "按节与键合并简单 INI，右侧覆盖并保留次序",
            "[app]\nmode=light\nfont=14", "Overrides", "覆盖项", "[app]\nmode=dark\n[log]\nlevel=info",
            Ini);

        tools.Pair("dev-layout", "Structure alignment", "结构体布局估算",
            "Model byte size and alignment per line with a pack ceiling", "每行指定大小和对齐字节数，计算打包上限下的字段偏移",
            "1 1\n4 4\n2 2", "Pack ceiling", "最大对齐字节数", "8",
            Layout);

        tools.Pair("dev-sign", "Fixed-width integer view", "定宽整数表示",
            "View signedness, two’s complement and both byte orders at 8–256 bits", "按 8–256 位查看有符号值、补码与两种字节序",
            "-12345", "Bit width (multiple of 8)", "位宽（8 的倍数）", "16",
            Signed);

        tools.Codec("dev-varint", "Unsigned LEB128", "无符号 LEB128",
            "Convert unsigned 64-bit integers to and from compact varint bytes", "无符号 64 位整数与可变长字节序列互转",
            "300",
            EncodeVarint, DecodeVarint, "Integer → Hex bytes", "整数 → 十六进制字节", "Hex bytes → Integer", "十六进制字节 → 整数");

        tools.Codec("dev-rle", "Run-length codec", "游程编解码",
            "Lossless Unicode run-length pairs as count and scalar hex", "用重复次数和码位十六进制压缩连续相同字符",
            "aaaabb😀😀😀",
            RunLength, ExpandRuns, "Compress", "压缩", "Expand", "展开");

        tools.Text("dev-samples", "Folded stack profiler", "折叠调用栈分析",
            "Read semicolon-separated stacks followed by a sample count; show self and inclusive totals", "解析以分号分隔并带计数的调用栈，统计自身和包含子项的采样数",
            "main;draw;line 8\nmain;draw 2\nmain;load 3",
            Stacks);

        tools.Formula("dev-retry-plan", "Retry time budget", "重试耗时预算",
            "Model capped exponential waits and per-attempt timeouts without making requests", "仅计算有上限的指数退避和超时总耗时，不发起请求",
            Whole("Attempts", "总尝试次数", 5, 1, 64),
            NonNeg("Initial wait (s)", "首次等待（秒）", 1),
            Real("Multiplier", "倍数", 2, 1, 100),
            NonNeg("Max wait (s)", "最长等待（秒）", 16),
            NonNeg("Timeout (s)", "单次超时（秒）", 5),
            (n, initial, factor, cap, timeout) => Retry((int)n, initial, factor, cap, timeout));

        tools.Pair("dev-lru", "LRU cache simulator", "LRU 缓存模拟",
            "Replay a sequence of keys and list hits, evictions and final cache order", "重放一串键并列出命中、淘汰及最终缓存顺序",
            "A B A C D A B", "Cache entries", "缓存容量", "2",
            Cache);

        tools.Text("dev-artifacts", "Build artifact breakdown", "构建产物体积分析",
            "Group pasted byte counts and file paths by extension and flag largest artifacts", "根据每行的字节数及文件路径，按扩展名汇总体积并找出大文件",
            "1000 dist/app.dll\n200 assets/icon.png\n300 lib/core.dll",
            Artifacts);
    }

    private static string Changelog(string s)
    {
        Dictionary<string, List<string>> groups = [];
        foreach (string line in Rows(s))
        {
            var m = Regex.Match(line, @"^([a-zA-Z][\w-]*)(?:\(([^)]+)\))?(!)?:\s+(.+)$", RegexOptions.NonBacktracking);
            string key = m.Groups[3].Success ? "Breaking / 不兼容" : m.Success ? m.Groups[1].Value : "Other / 其他";
            if (!groups.TryGetValue(key, out var items)) groups[key] = items = [];
            string scope = m.Groups[2].Success ? "**" + m.Groups[2].Value + "**: " : "";
            items.Add("- " + scope + (m.Success ? m.Groups[4].Value : line));
        }
        return string.Join("\n\n", groups.Select(p => "## " + p.Key + "\n" + Lines(p.Value)));
    }

    private static string DiffStats(string s)
    {
        List<string> result = [];
        int added = 0, removed = 0, left = 0, right = 0;
        string name = "(patch)";
        void Emit()
        {
            if (added + removed > 0) result.Add($"{name}\t+{added}\t−{removed}");
            added = removed = 0;
        }
        foreach (string line in s.ReplaceLineEndings("\n").Split('\n'))
        {
            if (left > 0 || right > 0)
            {
                if (line.StartsWith('-')) { removed++; left--; }
                else if (line.StartsWith('+')) { added++; right--; }
                else if (line.StartsWith(' ')) { left--; right--; }
                else if (!line.StartsWith('\\')) throw new FormatException("Malformed hunk / 补丁块格式错误");
                Require(left >= 0 && right >= 0, "Hunk count mismatch / 补丁行数不符");
                continue;
            }
            if (line.StartsWith("--- ")) { Emit(); name = line[4..]; }
            else if (line.StartsWith("+++ ") && !line.StartsWith("+++ /dev/null")) name = line[4..];
            else if (line.StartsWith("@@ "))
            {
                var m = Regex.Match(line, @"^@@ -\d+(?:,(\d+))? \+\d+(?:,(\d+))? @@");
                Require(m.Success, "Invalid hunk header / 补丁块头部格式无效");
                left = m.Groups[1].Success ? Int(m.Groups[1].Value, 0, 65536) : 1;
                right = m.Groups[2].Success ? Int(m.Groups[2].Value, 0, 65536) : 1;
            }
        }
        Require(left == 0 && right == 0, "Truncated patch / 补丁不完整");
        Emit();
        return result.Count == 0 ? "No edits / 无改动" : Lines(result);
    }

    private static string Conflicts(string s)
    {
        int state = 0, count = 0;
        List<string> ours = [], theirs = [];
        foreach (string line in s.ReplaceLineEndings("\n").Split('\n'))
        {
            const string error = "Malformed two-way conflict / 双边冲突块格式错误";
            if (line.StartsWith("<<<<<<<")) { Require(state == 0, error); state = 1; count++; }
            else if (line == "=======" && state != 0) { Require(state == 1, error); state = 2; }
            else if (line.StartsWith(">>>>>>>")) { Require(state == 2, error); state = 0; }
            else
            {
                Require(state == 0 || !line.StartsWith("|||||||"), error);
                if (state != 2) ours.Add(line);
                if (state != 1) theirs.Add(line);
            }
        }
        Require(state == 0 && count > 0, "Need complete conflict blocks / 需要完整的冲突块");
        return $"Conflicts / 冲突: {count}\n[Ours / 本地]\n{Lines(ours)}\n[Theirs / 对方]\n{Lines(theirs)}";
    }

    private static string FileNames(string s)
    {
        HashSet<string> names = new(StringComparer.OrdinalIgnoreCase);
        List<string> errors = [];
        foreach (string name in s.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            List<string> issues = [];
            if (name.Any(c => c < 32 || "<>:\"/\\|?*".Contains(c))) issues.Add("Invalid character / 非法字符");
            if (name.Length > 255) issues.Add("Length > 255 / 过长");
            if (name.EndsWith(' ') || name.EndsWith('.')) issues.Add("Trailing dot or space / 尾部点或空格");
            if (Regex.IsMatch(name.Split('.')[0].TrimEnd().ToUpperInvariant(), @"^(CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³])$"))
                issues.Add("Reserved / 保留名");
            if (!names.Add(name.TrimEnd(' ', '.'))) issues.Add("Collision / 冲突");
            if (issues.Count != 0) errors.Add(name + ": " + string.Join("; ", issues));
        }
        return errors.Count == 0 ? $"OK: {names.Count}" : Lines(errors);
    }

    private static string Relative(string dir, string target)
    {
        static List<string> Parts(string path)
        {
            Require(path.StartsWith('/'), "Use absolute / paths / 请使用斜杠开头的绝对路径");
            List<string> list = [];
            foreach (string p in path.Split('/', StringSplitOptions.RemoveEmptyEntries))
            {
                if (p == "..") { if (list.Count > 0) list.RemoveAt(list.Count - 1); }
                else if (p != ".") list.Add(p);
            }
            return list;
        }
        var source = Parts(dir); var dest = Parts(target);
        int i = 0;
        while (i < Min(source.Count, dest.Count) && source[i] == dest[i]) i++;
        string result = string.Join('/', Enumerable.Repeat("..", source.Count - i).Concat(dest.Skip(i)));
        return result == "" ? "." : result;
    }

    private static string Glob(string s, string pattern)
    {
        Require(pattern.Length is > 0 and <= 128, "Use 1–128 characters / 限 1–128 个字符");
        string regex = "^" + Regex.Escape(pattern).Replace(@"\*", ".*").Replace(@"\?", ".") + "$";
        var match = new Regex(regex, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
        var hits = Rows(s).Where(x => match.IsMatch(x)).ToArray();
        return $"Matches / 匹配: {hits.Length}\n" + Lines(hits);
    }

    private static string Tree(string s)
    {
        var paths = Rows(s).Select(line => line.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries))
            .OrderBy(parts => string.Join('\0', parts), StringComparer.Ordinal);
        List<string> result = [];
        string[] last = [];
        foreach (var parts in paths)
        {
            Require(parts.Length is > 0 and <= 32, "Use 1–32 path segments / 路径限 1–32 级");
            int common = 0;
            while (common < Min(parts.Length, last.Length) && last[common] == parts[common]) common++;
            for (int i = common; i < parts.Length; i++) result.Add(new string(' ', i * 2) + "└ " + parts[i]);
            last = parts;
        }
        return Lines(result);
    }

    // Reject functional pseudo-classes rather than guessing specificity for :is() and :where().
    // 对 :is()、:where() 等函数伪类明确报错，避免给出误导性的权重。
    private static string Specificity(string s)
    {
        var token = new Regex(@"#[\w-]+|\.[\w-]+|::?[\w-]+|\[[^\[\]]+\]|[a-zA-Z_][\w-]*|[\s>+~*]+", RegexOptions.NonBacktracking);
        int a = 0, b = 0, c = 0, position = 0;
        const string error = "Use one simple selector without functions / 请输入单个不含函数的基本选择器";
        foreach (Match m in token.Matches(s))
        {
            Require(m.Index == position, error);
            position += m.Length;
            string t = m.Value;
            if (t[0] == '#') a++;
            else if (t.StartsWith("::") || t is ":before" or ":after" or ":first-line" or ":first-letter") c++;
            else if (t[0] is '.' or '[' or ':') b++;
            else if (char.IsLetter(t[0]) || t[0] == '_') c++;
        }
        Require(position == s.Length && !string.IsNullOrWhiteSpace(s), error);
        return $"({a}, {b}, {c})\nID: {a}\nClass / 类: {b}\nType / 元素: {c}";
    }

    private static string Box(string s)
    {
        var parts = s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Require(parts.Length is >= 1 and <= 4 && parts.All(t => t.IndexOfAny([';', ':', '(', ')']) < 0), "Use 1–4 simple tokens / 请输入 1–4 个简单值");
        string top = parts[0], right = parts.Length > 1 ? parts[1] : top, bottom = parts.Length > 2 ? parts[2] : top, left = parts.Length > 3 ? parts[3] : right;
        string[] all = [top, right, bottom, left];
        int n = left != right ? 4 : bottom != top ? 3 : right != top ? 2 : 1;
        return $"↑ {top}\n→ {right}\n↓ {bottom}\n← {left}\n" + string.Join(' ', all[..n]);
    }

    private static string Packages(string s)
    {
        using var doc = JsonDocument.Parse(s, new JsonDocumentOptions { AllowDuplicateProperties = false });
        Dictionary<string, List<string>> refs = [];
        foreach (string group in new[] { "dependencies", "devDependencies", "peerDependencies", "optionalDependencies" })
        {
            if (!doc.RootElement.TryGetProperty(group, out var deps)) continue;
            foreach (var item in deps.EnumerateObject())
            {
                if (!refs.TryGetValue(item.Name, out var entries)) refs[item.Name] = entries = [];
                entries.Add(group + "=" + item.Value.GetString());
            }
        }
        return $"Names / 包名: {refs.Count}\n" + Lines(refs.OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => (p.Value.Count > 1 ? "[Multiple groups / 多组] " : "") + p.Key + ": " + string.Join(", ", p.Value)));
    }

    private static string Project(string s)
    {
        using var reader = XmlReader.Create(new StringReader(s), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
        var root = XElement.Load(reader);
        Require(root.Name.LocalName == "Project", "Expected Project root / 需要 Project 根元素");
        var items = root.Descendants().Where(n => n.Name.LocalName is "ProjectReference" or "PackageReference" or "PackageVersion" or "Reference")
            .Select(n => n.Name.LocalName + "\t" + (n.Attribute("Include") ?? n.Attribute("Update"))?.Value + "\t" +
                (n.Attribute("Version")?.Value ?? n.Elements().FirstOrDefault(x => x.Name.LocalName == "Version")?.Value ?? "")).ToArray();
        return $"References / 引用: {items.Length}\n" + Lines(items);
    }

    private static string Ini(string s, string overrides)
    {
        Dictionary<string, Dictionary<string, string>> sections = new(StringComparer.OrdinalIgnoreCase);
        sections[""] = new(StringComparer.OrdinalIgnoreCase);
        foreach (string text in new[] { s, overrides })
        {
            string section = "";
            foreach (string line in Rows(text))
            {
                if (line.StartsWith(';') || line.StartsWith('#')) continue;
                if (line.StartsWith('[') && line.EndsWith(']'))
                {
                    section = line[1..^1].Trim();
                    sections.TryAdd(section, new(StringComparer.OrdinalIgnoreCase));
                    continue;
                }
                int eq = line.IndexOf('=');
                Require(eq > 0, "Use key=value / 请使用 键=值");
                sections[section][line[..eq].Trim()] = line[(eq + 1)..].Trim();
            }
        }
        return string.Join("\n\n", sections.Where(p => p.Value.Count > 0).Select(p => (p.Key == "" ? "" : "[" + p.Key + "]\n") +
            Lines(p.Value.Select(x => x.Key + "=" + x.Value))));
    }

    private static string Layout(string s, string pack)
    {
        static int Alignment(string token)
        {
            int value = Int(token, 1, 128);
            Require(BitOperations.IsPow2(value), "Alignment must be a power of two / 对齐值须为 2 的幂");
            return value;
        }
        int limit = Alignment(pack), offset = 0, max = 1, used = 0;
        List<string> report = [];
        foreach (string line in Rows(s, 1024))
        {
            string[] pair = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            Require(pair.Length == 2, "Use size alignment / 需要 大小 对齐值");
            int size = Int(pair[0], 1, 1000000), align = Min(limit, Alignment(pair[1]));
            max = Max(max, align);
            offset = (offset + align - 1) / align * align;
            report.Add($"#{report.Count + 1}: +{offset} ({size} B)");
            offset += size; used += size;
        }
        int total = (offset + max - 1) / max * max;
        return Lines(report) + $"\nSize / 大小: {total} B\nPadding / 填充: {total - used} B";
    }

    private static string Signed(string s, string width)
    {
        int n = Int(width, 8, 256);
        Require(n % 8 == 0 && s.Length <= 100, "Use a byte multiple and ≤100 digits / 位宽应为整字节，整数不超过 100 位");
        BigInteger v = BigInteger.Parse(s, CultureInfo.InvariantCulture), mod = BigInteger.One << n;
        Require(v >= -(mod >> 1) && v < mod, "Out of range / 超出位宽范围");
        BigInteger unsigned = v < 0 ? v + mod : v;
        var data = new byte[n / 8];
        unsigned.TryWriteBytes(data, out _, isUnsigned: true);
        return $"Signed / 有符号: {(unsigned >= mod / 2 ? unsigned - mod : unsigned)}\nUnsigned / 无符号: {unsigned}" +
            $"\nLE / 小端: {Convert.ToHexString(data)}\nBE / 大端: {Convert.ToHexString(data.Reverse().ToArray())}";
    }

    private static string EncodeVarint(string s)
    {
        ulong x = ulong.Parse(s, CultureInfo.InvariantCulture);
        List<byte> bytes = [];
        while (x >= 128)
        {
            bytes.Add((byte)((x & 127) | 128));
            x >>= 7;
        }
        bytes.Add((byte)x);
        return string.Join(' ', bytes.Select(b => b.ToString("X2")));
    }

    // A 64-bit value needs at most ten groups; the last group has only one payload bit.
    // 64 位整数最多需要十组字节，第十组只有一位可存储有效数据。
    private static string DecodeVarint(string s)
    {
        var bytes = Convert.FromHexString(string.Concat(s.Where(c => !char.IsWhiteSpace(c))));
        const string error = "Expected one canonical unsigned LEB128 integer / 需要单个规范的无符号 LEB128 整数";
        Require(bytes.Length is > 0 and <= 10, error);
        ulong total = 0;
        for (int i = 0; i < bytes.Length; i++)
        {
            byte b = bytes[i];
            Require((b >= 128) == (i < bytes.Length - 1) && (i < 9 || b <= 1) && (i == 0 || b != 0), error);
            total |= (ulong)(b & 127) << (7 * i);
        }
        return total.ToString(CultureInfo.InvariantCulture);
    }

    private static string RunLength(string s)
    {
        var input = s.EnumerateRunes().ToArray();
        List<string> pairs = [];
        for (int i = 0; i < input.Length;)
        {
            int j = i + 1;
            while (j < input.Length && input[j] == input[i]) j++;
            pairs.Add($"{j - i}:{input[i].Value:X}");
            i = j;
        }
        return string.Join(' ', pairs);
    }

    private static string ExpandRuns(string s)
    {
        StringBuilder result = new();
        foreach (string token in s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = token.Split(':');
            Require(pair.Length == 2, "Use count:hex / 需要 次数:码位");
            int count = Int(pair[0], 1, 65536);
            string rune = new Rune(int.Parse(pair[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture)).ToString();
            Require(result.Length + count * rune.Length <= 65536, "Output too long / 解码后过长");
            for (int i = 0; i < count; i++) result.Append(rune);
        }
        return result.ToString();
    }

    private static string Stacks(string s)
    {
        Dictionary<string, long> self = [], all = [];
        foreach (string row in Rows(s))
        {
            int split = row.LastIndexOf(' ');
            Require(split > 0, "Use frame;frame count / 使用 帧;帧 次数");
            long count = Int(row[(split + 1)..], 1, int.MaxValue);
            var frames = row[..split].Split(';', StringSplitOptions.TrimEntries);
            Require(!frames.Any(string.IsNullOrEmpty), "Empty frame / 帧名不能为空");
            foreach (string frame in frames.Distinct()) all[frame] = all.GetValueOrDefault(frame) + count;
            self[frames[^1]] = self.GetValueOrDefault(frames[^1]) + count;
        }
        return "Frame / 帧\tSelf / 自身\tInclusive / 含子项\n" + Lines(all.OrderByDescending(p => p.Value)
            .Select(p => $"{p.Key}\t{self.GetValueOrDefault(p.Key)}\t{p.Value}"));
    }

    private static string Retry(int n, double initial, double factor, double cap, double timeout)
    {
        var waits = new List<double>();
        double delay = Min(initial, cap);
        for (int i = 1; i < n; i++)
        {
            waits.Add(delay);
            delay = Min(delay * factor, cap);
        }
        return "Waits / 等待 (s): " + string.Join(", ", waits.Select(N)) + "\n" +
            Report(("Total wait / 等待合计 (s)", waits.Sum()), ("Worst case / 最长耗时 (s)", waits.Sum() + n * timeout));
    }

    // Map keys to linked-list nodes so a cache hit moves to the front without scanning.
    // 将键映射到链表节点，命中时直接移到表头，无需遍历缓存。
    private static string Cache(string s, string capacity)
    {
        int k = Int(capacity, 1, 4096), hits = 0, evictions = 0;
        var keys = s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Require(keys.Length > 0, "Enter cache keys / 请输入缓存键");
        LinkedList<string> order = new();
        Dictionary<string, LinkedListNode<string>> cache = [];
        foreach (string key in keys)
        {
            if (cache.TryGetValue(key, out var node)) { hits++; order.Remove(node); }
            else if (cache.Count >= k)
            {
                cache.Remove(order.Last!.Value); order.RemoveLast(); evictions++;
            }
            cache[key] = order.AddFirst(key);
        }
        return Report(("Hits / 命中", hits), ("Misses / 未命中", keys.Length - hits), ("Evictions / 淘汰", evictions),
            ("Hit rate / 命中率 (%)", 100d * hits / keys.Length)) + "\nMRU → LRU: " + string.Join(", ", order);
    }

    private static string Artifacts(string s)
    {
        var sizes = Rows(s).Select(line =>
        {
            int split = line.IndexOf(' ');
            Require(split > 0, "Use bytes path / 格式为 字节数 路径");
            long size = long.Parse(line[..split], NumberStyles.None, CultureInfo.InvariantCulture);
            string path = line[(split + 1)..].Trim();
            string ext = Path.GetExtension(path).ToLowerInvariant();
            return (size, path, ext);
        }).ToArray();
        var groups = sizes.GroupBy(p => p.ext).Select(g => (ext: g.Key, size: g.Sum(p => p.size))).OrderByDescending(p => p.size);
        return $"Total / 总计: {sizes.Sum(p => p.size)} B\n" + Lines(groups.Select(p => $"{p.ext}\t{p.size} B")) +
            "\nTop 5 / 最大 5 项:\n" + Lines(sizes.OrderByDescending(p => p.size).Take(5).Select(p => $"{p.size} B\t{p.path}"));
    }
}
