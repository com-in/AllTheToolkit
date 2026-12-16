using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace AllTheToolkit.Core.Tools;

/// <summary>
/// 26 distinct tools across Text (10), Math/Finance/Science/Time (12) and Network (4).
/// 26 个独立工具：文本（10）、数学/金融/科学/时间（12）与网络（4）。
/// </summary>
public static partial class DynamicToolCatalog
{
    private static void AddBatchTextMathNetTools(List<DynamicToolSpec> list)
    {
        // ══════════ TEXT (10 tools) / 文本类（10 个）══════════

        // 15. Caesar Cipher (custom shift) / 凯撒密码（自定义偏移）
        list.Add(new DynamicToolSpec
        {
            Id = "text-caesar",
            Category = "Text",
            Glyph = "\uE72E",
            NameEn = "Caesar Cipher",
            NameZh = "凯撒密码",
            DescEn = "Encrypt or decrypt ASCII text with any shift (1–25)",
            DescZh = "使用任意偏移量（1–25）加解密英文字母",
            Kind = DynamicToolKind.TwoTextInput,
            ForwardModeEn = "Encrypt",
            ForwardModeZh = "加密",
            ReverseModeEn = "Decrypt",
            ReverseModeZh = "解密",
            InputLabelEn = "Text",
            InputLabelZh = "文本",
            Input2LabelEn = "Shift (integer)",
            Input2LabelZh = "偏移量（整数）",
            DefaultInput = "Hello AllTheToolkit!",
            DefaultInput2 = "3",
            TwoTextFunc = (t, k) => CaesarShift(t, int.TryParse(k.Trim(), out int s) ? s : 3),
            TwoTextReverseFunc = (t, k) => CaesarShift(t, -(int.TryParse(k.Trim(), out int s) ? s : 3))
        });

        // 16. Vigenère Cipher / 维吉尼亚密码
        list.Add(new DynamicToolSpec
        {
            Id = "text-vigenere",
            Category = "Text",
            Glyph = "\uE72E",
            NameEn = "Vigenère Cipher",
            NameZh = "维吉尼亚密码",
            DescEn = "Polyalphabetic substitution cipher using a keyword",
            DescZh = "使用关键词对英文文本进行维吉尼亚加密与解密",
            Kind = DynamicToolKind.TwoTextInput,
            ForwardModeEn = "Encrypt",
            ForwardModeZh = "加密",
            ReverseModeEn = "Decrypt",
            ReverseModeZh = "解密",
            InputLabelEn = "Text",
            InputLabelZh = "文本",
            Input2LabelEn = "Keyword",
            Input2LabelZh = "密钥词",
            DefaultInput = "Attack at dawn",
            DefaultInput2 = "TOOLKIT",
            TwoTextFunc = (t, k) => Vigenere(t, k, encrypt: true),
            TwoTextReverseFunc = (t, k) => Vigenere(t, k, encrypt: false)
        });

        // 17. Rail Fence Cipher / 栅栏密码
        list.Add(new DynamicToolSpec
        {
            Id = "text-railfence",
            Category = "Text",
            Glyph = "\uE72E",
            NameEn = "Rail Fence Cipher",
            NameZh = "栅栏密码",
            DescEn = "Zig-zag transposition cipher with configurable rails",
            DescZh = "可自定义栅栏行数的之字形换位加密与解密",
            Kind = DynamicToolKind.TwoTextInput,
            ForwardModeEn = "Encrypt",
            ForwardModeZh = "加密",
            ReverseModeEn = "Decrypt",
            ReverseModeZh = "解密",
            InputLabelEn = "Text",
            InputLabelZh = "文本",
            Input2LabelEn = "Rails (2–20)",
            Input2LabelZh = "栏数（2–20）",
            DefaultInput = "WEAREDISCOVEREDRUNATONCE",
            DefaultInput2 = "3",
            TwoTextFunc = (t, k) => RailFenceEncrypt(t, Math.Clamp(int.TryParse(k.Trim(), out int r) ? r : 3, 2, 20)),
            TwoTextReverseFunc = (t, k) => RailFenceDecrypt(t, Math.Clamp(int.TryParse(k.Trim(), out int r) ? r : 3, 2, 20))
        });

        // 18. Pig Latin Translator / 猪拉丁语转换
        list.Add(new DynamicToolSpec
        {
            Id = "text-piglatin",
            Category = "Text",
            Glyph = "\uE8BD",
            NameEn = "Pig Latin Translator",
            NameZh = "猪拉丁语转换",
            DescEn = "Translate English words into Pig Latin",
            DescZh = "将英文单词趣味转换为 Pig Latin",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Hello world from AllTheToolkit",
            TextFunc = ToPigLatin
        });

        // 19. Upside-Down Text / 倒立文字生成
        list.Add(new DynamicToolSpec
        {
            Id = "text-upsidedown",
            Category = "Text",
            Glyph = "\uE8D2",
            NameEn = "Upside-Down Text",
            NameZh = "倒立文字生成",
            DescEn = "Flip ASCII text upside down using Unicode characters",
            DescZh = "使用 Unicode 字符将英文与数字倒立翻转",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit 2026!",
            TextFunc = FlipUpsideDown
        });

        // 20. Palindrome, Anagram & Edit Distance Checker / 回文、变位词与编辑距离检测
        list.Add(new DynamicToolSpec
        {
            Id = "text-similarity",
            Category = "Text",
            Glyph = "\uE8D3",
            NameEn = "Anagram & Edit Distance",
            NameZh = "变位词与编辑距离",
            DescEn = "Check palindrome/anagram and compute Levenshtein edit distance",
            DescZh = "检测回文、变位词并计算两段文本的 Levenshtein 编辑距离",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Text A",
            InputLabelZh = "文本 A",
            Input2LabelEn = "Text B",
            Input2LabelZh = "文本 B",
            DefaultInput = "listen",
            DefaultInput2 = "silent",
            TwoTextFunc = AnalyzeSimilarity
        });

        // 21. Reading & Speaking Time Estimator / 阅读与演讲时长估算
        list.Add(new DynamicToolSpec
        {
            Id = "text-reading-time",
            Category = "Text",
            Glyph = "\uEC92",
            NameEn = "Reading & Speaking Time",
            NameZh = "阅读与演讲时长估算",
            DescEn = "Estimate silent reading and aloud speaking duration (EN + CJK)",
            DescZh = "统计中英文字数并估算默读与演讲所需时长",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit 是一个本地优先的桌面工具箱。Why should an offline operation require an internet connection?",
            TextFunc = EstimateReadingTime
        });

        // 22. CSV / TSV to Markdown Table / CSV/TSV 转 Markdown 表格
        list.Add(new DynamicToolSpec
        {
            Id = "doc-md-table",
            Category = "Documents",
            Glyph = "\uE8A5",
            NameEn = "CSV/TSV → Markdown Table",
            NameZh = "CSV/TSV 转 Markdown 表格",
            DescEn = "Convert pasted CSV or Excel/TSV rows into a Markdown table",
            DescZh = "将粘贴的 CSV 或表格数据转换为对齐的 Markdown 表格",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "Tool,Category,Offline\nJSON Formatter,Developer,Yes\nFFmpeg,Media,Yes",
            TextFunc = CsvToMarkdownTable
        });

        // 23. Character Code Point & UTF-8 Inspector / 字符编码与 UTF-8 字节检查器
        list.Add(new DynamicToolSpec
        {
            Id = "text-char-inspector",
            Category = "Developer",
            Glyph = "\uE8C1",
            NameEn = "Unicode & UTF-8 Inspector",
            NameZh = "字符 Unicode / UTF-8 解析",
            DescEn = "Inspect code points (U+XXXX), decimal, HTML entity and UTF-8 bytes",
            DescZh = "逐字符显示 Unicode 码点、十进制、HTML 实体与 UTF-8 字节",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "A中🚀",
            TextFunc = InspectCharacters
        });

        // 24. Line Prefix & Suffix Wrapper / 批量行前后缀添加器
        list.Add(new DynamicToolSpec
        {
            Id = "text-line-wrap",
            Category = "Text",
            Glyph = "\uE8FD",
            NameEn = "Line Prefix / Suffix",
            NameZh = "批量添加行前后缀",
            DescEn = "Wrap every line with custom prefix|suffix (separated by |)",
            DescZh = "为每行批量添加自定义前缀和后缀（格式：前缀|后缀）",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Lines",
            InputLabelZh = "多行文本",
            Input2LabelEn = "Prefix|Suffix",
            Input2LabelZh = "前缀|后缀",
            DefaultInput = "apple\nbanana\ncherry",
            DefaultInput2 = "- \"|\"",
            TwoTextFunc = WrapLinesPrefixSuffix
        });

        // ══════════ MATH / FINANCE / SCIENCE / TIME (12 tools) / 数学金融科学时间（12 个）══════════

        // 25. GCD & LCM Calculator / 最大公约数与最小公倍数
        list.Add(new DynamicToolSpec
        {
            Id = "math-gcd-lcm",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "GCD & LCM Calculator",
            NameZh = "最大公约数与最小公倍数",
            DescEn = "Compute Greatest Common Divisor, Least Common Multiple & coprime check",
            DescZh = "计算两个整数的最大公约数、最小公倍数及互质判定",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Integer A", "整数 A", 48), new FormulaField("Integer B", "整数 B", 180) },
            FormulaFunc = a =>
            {
                long x = Math.Abs((long)a[0]), y = Math.Abs((long)a[1]);
                if (x == 0 && y == 0) return "Both numbers cannot be 0.";
                long g = Gcd(x, y);
                BigInteger l = g == 0 ? 0 : (BigInteger)x / g * y;
                return $"GCD: {g}\nLCM: {l}\nCoprime (互质): {(g == 1 ? "Yes" : "No")}";
            }
        });

        // 26. Prime Checker & Factorization / 质数判定与质因数分解
        list.Add(new DynamicToolSpec
        {
            Id = "math-prime",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Prime Factorizer",
            NameZh = "质数判定与因数分解",
            DescEn = "Test primality, factorize integers and find the next prime",
            DescZh = "判断是否为质数、进行质因数分解并寻找下一个质数",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Positive integer", "正整数", 2026) },
            FormulaFunc = a => Factorize((long)a[0])
        });

        // 27. Permutations & Combinations / 排列组合与阶乘
        list.Add(new DynamicToolSpec
        {
            Id = "math-combinatorics",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Permutations & Combinations",
            NameZh = "排列组合 (nPr / nCr / n!)",
            DescEn = "Exact BigInteger n!, nPr and nCr",
            DescZh = "精确大整数计算 n!、排列数 nPr 与组合数 nCr",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("n (0–1000)", "n (0–1000)", 10), new FormulaField("r (0–n)", "r (0–n)", 3) },
            FormulaFunc = a =>
            {
                int n = Math.Clamp((int)a[0], 0, 1000);
                int r = Math.Clamp((int)a[1], 0, n);
                BigInteger npr = 1;
                for (int i = 0; i < r; i++) npr *= (n - i);
                BigInteger rFact = Factorial(r);
                BigInteger ncr = npr / rFact;
                string factStr = n <= 100 ? Factorial(n).ToString() : "(n > 100 omitted)";
                return $"P({n}, {r}) = {npr}\nC({n}, {r}) = {ncr}\n{n}! = {factStr}";
            }
        });

        // 28. Descriptive Statistics / 描述性统计计算
        list.Add(new DynamicToolSpec
        {
            Id = "math-stats",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Statistics Calculator",
            NameZh = "描述性统计计算",
            DescEn = "Mean, median, mode, variance, std dev, min, max from a list of numbers",
            DescZh = "输入一组数字，一键计算均值、中位数、众数、方差、标准差与极值",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "12, 15, 18, 22, 22, 25, 30, 42",
            TextFunc = ComputeStatistics
        });

        // 29. 2x2 Matrix Calculator / 2×2 矩阵计算器
        list.Add(new DynamicToolSpec
        {
            Id = "math-matrix2x2",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "2×2 Matrix Calculator",
            NameZh = "2×2 矩阵计算器",
            DescEn = "Determinant, trace, transpose and inverse matrix",
            DescZh = "计算 2×2 矩阵的行列式、迹、转置矩阵与逆矩阵",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("a11 (row 1, col 1)", "a11（第1行第1列）", 4),
                new FormulaField("a12 (row 1, col 2)", "a12（第1行第2列）", 7),
                new FormulaField("a21 (row 2, col 1)", "a21（第2行第1列）", 2),
                new FormulaField("a22 (row 2, col 2)", "a22（第2行第2列）", 6)
            },
            FormulaFunc = a =>
            {
                double det = a[0] * a[3] - a[1] * a[2];
                double trace = a[0] + a[3];
                string inv = Math.Abs(det) < 1e-12
                    ? "Singular (no inverse)"
                    : $"[ {a[3] / det:G6},  {-a[1] / det:G6} ]\n[ {-a[2] / det:G6},  {a[0] / det:G6} ]";
                return $"Determinant: {det:G10}\nTrace: {trace:G10}\n\nTranspose:\n[ {a[0]:G6},  {a[2]:G6} ]\n[ {a[1]:G6},  {a[3]:G6} ]\n\nInverse:\n{inv}";
            }
        });

        // 30. Date Difference & Workdays Calculator / 日期间隔与工作日计算
        list.Add(new DynamicToolSpec
        {
            Id = "time-date-diff",
            Category = "Converters",
            Glyph = "\uEC92",
            NameEn = "Date Difference & Age",
            NameZh = "日期间隔与工作日计算",
            DescEn = "Days, weeks, weekdays and years between two dates",
            DescZh = "计算两个日期之间的总天数、周数、工作日（不含周末）与小时数",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Start Date (YYYY-MM-DD)",
            InputLabelZh = "开始日期（YYYY-MM-DD）",
            Input2LabelEn = "End Date (YYYY-MM-DD)",
            Input2LabelZh = "结束日期（YYYY-MM-DD）",
            DefaultInput = "2026-01-01",
            DefaultInput2 = "2026-12-31",
            TwoTextFunc = ComputeDateDiff
        });

        // 31. World Time Converter (All major cities in ONE tool!) / 世界城市时区一览
        list.Add(new DynamicToolSpec
        {
            Id = "time-world-clock",
            Category = "Converters",
            Glyph = "\uEC92",
            NameEn = "World Time Converter",
            NameZh = "世界城市时间换算",
            DescEn = "Convert a UTC/local timestamp across 16 major global cities at once",
            DescZh = "输入任意时间，一次性查看全球 16 个主要城市的对应当地时间",
            Kind = DynamicToolKind.TextTransform,
            InputLabelEn = "Date/Time (local or with offset, e.g. 2026-12-16 16:00 +08:00)",
            InputLabelZh = "日期时间（本地时间或带时区偏移，如 2026-12-16 16:00 +08:00）",
            DefaultInput = "2026-12-16 16:00 +08:00",
            TextFunc = ConvertWorldTime
        });

        // 32. Tip & Bill Splitter / 小费与 AA 账单分摊
        list.Add(new DynamicToolSpec
        {
            Id = "fin-tip-split",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Tip & Bill Splitter",
            NameZh = "小费与 AA 分摊",
            DescEn = "Split a bill with optional tip across multiple people",
            DescZh = "计算含小费的总金额以及每人 AA 应付金额",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("Bill amount", "账单金额", 240),
                new FormulaField("Tip (%)", "小费比例 (%)", 15),
                new FormulaField("People", "分摊人数", 4)
            },
            FormulaFunc = a =>
            {
                double people = Math.Max(1, Math.Round(a[2]));
                double tip = a[0] * a[1] / 100.0;
                double total = a[0] + tip;
                return $"Tip: {tip:F2}\nTotal: {total:F2}\nPer Person ({people:0}): {total / people:F2}";
            }
        });

        // 33. ROI & CAGR Calculator / 投资回报率与年化复合增长率
        list.Add(new DynamicToolSpec
        {
            Id = "fin-cagr-roi",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "ROI & CAGR Calculator",
            NameZh = "ROI 与年化收益率 (CAGR)",
            DescEn = "Compute total ROI and Compound Annual Growth Rate",
            DescZh = "根据期初/期末金额与年数计算总回报率 ROI 与复合年化增长率 CAGR",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("Initial value", "期初投入", 10000),
                new FormulaField("Final value", "期末价值", 18500),
                new FormulaField("Years", "投资年数", 5)
            },
            FormulaFunc = a =>
            {
                if (a[0] <= 0 || a[2] <= 0) return "Initial value and years must be > 0.";
                double roi = (a[1] - a[0]) / a[0] * 100.0;
                double cagr = (Math.Pow(a[1] / a[0], 1.0 / a[2]) - 1.0) * 100.0;
                return $"Profit: {a[1] - a[0]:+0.00;-0.00;0.00}\nTotal ROI: {roi:+0.00;-0.00;0.00}%\nCAGR: {cagr:+0.00;-0.00;0.00}% / yr";
            }
        });

        // 34. BMR & Daily Calorie (TDEE) / 基础代谢与每日热量估算
        list.Add(new DynamicToolSpec
        {
            Id = "health-bmr-tdee",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "BMR & TDEE Calories",
            NameZh = "基础代谢 (BMR) 与热量消耗",
            DescEn = "Mifflin-St Jeor BMR and daily calorie needs by activity level",
            DescZh = "按 Mifflin-St Jeor 公式估算男女基础代谢率及各运动强度每日消耗",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("Weight (kg)", "体重 (kg)", 70),
                new FormulaField("Height (cm)", "身高 (cm)", 175),
                new FormulaField("Age (years)", "年龄", 28)
            },
            FormulaFunc = a =>
            {
                double male = 10 * a[0] + 6.25 * a[1] - 5 * a[2] + 5;
                double female = 10 * a[0] + 6.25 * a[1] - 5 * a[2] - 161;
                return $"BMR (Male / 男):   {male:0} kcal/day\n  Sedentary (×1.2): {male * 1.2:0} kcal\n  Moderate (×1.55): {male * 1.55:0} kcal\n\n" +
                       $"BMR (Female / 女): {female:0} kcal/day\n  Sedentary (×1.2): {female * 1.2:0} kcal\n  Moderate (×1.55): {female * 1.55:0} kcal";
            }
        });

        // 35. Running Pace & Race Split Calculator / 跑步配速与完赛预测
        list.Add(new DynamicToolSpec
        {
            Id = "health-running-pace",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Running Pace Calculator",
            NameZh = "跑步配速与完赛时间",
            DescEn = "Pace per km/mi, speed and 5K/10K/Half/Marathon finish times",
            DescZh = "根据距离和耗时计算每公里/英里配速及 5K/10K/半马/全马预计完赛时间",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("Distance (km)", "距离 (公里)", 10),
                new FormulaField("Time (minutes)", "用时 (分钟)", 50)
            },
            FormulaFunc = a =>
            {
                if (a[0] <= 0 || a[1] <= 0) return "Distance and time must be > 0.";
                double minPerKm = a[1] / a[0];
                double minPerMi = minPerKm * 1.609344;
                double kmh = a[0] / (a[1] / 60.0);
                static string Fmt(double mins) { var ts = TimeSpan.FromMinutes(mins); return ts.Hours > 0 ? $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}" : $"{ts.Minutes}:{ts.Seconds:D2}"; }
                return $"Pace: {Fmt(minPerKm)} /km  ({Fmt(minPerMi)} /mi)\nSpeed: {kmh:F2} km/h\n\nProjected Finish:\n  5K: {Fmt(minPerKm * 5)}\n  10K: {Fmt(minPerKm * 10)}\n  Half (21.1k): {Fmt(minPerKm * 21.0975)}\n  Full (42.2k): {Fmt(minPerKm * 42.195)}";
            }
        });

        // 36. Voltage Divider Calculator / 分压电路计算器
        list.Add(new DynamicToolSpec
        {
            Id = "phys-voltage-divider",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "Voltage Divider Calculator",
            NameZh = "电阻分压计算器",
            DescEn = "Compute Vout, current and resistor power dissipation",
            DescZh = "根据输入电压和 R1/R2 阻值计算分压输出电压、电流与功耗",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("Vin (V)", "输入电压 Vin (V)", 5),
                new FormulaField("R1 (Ω)", "上拉电阻 R1 (Ω)", 1000),
                new FormulaField("R2 (Ω)", "下拉电阻 R2 (Ω)", 2000)
            },
            FormulaFunc = a =>
            {
                double rTotal = a[1] + a[2];
                if (rTotal <= 0) return "R1 + R2 must be > 0.";
                double i = a[0] / rTotal;
                double vout = a[0] * (a[2] / rTotal);
                return $"Vout: {vout:G8} V\nCurrent I: {i * 1000:G6} mA\nPower (R1): {i * i * a[1] * 1000:G6} mW\nPower (R2): {i * i * a[2] * 1000:G6} mW";
            }
        });

        // ══════════ NETWORK (4 tools) / 网络类（4 个）══════════

        // 37. IP in CIDR Membership Checker / IP 网段归属检测
        list.Add(new DynamicToolSpec
        {
            Id = "net-cidr-contains",
            Category = "Network",
            Glyph = "\uE968",
            NameEn = "IP in CIDR Checker",
            NameZh = "IP 网段归属检测",
            DescEn = "Verify whether an IPv4 address belongs to a given CIDR subnet",
            DescZh = "检测指定 IPv4 地址是否位于给定 CIDR 子网范围内",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "CIDR Range (e.g. 192.168.1.0/24)",
            InputLabelZh = "CIDR 网段（如 192.168.1.0/24）",
            Input2LabelEn = "IPv4 Address",
            Input2LabelZh = "待检测 IPv4 地址",
            DefaultInput = "192.168.1.0/24",
            DefaultInput2 = "192.168.1.42",
            TwoTextFunc = CheckIpInCidr
        });

        // 38. MAC Address Formatter & EUI-64 / MAC 地址格式化与 EUI-64
        list.Add(new DynamicToolSpec
        {
            Id = "net-mac-format",
            Category = "Network",
            Glyph = "\uE774",
            NameEn = "MAC Address Formatter",
            NameZh = "MAC 地址格式化与 EUI-64",
            DescEn = "Normalize MAC address formats and compute IPv6 EUI-64 link-local",
            DescZh = "格式化 MAC 地址（冒号/短横/Cisco 点分）并推导 IPv6 EUI-64 地址",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "00:1A:2B:3C:4D:5E",
            TextFunc = FormatMacAddress
        });

        // 39. File Extension ⇄ MIME Type Lookup / 扩展名与 MIME 类型查询
        list.Add(new DynamicToolSpec
        {
            Id = "net-mime-lookup",
            Category = "Network",
            Glyph = "\uE946",
            NameEn = "MIME Type Lookup",
            NameZh = "MIME 类型查询",
            DescEn = "Search file extensions and corresponding HTTP Content-Type MIME types",
            DescZh = "按扩展名或关键词离线查询对应的 HTTP MIME 类型",
            Kind = DynamicToolKind.TextTransform,
            InputLabelEn = "Filter (e.g. json, png, video, pdf)",
            InputLabelZh = "筛选关键词（如 json、png、video、pdf）",
            DefaultInput = "json",
            TextFunc = LookupMimeTypes
        });

        // 40. Common TCP/UDP Port Reference / 常用端口速查表
        list.Add(new DynamicToolSpec
        {
            Id = "net-port-ref",
            Category = "Network",
            Glyph = "\uE946",
            NameEn = "Common Port Reference",
            NameZh = "常用端口速查表",
            DescEn = "Search well-known TCP/UDP ports (SSH, HTTP, DNS, SQL, Redis…)",
            DescZh = "离线搜索常见 TCP/UDP 端口号与服务说明（SSH、HTTP、MySQL、Redis 等）",
            Kind = DynamicToolKind.TextTransform,
            InputLabelEn = "Filter by port or service (leave empty for all)",
            InputLabelZh = "按端口号或服务名筛选（留空显示全部）",
            DefaultInput = "",
            TextFunc = LookupCommonPorts
        });
    }

    // ── Helper implementations / 工具算法实现 ──

    private static string CaesarShift(string text, int shift)
    {
        int s = ((shift % 26) + 26) % 26;
        return new string((text ?? "").Select(c =>
            c is >= 'A' and <= 'Z' ? (char)('A' + (c - 'A' + s) % 26) :
            c is >= 'a' and <= 'z' ? (char)('a' + (c - 'a' + s) % 26) : c).ToArray());
    }

    private static string Vigenere(string text, string key, bool encrypt)
    {
        string k = new string((key ?? "").ToUpperInvariant().Where(c => c is >= 'A' and <= 'Z').ToArray());
        if (k.Length == 0) return text;
        var sb = new StringBuilder(text.Length);
        int ki = 0;
        foreach (char c in text)
        {
            if (c is >= 'A' and <= 'Z' or >= 'a' and <= 'z')
            {
                int shift = k[ki++ % k.Length] - 'A';
                if (!encrypt) shift = 26 - shift;
                char baseCh = char.IsUpper(c) ? 'A' : 'a';
                sb.Append((char)(baseCh + (c - baseCh + shift) % 26));
            }
            else sb.Append(c);
        }
        return sb.ToString();
    }

    private static string RailFenceEncrypt(string text, int rails)
    {
        if (string.IsNullOrEmpty(text)) return "";
        var rows = Enumerable.Range(0, rails).Select(_ => new StringBuilder()).ToArray();
        int row = 0, dir = 1;
        foreach (char c in text)
        {
            rows[row].Append(c);
            if (row == 0) dir = 1;
            else if (row == rails - 1) dir = -1;
            row += dir;
        }
        return string.Concat(rows.Select(r => r.ToString()));
    }

    private static string RailFenceDecrypt(string text, int rails)
    {
        if (string.IsNullOrEmpty(text)) return "";
        int len = text.Length;
        int[] pattern = new int[len];
        int row = 0, dir = 1;
        for (int i = 0; i < len; i++)
        {
            pattern[i] = row;
            if (row == 0) dir = 1;
            else if (row == rails - 1) dir = -1;
            row += dir;
        }
        char[] output = new char[len];
        int idx = 0;
        for (int r = 0; r < rails; r++)
            for (int i = 0; i < len; i++)
                if (pattern[i] == r) output[i] = text[idx++];
        return new string(output);
    }

    private static string ToPigLatin(string text)
    {
        return Regex.Replace(text ?? "", @"[A-Za-z]+", m =>
        {
            string w = m.Value;
            int idx = 0;
            while (idx < w.Length && !"aeiouAEIOU".Contains(w[idx])) idx++;
            return idx == 0 ? w + "yay" : w[idx..] + w[..idx] + "ay";
        });
    }

    private static string FlipUpsideDown(string text)
    {
        const string normal = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.,?!'\"()[]{}";
        const string flipped = "ɐqɔpǝɟƃɥᴉɾʞlɯuodbɹsʇnʌʍxʎz∀qƆpƎℲפHIſʞ˥WNOԀQɹS┴∩ΛMX⅄Z0ƖᄅƐㄣϛ9ㄥ86˙'¿¡,„)(][}{";
        var sb = new StringBuilder(text.Length);
        for (int i = text.Length - 1; i >= 0; i--)
        {
            int idx = normal.IndexOf(text[i]);
            sb.Append(idx >= 0 && idx < flipped.Length ? flipped[idx] : text[i]);
        }
        return sb.ToString();
    }

    private static string AnalyzeSimilarity(string a, string b)
    {
        static string Norm(string s) => new(s.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
        string na = Norm(a ?? ""), nb = Norm(b ?? "");
        bool palA = na.Length > 0 && na.SequenceEqual(na.Reverse());
        bool palB = nb.Length > 0 && nb.SequenceEqual(nb.Reverse());
        bool anagram = na.Length == nb.Length && na.OrderBy(c => c).SequenceEqual(nb.OrderBy(c => c));

        int n = (a ?? "").Length, m = (b ?? "").Length;
        int[,] dp = new int[n + 1, m + 1];
        for (int i = 0; i <= n; i++) dp[i, 0] = i;
        for (int j = 0; j <= m; j++) dp[0, j] = j;
        for (int i = 1; i <= n; i++)
            for (int j = 1; j <= m; j++)
                dp[i, j] = Math.Min(Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1), dp[i - 1, j - 1] + (a![i - 1] == b![j - 1] ? 0 : 1));

        int dist = dp[n, m];
        double sim = Math.Max(n, m) == 0 ? 100 : (1.0 - (double)dist / Math.Max(n, m)) * 100;
        return $"Levenshtein Edit Distance: {dist}\nSimilarity: {sim:F1}%\nAnagram (变位词): {(anagram ? "Yes" : "No")}\nText A Palindrome (回文): {(palA ? "Yes" : "No")}\nText B Palindrome (回文): {(palB ? "Yes" : "No")}";
    }

    private static string EstimateReadingTime(string text)
    {
        int cjk = Regex.Matches(text ?? "", @"[\p{IsCJKUnifiedIdeographs}]").Count;
        int words = Regex.Matches(text ?? "", @"[A-Za-z0-9]+").Count;
        double readSec = (words / 220.0 + cjk / 400.0) * 60.0;
        double speakSec = (words / 130.0 + cjk / 220.0) * 60.0;
        return $"English words: {words}\nCJK characters: {cjk}\n\nSilent Reading (~220 wpm / 400 cpm): {Math.Ceiling(readSec)}s ({readSec / 60:F1} min)\nSpeaking Aloud (~130 wpm / 220 cpm): {Math.Ceiling(speakSec)}s ({speakSec / 60:F1} min)";
    }

    private static string CsvToMarkdownTable(string input)
    {
        var lines = (input ?? "").Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        if (lines.Length == 0) return "";
        char sep = lines[0].Contains('\t') ? '\t' : ',';
        var rows = lines.Select(l => l.Split(sep).Select(c => c.Trim()).ToArray()).ToList();
        int cols = rows.Max(r => r.Length);
        var sb = new StringBuilder();
        for (int r = 0; r < rows.Count; r++)
        {
            sb.Append('|');
            for (int c = 0; c < cols; c++)
                sb.Append(' ').Append(c < rows[r].Length ? rows[r][c] : "").Append(" |");
            sb.AppendLine();
            if (r == 0)
            {
                sb.Append('|');
                for (int c = 0; c < cols; c++) sb.Append(" --- |");
                sb.AppendLine();
            }
        }
        return sb.ToString().TrimEnd();
    }

    private static string InspectCharacters(string text)
    {
        var sb = new StringBuilder();
        foreach (Rune rune in (text ?? "").EnumerateRunes().Take(200))
        {
            byte[] utf8 = Encoding.UTF8.GetBytes(rune.ToString());
            string hexBytes = string.Join(' ', utf8.Select(b => b.ToString("X2")));
            sb.AppendLine($"'{rune}'  |  U+{rune.Value:X4}  |  Dec: {rune.Value}  |  HTML: &#{rune.Value};  |  UTF-8: {hexBytes}");
        }
        return sb.ToString().TrimEnd();
    }

    private static string WrapLinesPrefixSuffix(string text, string spec)
    {
        string[] parts = (spec ?? "").Split('|', 2);
        string pre = parts[0];
        string suf = parts.Length > 1 ? parts[1] : "";
        return string.Join(Environment.NewLine, (text ?? "").Replace("\r\n", "\n").Split('\n').Select(l => pre + l + suf));
    }

    private static string Factorize(long n)
    {
        if (n < 2) return $"{n} is neither prime nor composite.";
        var factors = new List<long>();
        long tmp = n;
        for (long d = 2; d * d <= tmp; d++)
            while (tmp % d == 0) { factors.Add(d); tmp /= d; }
        if (tmp > 1) factors.Add(tmp);

        bool isPrime = factors.Count == 1;
        long next = n + 1;
        while (!IsPrime(next)) next++;
        return $"Prime (质数): {(isPrime ? "Yes" : "No")}\nPrime Factors: {string.Join(" × ", factors)}\nNext Prime: {next}";
    }

    private static bool IsPrime(long n)
    {
        if (n < 2) return false;
        if (n % 2 == 0) return n == 2;
        for (long d = 3; d * d <= n; d += 2) if (n % d == 0) return false;
        return true;
    }

    private static BigInteger Factorial(int n)
    {
        BigInteger res = 1;
        for (int i = 2; i <= n; i++) res *= i;
        return res;
    }

    private static string ComputeStatistics(string input)
    {
        var nums = Regex.Matches(input ?? "", @"-?\d+(?:\.\d+)?")
            .Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture))
            .OrderBy(x => x)
            .ToArray();

        if (nums.Length == 0) return "No numbers found.";
        int n = nums.Length;
        double sum = nums.Sum();
        double mean = sum / n;
        double median = n % 2 == 1 ? nums[n / 2] : (nums[n / 2 - 1] + nums[n / 2]) / 2.0;
        double variance = nums.Sum(x => (x - mean) * (x - mean)) / n;
        var modeGroup = nums.GroupBy(x => x).OrderByDescending(g => g.Count()).First();
        return $"Count: {n}\nSum: {sum:G10}\nMean (均值): {mean:G10}\nMedian (中位数): {median:G10}\nMode (众数): {modeGroup.Key:G10} (×{modeGroup.Count()})\nMin: {nums[0]:G10}\nMax: {nums[^1]:G10}\nRange: {nums[^1] - nums[0]:G10}\nVariance: {variance:G10}\nStd Dev (标准差): {Math.Sqrt(variance):G10}";
    }

    private static string ComputeDateDiff(string startStr, string endStr)
    {
        if (!DateTime.TryParse(startStr, out var d1) || !DateTime.TryParse(endStr, out var d2))
            throw new FormatException("Use valid date format (e.g. 2026-01-01).");
        if (d1 > d2) (d1, d2) = (d2, d1);

        int days = (d2.Date - d1.Date).Days;
        int weekdays = 0;
        for (var cur = d1.Date; cur < d2.Date; cur = cur.AddDays(1))
            if (cur.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) weekdays++;

        return $"Total Days: {days:N0}\nWeeks: {days / 7} weeks, {days % 7} days\nWeekdays (工作日): {weekdays:N0}\nApprox Years: {days / 365.2425:F2}\nHours: {days * 24:N0}";
    }

    private static string ConvertWorldTime(string input)
    {
        if (!DateTimeOffset.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dto))
            throw new FormatException("Invalid date/time. Example: 2026-12-16 16:00 +08:00");

        var utc = dto.ToUniversalTime();
        var cities = new (string Label, double Offset)[]
        {
            ("UTC", 0), ("London", 0), ("Paris / Berlin", 1), ("Moscow", 3), ("Dubai", 4),
            ("Mumbai", 5.5), ("Bangkok", 7), ("Beijing / Singapore / HK", 8),
            ("Tokyo / Seoul", 9), ("Sydney", 10), ("Auckland", 12),
            ("New York (EST)", -5), ("Chicago (CST)", -6), ("Denver (MST)", -7), ("Los Angeles (PST)", -8)
        };

        var sb = new StringBuilder();
        foreach (var (label, off) in cities)
        {
            var local = utc.ToOffset(TimeSpan.FromHours(off));
            sb.AppendLine($"{label,-26} {local:yyyy-MM-dd HH:mm} (UTC{off:+0.#;-0.#;0})");
        }
        return sb.ToString().TrimEnd();
    }

    private static string CheckIpInCidr(string cidr, string ipStr)
    {
        string[] parts = (cidr ?? "").Trim().Split('/');
        if (parts.Length != 2 || !IPAddress.TryParse(parts[0], out var netIp) || netIp.AddressFamily != AddressFamily.InterNetwork || !int.TryParse(parts[1], out int prefix) || prefix is < 0 or > 32)
            throw new FormatException("Invalid CIDR (e.g. 192.168.1.0/24).");
        if (!IPAddress.TryParse((ipStr ?? "").Trim(), out var testIp) || testIp.AddressFamily != AddressFamily.InterNetwork)
            throw new FormatException("Invalid IPv4 address.");

        static uint ToU32(IPAddress ip) { byte[] b = ip.GetAddressBytes(); return ((uint)b[0] << 24) | ((uint)b[1] << 16) | ((uint)b[2] << 8) | b[3]; }
        uint mask = prefix == 0 ? 0u : uint.MaxValue << (32 - prefix);
        uint nNet = ToU32(netIp) & mask;
        uint tNet = ToU32(testIp) & mask;
        bool inside = nNet == tNet;

        return $"Match: {(inside ? "YES — IP is inside CIDR / 属于该网段" : "NO — IP is outside CIDR / 不属于该网段")}\n\n" +
               $"IP Binary:   {Convert.ToString(ToU32(testIp), 2).PadLeft(32, '0')}\n" +
               $"Mask Binary: {Convert.ToString(mask, 2).PadLeft(32, '0')}";
    }

    private static string FormatMacAddress(string input)
    {
        string hex = Regex.Replace(input ?? "", @"[^0-9A-Fa-f]", "").ToUpperInvariant();
        if (hex.Length != 12) throw new FormatException("MAC address must contain exactly 12 hex digits.");

        string colon = string.Join(':', Enumerable.Range(0, 6).Select(i => hex.Substring(i * 2, 2)));
        string dash = colon.Replace(':', '-');
        string cisco = $"{hex[0..4]}.{hex[4..8]}.{hex[8..12]}".ToLowerInvariant();

        byte b0 = (byte)(Convert.ToByte(hex[0..2], 16) ^ 0x02);
        string eui64 = $"fe80::{b0:x2}{hex[2..4].ToLowerInvariant()}:{hex[4..6].ToLowerInvariant()}ff:fe{hex[6..8].ToLowerInvariant()}:{hex[8..12].ToLowerInvariant()}";
        return $"Colon (Linux/macOS): {colon}\nHyphen (Windows):    {dash}\nCisco Dot:           {cisco}\nBare Hex:            {hex}\nIPv6 EUI-64:         {eui64}";
    }

    private static string LookupMimeTypes(string query)
    {
        var map = new (string Ext, string Mime)[]
        {
            (".html", "text/html"), (".css", "text/css"), (".js", "application/javascript"),
            (".json", "application/json"), (".xml", "application/xml"), (".txt", "text/plain"),
            (".csv", "text/csv"), (".md", "text/markdown"), (".pdf", "application/pdf"),
            (".png", "image/png"), (".jpg", "image/jpeg"), (".gif", "image/gif"),
            (".webp", "image/webp"), (".svg", "image/svg+xml"), (".ico", "image/x-icon"),
            (".mp3", "audio/mpeg"), (".wav", "audio/wav"), (".flac", "audio/flac"), (".ogg", "audio/ogg"),
            (".mp4", "video/mp4"), (".webm", "video/webm"), (".mkv", "video/x-matroska"),
            (".woff2", "font/woff2"), (".wasm", "application/wasm"), (".bin", "application/octet-stream"),
            (".zip", "application/zip"), (".tar", "application/x-tar"), (".gz", "application/gzip")
        };
        string q = (query ?? "").Trim();
        var matches = map.Where(m => q.Length == 0 || m.Ext.Contains(q, StringComparison.OrdinalIgnoreCase) || m.Mime.Contains(q, StringComparison.OrdinalIgnoreCase));
        return string.Join(Environment.NewLine, matches.Select(m => $"{m.Ext,-8} →  {m.Mime}"));
    }

    private static string LookupCommonPorts(string query)
    {
        var ports = new (string Port, string Proto, string Service)[]
        {
            ("20/21", "TCP", "FTP (File Transfer)"), ("22", "TCP", "SSH / SFTP"), ("23", "TCP", "Telnet"),
            ("25", "TCP", "SMTP (Mail)"), ("53", "TCP/UDP", "DNS"), ("67/68", "UDP", "DHCP"),
            ("80", "TCP", "HTTP"), ("110", "TCP", "POP3"), ("123", "UDP", "NTP (Time)"),
            ("143", "TCP", "IMAP"), ("443", "TCP/UDP", "HTTPS / QUIC"), ("445", "TCP", "SMB (Windows Share)"),
            ("465/587", "TCP", "SMTPS / Mail Submission"), ("993", "TCP", "IMAPS"), ("1433", "TCP", "Microsoft SQL Server"),
            ("1521", "TCP", "Oracle DB"), ("3000", "TCP", "Node / Dev Server"), ("3306", "TCP", "MySQL / MariaDB"),
            ("3389", "TCP/UDP", "RDP (Remote Desktop)"), ("5173", "TCP", "Vite Dev Server"), ("5432", "TCP", "PostgreSQL"),
            ("5672", "TCP", "RabbitMQ (AMQP)"), ("6379", "TCP", "Redis"), ("8080", "TCP", "HTTP Alternate / Proxy"),
            ("8443", "TCP", "HTTPS Alternate"), ("9090", "TCP", "Prometheus"), ("9200", "TCP", "Elasticsearch"),
            ("27017", "TCP", "MongoDB")
        };
        string q = (query ?? "").Trim();
        var matches = ports.Where(p => q.Length == 0 || p.Port.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Service.Contains(q, StringComparison.OrdinalIgnoreCase));
        return string.Join(Environment.NewLine, matches.Select(p => $"{p.Port,-10} {p.Proto,-8} {p.Service}"));
    }
}
