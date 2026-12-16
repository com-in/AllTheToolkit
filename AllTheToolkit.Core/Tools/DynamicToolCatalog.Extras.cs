using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AllTheToolkit.Core.Tools;

public static partial class DynamicToolCatalog
{
    private static void AddTextAndCipherTools(List<DynamicToolSpec> list)
    {
        void AddText(string id, string cat, string glyph, string en, string zh, string descEn, string descZh, string sample, Func<string, string> fn)
        {
            list.Add(new DynamicToolSpec
            {
                Id = id,
                Category = cat,
                Glyph = glyph,
                NameEn = en,
                NameZh = zh,
                DescEn = descEn,
                DescZh = descZh,
                Kind = DynamicToolKind.TextTransform,
                DefaultInput = sample,
                TextFunc = fn
            });
        }

        AddText("cipher-rot47", "Text", "\uE72E", "ROT47 Cipher", "ROT47 编解码", "Rotate printable ASCII characters by 47", "将可打印 ASCII 字符偏移 47 位", "AllTheToolkit 2026!",
            t => new string(t.Select(c => c is >= '!' and <= '~' ? (char)('!' + (c - '!' + 47) % 94) : c).ToArray()));

        AddText("cipher-atbash", "Text", "\uE72E", "Atbash Cipher", "阿特巴希密码", "Mirror A-Z to Z-A", "将 A-Z 镜像映射为 Z-A", "Hello World",
            t => new string(t.Select(c => c is >= 'A' and <= 'Z' ? (char)('Z' - (c - 'A')) : c is >= 'a' and <= 'z' ? (char)('z' - (c - 'a')) : c).ToArray()));

        AddText("text-reverse", "Text", "\uE8D2", "Reverse Text", "文本反转", "Reverse all characters", "将文本按字符倒序排列", "AllTheToolkit",
            t => new string(t.Reverse().ToArray()));

        AddText("text-slugify", "Text", "\uE8D2", "Slugify", "生成 URL Slug", "Convert text to URL-friendly slug", "将标题转换为 URL 友好的短横线格式", "Hello, World! 2026",
            t => Regex.Replace(t.ToLowerInvariant().Trim(), @"[^a-z0-9]+", "-").Trim('-'));

        AddText("text-strip-html", "Text", "\uE8D2", "Strip HTML Tags", "移除 HTML 标签", "Remove all HTML/XML tags", "提取纯文本并移除 HTML 标签", "<p>Hello <b>World</b>!</p>",
            t => Regex.Replace(t, "<.*?>", ""));

        AddText("text-extract-emails", "Text", "\uE8D2", "Extract Emails", "提取邮箱地址", "Find all email addresses", "提取文本中的所有电子邮箱", "Contact a@b.com or c@d.org",
            t => string.Join(Environment.NewLine, Regex.Matches(t, @"[\w.+-]+@[\w-]+\.[\w.-]+").Select(m => m.Value).Distinct()));

        AddText("text-extract-urls", "Text", "\uE8D2", "Extract URLs", "提取网址链接", "Find all HTTP/HTTPS links", "提取文本中的所有 HTTP/HTTPS 链接", "Visit https://example.com and http://test.org",
            t => string.Join(Environment.NewLine, Regex.Matches(t, @"https?://[^\s<>""']+").Select(m => m.Value).Distinct()));

        AddText("text-extract-ips", "Text", "\uE8D2", "Extract IPv4 Addresses", "提取 IPv4 地址", "Find all IPv4 addresses", "提取文本中的所有 IPv4 地址", "Servers: 192.168.1.1 and 10.0.0.5",
            t => string.Join(Environment.NewLine, Regex.Matches(t, @"\b(?:\d{1,3}\.){3}\d{1,3}\b").Select(m => m.Value).Distinct()));

        AddText("text-word-freq", "Text", "\uE8D2", "Word Frequency", "词频统计", "Count occurrences of each word", "统计每个单词出现的次数", "apple banana apple cherry apple",
            t => string.Join(Environment.NewLine, Regex.Matches(t.ToLowerInvariant(), @"[\p{L}\p{N}]+").Select(m => m.Value).GroupBy(w => w).OrderByDescending(g => g.Count()).Select(g => $"{g.Key}: {g.Count()}")));

        AddText("text-char-freq", "Text", "\uE8D2", "Character Frequency", "字符频率统计", "Count occurrences of each character", "统计每个字符出现的次数", "AllTheToolkit",
            t => string.Join(Environment.NewLine, t.Where(c => !char.IsWhiteSpace(c)).GroupBy(c => c).OrderByDescending(g => g.Count()).Select(g => $"'{g.Key}': {g.Count()}")));

        // Treat decode as a direction, not another tool. Reject malformed UTF-8 instead of losing bytes.
        // 解码是同一工具的反向操作；遇到非法 UTF-8 直接报错，避免静默丢失数据。
        var bytes = new Catalog.ToolSet(list, "Developer", "\uE8C1");
        var utf8 = new UTF8Encoding(false, true);
        bytes.Codec("text-to-binary", "Binary ⇄ UTF-8", "二进制 ⇄ 文本",
            "Encode or decode space-separated 8-bit groups", "使用空格分隔的八位二进制字节编解码", "Hi",
            t => string.Join(' ', utf8.GetBytes(t).Select(b => Convert.ToString(b, 2).PadLeft(8, '0'))),
            t => utf8.GetString(t.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(s => Convert.ToByte(s, 2)).ToArray()));
        bytes.Codec("text-to-hex", "Hex ⇄ UTF-8", "十六进制 ⇄ 文本",
            "Encode or decode UTF-8 bytes in hexadecimal", "以十六进制格式编解码 UTF-8 字节", "Hello",
            t => Convert.ToHexString(utf8.GetBytes(t)),
            t => utf8.GetString(Convert.FromHexString(Regex.Replace(t, @"\s+", ""))));
        bytes.Codec("text-to-unicode", "Unicode escapes", "Unicode 转义与还原",
            "Escape non-ASCII text and literal backslashes", "转义非 ASCII 字符及反斜杠，或还原文本", "你好 Hello",
            t => string.Concat(t.Select(c => c > 127 || c == '\\' ? $"\\u{(int)c:X4}" : c.ToString())),
            t => Regex.Replace(t, @"\\u([0-9A-Fa-f]{4})", m => ((char)Convert.ToInt32(m.Groups[1].Value, 16)).ToString()));

        AddText("text-json-escape", "Developer", "\uE943", "JSON String Escape", "JSON 字符串转义", "Escape text for JSON string literals", "转义为合法的 JSON 字符串", "Line 1\n\"Quoted\"",
            t => JsonSerializer.Serialize(t, ToolJsonContext.Default.String));

        AddText("text-nato", "Text", "\uE8BD", "NATO Phonetic Alphabet", "北约音标字母", "Spell text using NATO phonetics", "将字母转换为北约无线电音标", "SOS 123",
            ToNato);

        new Catalog.ToolSet(list, "Text", "\uE8D2").Codec("text-full-to-half",
            "Fullwidth ⇄ Halfwidth", "全角 ⇄ 半角", "Change the width of ASCII text", "切换 ASCII 字母、数字、标点和空格的宽度", "ＡＢＣ１２３！",
            t => new string(t.Select(c => c == '\u3000' ? ' ' : c is >= '\uFF01' and <= '\uFF5E' ? (char)(c - 0xFEE0) : c).ToArray()),
            t => new string(t.Select(c => c == ' ' ? '\u3000' : c is >= '!' and <= '~' ? (char)(c + 0xFEE0) : c).ToArray()),
            "Halfwidth", "转半角", "Fullwidth", "转全角");
    }

    private static void AddMathScienceFinanceTools(List<DynamicToolSpec> list)
    {
        void AddCalc(string id, string cat, string glyph, string en, string zh, string descEn, string descZh, FormulaField[] fields, Func<double[], string> fn)
        {
            list.Add(new DynamicToolSpec
            {
                Id = id,
                Category = cat,
                Glyph = glyph,
                NameEn = en,
                NameZh = zh,
                DescEn = descEn,
                DescZh = descZh,
                Kind = DynamicToolKind.FormulaCalculator,
                Fields = fields,
                FormulaFunc = fn
            });
        }

        AddCalc("math-circle", "Math", "\uE8EF", "Circle Calculator", "圆面积与周长", "Area & circumference from radius", "根据半径计算圆的面积与周长",
            new[] { new FormulaField("Radius (r)", "半径 (r)", 5) },
            a => $"Area: {Math.PI * a[0] * a[0]:G10}\nCircumference: {2 * Math.PI * a[0]:G10}\nDiameter: {2 * a[0]:G10}");

        AddCalc("math-rect", "Math", "\uE8EF", "Rectangle Calculator", "矩形面积与周长", "Area, perimeter & diagonal", "计算矩形的面积、周长与对角线",
            new[] { new FormulaField("Width", "宽度", 10), new FormulaField("Height", "高度", 6) },
            a => $"Area: {a[0] * a[1]:G10}\nPerimeter: {2 * (a[0] + a[1]):G10}\nDiagonal: {Math.Sqrt(a[0] * a[0] + a[1] * a[1]):G10}");

        AddCalc("math-sphere", "Math", "\uE8EF", "Sphere Calculator", "球体体积与表面积", "Volume & surface area from radius", "根据半径计算球体体积与表面积",
            new[] { new FormulaField("Radius (r)", "半径 (r)", 5) },
            a => $"Volume: {4.0 / 3.0 * Math.PI * Math.Pow(a[0], 3):G10}\nSurface Area: {4 * Math.PI * a[0] * a[0]:G10}");

        AddCalc("math-quadratic", "Math", "\uE8EF", "Quadratic Equation", "一元二次方程求解", "Solve ax² + bx + c = 0", "求解 ax² + bx + c = 0 的根",
            new[] { new FormulaField("a", "a", 1), new FormulaField("b", "b", -5), new FormulaField("c", "c", 6) },
            a =>
            {
                double d = a[1] * a[1] - 4 * a[0] * a[2];
                if (Math.Abs(a[0]) < 1e-12) return "a cannot be 0";
                if (d < 0) return $"Discriminant Δ = {d:G8} (< 0, complex roots)";
                double r1 = (-a[1] + Math.Sqrt(d)) / (2 * a[0]);
                double r2 = (-a[1] - Math.Sqrt(d)) / (2 * a[0]);
                return $"Δ = {d:G8}\nx₁ = {r1:G10}\nx₂ = {r2:G10}";
            });

        AddCalc("fin-percent-change", "Planning", "\uE8EF", "Percentage Change", "百分比变化", "Change from old value to new value", "计算两个数值间的涨跌百分比",
            new[] { new FormulaField("Old value", "原数值", 100), new FormulaField("New value", "新数值", 125) },
            a => a[0] == 0 ? "Old value cannot be 0" : $"Change: {(a[1] - a[0]) / a[0] * 100:+0.##;-0.##;0}%\nDifference: {a[1] - a[0]:G10}");

        AddCalc("fin-discount", "Planning", "\uE8EF", "Discount Calculator", "折扣计算器", "Final price after discount %", "计算折后价与节省金额",
            new[] { new FormulaField("Original price", "原价", 299), new FormulaField("Discount (%)", "折扣 (%)", 20) },
            a => $"Final Price: {a[0] * (1 - a[1] / 100):F2}\nYou Save: {a[0] * a[1] / 100:F2}");

        AddCalc("fin-compound", "Planning", "\uE8EF", "Compound Interest", "复利计算器", "Future value with annual compounding", "计算按年复利的终值与利息",
            new[] { new FormulaField("Principal", "本金", 10000), new FormulaField("Annual rate (%)", "年利率 (%)", 5), new FormulaField("Years", "年限", 10) },
            a => { double fv = a[0] * Math.Pow(1 + a[1] / 100, a[2]); return $"Future Value: {fv:F2}\nTotal Interest: {fv - a[0]:F2}"; });

        AddCalc("fin-loan", "Planning", "\uE8EF", "Loan Monthly Payment", "等额本息月供", "Monthly EMI for a fixed-rate loan", "计算固定利率贷款的每月还款额",
            new[] { new FormulaField("Loan amount", "贷款总额", 500000), new FormulaField("Annual rate (%)", "年利率 (%)", 3.5), new FormulaField("Years", "贷款年限", 30) },
            a =>
            {
                double r = a[1] / 100 / 12;
                double n = a[2] * 12;
                double pmt = r == 0 ? a[0] / n : a[0] * r * Math.Pow(1 + r, n) / (Math.Pow(1 + r, n) - 1);
                return $"Monthly Payment: {pmt:F2}\nTotal Paid: {pmt * n:F2}\nTotal Interest: {pmt * n - a[0]:F2}";
            });

        AddCalc("health-bmi", "Daily", "\uE8EF", "BMI Calculator", "BMI 体质指数", "Body Mass Index from weight & height", "根据体重和身高计算 BMI",
            new[] { new FormulaField("Weight (kg)", "体重 (kg)", 70), new FormulaField("Height (cm)", "身高 (cm)", 175) },
            a => { double m = a[1] / 100; double bmi = a[0] / (m * m); return $"BMI: {bmi:F2}"; });

        AddCalc("phys-ohm", "Engineering", "\uE943", "Ohm's Law (V & P)", "欧姆定律计算", "Voltage & Power from Current and Resistance", "根据电流和电阻计算电压与功率",
            new[] { new FormulaField("Current I (A)", "电流 I (A)", 2), new FormulaField("Resistance R (Ω)", "电阻 R (Ω)", 10) },
            a => $"Voltage V = {a[0] * a[1]:G10} V\nPower P = {a[0] * a[0] * a[1]:G10} W");

        AddCalc("design-aspect", "Image", "\uEB9F", "Aspect Ratio Calculator", "宽高比计算", "Calculate simplified ratio", "计算像素宽高比",
            new[] { new FormulaField("Width", "宽度", 1920), new FormulaField("Height", "高度", 1080) },
            a => { long g = Gcd((long)Math.Max(1, a[0]), (long)Math.Max(1, a[1])); return $"Ratio: {(long)a[0] / g}:{(long)a[1] / g}\nDecimal: {a[0] / a[1]:F4}"; });

        AddCalc("design-ppi", "Image", "\uEB9F", "Screen PPI Calculator", "屏幕 PPI 计算", "Pixels per inch from resolution & diagonal", "根据分辨率和屏幕尺寸计算 PPI",
            new[] { new FormulaField("Width (px)", "宽度 (px)", 2560), new FormulaField("Height (px)", "高度 (px)", 1440), new FormulaField("Diagonal (in)", "尺寸 (英寸)", 27) },
            a => $"PPI: {Math.Sqrt(a[0] * a[0] + a[1] * a[1]) / a[2]:F2}");
    }

    private static void AddDevAndNetworkTools(List<DynamicToolSpec> list)
    {
        void AddGen(string id, string cat, string glyph, string en, string zh, string descEn, string descZh, Func<string> fn)
        {
            list.Add(new DynamicToolSpec
            {
                Id = id,
                Category = cat,
                Glyph = glyph,
                NameEn = en,
                NameZh = zh,
                DescEn = descEn,
                DescZh = descZh,
                Kind = DynamicToolKind.Generator,
                GenerateFunc = fn
            });
        }

        AddGen("gen-hex-color", "Converters", "\uE790", "Random Color", "随机颜色生成", "Generate random HEX & RGB colors", "随机生成 HEX 与 RGB 颜色",
            () => { byte r = (byte)Random.Shared.Next(256), g = (byte)Random.Shared.Next(256), b = (byte)Random.Shared.Next(256); return $"#{r:X2}{g:X2}{b:X2}\nrgb({r}, {g}, {b})"; });
        AddGen("gen-ipv4", "Network", "\uE774", "Random IPv4", "随机 IPv4 生成", "Generate random IPv4 addresses", "随机生成 IPv4 地址",
            () => string.Join(Environment.NewLine, Enumerable.Range(0, 5).Select(_ => $"{Random.Shared.Next(1, 255)}.{Random.Shared.Next(256)}.{Random.Shared.Next(256)}.{Random.Shared.Next(1, 255)}")));
        AddGen("gen-mac", "Network", "\uE774", "Random MAC Address", "随机 MAC 地址", "Generate random MAC addresses", "随机生成 MAC 地址",
            () => string.Join(Environment.NewLine, Enumerable.Range(0, 5).Select(_ => string.Join(':', Enumerable.Range(0, 6).Select(_ => Random.Shared.Next(256).ToString("X2"))))));
        AddGen("gen-token-32", "Developer", "\uE72E", "Random API Token (256-bit)", "随机 API 密钥 (256位)", "Cryptographically secure 256-bit hex token", "加密安全的 256 位十六进制密钥",
            () => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant());
        AddGen("gen-dice", "Daily", "\uE8EF", "Dice Roller (d6 / d20)", "掷骰子 (d6 / d20)", "Roll standard tabletop dice", "投掷常用桌游骰子",
            () => $"d6: {Random.Shared.Next(1, 7)}\nd20: {Random.Shared.Next(1, 21)}\nd100: {Random.Shared.Next(1, 101)}");
    }

    private static string ToNato(string text)
    {
        string[] nato = { "Alfa", "Bravo", "Charlie", "Delta", "Echo", "Foxtrot", "Golf", "Hotel", "India", "Juliett", "Kilo", "Lima", "Mike", "November", "Oscar", "Papa", "Quebec", "Romeo", "Sierra", "Tango", "Uniform", "Victor", "Whiskey", "X-ray", "Yankee", "Zulu" };
        return string.Join(' ', text.ToUpperInvariant().Select(c => c is >= 'A' and <= 'Z' ? nato[c - 'A'] : c == ' ' ? "/" : c.ToString()));
    }

    private static long Gcd(long a, long b)
    {
        while (b != 0) (a, b) = (b, a % b);
        return a;
    }
}
