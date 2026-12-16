using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using AllTheToolkit.Core.Tools.Developer;

namespace AllTheToolkit.Core.Tools;

/// <summary>
/// 14 distinct developer tools (codecs, code generators, crypto, CSS, SemVer).
/// 14 个独立开发工具（编解码、代码生成、加密签名、CSS、SemVer）。
/// </summary>
public static partial class DynamicToolCatalog
{
    private static void AddBatchDevTools(List<DynamicToolSpec> list)
    {
        // 1. Base32 (RFC 4648) Encode / Decode
        // 1. Base32 (RFC 4648) 编解码
        list.Add(new DynamicToolSpec
        {
            Id = "dev-base32",
            Category = "Developer",
            Glyph = "\uE8C1",
            NameEn = "Base32 Codec",
            NameZh = "Base32 编解码",
            DescEn = "Encode and decode RFC 4648 Base32 strings",
            DescZh = "RFC 4648 Base32 编码与解码",
            Kind = DynamicToolKind.BidirectionalText,
            DefaultInput = "AllTheToolkit",
            TextFunc = Base32Encode,
            ReverseTextFunc = Base32Decode
        });

        // 2. Base58 (Bitcoin alphabet) Encode / Decode
        // 2. Base58（比特币字母表）编解码
        list.Add(new DynamicToolSpec
        {
            Id = "dev-base58",
            Category = "Developer",
            Glyph = "\uE8C1",
            NameEn = "Base58 Codec",
            NameZh = "Base58 编解码",
            DescEn = "Encode and decode Base58 strings (Bitcoin/IPFS alphabet)",
            DescZh = "Base58（比特币/IPFS 字母表）编码与解码",
            Kind = DynamicToolKind.BidirectionalText,
            DefaultInput = "Hello World",
            TextFunc = Base58Encode,
            ReverseTextFunc = Base58Decode
        });

        // 3. Base85 / Ascii85 Encode / Decode
        // 3. Base85 / Ascii85 编解码
        list.Add(new DynamicToolSpec
        {
            Id = "dev-ascii85",
            Category = "Developer",
            Glyph = "\uE8C1",
            NameEn = "Base85 (Ascii85) Codec",
            NameZh = "Base85 (Ascii85) 编解码",
            DescEn = "Compact ASCII encoding for binary/text data",
            DescZh = "更紧凑的 Ascii85 文本编码与解码",
            Kind = DynamicToolKind.BidirectionalText,
            DefaultInput = "AllTheToolkit",
            TextFunc = Ascii85Encode,
            ReverseTextFunc = Ascii85Decode
        });

        // 4. Quoted-Printable (MIME) Codec
        // 4. Quoted-Printable (MIME) 编解码
        list.Add(new DynamicToolSpec
        {
            Id = "dev-quoted-printable",
            Category = "Developer",
            Glyph = "\uE8C1",
            NameEn = "Quoted-Printable Codec",
            NameZh = "Quoted-Printable 编解码",
            DescEn = "Encode and decode MIME Quoted-Printable text",
            DescZh = "MIME 邮件 Quoted-Printable 编码与解码",
            Kind = DynamicToolKind.BidirectionalText,
            DefaultInput = "Hello 你好 = 100%",
            TextFunc = QuotedPrintableEncode,
            ReverseTextFunc = QuotedPrintableDecode
        });

        // 5. HMAC-SHA256 / SHA512 Signer
        // 5. HMAC-SHA256 / SHA512 签名计算
        list.Add(new DynamicToolSpec
        {
            Id = "dev-hmac",
            Category = "Developer",
            Glyph = "\uE72E",
            NameEn = "HMAC Signer",
            NameZh = "HMAC 签名计算",
            DescEn = "Compute HMAC-SHA256 & HMAC-SHA512 with a secret key",
            DescZh = "使用密钥计算 HMAC-SHA256 与 HMAC-SHA512（Hex / Base64）",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Message",
            InputLabelZh = "消息内容",
            Input2LabelEn = "Secret Key",
            Input2LabelZh = "密钥 (Secret)",
            DefaultInput = "AllTheToolkit",
            DefaultInput2 = "my-secret-key",
            TwoTextFunc = ComputeHmac
        });

        // 6. Non-cryptographic Fast Checksums (CRC32, Adler-32, FNV-1a, DJB2)
        // 6. 非加密快速校验和（CRC32、Adler-32、FNV-1a、DJB2）
        list.Add(new DynamicToolSpec
        {
            Id = "dev-fast-checksum",
            Category = "Developer",
            Glyph = "\uE72E",
            NameEn = "CRC32 & Fast Checksums",
            NameZh = "CRC32 与快速校验和",
            DescEn = "Compute CRC32, Adler-32, FNV-1a (32/64) and DJB2 at once",
            DescZh = "一次计算 CRC32、Adler-32、FNV-1a (32/64) 与 DJB2 校验和",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "AllTheToolkit",
            TextFunc = ComputeFastChecksums
        });

        // 7. JSON to C# Classes Generator
        // 7. JSON 转 C# 类定义
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-csharp",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON → C# Classes",
            NameZh = "JSON 转 C# 模型类",
            DescEn = "Generate C# classes from sample JSON",
            DescZh = "根据 JSON 示例自动推断并生成 C# 类定义",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"id\":1,\"name\":\"AllTheToolkit\",\"offline\":true,\"tags\":[\"winui\",\"local\"]}",
            TextFunc = JsonToCSharp
        });

        // 8. JSON to TypeScript Interfaces Generator
        // 8. JSON 转 TypeScript 接口
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-to-ts",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON → TypeScript",
            NameZh = "JSON 转 TypeScript 接口",
            DescEn = "Generate TypeScript interfaces from sample JSON",
            DescZh = "根据 JSON 示例自动推断并生成 TypeScript 接口",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "{\"id\":1,\"name\":\"AllTheToolkit\",\"offline\":true,\"tags\":[\"winui\",\"local\"]}",
            TextFunc = JsonToTypeScript
        });

        // 9. JSON Flattener & Unflattener
        // 9. JSON 扁平化与还原
        list.Add(new DynamicToolSpec
        {
            Id = "dev-json-flatten",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "JSON Flatten / Unflatten",
            NameZh = "JSON 扁平化 / 还原",
            DescEn = "Flatten nested JSON to dot-notation keys or unflatten back",
            DescZh = "将嵌套 JSON 展开为点号路径键值对，或反向还原为嵌套结构",
            Kind = DynamicToolKind.BidirectionalText,
            ForwardModeEn = "Flatten",
            ForwardModeZh = "扁平化",
            ReverseModeEn = "Unflatten",
            ReverseModeZh = "还原嵌套",
            DefaultInput = "{\"app\":{\"name\":\"ATT\",\"ui\":{\"theme\":\"dark\"}}}",
            TextFunc = FlattenJson,
            ReverseTextFunc = UnflattenJson
        });

        // 10. cURL to C# HttpClient Converter
        // 10. cURL 命令转 C# HttpClient 代码
        list.Add(new DynamicToolSpec
        {
            Id = "dev-curl-to-csharp",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "cURL → C# HttpClient",
            NameZh = "cURL 转 C# HttpClient",
            DescEn = "Convert a cURL command into C# HttpRequestMessage code",
            DescZh = "将 cURL 命令解析并转换为 C# HttpClient 调用代码",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "curl -X POST https://api.example.com/v1/items -H \"Authorization: Bearer token123\" -H \"Content-Type: application/json\" -d '{\"name\":\"demo\"}'",
            TextFunc = CurlToCSharp
        });

        // 11. SemVer Comparator & Bumper
        // 11. SemVer 语义化版本号对比与升级
        list.Add(new DynamicToolSpec
        {
            Id = "dev-semver",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "SemVer Comparator",
            NameZh = "SemVer 版本号对比",
            DescEn = "Compare two semantic versions and show next Major/Minor/Patch",
            DescZh = "比较两个语义化版本号高低，并给出下次 Major/Minor/Patch 版本",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Version A",
            InputLabelZh = "版本 A",
            Input2LabelEn = "Version B",
            Input2LabelZh = "版本 B",
            DefaultInput = "1.10.2-beta.1",
            DefaultInput2 = "1.9.8",
            TwoTextFunc = CompareSemVer
        });

        // 12. CSS Formatter & Minifier
        // 12. CSS 格式化与压缩
        list.Add(new DynamicToolSpec
        {
            Id = "dev-css-format",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "CSS Formatter & Minifier",
            NameZh = "CSS 格式化与压缩",
            DescEn = "Pretty-print or minify CSS stylesheets",
            DescZh = "美化或压缩 CSS 样式表代码",
            Kind = DynamicToolKind.BidirectionalText,
            ForwardModeEn = "Format",
            ForwardModeZh = "格式化",
            ReverseModeEn = "Minify",
            ReverseModeZh = "压缩",
            DefaultInput = ".card{padding:16px;border-radius:8px;background:#fff;}.card:hover{opacity:0.9;}",
            TextFunc = FormatCss,
            ReverseTextFunc = MinifyCss
        });

        // 13. Regex Metacharacter Escaper
        // 13. 正则表达式特殊字符转义
        list.Add(new DynamicToolSpec
        {
            Id = "dev-regex-escape",
            Category = "Developer",
            Glyph = "\uE721",
            NameEn = "Regex Escaper",
            NameZh = "正则特殊字符转义",
            DescEn = "Escape or unescape regular expression metacharacters",
            DescZh = "转义或还原正则表达式中的特殊元字符",
            Kind = DynamicToolKind.BidirectionalText,
            ForwardModeEn = "Escape",
            ForwardModeZh = "转义",
            ReverseModeEn = "Unescape",
            ReverseModeZh = "还原",
            DefaultInput = "https://example.com/item?id=123&price=$9.99",
            TextFunc = Regex.Escape,
            ReverseTextFunc = Regex.Unescape
        });

        // 14. HS256 JWT Generator
        // 14. HS256 JWT 令牌生成器
        list.Add(new DynamicToolSpec
        {
            Id = "dev-jwt-gen",
            Category = "Developer",
            Glyph = "\uE8D7",
            NameEn = "JWT Generator (HS256)",
            NameZh = "JWT 令牌生成 (HS256)",
            DescEn = "Sign a local HS256 JWT token from JSON payload and secret",
            DescZh = "使用 JSON 载荷和密钥在本地签发 HS256 JWT 令牌",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Payload JSON",
            InputLabelZh = "载荷 JSON",
            Input2LabelEn = "HMAC Secret",
            Input2LabelZh = "签名密钥",
            DefaultInput = "{\"sub\":\"1234567890\",\"name\":\"AllTheToolkit\",\"iat\":1765800000}",
            DefaultInput2 = "your-256-bit-secret",
            TwoTextFunc = GenerateHs256Jwt
        });
    }

    // ── Base32 helpers / Base32 编解码实现 ──

    private const string Base32Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";

    private static string Base32Encode(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
        if (bytes.Length == 0) return "";
        var sb = new StringBuilder();
        int buffer = bytes[0], next = 1, bitsLeft = 8;

        while (bitsLeft > 0 || next < bytes.Length)
        {
            if (bitsLeft < 5)
            {
                if (next < bytes.Length) { buffer = (buffer << 8) | bytes[next++]; bitsLeft += 8; }
                else { int pad = 5 - bitsLeft; buffer <<= pad; bitsLeft += pad; }
            }
            int index = (buffer >> (bitsLeft - 5)) & 0x1F;
            bitsLeft -= 5;
            sb.Append(Base32Alphabet[index]);
        }

        while (sb.Length % 8 != 0) sb.Append('=');
        return sb.ToString();
    }

    private static string Base32Decode(string input)
    {
        string clean = (input ?? "").Trim().TrimEnd('=').Replace(" ", "").ToUpperInvariant();
        if (clean.Length == 0) return "";
        var bytes = new List<byte>();
        int buffer = 0, bitsLeft = 0;

        foreach (char c in clean)
        {
            int val = Base32Alphabet.IndexOf(c);
            if (val < 0) throw new FormatException($"Invalid Base32 character: '{c}'");
            buffer = (buffer << 5) | val;
            bitsLeft += 5;
            if (bitsLeft >= 8)
            {
                bitsLeft -= 8;
                bytes.Add((byte)((buffer >> bitsLeft) & 0xFF));
            }
        }

        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    // ── Base58 helpers / Base58 编解码实现 ──

    private const string Base58Alphabet = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";

    private static string Base58Encode(string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
        if (bytes.Length == 0) return "";

        BigInteger value = 0;
        foreach (byte b in bytes) value = value * 256 + b;

        var sb = new StringBuilder();
        while (value > 0)
        {
            value = BigInteger.DivRem(value, 58, out var rem);
            sb.Append(Base58Alphabet[(int)rem]);
        }
        foreach (byte b in bytes)
        {
            if (b == 0) sb.Append(Base58Alphabet[0]);
            else break;
        }
        var chars = sb.ToString().ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    private static string Base58Decode(string input)
    {
        string s = (input ?? "").Trim();
        if (s.Length == 0) return "";

        BigInteger value = 0;
        foreach (char c in s)
        {
            int idx = Base58Alphabet.IndexOf(c);
            if (idx < 0) throw new FormatException($"Invalid Base58 character: '{c}'");
            value = value * 58 + idx;
        }

        var bytes = new List<byte>();
        while (value > 0)
        {
            value = BigInteger.DivRem(value, 256, out var rem);
            bytes.Add((byte)rem);
        }
        foreach (char c in s)
        {
            if (c == Base58Alphabet[0]) bytes.Add(0);
            else break;
        }
        bytes.Reverse();
        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    // ── Ascii85 helpers / Ascii85 编解码实现 ──

    private static string Ascii85Encode(string text)
    {
        byte[] data = Encoding.UTF8.GetBytes(text ?? "");
        if (data.Length == 0) return "";
        var sb = new StringBuilder("<~");

        for (int i = 0; i < data.Length; i += 4)
        {
            int count = Math.Min(4, data.Length - i);
            uint val = 0;
            for (int j = 0; j < 4; j++)
                val = (val << 8) | (j < count ? data[i + j] : (uint)0);

            if (count == 4 && val == 0) { sb.Append('z'); continue; }

            char[] block = new char[5];
            for (int j = 4; j >= 0; j--) { block[j] = (char)('!' + val % 85); val /= 85; }
            sb.Append(block, 0, count + 1);
        }

        sb.Append("~>");
        return sb.ToString();
    }

    private static string Ascii85Decode(string input)
    {
        string s = Regex.Replace(input ?? "", @"\s+", "");
        if (s.StartsWith("<~")) s = s[2..];
        if (s.EndsWith("~>")) s = s[..^2];
        if (s.Length == 0) return "";

        var output = new List<byte>();
        var chunk = new List<int>(5);

        foreach (char c in s)
        {
            if (c == 'z' && chunk.Count == 0)
            {
                output.AddRange(new byte[] { 0, 0, 0, 0 });
                continue;
            }
            if (c is < '!' or > 'u') throw new FormatException($"Invalid Ascii85 character: '{c}'");
            chunk.Add(c - '!');
            if (chunk.Count == 5)
            {
                ulong val = 0;
                foreach (int v in chunk) val = val * 85 + (ulong)v;
                output.Add((byte)(val >> 24));
                output.Add((byte)(val >> 16));
                output.Add((byte)(val >> 8));
                output.Add((byte)val);
                chunk.Clear();
            }
        }

        if (chunk.Count > 1)
        {
            int count = chunk.Count;
            while (chunk.Count < 5) chunk.Add(84);
            ulong val = 0;
            foreach (int v in chunk) val = val * 85 + (ulong)v;
            byte[] tail = { (byte)(val >> 24), (byte)(val >> 16), (byte)(val >> 8), (byte)val };
            for (int i = 0; i < count - 1; i++) output.Add(tail[i]);
        }

        return Encoding.UTF8.GetString(output.ToArray());
    }

    // ── Quoted-Printable helpers / Quoted-Printable 编解码实现 ──

    private static string QuotedPrintableEncode(string text)
    {
        var sb = new StringBuilder();
        foreach (byte b in Encoding.UTF8.GetBytes(text ?? ""))
        {
            if (b is (>= 33 and <= 60) or (>= 62 and <= 126) or 9 or 32)
                sb.Append((char)b);
            else if (b is 10 or 13)
                sb.Append((char)b);
            else
                sb.Append($"={b:X2}");
        }
        return sb.ToString();
    }

    private static string QuotedPrintableDecode(string input)
    {
        string s = (input ?? "").Replace("=\r\n", "").Replace("=\n", "");
        var bytes = new List<byte>();
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '=' && i + 2 < s.Length && byte.TryParse(s.AsSpan(i + 1, 2), System.Globalization.NumberStyles.HexNumber, null, out byte b))
            {
                bytes.Add(b);
                i += 2;
            }
            else
            {
                bytes.Add((byte)s[i]);
            }
        }
        return Encoding.UTF8.GetString(bytes.ToArray());
    }

    // ── HMAC & Fast Checksums / HMAC 与快速校验和 ──

    private static string ComputeHmac(string message, string secret)
    {
        byte[] key = Encoding.UTF8.GetBytes(secret ?? "");
        byte[] data = Encoding.UTF8.GetBytes(message ?? "");
        byte[] h256 = HMACSHA256.HashData(key, data);
        byte[] h512 = HMACSHA512.HashData(key, data);
        return $"HMAC-SHA256 (Hex):\n{Convert.ToHexString(h256).ToLowerInvariant()}\n\n" +
               $"HMAC-SHA256 (Base64):\n{Convert.ToBase64String(h256)}\n\n" +
               $"HMAC-SHA512 (Hex):\n{Convert.ToHexString(h512).ToLowerInvariant()}";
    }

    private static string ComputeFastChecksums(string text)
    {
        byte[] data = Encoding.UTF8.GetBytes(text ?? "");
        uint crc = 0xFFFFFFFF;
        foreach (byte b in data)
        {
            crc ^= b;
            for (int i = 0; i < 8; i++) crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320 : crc >> 1;
        }
        crc = ~crc;

        uint a = 1, bSum = 0;
        foreach (byte x in data) { a = (a + x) % 65521; bSum = (bSum + a) % 65521; }
        uint adler = (bSum << 16) | a;

        uint fnv32 = 2166136261;
        ulong fnv64 = 14695981039346656037;
        ulong djb2 = 5381;
        foreach (byte x in data)
        {
            fnv32 = (fnv32 ^ x) * 16777619;
            fnv64 = (fnv64 ^ x) * 1099511628211;
            djb2 = ((djb2 << 5) + djb2) + x;
        }

        return $"CRC32:      {crc:x8}\nAdler-32:   {adler:x8}\nFNV-1a 32:  {fnv32:x8}\nFNV-1a 64:  {fnv64:x16}\nDJB2:       {djb2:x16}";
    }

    // ── JSON → C# / TypeScript / Flatten / Unflatten ──

    private static string JsonToCSharp(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var sb = new StringBuilder();
        var emitted = new HashSet<string>();
        EmitCSharpClass("RootObject", doc.RootElement, sb, emitted);
        return sb.ToString().TrimEnd();
    }

    private static void EmitCSharpClass(string name, JsonElement el, StringBuilder sb, HashSet<string> emitted)
    {
        if (el.ValueKind != JsonValueKind.Object || !emitted.Add(name)) return;
        var nested = new List<(string Name, JsonElement El)>();

        sb.AppendLine($"public sealed class {name}");
        sb.AppendLine("{");
        foreach (var prop in el.EnumerateObject())
        {
            string propName = ToPascal(prop.Name);
            string type = InferCSharpType(propName, prop.Value, nested);
            sb.AppendLine($"    public {type} {propName} {{ get; set; }}");
        }
        sb.AppendLine("}");
        sb.AppendLine();

        foreach (var (n, child) in nested)
            EmitCSharpClass(n, child, sb, emitted);
    }

    private static string InferCSharpType(string propName, JsonElement val, List<(string, JsonElement)> nested)
    {
        switch (val.ValueKind)
        {
            case JsonValueKind.String: return "string";
            case JsonValueKind.True:
            case JsonValueKind.False: return "bool";
            case JsonValueKind.Number: return val.TryGetInt64(out _) ? "long" : "double";
            case JsonValueKind.Object:
                nested.Add((propName, val));
                return propName;
            case JsonValueKind.Array:
                var first = val.EnumerateArray().FirstOrDefault();
                if (first.ValueKind == JsonValueKind.Undefined) return "List<object>";
                return $"List<{InferCSharpType(propName + "Item", first, nested)}>";
            default: return "object?";
        }
    }

    private static string JsonToTypeScript(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var sb = new StringBuilder();
        var emitted = new HashSet<string>();
        EmitTsInterface("RootObject", doc.RootElement, sb, emitted);
        return sb.ToString().TrimEnd();
    }

    private static void EmitTsInterface(string name, JsonElement el, StringBuilder sb, HashSet<string> emitted)
    {
        if (el.ValueKind != JsonValueKind.Object || !emitted.Add(name)) return;
        var nested = new List<(string Name, JsonElement El)>();

        sb.AppendLine($"export interface {name} {{");
        foreach (var prop in el.EnumerateObject())
        {
            string type = InferTsType(ToPascal(prop.Name), prop.Value, nested);
            sb.AppendLine($"  {prop.Name}: {type};");
        }
        sb.AppendLine("}");
        sb.AppendLine();

        foreach (var (n, child) in nested)
            EmitTsInterface(n, child, sb, emitted);
    }

    private static string InferTsType(string propName, JsonElement val, List<(string, JsonElement)> nested)
    {
        switch (val.ValueKind)
        {
            case JsonValueKind.String: return "string";
            case JsonValueKind.True:
            case JsonValueKind.False: return "boolean";
            case JsonValueKind.Number: return "number";
            case JsonValueKind.Object:
                nested.Add((propName, val));
                return propName;
            case JsonValueKind.Array:
                var first = val.EnumerateArray().FirstOrDefault();
                if (first.ValueKind == JsonValueKind.Undefined) return "unknown[]";
                return $"{InferTsType(propName + "Item", first, nested)}[]";
            default: return "null";
        }
    }

    private static string ToPascal(string s)
    {
        var parts = Regex.Split(s, @"[^a-zA-Z0-9]+").Where(p => p.Length > 0);
        string res = string.Concat(parts.Select(p => char.ToUpperInvariant(p[0]) + p[1..]));
        return string.IsNullOrEmpty(res) ? "Property" : res;
    }

    private static string FlattenJson(string json)
    {
        var node = JsonNode.Parse(json);
        var flat = new JsonObject();
        void Walk(JsonNode? n, string prefix)
        {
            if (n is JsonObject obj)
                foreach (var kv in obj) Walk(kv.Value, string.IsNullOrEmpty(prefix) ? kv.Key : $"{prefix}.{kv.Key}");
            else if (n is JsonArray arr)
                for (int i = 0; i < arr.Count; i++) Walk(arr[i], $"{prefix}[{i}]");
            else
                flat[prefix] = n?.DeepClone();
        }
        Walk(node, "");
        return flat.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    private static string UnflattenJson(string json)
    {
        var flat = JsonNode.Parse(json)?.AsObject() ?? throw new FormatException("Expected a JSON object.");
        var root = new JsonObject();
        foreach (var kv in flat)
        {
            string[] segs = kv.Key.Split('.');
            JsonObject cur = root;
            for (int i = 0; i < segs.Length - 1; i++)
            {
                if (cur[segs[i]] is not JsonObject next)
                {
                    next = new JsonObject();
                    cur[segs[i]] = next;
                }
                cur = next;
            }
            cur[segs[^1]] = kv.Value?.DeepClone();
        }
        return root.ToJsonString(new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
    }

    // ── cURL → C# HttpClient / cURL 转 C# 代码 ──

    private static string CurlToCSharp(string curl)
    {
        string method = Regex.Match(curl, @"-X\s+(\w+)").Groups[1].Value;
        string url = Regex.Match(curl, @"https?://[^\s'""]+").Value;
        var headers = Regex.Matches(curl, @"-H\s+[""']([^:]+):\s*([^""']+)[""']");
        var bodyMatch = Regex.Match(curl, @"(?:-d|--data|--data-raw)\s+[""']([^""']+)[""']");
        if (string.IsNullOrEmpty(method)) method = bodyMatch.Success ? "POST" : "GET";

        var sb = new StringBuilder();
        sb.AppendLine("using var client = new HttpClient();");
        sb.AppendLine($"using var req = new HttpRequestMessage(HttpMethod.{ToPascal(method.ToLowerInvariant())}, \"{url}\");");
        string contentType = "application/json";
        foreach (Match h in headers)
        {
            string k = h.Groups[1].Value.Trim(), v = h.Groups[2].Value.Trim();
            if (k.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)) contentType = v;
            else sb.AppendLine($"req.Headers.TryAddWithoutValidation(\"{k}\", \"{v}\");");
        }
        if (bodyMatch.Success)
            sb.AppendLine($"req.Content = new StringContent({JsonSerializer.Serialize(bodyMatch.Groups[1].Value, ToolJsonContext.Default.String)}, Encoding.UTF8, \"{contentType}\");");
        sb.AppendLine("using var res = await client.SendAsync(req);");
        sb.AppendLine("string body = await res.Content.ReadAsStringAsync();");
        return sb.ToString();
    }

    // ── SemVer Comparator / 语义化版本号比较 ──

    private static string CompareSemVer(string a, string b)
    {
        static (int Maj, int Min, int Pat, string Pre) Parse(string s)
        {
            var m = Regex.Match(s.Trim().TrimStart('v', 'V'), @"^(\d+)\.(\d+)\.(\d+)(?:-([0-9A-Za-z.-]+))?(?:\+.*)?$");
            if (!m.Success) throw new FormatException($"Invalid SemVer: {s}");
            return (int.Parse(m.Groups[1].Value), int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value), m.Groups[4].Value);
        }

        var va = Parse(a);
        var vb = Parse(b);
        int cmp = va.Maj.CompareTo(vb.Maj);
        if (cmp == 0) cmp = va.Min.CompareTo(vb.Min);
        if (cmp == 0) cmp = va.Pat.CompareTo(vb.Pat);
        if (cmp == 0)
        {
            if (va.Pre == vb.Pre) cmp = 0;
            else if (string.IsNullOrEmpty(va.Pre)) cmp = 1;
            else if (string.IsNullOrEmpty(vb.Pre)) cmp = -1;
            else cmp = string.Compare(va.Pre, vb.Pre, StringComparison.Ordinal);
        }

        string rel = cmp == 0 ? "==" : cmp > 0 ? ">" : "<";
        return $"Result: {a.Trim()}  {rel}  {b.Trim()}\n\n" +
               $"Next from A ({a.Trim()}):\n" +
               $"  Major: {va.Maj + 1}.0.0\n" +
               $"  Minor: {va.Maj}.{va.Min + 1}.0\n" +
               $"  Patch: {va.Maj}.{va.Min}.{va.Pat + 1}";
    }

    // ── CSS Format / Minify / CSS 格式化与压缩 ──

    private static string FormatCss(string css)
    {
        string s = MinifyCss(css);
        s = s.Replace("{", " {\n  ").Replace(";", ";\n  ").Replace("}", "\n}\n\n");
        s = Regex.Replace(s, @"\n  \n}", "\n}");
        return s.Trim();
    }

    private static string MinifyCss(string css)
    {
        string s = Regex.Replace(css ?? "", @"/\*[\s\S]*?\*/", "");
        s = Regex.Replace(s, @"\s+", " ");
        s = Regex.Replace(s, @"\s*([{}:;,])\s*", "$1");
        return s.Trim();
    }

    // ── HS256 JWT Generator / HS256 JWT 签发 ──

    private static string GenerateHs256Jwt(string payloadJson, string secret)
    {
        // Validate JSON first. / 先校验载荷 JSON。
        using var _ = JsonDocument.Parse(payloadJson);
        string headerB64 = Base64Codec.Encode("{\"alg\":\"HS256\",\"typ\":\"JWT\"}", urlSafe: true);
        string payloadB64 = Base64Codec.Encode(JsonFormatter.Minify(payloadJson), urlSafe: true);
        string signingInput = $"{headerB64}.{payloadB64}";
        byte[] sig = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret ?? ""), Encoding.UTF8.GetBytes(signingInput));
        string sigB64 = Convert.ToBase64String(sig).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        return $"{signingInput}.{sigB64}";
    }
}
