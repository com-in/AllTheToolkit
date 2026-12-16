using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Encodings.Web;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// JSON operations use typed nodes, not string substitutions. No remote references are fetched.
// JSON 操作基于有类型的节点，而不是文本替换；不会请求远程引用。
internal static class JsonLab
{
    public static void Register(ToolSet tools)
    {
        tools.Pair("json-pointer", "JSON Pointer reader", "JSON 指针读取",
            "Resolve a path using RFC 6901 token escaping", "按 RFC 6901 转义规则读取指定节点",
            "{\"items\":[{\"a/b\":42}]}", "Pointer", "指针路径", "/items/0/a~1b",
            (s, path) => Pretty(Lookup(Read(s), Tokens(path))));

        tools.Pair("json-diff", "JSON Patch generator", "JSON 补丁生成",
            "Create add, remove and replace operations; arrays change atomically", "生成添加、删除和替换操作，数组整体替换",
            "{\"old\":1,\"qty\":4}", "New JSON", "新 JSON", "{\"qty\":8,\"note\":true}",
            PatchDiff);

        tools.Pair("json-apply", "Apply JSON edits", "应用 JSON 编辑",
            "Apply add, replace, remove or test operations by JSON Pointer", "按 JSON 指针执行添加、替换、删除或测试操作",
            "{\"items\":[1,2]}", "Edit array", "操作数组", "[{\"op\":\"add\",\"path\":\"/items/-\",\"value\":3}]",
            Apply);

        tools.Pair("json-merge", "JSON Merge Patch", "JSON 合并补丁",
            "Merge objects recursively; null removes a property (RFC 7396)", "递归合并对象，null 删除对应字段（RFC 7396）",
            "{\"a\":1,\"box\":{\"b\":2}}", "Merge patch", "合并补丁", "{\"a\":null,\"box\":{\"c\":3}}",
            (s, t) => Pretty(Merge(Read(s), Read(t))));

        tools.Text("json-sort-keys", "Stable JSON key order", "JSON 键排序",
            "Order object keys recursively while preserving array order", "递归按序排列对象键，不改变数组顺序",
            "{\"z\":{\"x\":2,\"a\":0},\"a\":[3,1]}",
            s => Pretty(Transform(Read(s), sort: true)));

        tools.Text("json-duplicate-keys", "JSON duplicate key audit", "JSON 重名键检测",
            "Report repeated property names at any object depth", "按路径定位任意深度的重复属性",
            "{\"item\":{\"id\":1,\"id\":2}}",
            Duplicates);

        tools.Text("json-schema", "Infer JSON Schema", "JSON Schema 推断",
            "Create a structural schema for one example; no network access", "从单个样本推断结构约束，完全离线",
            "{\"person\":{\"name\":\"Ada\",\"id\":3},\"labels\":[\"ok\",\"go\"]}",
            s => Pretty(Schema(Read(s))));

        tools.Codec("json-lines", "JSON Lines ⇄ array", "JSON Lines 与数组互转",
            "Convert between one JSON value per line and a JSON array", "在逐行 JSON 值和 JSON 数组之间转换",
            "{\"x\":1}\n{\"x\":2}",
            FromLines, ToLines, "Lines → Array", "行 → 数组", "Array → Lines", "数组 → 行");

        tools.Pair("json-rename", "Recursive JSON key migration", "JSON 字段迁移",
            "Rename properties recursively with a mapping; reject name collisions", "按映射表递归改名，禁止覆盖现有同名字段",
            "{\"items\":[{\"oldId\":3}]}", "Name mapping JSON", "字段映射 JSON", "{\"oldId\":\"id\"}",
            Rename);

        tools.Pair("json-mask", "Structured JSON redaction", "JSON 字段遮盖",
            "Mask values for named keys at every depth, ignoring case", "忽略大小写，在所有层级遮盖指定键的值",
            "{\"people\":[{\"name\":\"Kai\",\"mobile\":\"123\"}]}", "Keys separated by commas", "逗号分隔的键", "mobile,email",
            Mask);

        tools.Pair("json-index-records", "Index records by key", "按键建立对象索引",
            "Turn a record array into a lookup object by a unique string or number", "将记录数组按唯一的字符串或数字字段构造为索引对象",
            "[{\"id\":2,\"name\":\"A\"},{\"id\":4,\"name\":\"B\"}]", "Key field", "主键字段", "id",
            Index);

        tools.Text("json-inverse", "Invert JSON dictionary", "JSON 字典反向索引",
            "Collect all keys of each shared string value", "按相同的字符串值归集原字典的键",
            "{\"sky\":\"blue\",\"leaf\":\"green\",\"sea\":\"blue\"}",
            Invert);

        tools.Text("json-clean-comments", "JSONC cleaner", "JSONC 注释清理",
            "Remove comments and trailing commas without changing strings", "去掉注释及尾随逗号，保留字符串里的符号",
            "{ /* settings */ \"url\":\"https://example.com\", }",
            s => Pretty(JsonNode.Parse(s, documentOptions: new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip })));

        tools.Text("json-unpack", "Unpack embedded JSON", "展开内嵌 JSON",
            "Parse one layer of stringified object or array values", "将被字符串化的对象或数组展开一层",
            "{\"payload\":\"{\\\"x\\\":1}\",\"name\":\"Kai\"}",
            s => Pretty(Transform(Read(s), unpack: true)));

        tools.Pair("json-locate", "Find JSON string values", "JSON 字符串定位",
            "Show JSON Pointers to string values containing a term", "查找包含关键词的字符串并输出指针",
            "{\"tags\":[\"sun\",\"sunflower\",\"leaf\"]}", "Substring", "子串", "sun",
            Locate);

        tools.Codec("json-columnar", "JSON rows ⇄ columns", "JSON 行列式互转",
            "Switch between equal-field records and an object of equal-length arrays", "在等字段记录数组和等长列数组对象间转换",
            "[{\"id\":1,\"x\":4},{\"id\":2,\"x\":8}]",
            Columns, RowsFromColumns, "Rows → Columns", "行 → 列", "Columns → Rows", "列 → 行");

        tools.Pair("json-i18n", "Localization parity check", "本地化资源校验",
            "Compare nested translation paths and brace placeholders", "对比嵌套翻译键和大括号占位符是否完整",
            "{\"hi\":\"Hello {name}\",\"menu\":{\"run\":\"Run\"}}", "Translation JSON", "翻译 JSON", "{\"hi\":\"你好 {user}\"}",
            Localization);

        tools.Text("json-prune", "Prune empty JSON fields", "清理 JSON 空字段",
            "Drop nulls, empty strings and empty containers from objects; retain array indices", "删除对象中的空值、空字符串及空容器，保留数组索引",
            "{\"n\":null,\"x\":0,\"b\":false,\"a\":{\"c\":\"\"},\"v\":[null,2]}",
            s => Pretty(Transform(Read(s), prune: true)));

        tools.Text("json-plist", "JSON to XML property list", "JSON 转 XML 属性列表",
            "Emit Apple plist XML from JSON without null values", "将不含 null 的 JSON 转为 Apple plist XML",
            "{\"Name\":\"Demo\",\"Enabled\":true,\"Ports\":[80,443]}",
            Plist);

        tools.Text("json-expand", "JSON Cartesian product", "JSON 参数组合矩阵",
            "Build up to 1,000 configurations from independent option arrays", "根据独立选项数组生成最多 1000 种配置",
            "{\"os\":[\"Windows\",\"Linux\"],\"arch\":[\"x64\",\"arm64\"]}",
            Product);
    }

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    private static string Pretty(JsonNode? n) => n?.ToJsonString(Options) ?? "null";
    private static JsonNode? Read(string s) => JsonNode.Parse(s, documentOptions: new JsonDocumentOptions { AllowDuplicateProperties = false, MaxDepth = 48 });
    private static JsonArray ArrayOf(JsonNode? n) => n as JsonArray ?? throw new FormatException("Expected an array / 需要数组");
    private static JsonObject ObjectOf(JsonNode? n) => n as JsonObject ?? throw new FormatException("Expected an object / 需要对象");
    private static string Str(JsonNode? n) => n?.GetValueKind() == JsonValueKind.String ? n.GetValue<string>() :
        throw new FormatException("Expected a string / 需要字符串");
    private static string Escape(string key) => key.Replace("~", "~0").Replace("/", "~1");
    private static string[] Tokens(string path)
    {
        if (path == "") return [];
        Require(path.StartsWith('/') && !Regex.IsMatch(path, @"~(?![01])"), "Invalid JSON Pointer / 无效 JSON 指针");
        var parts = path[1..].Split('/');
        Require(parts.Length <= 48, "Pointer too deep / 指针路径过深");
        return parts.Select(x => x.Replace("~1", "/").Replace("~0", "~")).ToArray();
    }

    private static int Position(string token, int max)
    {
        Require(token.Length > 0 && token.All(char.IsAsciiDigit) && (token.Length == 1 || token[0] != '0'),
            "Invalid array index / 数组索引无效");
        return Int(token, 0, max);
    }

    private static JsonNode? Lookup(JsonNode? node, IEnumerable<string> parts)
    {
        foreach (string key in parts)
        {
            if (node is JsonArray a) node = a[Position(key, a.Count - 1)];
            else if (node is JsonObject o && o.TryGetPropertyValue(key, out var child)) node = child;
            else throw new FormatException("Path not found / 路径不存在: " + key);
        }
        return node;
    }

    private static string PatchDiff(string a, string b)
    {
        var edits = new JsonArray();
        int length = 0;
        void Add(string op, string path, JsonNode? value = null)
        {
            length += path.Length;
            Require(length < 250_000 && edits.Count < 4096, "Too many edits / 修改项过多");
            var edit = new JsonObject { ["op"] = op, ["path"] = path };
            if (op != "remove") edit["value"] = value?.DeepClone();
            edits.Add(edit);
        }
        void Compare(JsonNode? old, JsonNode? next, string path)
        {
            if (old is JsonObject x && next is JsonObject y)
            {
                foreach (var (k, v) in x)
                {
                    var child = path + "/" + Escape(k);
                    if (y.TryGetPropertyValue(k, out var current)) Compare(v, current, child);
                    else Add("remove", child);
                }
                foreach (var (k, v) in y)
                    if (!x.ContainsKey(k)) Add("add", path + "/" + Escape(k), v);
            }
            else if (!JsonNode.DeepEquals(old, next)) Add("replace", path, next);
        }
        Compare(Read(a), Read(b), "");
        return Pretty(edits);
    }

    // Edits are applied only to our local parse tree; failures never return partial output.
    // 仅在本地解析树中执行编辑；出错时不会返回半成品。
    private static string Apply(string s, string patch)
    {
        var root = Read(s);
        var edits = ArrayOf(Read(patch));
        Require(edits.Count <= 4096, "Too many changes / 修改项过多");
        foreach (var item in edits)
        {
            var edit = ObjectOf(item);
            string op = Str(edit["op"]);
            var path = Tokens(Str(edit["path"]));
            Require(op is "add" or "remove" or "replace" or "test", "Unsupported operation / 不支持该操作");
            Require(op == "remove" || edit.ContainsKey("value"), "Missing value / 缺少 value");
            var value = edit["value"]?.DeepClone();
            if (op == "test")
            {
                Require(JsonNode.DeepEquals(Lookup(root, path), value), "Test failed / 条件校验失败");
                continue;
            }
            if (path.Length == 0)
            {
                Require(op != "remove", "Cannot remove document root / 不能删除文档根节点");
                root = value;
                continue;
            }
            var parent = Lookup(root, path[..^1]);
            string last = path[^1];
            if (parent is JsonArray array)
            {
                if (op == "add") array.Insert(last == "-" ? array.Count : Position(last, array.Count), value);
                else
                {
                    int index = Position(last, array.Count - 1);
                    if (op == "remove") array.RemoveAt(index); else array[index] = value;
                }
            }
            else
            {
                var obj = ObjectOf(parent);
                Require(op == "add" || obj.ContainsKey(last), "Missing property / 属性不存在");
                if (op == "remove") obj.Remove(last); else obj[last] = value;
            }
        }
        return Pretty(root);
    }

    // Merge-patch null deletes an object member. Arrays are replaced rather than concatenated.
    // 合并补丁中的 null 表示删除对象属性，数组则整体替换而非拼接。
    private static JsonNode? Merge(JsonNode? source, JsonNode? patch)
    {
        if (patch is not JsonObject delta) return patch?.DeepClone();
        var target = source as JsonObject ?? new JsonObject();
        foreach (var (k, v) in delta)
            if (v == null) target.Remove(k);
            else
            {
                var merged = Merge(target[k], v);
                if (!ReferenceEquals(target[k], merged)) target[k] = merged;
            }
        return target;
    }

    private static JsonNode? Transform(JsonNode? node, bool sort = false, bool prune = false, bool unpack = false,
        Dictionary<string, string>? rename = null, HashSet<string>? mask = null)
    {
        JsonNode? Recur(JsonNode? n) => Transform(n, sort, prune, unpack, rename, mask);
        if (node is JsonArray a) return new JsonArray(a.Select(Recur).ToArray());
        if (node is JsonObject o)
        {
            var result = new JsonObject();
            IEnumerable<KeyValuePair<string, JsonNode?>> keys = o;
            if (sort) keys = o.OrderBy(p => p.Key, StringComparer.Ordinal);
            foreach (var (k, v) in keys)
            {
                JsonNode? val = mask?.Contains(k) == true ? JsonValue.Create("***") : Recur(v);
                if (prune && (val is null or JsonArray { Count: 0 } or JsonObject { Count: 0 }
                    || val.GetValueKind() == JsonValueKind.String && Str(val) == "")) continue;
                string name = rename?.GetValueOrDefault(k, k) ?? k;
                Require(!result.ContainsKey(name), "Duplicate key / 键名冲突: " + name);
                result.Add(name, val);
            }
            return result;
        }
        if (unpack && node?.GetValueKind() == JsonValueKind.String && Str(node).TrimStart().FirstOrDefault() is '[' or '{')
        {
            try { return Read(Str(node)); } catch (JsonException) { /* Keep literal text. / 保留普通文本。 */ }
        }
        return node?.DeepClone();
    }

    // Use JsonDocument before building a dictionary so earlier occurrences of a key remain visible.
    // 先用 JsonDocument 遍历再建字典，防止重名键覆盖后无法检测。
    private static string Duplicates(string s)
    {
        using var doc = JsonDocument.Parse(s);
        List<string> hits = [];
        int pathBudget = 500_000;
        void Walk(JsonElement n, string path)
        {
            pathBudget -= path.Length;
            Require(pathBudget >= 0, "Paths too long / 路径总长度超限");
            if (n.ValueKind == JsonValueKind.Object)
            {
                HashSet<string> names = [];
                foreach (var p in n.EnumerateObject())
                {
                    string next = path + "/" + Escape(p.Name);
                    if (!names.Add(p.Name)) hits.Add(next);
                    Walk(p.Value, next);
                }
            }
            else if (n.ValueKind == JsonValueKind.Array)
            {
                int i = 0;
                foreach (var child in n.EnumerateArray()) Walk(child, path + "/" + i++);
            }
        }
        Walk(doc.RootElement, "");
        return hits.Count == 0 ? "No duplicate keys / 没有重名键" : Lines(hits);
    }

    private static JsonObject Schema(JsonNode? node)
    {
        if (node is JsonObject o)
        {
            var props = new JsonObject();
            var required = new JsonArray();
            foreach (var (k, v) in o) { props.Add(k, Schema(v)); required.Add((JsonNode?)k); }
            return new JsonObject { ["type"] = "object", ["properties"] = props, ["required"] = required };
        }
        if (node is JsonArray a)
        {
            var result = new JsonObject { ["type"] = "array" };
            var types = a.Select(Schema).DistinctBy(t => t.ToJsonString()).ToArray();
            if (types.Length == 1) result["items"] = types[0];
            else if (types.Length > 1) result["items"] = new JsonObject { ["anyOf"] = new JsonArray(types) };
            return result;
        }
        string type = node?.GetValueKind() switch
        {
            JsonValueKind.String => "string",
            JsonValueKind.Number => "number",
            JsonValueKind.True or JsonValueKind.False => "boolean",
            _ => "null"
        };
        return new JsonObject { ["type"] = type };
    }

    private static string FromLines(string s) => Pretty(new JsonArray(Rows(s).Select(Read).ToArray()));
    private static string ToLines(string s) => Lines(ArrayOf(Read(s)).Select(v => v?.ToJsonString() ?? "null"));
    private static string Rename(string s, string mapping)
    {
        var keys = ObjectOf(Read(mapping)).ToDictionary(p => p.Key, p => Str(p.Value));
        var root = Read(s);
        Require(keys.Values.All(k => k.Length <= 256), "New key too long / 新键名过长");
        return Pretty(Transform(root, rename: keys));
    }

    private static string Mask(string s, string keys) =>
        Pretty(Transform(Read(s), mask: keys.Split(',', StringSplitOptions.TrimEntries).ToHashSet(StringComparer.OrdinalIgnoreCase)));
    private static string Index(string s, string key)
    {
        var result = new JsonObject();
        foreach (var row in ArrayOf(Read(s)))
        {
            var id = ObjectOf(row)[key];
            Require(id?.GetValueKind() is JsonValueKind.Number or JsonValueKind.String, "Need a number or string key / 键需为数字或字符串");
            result.Add(id!.ToString(), row!.DeepClone());
        }
        return Pretty(result);
    }

    private static string Invert(string s)
    {
        var result = new JsonObject();
        foreach (var (k, v) in ObjectOf(Read(s)))
        {
            string value = Str(v);
            if (!result.ContainsKey(value)) result[value] = new JsonArray();
            ArrayOf(result[value]).Add((JsonNode?)k);
        }
        return Pretty(result);
    }

    // Bound the cumulative pointer footprint, not just depth, for wide nested resources.
    // 对嵌套资源限制指针总长度，防止宽树重复长前缀而占用过多内存。
    private static Dictionary<string, string> StringLeaves(JsonNode? root)
    {
        Dictionary<string, string> result = [];
        int length = 0;
        void Visit(JsonNode? node, string path)
        {
            length += path.Length;
            Require(length <= 500_000, "Paths too long / 路径总长度超限");
            if (node is JsonArray a)
                for (int i = 0; i < a.Count; i++) Visit(a[i], path + "/" + i);
            else if (node is JsonObject o)
                foreach (var (k, v) in o) Visit(v, path + "/" + Escape(k));
            else if (node?.GetValueKind() == JsonValueKind.String) result[path] = Str(node);
        }
        Visit(root, "");
        return result;
    }

    private static string Locate(string s, string term)
    {
        var hits = StringLeaves(Read(s)).Where(p => p.Value.Contains(term, StringComparison.OrdinalIgnoreCase)).ToArray();
        return $"Matches / 匹配: {hits.Length}\n" + Lines(hits.Select(p => $"{p.Key}: {p.Value}"));
    }

    private static string Localization(string source, string translation)
    {
        var original = StringLeaves(Read(source)); var target = StringLeaves(Read(translation));
        static IEnumerable<string> Slots(string s) => Regex.Matches(s, @"\{[\w.]+\}", RegexOptions.NonBacktracking)
            .Select(m => m.Value).Order(StringComparer.Ordinal);
        List<string> errors = [];
        foreach (var (k, v) in original)
            if (!target.TryGetValue(k, out var t)) errors.Add("Missing / 缺少: " + k);
            else if (!Slots(v).SequenceEqual(Slots(t))) errors.Add("Placeholder mismatch / 占位符不符: " + k);
        errors.AddRange(target.Keys.Except(original.Keys).Select(k => "Extra / 多出: " + k));
        return errors.Count == 0 ? "Translation keys match / 翻译键及占位符一致" : Lines(errors);
    }

    private static string Columns(string s)
    {
        var rows = ArrayOf(Read(s)).Select(ObjectOf).ToArray();
        Require(rows.Length > 0 && rows[0].Count > 0, "Need populated records / 需要非空记录");
        var result = new JsonObject();
        foreach (var (k, _) in rows[0]) result[k] = new JsonArray();
        foreach (var row in rows)
        {
            Require(row.Count == result.Count && row.All(p => result.ContainsKey(p.Key)), "Different fields / 字段不一致");
            foreach (var (k, v) in row) ArrayOf(result[k]).Add(v?.DeepClone());
        }
        return Pretty(result);
    }

    private static string RowsFromColumns(string s)
    {
        var fields = ObjectOf(Read(s)).ToDictionary(p => p.Key, p => ArrayOf(p.Value));
        Require(fields.Count > 0 && fields.Values.Select(a => a.Count).Distinct().Count() == 1, "Column lengths differ / 需等长的列数组");
        int count = fields.First().Value.Count;
        Require(count > 0 && (long)count * fields.Keys.Sum(k => k.Length) < 250_000, "Empty or oversized result / 结果为空或过大");
        var result = new JsonArray();
        for (int i = 0; i < count; i++)
        {
            var row = new JsonObject();
            foreach (var (k, v) in fields) row[k] = v[i]?.DeepClone();
            result.Add(row);
        }
        return Pretty(result);
    }

    private static string Plist(string s)
    {
        static XElement Xml(JsonNode? n)
        {
            if (n is JsonArray a) return new XElement("array", a.Select(Xml));
            if (n is JsonObject o) return new XElement("dict", o.SelectMany(p => new[] { new XElement("key", p.Key), Xml(p.Value) }));
            return n?.GetValueKind() switch
            {
                JsonValueKind.True => new XElement("true"),
                JsonValueKind.False => new XElement("false"),
                JsonValueKind.Number => new XElement(long.TryParse(n.ToJsonString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ? "integer" : "real", n.ToJsonString()),
                JsonValueKind.String => new XElement("string", Str(n)),
                _ => throw new FormatException("No plist null type / plist 无 null 类型")
            };
        }
        return new XElement("plist", new XAttribute("version", "1.0"), Xml(Read(s))).ToString();
    }

    private static string Product(string s)
    {
        var fields = ObjectOf(Read(s)).ToDictionary(p => p.Key, p => ArrayOf(p.Value));
        Require(fields.Count is > 0 and <= 32, "Use 1–32 dimensions / 请使用 1–32 个维度");
        int count = 1;
        foreach (var a in fields.Values)
        {
            Require(a.Count > 0 && count * a.Count <= 1000, "Use 1–1000 combinations / 组合数应为 1–1000");
            count *= a.Count;
        }
        Require((long)count * fields.Sum(p => (long)p.Key.Length + p.Value.ToJsonString().Length / p.Value.Count) < 400_000,
            "Result too large / 结果过大");
        var result = new JsonArray();
        for (int i = 0; i < count; i++)
        {
            var item = new JsonObject();
            int index = i;
            foreach (var (key, values) in fields)
            {
                item[key] = values[index % values.Count]?.DeepClone();
                index /= values.Count;
            }
            result.Add(item);
        }
        return Pretty(result);
    }
}
