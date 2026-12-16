using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AllTheToolkit.Core.Tools;

// Release publishing trims reflection metadata. Keep the exact JSON shapes used by both UIs.
// 发布裁剪会移除反射元数据；在编译时保留原生页面和动态工具实际使用的 JSON 类型。
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(Dictionary<string, string>), TypeInfoPropertyName = "Fields")]
[JsonSerializable(typeof(List<Dictionary<string, string>>), TypeInfoPropertyName = "Rows")]
public sealed partial class ToolJsonContext : JsonSerializerContext
{
    // Do not apply this relaxed encoder to strings embedded in code.
    // 宽松转义仅供直接显示的 JSON 使用，不用于嵌入代码的字符串。
    public static ToolJsonContext Pretty { get; } = new(new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    });
}
