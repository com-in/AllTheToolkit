using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AllTheToolkit.Core.Tools.Developer;

/// <summary>
/// Formats, minifies and validates JSON text.
/// 格式化、压缩和校验 JSON 文本。
/// </summary>
public static class JsonFormatter
{
    private static readonly JsonDocumentOptions DocumentOptions = new()
    {
        AllowTrailingCommas = true,
        CommentHandling = JsonCommentHandling.Skip
    };

    /// <summary>
    /// Pretty-prints JSON. indent = 0 means tab indentation.
    /// 美化 JSON。indent 为 0 表示使用制表符缩进。
    /// </summary>
    public static string Format(string json, int indent = 2, bool sortKeys = false)
    {
        JsonNode? node = Parse(json);

        if (sortKeys)
            node = Sort(node);

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IndentCharacter = indent == 0 ? '\t' : ' ',
            IndentSize = indent == 0 ? 1 : indent,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        return node?.ToJsonString(options) ?? "null";
    }

    /// <summary>
    /// Removes all insignificant whitespace.
    /// 移除所有无意义的空白字符。
    /// </summary>
    public static string Minify(string json)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = false,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        return Parse(json)?.ToJsonString(options) ?? "null";
    }

    /// <summary>
    /// Parses JSON; throws JsonException with line/position on failure.
    /// 解析 JSON；失败时抛出带行号和位置的 JsonException。
    /// </summary>
    private static JsonNode? Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return JsonNode.Parse(json, documentOptions: DocumentOptions);
    }

    // Recursively sort object keys (ordinal).
    // 递归按序号顺序排列对象键。
    private static JsonNode? Sort(JsonNode? node) => node switch
    {
        JsonObject obj => new JsonObject(obj
            .OrderBy(p => p.Key, StringComparer.Ordinal)
            .Select(p => KeyValuePair.Create(p.Key, Sort(p.Value)))
            .ToList()),
        JsonArray arr => new JsonArray(arr.Select(Sort).ToArray()),
        _ => node?.DeepClone()
    };
}
