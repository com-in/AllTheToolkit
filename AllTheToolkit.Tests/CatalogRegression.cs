using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml;
using AllTheToolkit.Core.Tools;
using AllTheToolkit.Core.Tools.Converters;
using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.Core.Tools.Documents;

// Independent expected results supplement smoke tests: nonempty output alone proves very little.
// 用独立计算的预期结果补充冒烟测试；输出不为空并不能证明计算正确。
internal static class CatalogRegression
{
    internal static int Run(IReadOnlyList<DynamicToolSpec> tools, List<string> problems)
    {
        int checks = 0;
        var catalog = tools.ToDictionary(t => t.Id);
        string Text(string id, string s) => catalog[id].TextFunc!(s);
        string Pair(string id, string s, string t) => catalog[id].TwoTextFunc!(s, t);
        string Formula(string id, params double[] values) => catalog[id].FormulaFunc!(values);
        string Decode(string id, string input) => catalog[id].ReverseTextFunc!(input);

        void Case(string label, Func<bool> assertion)
        {
            checks++;
            try
            {
                if (!assertion()) problems.Add(label + ": unexpected result");
            }
            catch (Exception e)
            {
                problems.Add($"{label}: {e.GetType().Name}: {e.Message}");
            }
        }

        void Includes(string label, Func<string> calculate, params string[] fragments)
        {
            Case(label, () =>
            {
                string result = calculate().ReplaceLineEndings("\n");
                foreach (var expected in fragments)
                    if (!result.Contains(expected, StringComparison.Ordinal))
                        throw new InvalidOperationException($"Expected '{expected}'; got '{result[..Math.Min(240, result.Length)]}'");
                return true;
            });
        }

        void Rejects(string label, Func<string> calculate) => Case(label, () =>
        {
            try { calculate(); return false; }
            catch (Exception e) when (e is FormatException or ArgumentException or JsonException or XmlException
                or Microsoft.VisualBasic.FileIO.MalformedLineException or OverflowException)
            { return true; }
        });

        void JsonEqual(string label, Func<string> calculate, string expected) =>
            Case(label, () => JsonNode.DeepEquals(JsonNode.Parse(calculate()), JsonNode.Parse(expected)));

        Case("catalog size", () => tools.Count == 552);
        Case("trimmed JSON settings", () => !JsonSerializer.IsReflectionEnabledByDefault);
        JsonEqual("native CSV", () => CsvJsonConverter.CsvToJson("id,note\n1,示例"), """[{"id":"1","note":"示例"}]""");
        JsonEqual("native JSON", () => JsonFormatter.Format("""{"b":1,"a":"🧩"}""", sortKeys: true), """{"a":"🧩","b":1}""");
        JsonEqual("query JSON", () => Text("dev-query-json", "?key=A+B"), """{"key":"A B"}""");
        JsonEqual("embedded object", () => Text("text-extract-json", """note {"x":5} end"""), """{"x":5}""");
        Includes("quoted YAML", () => Text("dev-json-to-yaml", """{"label":"a:b"}"""), "\"a:b\"");
        Includes("required schema keys", () => Text("json-schema", """{"name":"Ada"}"""), "required", "name", "string");
        JsonEqual("inverse sets", () => Text("json-inverse", """{"a":"q","b":"q"}"""), """{"q":["a","b"]}""");
        Case("unique English titles", () => tools.DistinctBy(t => t.NameEn).Count() == tools.Count);
        Case("unique Chinese titles", () => tools.DistinctBy(t => t.NameZh).Count() == tools.Count);
        foreach (var t in tools)
        {
            Case(t.Id + " metadata", () =>
                new[] { t.NameEn, t.NameZh, t.DescEn, t.DescZh, t.Category, t.Glyph }.All(x => !string.IsNullOrWhiteSpace(x))
                && t.Id.All(c => char.IsAsciiLetterOrDigit(c) || c == '-')
                && (t.Fields ?? []).All(f => !string.IsNullOrWhiteSpace(f.LabelEn)
                    && !string.IsNullOrWhiteSpace(f.LabelZh) && double.IsFinite(f.DefaultValue)));
            if (t.Kind == DynamicToolKind.BidirectionalText)
                Case(t.Id + " reverse", () => !string.IsNullOrWhiteSpace(t.ReverseTextFunc!(t.TextFunc!(t.DefaultInput))));
        }

        // Rotations, base aliases and large signed integers cover the merged legacy pages.
        // 通过旋转密码、历史别名和大整数回环覆盖整合后的旧工具。
        Case("legacy shift", () => Pair("text-caesar", "Hello!", "13") == "Uryyb!");
        Case("old converter IDs", () => ToolIds.Canonical("math-base-any") == "number-base"
            && ToolIds.Canonical("text-from-hex") == "text-to-hex" && ToolIds.Canonical("cipher-rot13") == "text-caesar");
        foreach (var number in new BigInteger[] { 0, -1, 255, BigInteger.Pow(2, 257) + 1234, -BigInteger.Pow(7, 103) })
            for (int radix = 2; radix <= 36; radix++)
                Case($"radix {radix}: {number}", () => NumberBaseConverter.Parse(NumberBaseConverter.Format(number, radix), radix) == number);
        Rejects("radix 1", () => NumberBaseConverter.Format(9, 1));
        Rejects("radix 37", () => NumberBaseConverter.Parse("0", 37).ToString());
        Rejects("bad digit", () => NumberBaseConverter.Parse("12", 2).ToString());
        Includes("box", () => Formula("geo-box", 3, 4, 12), "体积: 144", "对角线: 13");
        Includes("rotation", () => Formula("geo-rotate", 2, 1, 1, 1, 90), "X′: 1", "Y′: 2");
        Rejects("invalid annulus", () => Formula("geo-annulus", 4, 5));
        Rejects("argument count", () => Formula("geo-box", 3, 4));
        Rejects("nonfinite", () => Formula("geo-box", 1, double.NaN, 2));
        Includes("concert pitch", () => Formula("music-pitch", 440, 440), "MIDI 69", "音分: 0");
        Includes("latency", () => Formula("audio-latency", 480, 48000), "单程 (ms): 10", "往返 (ms): 20");
        Rejects("fractional frames", () => Formula("audio-latency", 1.5, 48000));
        Includes("shutter", () => Formula("video-shutter", 25, 180), "曝光 (ms): 20", "快门分母: 50");
        Includes("SRT rollover", () => Pair("video-shift-srt", "1\n00:00:59,950 --> 00:01:02,000\nHello", "100"),
            "00:01:00,050 --> 00:01:02,100", "Hello");
        Rejects("shutter > 360", () => Formula("video-shutter", 30, 361));
        Includes("resistors", () => Text("ee-resistors", "100,100"), "串联 Ω: 200", "并联 Ω: 50");
        Rejects("zero resistor", () => Text("ee-resistors", "0,10"));
        Includes("heat", () => Formula("sci-heat", 2, 4200, 10, 1000), "热量 (kJ): 84", "时长 (s): 84");
        Includes("beats", () => Formula("sci-beats", 442, 440), "拍频 (Hz): 2", "周期 (s): 0.5");
        Includes("cent allocation", () => Pair("budget-weights", "1 1 1", "0.05"), "1: 0.02\n2: 0.02\n3: 0.01");
        Includes("fixed plus usage", () => Pair("budget-meter", "1 1\n1 3", "120,40"), "1\t1\t20.00\t20.00\t40.00", "2\t3\t20.00\t60.00\t80.00");
        Rejects("standing > total", () => Pair("budget-meter", "1 2", "10,11"));
        Rejects("budget overshoot", () => Pair("budget-plan", "A 33\nB 68", "1000"));
        Includes("EOQ", () => Formula("ops-eoq", 12000, 80, 12), "理论批量: 400");
        Rejects("unstable queue", () => Formula("ops-queue", 10, 10));
        Includes("runoff", () => Formula("home-rain", 80, 15, 80, 500), "960", "460");
        Rejects("bloom amount", () => Formula("home-coffee", 10, 15, 160, 2));
        Includes("Excel leap bug", () => Text("date-excel", "60"), "1900-02-29", "虚构");
        Includes("Excel after leap bug", () => Text("date-excel", "61.5"), "1900-03-01 12:00:00");
        Includes("last February Thursday", () => Formula("date-nth", 2024, 4, -1), "2024-02-29");
        Rejects("zero weekday index", () => Formula("date-nth", 2024, 3, 0));
        Includes("ordinary least squares", () => Text("stat-regression", "1,3\n2,5\n3,7"), "斜率: 2", "截距: 1", "R²: 1");
        Includes("quantile", () => Pair("stat-quantile", "1 3 5 7", "25 50"), "P25: 2.5", "P50: 4");
        Rejects("constant x", () => Text("stat-regression", "1,1\n1,2\n1,3"));
        Includes("binomial", () => Formula("prob-binomial", 2, 0.5, 1), "P(X=k): 0.5", "P(X≤k): 0.75", "P(X≥k): 0.75");
        Includes("degenerate event", () => Formula("prob-binomial", 10, 1, 10), "P(X=k): 1");
        Rejects("impossible evidence", () => Formula("prob-bayes", 0.4, 0, 0));
        Includes("CRT", () => Text("alg-crt", "2 3\n3 5\n2 7"), "23 (mod 105)");
        Includes("noncoprime CRT", () => Text("alg-crt", "1 4\n3 6"), "9 (mod 12)");
        Includes("incompatible CRT", () => Text("alg-crt", "0 2\n1 4"), "无解");
        Includes("totient", () => Formula("alg-totient", 36), "φ(n): 12");
        Includes("CIELAB", () => Text("design-deltae", "#321ABC #321ABC"), "ΔE76: 0");
        Includes("linear light", () => Pair("design-gradient", "#000000 #FFFFFF", "3").ToUpperInvariant(), "#BCBCBC");
        Rejects("negative radius", () => Formula("design-arc", -2, 1, 25));

        // Bodies contain quotes, nulls, emoji and separators deliberately.
        // 用引号、空值、表情符号及分隔符覆盖普通 ASCII 示例遗漏的情况。
        Includes("CSV quoting", () => Text("table-transpose", "key,value\na,\"x,y\"\nb,\"p\"\"q\""), "value,\"x,y\",\"p\"\"q\"");
        Includes("CSV multiline", () => Pair("table-filter", "id,note\n1,\"one\ntwo\"\n2,other", "note=two"), "\"one\ntwo\"");
        Includes("pivot", () => Text("table-pivot", "team,item,count\nA,x,1\nA,x,3\nB,y,5"), "team,x,y\nA,4,0\nB,0,5");
        Includes("as-of boundary", () => Pair("table-asof", "date\n2026-01-01\n2026-01-06\n2026-01-07",
            "day,price\n2026-01-07,9\n2026-01-03,6"), "2026-01-01,\"\",\"\"", "2026-01-06,2026-01-03,6", "2026-01-07,2026-01-07,9");
        Includes("template injection", () => Pair("table-template", "a,b\n{b},B", "{a}"), "{b}");
        Includes("escaping", () => Text("table-html", "label\n<script>"), "&lt;script&gt;");
        Rejects("duplicate lookups", () => Pair("table-join", "id\n1", "id,value\n1,A\n1,B"));
        Rejects("short CSV", () => Text("table-transpose", "x,y,z\n1,2"));
        Includes("decomposed accents", () => Pair("text-anagram", "é Cat", "taCe\u0301"), "字符组成相同");
        Includes("emoji chunks", () => Pair("text-segment-bytes", "👩‍💻A", "11"), "👩‍💻\nA");
        Rejects("split emoji", () => Pair("text-segment-bytes", "👩‍💻", "10"));
        Includes("natural order", () => Text("text-natural-order", "z100\nz2\nz10"), "z2\nz10\nz100");
        Includes("mixed", () => Text("text-cjk-spacing", "电脑RAM有32GB。"), "电脑 RAM 有 32GB。");
        Includes("CJK punctuation", () => Text("text-sentences", "3.14。好了？！"), "3.14。\n好了？！");
        Rejects("user input bound", () => Text("text-palindrome", new string('a', 65537)));
        JsonEqual("JSON pointer", () => Pair("json-pointer", """{"a/b":{"~":[null,4]}}""", "/a~1b/~0/1"), "4");
        JsonEqual("merge null", () => Pair("json-merge", """{"x":{"a":1,"b":2}}""", """{"x":{"a":null,"c":3}}"""), """{"x":{"b":2,"c":3}}""");
        JsonEqual("prune", () => Text("json-prune", """{"a":null,"b":0,"c":false,"d":[null,""]}"""), """{"b":0,"c":false,"d":[null,""]}""");
        foreach ((string oldValue, string newValue) in new[]
        {
            ("""{"a":1}""","""{"a":2,"b":null}"""), ("[1,2]","[2,1]"), ("null","true"),
            ("""{"a/b":{"~":5}}""","""{"a/b":{"~":7}}"""), ("""{"a":null}""","{}")
        })
            JsonEqual("diff/apply: " + oldValue, () => Pair("json-apply", oldValue, Pair("json-diff", oldValue, newValue)), newValue);
        const string array = """[{"id":1,"s":null},{"id":2,"s":"雪"}]""";
        JsonEqual("column rotation", () => Decode("json-columnar", Text("json-columnar", array)), array);
        Includes("duplicate key detection", () => Text("json-duplicate-keys", """{"a":{"x":2,"x":5}}"""), "/a/x");
        Rejects("JSON duplicate", () => Text("json-sort-keys", """{"a":1,"a":1}"""));
        Rejects("pointer leading zero", () => Pair("json-pointer", "[1]", "/00"));
        Rejects("patch missing", () => Pair("json-apply", "{}", """[{"op":"remove","path":"/a"}]"""));
        Rejects("name conflict", () => Pair("json-rename", """{"x":1,"y":2}""", """{"x":"y"}"""));
        Includes("fence isolation", () => Pair("doc-md-shift", "# Title\n~~~\n## unchanged\n~~~", "2"), "### Title\n~~~\n## unchanged");
        Includes("page exclusions", () => Pair("doc-page-range", "1-4,7-,!8", "9"), "1,2,3,4,7,9");
        Includes("lyrics timing", () => Pair("doc-lrc", "[00:59.55]one\n[01:01.100]two", "2"), "00:00:59,550 --> 00:01:01,100", "00:01:03,100");
        Rejects("DTD disallowed", () => Text("doc-xml-outline", "<!DOCTYPE root [<!ENTITY e 'text'>]><root>&e;</root>"));
        Rejects("bad heading", () => Pair("doc-md-shift", "###### End", "1"));
        Includes("relative path", () => Pair("dev-relative", "/a/b/c", "/a/d/./e/../f"), "../../d/f");
        Includes("CSS priority", () => Text("dev-css-weight", "#menu .active > a:hover"), "(1, 2, 1)");
        Includes("varint known value", () => Text("dev-varint", "300"), "AC 02");
        Rejects("varint truncation", () => Decode("dev-varint", "80"));
        Rejects("varint overlong", () => Decode("dev-varint", "80 00"));
        Includes("signed integer", () => Pair("dev-sign", "-2", "16"), "65534", "FEFF", "FFFE");
        Includes("layout", () => Pair("dev-layout", "1 1\n4 4\n2 2", "8"), "大小: 12 B", "填充: 5 B");
        Includes("LRU", () => Pair("dev-lru", "A B A C A", "2"), "命中: 2", "淘汰: 1");
        const string source = "👨‍💻👨‍💻 café 你你你\n:🚆";
        Case("RLE scalars", () => Decode("dev-rle", Text("dev-rle", source)) == source);
        Rejects("RLE output bound", () => Decode("dev-rle", "50000:1F600"));
        Rejects("invalid patch", () => Text("dev-patch-size", "@@ -1 +1 @@\n-old"));
        Includes("Dijkstra", () => Pair("algo-path", "A B 8\nA C 2\nC B 3", "A B"), "权重: 5", "A → C → B");
        Rejects("negative edge", () => Pair("algo-path", "A B -1", "A B"));
        Includes("Kruskal", () => Text("algo-mst", "a b 3\nb c 1\nc a 1"), "总成本: 2");
        Includes("cycle detection", () => Text("algo-order", "A B\nB A"), "成环");
        Includes("maximum matching", () => Text("algo-matching", "A 1\nA 2\nB 1"), "配对数: 2");
        Includes("critical path", () => Text("algo-critical", "A 2\nB 4 A\nC 5 A\nD 1 C B"), "工期: 8", "A → C → D");
        Includes("grid path", () => Text("algo-grid", "S#E\n..."), "步数: 4");
        Includes("LIS with duplicates", () => Text("algo-lis", "1 1 2 2 3 3"), "长度: 3");
        Includes("all negative", () => Text("algo-kadane", "-5 -2 -6"), "总和: -2", "区间: 2–2");
        Includes("knapsack", () => Pair("algo-knapsack", "A 3 4\nB 4 5\nC 2 3", "6"), "价值: 8", "B, C");
        Includes("weighted events", () => Text("algo-weighted-time", "A 0 3 4\nB 1 5 7\nC 3 6 5"), "价值: 9", "A, C");
        Includes("matrix ordering", () => Text("algo-chain", "30 35 15 5 10 20 25"), "15125");
        Includes("queens", () => Formula("algo-queens", 8), "解数: 92");
        Includes("sudoku", () => Text("algo-sudoku", catalog["algo-sudoku"].DefaultInput), "534678912", "345286179");
        Rejects("sudoku duplicate", () => Text("algo-sudoku", new string('1', 9) + "\n" + string.Join('\n', Enumerable.Repeat("000000000", 8))));
        return checks;
    }
}
