using System.Text;

namespace AllTheToolkit.Core.Tools.Developer;

/// <summary>
/// Encodes and decodes Base64 (standard and URL-safe).
/// Base64 编码与解码（标准与 URL 安全）。
/// </summary>
public static class Base64Codec
{
    /// <summary>
    /// Encodes UTF-8 text to Base64.
    /// 将 UTF-8 文本编码为 Base64。
    /// </summary>
    public static string Encode(string text, bool urlSafe = false)
    {
        string result = Convert.ToBase64String(Encoding.UTF8.GetBytes(text ?? ""));

        if (urlSafe)
            result = result.TrimEnd('=').Replace('+', '-').Replace('/', '_');

        return result;
    }

    /// <summary>
    /// Decodes Base64 (either alphabet, padding optional) to UTF-8 text.
    /// Throws FormatException on invalid input.
    /// 将 Base64（任意字母表，填充可省略）解码为 UTF-8 文本；输入无效时抛出 FormatException。
    /// </summary>
    public static string Decode(string base64)
    {
        var sb = new StringBuilder(base64?.Length ?? 0);

        foreach (char c in base64 ?? "")
        {
            if (char.IsWhiteSpace(c))
                continue;

            sb.Append(c switch { '-' => '+', '_' => '/', _ => c });
        }

        int remainder = sb.Length % 4;

        if (remainder == 1)
            throw new FormatException("Invalid Base64 length.");

        if (remainder > 0)
            sb.Append('=', 4 - remainder);

        byte[] bytes = Convert.FromBase64String(sb.ToString());

        // Strict UTF-8 so binary data is reported instead of garbled.
        // 使用严格 UTF-8，二进制数据会报错而不是显示乱码。
        return new UTF8Encoding(false, true).GetString(bytes);
    }
}
