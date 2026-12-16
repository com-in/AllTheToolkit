using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AllTheToolkit.Core.Tools;

/// <summary>
/// Batch A of 100: 25 distinct developer, security, protocol and code-generation tools.
/// 100 工具批次 A：25 个独立的开发、安全、协议与代码生成工具。
/// </summary>
public static partial class DynamicToolCatalog
{
    private static void AddBatch100A(List<DynamicToolSpec> list)
    {
        // 1. Canonical Hex Dump Viewer / 经典十六进制转储视图
        list.Add(new DynamicToolSpec
        {
            Id = "dev-hex-dump",
            Category = "Developer",
            Glyph = "\uE8C1",
            NameEn = "Hex Dump Viewer",
            NameZh = "Hex Dump 十六进制视图",
            DescEn = "Format UTF-8 text as an offset + hex + ASCII dump",
            DescZh = "将文本格式化为经典偏移量 + 十六进制 + ASCII 对照视图",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit: Local-first desktop utilities!",
            TextFunc = FormatHexDump
        });

        // 2. Bitwise Operations Calculator / 位运算计算器
        list.Add(new DynamicToolSpec
        {
            Id = "dev-bitmask",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "Bitwise Calculator",
            NameZh = "位运算计算器",
            DescEn = "Compute AND, OR, XOR, NOT, shifts and popcount on two integers",
            DescZh = "计算两个整数的 AND、OR、XOR、NOT、移位与置位数（popcount）",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Integer A", "整数 A", 42), new FormulaField("Integer B", "整数 B", 27) },
            FormulaFunc = a =>
            {
                long x = (long)a[0], y = (long)a[1];
                return $"A (bin):      {Convert.ToString(x, 2)}\nB (bin):      {Convert.ToString(y, 2)}\n\n" +
                       $"A & B (AND):  {x & y}  (0x{x & y:X})\nA | B (OR):   {x | y}  (0x{x | y:X})\nA ^ B (XOR):  {x ^ y}  (0x{x ^ y:X})\n" +
                       $"~A (NOT):     {~x}\nA << 1:       {x << 1}\nA >> 1:       {x >> 1}\nPopCount(A):  {BitOperations.PopCount((ulong)x)}";
            }
        });

        // 3. IEEE 754 Float Inspector / IEEE 754 浮点数二进制解析
        list.Add(new DynamicToolSpec
        {
            Id = "dev-ieee754",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "IEEE 754 Float Inspector",
            NameZh = "IEEE 754 浮点数解析",
            DescEn = "Inspect sign, exponent and mantissa bits for float32 & float64",
            DescZh = "解析单精度 (float32) 与双精度 (float64) 的符号位、指数位和尾数位",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Decimal number", "十进制浮点数", 3.14159265) },
            FormulaFunc = a =>
            {
                float f32 = (float)a[0];
                uint u32 = BitConverter.SingleToUInt32Bits(f32);
                string b32 = Convert.ToString(u32, 2).PadLeft(32, '0');
                ulong u64 = BitConverter.DoubleToUInt64Bits(a[0]);
                string b64 = Convert.ToString((long)u64, 2).PadLeft(64, '0');
                return $"Float32 (0x{u32:X8}):\n  Sign:     {b32[0]}\n  Exponent: {b32[1..9]} (unbiased {((u32 >> 23) & 0xFF) - 127})\n  Mantissa: {b32[9..]}\n\n" +
                       $"Float64 (0x{u64:X16}):\n  Sign:     {b64[0]}\n  Exponent: {b64[1..12]} (unbiased {(int)((u64 >> 52) & 0x7FF) - 1023})\n  Mantissa: {b64[12..]}";
            }
        });

        // 4. ULID Generator / ULID 排序唯一标识生成器
        list.Add(new DynamicToolSpec
        {
            Id = "dev-ulid-gen",
            Category = "Developer",
            Glyph = "\uE8EC",
            NameEn = "ULID Generator",
            NameZh = "ULID 生成器",
            DescEn = "Generate 10 lexicographically sortable 26-char Crockford Base32 ULIDs",
            DescZh = "生成 10 个按时间可字典排序的 26 位 ULID",
            Kind = DynamicToolKind.Generator,
            GenerateFunc = () => string.Join(Environment.NewLine, Enumerable.Range(0, 10).Select(_ => GenerateUlid()))
        });

        // 5. NanoID Generator / NanoID 短唯一标识生成器
        list.Add(new DynamicToolSpec
        {
            Id = "dev-nanoid-gen",
            Category = "Developer",
            Glyph = "\uE8EC",
            NameEn = "NanoID Generator",
            NameZh = "NanoID 生成器",
            DescEn = "Generate 10 URL-safe cryptographically secure 21-char NanoIDs",
            DescZh = "生成 10 个 URL 安全、加密随机的 21 位 NanoID",
            Kind = DynamicToolKind.Generator,
            GenerateFunc = () => string.Join(Environment.NewLine, Enumerable.Range(0, 10).Select(_ => GenerateNanoId(21)))
        });

        // 6. MongoDB ObjectId Inspector / MongoDB ObjectId 解析与生成
        list.Add(new DynamicToolSpec
        {
            Id = "dev-objectid",
            Category = "Developer",
            Glyph = "\uE8EC",
            NameEn = "MongoDB ObjectId Inspector",
            NameZh = "MongoDB ObjectId 解析",
            DescEn = "Decode 24-hex ObjectId creation timestamp and structure",
            DescZh = "解析 24 位十六进制 ObjectId 的创建时间、随机段与计数器",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "67600000a1b2c3d4e5f60001",
            TextFunc = InspectObjectId
        });

        // 7. Snowflake ID Decoder / Twitter & Discord 雪花 ID 解析
        list.Add(new DynamicToolSpec
        {
            Id = "dev-snowflake",
            Category = "Developer",
            Glyph = "\uE8EC",
            NameEn = "Snowflake ID Decoder",
            NameZh = "雪花 ID (Snowflake) 解析",
            DescEn = "Decode 64-bit Twitter / Discord Snowflake IDs into timestamps and worker bits",
            DescZh = "解析 64 位 Twitter / Discord 雪花 ID 中的时间戳、机器位与序列号",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "175928847299117063",
            TextFunc = DecodeSnowflake
        });

        // 8. HTTP Basic Auth Header Generator / HTTP Basic 认证头生成
        list.Add(new DynamicToolSpec
        {
            Id = "dev-basic-auth",
            Category = "Developer",
            Glyph = "\uE72E",
            NameEn = "HTTP Basic Auth Generator",
            NameZh = "HTTP Basic Auth 生成",
            DescEn = "Generate Authorization: Basic header from username and password",
            DescZh = "根据用户名和密码生成 Authorization: Basic 请求头与 cURL 参数",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Username",
            InputLabelZh = "用户名",
            Input2LabelEn = "Password",
            Input2LabelZh = "密码",
            DefaultInput = "admin",
            DefaultInput2 = "s3cr3t!",
            TwoTextFunc = (u, p) =>
            {
                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{u}:{p}"));
                return $"Header:\nAuthorization: Basic {b64}\n\ncURL:\ncurl -H \"Authorization: Basic {b64}\" https://example.com";
            }
        });

        // 9. CSP Header Builder / 内容安全策略 (CSP) 响应头生成
        list.Add(new DynamicToolSpec
        {
            Id = "dev-csp-builder",
            Category = "Developer",
            Glyph = "\uE72E",
            NameEn = "CSP Header Builder",
            NameZh = "CSP 安全策略头生成",
            DescEn = "Build a Content-Security-Policy header from allowed script and image origins",
            DescZh = "根据允许的脚本与图片域名快速生成 Content-Security-Policy 响应头",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Allowed Script Origins (space-separated)",
            InputLabelZh = "允许的脚本源（空格分隔）",
            Input2LabelEn = "Allowed Image/Connect Origins",
            Input2LabelZh = "允许的图片/接口源（空格分隔）",
            DefaultInput = "'self' https://cdn.example.com",
            DefaultInput2 = "'self' data: https://api.example.com",
            TwoTextFunc = (scr, img) => $"Content-Security-Policy: default-src 'self'; script-src {scr.Trim()}; img-src {img.Trim()}; connect-src {img.Trim()}; object-src 'none'; frame-ancestors 'none'; base-uri 'self';"
        });

        // 10. CORS Headers Generator / CORS 跨域响应头生成
        list.Add(new DynamicToolSpec
        {
            Id = "dev-cors-headers",
            Category = "Developer",
            Glyph = "\uE774",
            NameEn = "CORS Headers Generator",
            NameZh = "CORS 跨域响应头生成",
            DescEn = "Generate Access-Control-Allow-* HTTP response headers",
            DescZh = "根据允许的源站与方法生成标准 CORS 响应头与 Nginx 配置",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Allowed Origin",
            InputLabelZh = "允许的源站 (Origin)",
            Input2LabelEn = "Allowed Methods",
            Input2LabelZh = "允许的方法 (Methods)",
            DefaultInput = "https://app.example.com",
            DefaultInput2 = "GET, POST, PUT, DELETE, OPTIONS",
            TwoTextFunc = (o, m) =>
                $"Access-Control-Allow-Origin: {o.Trim()}\nAccess-Control-Allow-Methods: {m.Trim()}\nAccess-Control-Allow-Headers: Content-Type, Authorization\nAccess-Control-Max-Age: 86400\n\n" +
                $"# Nginx:\nadd_header Access-Control-Allow-Origin \"{o.Trim()}\" always;\nadd_header Access-Control-Allow-Methods \"{m.Trim()}\" always;"
        });

        // 11. .gitignore Template Generator / .gitignore 模板生成
        list.Add(new DynamicToolSpec
        {
            Id = "dev-gitignore",
            Category = "Developer",
            Glyph = "\uE8A5",
            NameEn = ".gitignore Generator",
            NameZh = ".gitignore 模板生成",
            DescEn = "Combine .gitignore rules for dotnet, node, python, java, go, rust, macos, windows",
            DescZh = "输入技术栈关键词（dotnet/node/python/java/go/rust/macos/windows）合并生成 .gitignore",
            Kind = DynamicToolKind.TextTransform,
            InputLabelEn = "Stacks (comma or space separated)",
            InputLabelZh = "技术栈（逗号或空格分隔）",
            DefaultInput = "dotnet, node, windows, macos",
            TextFunc = GenerateGitignore
        });

        // 12. robots.txt Generator / robots.txt 生成器
        list.Add(new DynamicToolSpec
        {
            Id = "dev-robots",
            Category = "Developer",
            Glyph = "\uE8A5",
            NameEn = "robots.txt Generator",
            NameZh = "robots.txt 生成器",
            DescEn = "Generate a standard robots.txt file from disallowed paths and sitemap URL",
            DescZh = "根据禁止抓取路径和 Sitemap 地址生成标准 robots.txt 文件",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Disallowed paths (one per line)",
            InputLabelZh = "禁止抓取路径（每行一条）",
            Input2LabelEn = "Sitemap URL",
            Input2LabelZh = "Sitemap 网址",
            DefaultInput = "/admin/\n/api/internal/\n/tmp/",
            DefaultInput2 = "https://example.com/sitemap.xml",
            TwoTextFunc = (paths, map) =>
            {
                var sb = new StringBuilder("User-agent: *\n");
                foreach (string p in paths.Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries))
                    sb.AppendLine($"Disallow: {p.Trim()}");
                if (!string.IsNullOrWhiteSpace(map))
                    sb.AppendLine($"\nSitemap: {map.Trim()}");
                return sb.ToString().TrimEnd();
            }
        });

        // 13. SEO & OpenGraph Meta Tag Generator / SEO 与 OpenGraph 元标签生成
        list.Add(new DynamicToolSpec
        {
            Id = "dev-meta-tags",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "SEO & OpenGraph Meta Tags",
            NameZh = "SEO 与 OpenGraph 标签生成",
            DescEn = "Generate HTML meta, OpenGraph and Twitter Card tags",
            DescZh = "一键生成标准 HTML Meta、OpenGraph 与 Twitter Card 社交分享标签",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Page Title",
            InputLabelZh = "页面标题",
            Input2LabelEn = "Description",
            Input2LabelZh = "页面简介",
            DefaultInput = "AllTheToolkit — Local Desktop Utilities",
            DefaultInput2 = "Fast, free, open-source and 100% offline desktop toolkit.",
            TwoTextFunc = (title, desc) =>
            {
                string t = System.Net.WebUtility.HtmlEncode(title.Trim());
                string d = System.Net.WebUtility.HtmlEncode(desc.Trim());
                return $"<title>{t}</title>\n<meta name=\"description\" content=\"{d}\" />\n<meta property=\"og:type\" content=\"website\" />\n<meta property=\"og:title\" content=\"{t}\" />\n<meta property=\"og:description\" content=\"{d}\" />\n<meta name=\"twitter:card\" content=\"summary_large_image\" />\n<meta name=\"twitter:title\" content=\"{t}\" />\n<meta name=\"twitter:description\" content=\"{d}\" />";
            }
        });

        // 14. JSON Structure & Depth Analyzer / JSON 结构深度与统计分析
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-stats",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON Structure Analyzer",
            NameZh = "JSON 结构与深度分析",
            DescEn = "Analyze JSON max depth, total keys, objects, arrays and UTF-8 size",
            DescZh = "分析 JSON 的最大嵌套深度、键总数、对象/数组数量及 UTF-8 字节体积",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"app\":\"ATT\",\"version\":2,\"features\":{\"offline\":true,\"tools\":[1,2,3]}}",
            TextFunc = AnalyzeJsonStats
        });

        // 15. JSON Array to SQL INSERT / JSON 数组转 SQL INSERT 语句
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-sql",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON → SQL INSERT",
            NameZh = "JSON 转 SQL INSERT",
            DescEn = "Generate SQL INSERT statements from a JSON array of objects",
            DescZh = "将 JSON 对象数组转换为可直接执行的 SQL INSERT 语句",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "JSON Array",
            InputLabelZh = "JSON 对象数组",
            Input2LabelEn = "Table Name",
            Input2LabelZh = "目标表名",
            DefaultInput = "[{\"id\":1,\"name\":\"Alice\",\"active\":true},{\"id\":2,\"name\":\"Bob\",\"active\":false}]",
            DefaultInput2 = "users",
            TwoTextFunc = JsonToSqlInsert
        });

        // 16. JSON to Go Struct / JSON 转 Go 结构体
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-go",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON → Go Struct",
            NameZh = "JSON 转 Go 结构体",
            DescEn = "Generate Go struct definitions with json tags from JSON",
            DescZh = "根据 JSON 示例生成带 json 标签的 Go 结构体定义",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"id\":1,\"name\":\"AllTheToolkit\",\"offline\":true,\"tags\":[\"fast\"]}",
            TextFunc = JsonToGoStruct
        });

        // 17. JSON to Python Dataclass / JSON 转 Python Dataclass
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-python",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON → Python Dataclass",
            NameZh = "JSON 转 Python Dataclass",
            DescEn = "Generate typed Python @dataclass definitions from JSON",
            DescZh = "根据 JSON 示例生成带类型注解的 Python @dataclass 定义",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"id\":1,\"name\":\"AllTheToolkit\",\"offline\":true,\"tags\":[\"fast\"]}",
            TextFunc = JsonToPythonDataclass
        });

        // 18. JSON to Rust Serde Struct / JSON 转 Rust Serde 结构体
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-rust",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON → Rust Struct",
            NameZh = "JSON 转 Rust 结构体",
            DescEn = "Generate Rust Serde structs from JSON",
            DescZh = "根据 JSON 示例生成带 Serde 派生宏的 Rust 结构体",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"id\":1,\"name\":\"AllTheToolkit\",\"offline\":true,\"tags\":[\"fast\"]}",
            TextFunc = JsonToRustStruct
        });

        // 19. JSON to Java Record / JSON 转 Java Record
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-java",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON → Java Record",
            NameZh = "JSON 转 Java Record",
            DescEn = "Generate immutable Java record types from sample JSON",
            DescZh = "根据 JSON 示例生成不可变 Java Record 类型定义",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"id\":1,\"name\":\"AllTheToolkit\",\"offline\":true,\"tags\":[\"fast\"]}",
            TextFunc = JsonToJavaRecord
        });

        // 20. JSON to YAML / JSON 转 YAML
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-yaml",
            Category = "Documents",
            Glyph = "\uE8A5",
            NameEn = "JSON → YAML",
            NameZh = "JSON 转 YAML",
            DescEn = "Convert JSON objects and arrays into clean YAML",
            DescZh = "将 JSON 对象与数组转换为格式清晰的 YAML",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"app\":\"AllTheToolkit\",\"offline\":true,\"features\":[\"JSON\",\"YAML\",\"FFmpeg\"]}",
            TextFunc = JsonToYaml
        });

        // 21. Query String ⇄ JSON / URL 查询参数与 JSON 互转
        list.Add(new DynamicToolSpec
        {
            Id = "dev-query-json",
            Category = "Developer",
            Glyph = "\uE71B",
            NameEn = "Query String ⇄ JSON",
            NameZh = "Query 参数 ⇄ JSON",
            DescEn = "Convert URL query parameters to JSON and back",
            DescZh = "在 URL 查询字符串（a=1&b=2）与 JSON 对象之间双向转换",
            Kind = DynamicToolKind.BidirectionalText,
            ForwardModeEn = "Query → JSON",
            ForwardModeZh = "Query → JSON",
            ReverseModeEn = "JSON → Query",
            ReverseModeZh = "JSON → Query",
            DefaultInput = "page=1&limit=20&sort=desc&tag=winui",
            TextFunc = QueryToJson,
            ReverseTextFunc = JsonToQuery
        });

        // 22. SQL IN (...) Builder / SQL IN 子句生成器
        list.Add(new DynamicToolSpec
        {
            Id = "dev-sql-in",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "SQL IN (...) Builder",
            NameZh = "SQL IN 条件生成器",
            DescEn = "Turn line-separated IDs or strings into a SQL IN (...) clause",
            DescZh = "将多行 ID 或字符串一键整理为带引号或数值的 SQL IN (...) 条件",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "1001\n1002\n1003\n1004",
            TextFunc = BuildSqlInClause
        });

        // 23. C# / JS String Literal Escaper / C# 与 JS 字符串字面量转义
        list.Add(new DynamicToolSpec
        {
            Id = "dev-string-escape",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "C# / JS String Escaper",
            NameZh = "C# / JS 字符串转义",
            DescEn = "Escape or unescape string literals (\\n, \\t, \\\", \\\\)",
            DescZh = "转义或还原 C#/JavaScript 字符串中的换行、制表符、引号与反斜杠",
            Kind = DynamicToolKind.BidirectionalText,
            ForwardModeEn = "Escape",
            ForwardModeZh = "转义",
            ReverseModeEn = "Unescape",
            ReverseModeZh = "还原",
            DefaultInput = "C:\\Users\\Demo\n\"Hello\tWorld\"",
            TextFunc = s => (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t"),
            ReverseTextFunc = Regex.Unescape
        });

        // 24. Shell Argument Quoter / Shell 与 PowerShell 参数安全引用
        list.Add(new DynamicToolSpec
        {
            Id = "dev-shell-quote",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "Shell / PowerShell Quoter",
            NameZh = "Shell / PowerShell 安全引用",
            DescEn = "Safely quote arbitrary text as a POSIX Bash or PowerShell argument",
            DescZh = "将任意文本安全转义为 POSIX Bash 与 PowerShell 命令行参数",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "it's a $test \"file\" with spaces & symbols!",
            TextFunc = s => $"POSIX / Bash:\n'{(s ?? "").Replace("'", "'\\''")}'\n\nPowerShell:\n'{(s ?? "").Replace("'", "''")}'"
        });

        // 25. UUID / GUID Inspector / UUID 版本与字节布局检查器
        list.Add(new DynamicToolSpec
        {
            Id = "dev-uuid-inspect",
            Category = "Developer",
            Glyph = "\uE8EC",
            NameEn = "UUID Inspector",
            NameZh = "UUID / GUID 结构解析",
            DescEn = "Inspect UUID version (v1–v7), variant, hex bytes and v7 timestamp",
            DescZh = "解析 UUID 版本号（v1–v7）、变体、字节序列以及 v7 内嵌时间戳",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = Guid.CreateVersion7().ToString(),
            TextFunc = InspectUuid
        });
    }

    // ── Batch A algorithm helpers / 批次 A 算法辅助实现 ──

    private static string FormatHexDump(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
        var sb = new StringBuilder();
        for (int i = 0; i < bytes.Length; i += 16)
        {
            sb.Append($"{i:X8}  ");
            for (int j = 0; j < 16; j++)
            {
                if (i + j < bytes.Length) sb.Append($"{bytes[i + j]:X2} ");
                else sb.Append("   ");
                if (j == 7) sb.Append(' ');
            }
            sb.Append(" |");
            for (int j = 0; j < 16 && i + j < bytes.Length; j++)
            {
                byte b = bytes[i + j];
                sb.Append(b is >= 32 and <= 126 ? (char)b : '.');
            }
            sb.AppendLine("|");
        }
        return sb.ToString().TrimEnd();
    }

    private static string GenerateUlid()
    {
        const string alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        long ms = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        char[] chars = new char[26];
        for (int i = 9; i >= 0; i--) { chars[i] = alphabet[(int)(ms & 31)]; ms >>= 5; }
        byte[] rand = RandomNumberGenerator.GetBytes(16);
        for (int i = 10; i < 26; i++) chars[i] = alphabet[rand[i - 10] & 31];
        return new string(chars);
    }

    private static string GenerateNanoId(int size)
    {
        const string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz_-";
        byte[] bytes = RandomNumberGenerator.GetBytes(size);
        char[] chars = new char[size];
        for (int i = 0; i < size; i++) chars[i] = alphabet[bytes[i] & 63];
        return new string(chars);
    }

    private static string InspectObjectId(string input)
    {
        string hex = (input ?? "").Trim();
        if (!Regex.IsMatch(hex, "^[0-9a-fA-F]{24}$"))
            throw new FormatException("MongoDB ObjectId must be exactly 24 hex characters.");
        uint unix = Convert.ToUInt32(hex[0..8], 16);
        var dt = DateTimeOffset.FromUnixTimeSeconds(unix);
        uint counter = Convert.ToUInt32(hex[18..24], 16);
        return $"Valid ObjectId: {hex.ToLowerInvariant()}\nUTC Time:       {dt:yyyy-MM-dd HH:mm:ss} UTC\nLocal Time:     {dt.ToLocalTime():yyyy-MM-dd HH:mm:ss zzz}\nRandom (5B):    {hex[8..18]}\nCounter (3B):   {counter}";
    }

    private static string DecodeSnowflake(string input)
    {
        if (!ulong.TryParse((input ?? "").Trim(), out ulong id))
            throw new FormatException("Enter a valid 64-bit unsigned integer Snowflake ID.");
        ulong ms = id >> 22;
        ulong worker = (id >> 12) & 0x3FF;
        ulong seq = id & 0xFFF;
        var twitter = DateTimeOffset.FromUnixTimeMilliseconds((long)(ms + 1288834974657UL));
        var discord = DateTimeOffset.FromUnixTimeMilliseconds((long)(ms + 1420070400000UL));
        return $"Raw ID:       {id}\nTwitter UTC:  {twitter:yyyy-MM-dd HH:mm:ss.fff} UTC\nDiscord UTC:  {discord:yyyy-MM-dd HH:mm:ss.fff} UTC\nWorker/Node:  {worker}\nSequence:     {seq}";
    }

    private static string GenerateGitignore(string input)
    {
        var templates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["dotnet"] = "# .NET\nbin/\nobj/\n*.user\n*.suo\n.vs/",
            ["node"] = "# Node.js\nnode_modules/\ndist/\n.env.local\nnpm-debug.log*",
            ["python"] = "# Python\n__pycache__/\n*.py[cod]\n.venv/\nvenv/\n.pytest_cache/",
            ["java"] = "# Java\ntarget/\n*.class\n*.jar\n.gradle/\nbuild/",
            ["go"] = "# Go\n*.exe\n*.test\n*.out\nvendor/",
            ["rust"] = "# Rust\n/target/\n**/*.rs.bk",
            ["windows"] = "# Windows\nThumbs.db\nDesktop.ini\n*.lnk",
            ["macos"] = "# macOS\n.DS_Store\n.AppleDouble\n._*"
        };
        var keys = Regex.Split(input ?? "", @"[\s,;]+").Where(s => s.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase);
        var sections = keys.Where(templates.ContainsKey).Select(k => templates[k]).ToList();
        return sections.Count > 0 ? string.Join("\n\n", sections) : "Available: " + string.Join(", ", templates.Keys);
    }

    private static string AnalyzeJsonStats(string json)
    {
        using var doc = JsonDocument.Parse(json);
        int objects = 0, arrays = 0, keys = 0, primitives = 0, maxDepth = 0;
        void Walk(JsonElement el, int depth)
        {
            if (depth > maxDepth) maxDepth = depth;
            if (el.ValueKind == JsonValueKind.Object)
            {
                objects++;
                foreach (var p in el.EnumerateObject()) { keys++; Walk(p.Value, depth + 1); }
            }
            else if (el.ValueKind == JsonValueKind.Array)
            {
                arrays++;
                foreach (var item in el.EnumerateArray()) Walk(item, depth + 1);
            }
            else primitives++;
        }
        Walk(doc.RootElement, 1);
        return $"UTF-8 Size:   {Encoding.UTF8.GetByteCount(json):N0} bytes\nMax Depth:    {maxDepth}\nObjects:      {objects}\nArrays:       {arrays}\nTotal Keys:   {keys}\nLeaf Values:  {primitives}";
    }

    private static string JsonToSqlInsert(string json, string table)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            throw new FormatException("JSON root must be an array of objects.");
        string tbl = string.IsNullOrWhiteSpace(table) ? "items" : table.Trim();
        var sb = new StringBuilder();
        foreach (var el in doc.RootElement.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object) continue;
            var cols = new List<string>();
            var vals = new List<string>();
            foreach (var p in el.EnumerateObject())
            {
                cols.Add(p.Name);
                vals.Add(p.Value.ValueKind switch
                {
                    JsonValueKind.String => $"'{(p.Value.GetString() ?? "").Replace("'", "''")}'",
                    JsonValueKind.Null => "NULL",
                    JsonValueKind.True => "TRUE",
                    JsonValueKind.False => "FALSE",
                    _ => p.Value.GetRawText()
                });
            }
            sb.AppendLine($"INSERT INTO {tbl} ({string.Join(", ", cols)}) VALUES ({string.Join(", ", vals)});");
        }
        return sb.ToString().TrimEnd();
    }

    private static string JsonToGoStruct(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new FormatException("Expected a JSON object.");
        var sb = new StringBuilder("type RootObject struct {\n");
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            string t = p.Value.ValueKind switch
            {
                JsonValueKind.String => "string",
                JsonValueKind.True or JsonValueKind.False => "bool",
                JsonValueKind.Number => p.Value.TryGetInt64(out _) ? "int64" : "float64",
                JsonValueKind.Array => "[]any",
                JsonValueKind.Object => "map[string]any",
                _ => "any"
            };
            sb.AppendLine($"\t{ToPascal(p.Name)} {t} `json:\"{p.Name}\"`");
        }
        sb.Append('}');
        return sb.ToString();
    }

    private static string JsonToPythonDataclass(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new FormatException("Expected a JSON object.");
        var sb = new StringBuilder("from dataclasses import dataclass\nfrom typing import Any\n\n@dataclass\nclass RootObject:\n");
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            string t = p.Value.ValueKind switch
            {
                JsonValueKind.String => "str",
                JsonValueKind.True or JsonValueKind.False => "bool",
                JsonValueKind.Number => p.Value.TryGetInt64(out _) ? "int" : "float",
                JsonValueKind.Array => "list[Any]",
                JsonValueKind.Object => "dict[str, Any]",
                _ => "Any"
            };
            sb.AppendLine($"    {p.Name}: {t}");
        }
        return sb.ToString().TrimEnd();
    }

    private static string JsonToRustStruct(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new FormatException("Expected a JSON object.");
        var sb = new StringBuilder("use serde::{Deserialize, Serialize};\n\n#[derive(Debug, Serialize, Deserialize)]\npub struct RootObject {\n");
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            string t = p.Value.ValueKind switch
            {
                JsonValueKind.String => "String",
                JsonValueKind.True or JsonValueKind.False => "bool",
                JsonValueKind.Number => p.Value.TryGetInt64(out _) ? "i64" : "f64",
                JsonValueKind.Array => "Vec<serde_json::Value>",
                _ => "serde_json::Value"
            };
            sb.AppendLine($"    pub {p.Name}: {t},");
        }
        sb.Append('}');
        return sb.ToString();
    }

    private static string JsonToJavaRecord(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new FormatException("Expected a JSON object.");
        var fields = new List<string>();
        foreach (var p in doc.RootElement.EnumerateObject())
        {
            string t = p.Value.ValueKind switch
            {
                JsonValueKind.String => "String",
                JsonValueKind.True or JsonValueKind.False => "boolean",
                JsonValueKind.Number => p.Value.TryGetInt64(out _) ? "long" : "double",
                JsonValueKind.Array => "List<Object>",
                _ => "Object"
            };
            fields.Add($"    {t} {p.Name}");
        }
        return "public record RootObject(\n" + string.Join(",\n", fields) + "\n) {}";
    }

    private static string JsonToYaml(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var sb = new StringBuilder();
        void Emit(JsonElement el, int indent)
        {
            string pad = new(' ', indent * 2);
            switch (el.ValueKind)
            {
                case JsonValueKind.Object:
                    foreach (var p in el.EnumerateObject())
                    {
                        if (p.Value.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                        {
                            sb.AppendLine($"{pad}{p.Name}:");
                            Emit(p.Value, indent + 1);
                        }
                        else sb.AppendLine($"{pad}{p.Name}: {ScalarYaml(p.Value)}");
                    }
                    break;
                case JsonValueKind.Array:
                    foreach (var item in el.EnumerateArray())
                    {
                        if (item.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
                        {
                            sb.AppendLine($"{pad}-");
                            Emit(item, indent + 1);
                        }
                        else sb.AppendLine($"{pad}- {ScalarYaml(item)}");
                    }
                    break;
                default:
                    sb.AppendLine($"{pad}{ScalarYaml(el)}");
                    break;
            }
        }
        static string ScalarYaml(JsonElement v) => v.ValueKind switch
        {
            JsonValueKind.String => Regex.IsMatch(v.GetString() ?? "", @"[:#\n]") ? JsonSerializer.Serialize(v.GetString()) : v.GetString() ?? "",
            JsonValueKind.Null => "null",
            _ => v.GetRawText()
        };
        Emit(doc.RootElement, 0);
        return sb.ToString().TrimEnd();
    }

    private static string QueryToJson(string query)
    {
        string q = (query ?? "").Trim().TrimStart('?');
        var dict = new Dictionary<string, string>();
        foreach (string pair in q.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            int eq = pair.IndexOf('=');
            string k = Uri.UnescapeDataString((eq >= 0 ? pair[..eq] : pair).Replace('+', ' '));
            string v = Uri.UnescapeDataString((eq >= 0 ? pair[(eq + 1)..] : "").Replace('+', ' '));
            dict[k] = v;
        }
        return JsonSerializer.Serialize(dict, new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    private static string JsonToQuery(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object) throw new FormatException("JSON root must be an object.");
        var pairs = doc.RootElement.EnumerateObject().Select(p =>
        {
            string v = p.Value.ValueKind == JsonValueKind.String ? p.Value.GetString() ?? "" : p.Value.GetRawText();
            return $"{Uri.EscapeDataString(p.Name)}={Uri.EscapeDataString(v)}";
        });
        return string.Join('&', pairs);
    }

    private static string BuildSqlInClause(string text)
    {
        var items = (text ?? "").Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()).Distinct().ToArray();
        if (items.Length == 0) return "";
        string quoted = $"IN ({string.Join(", ", items.Select(s => $"'{s.Replace("'", "''")}'"))})";
        bool allNum = items.All(s => double.TryParse(s, out _));
        return allNum
            ? $"Numeric:\nIN ({string.Join(", ", items)})\n\nQuoted:\n{quoted}"
            : quoted;
    }

    private static string InspectUuid(string input)
    {
        if (!Guid.TryParse((input ?? "").Trim(), out var guid))
            throw new FormatException("Invalid UUID / GUID.");
        byte[] rfc = guid.ToByteArray(bigEndian: true);
        int version = (rfc[6] >> 4) & 0x0F;
        string variant = (rfc[8] & 0xC0) == 0x80 ? "RFC 4122 / RFC 9562" : "Non-standard";
        string extra = "";
        if (version == 7)
        {
            long ms = ((long)rfc[0] << 40) | ((long)rfc[1] << 32) | ((long)rfc[2] << 24) | ((long)rfc[3] << 16) | ((long)rfc[4] << 8) | rfc[5];
            var ts = DateTimeOffset.FromUnixTimeMilliseconds(ms);
            extra = $"\nv7 Timestamp: {ts:yyyy-MM-dd HH:mm:ss.fff} UTC";
        }
        return $"Canonical:    {guid:D}\nVersion:      v{version}\nVariant:      {variant}\nBytes (BE):   {Convert.ToHexString(rfc)}{extra}";
    }
}
