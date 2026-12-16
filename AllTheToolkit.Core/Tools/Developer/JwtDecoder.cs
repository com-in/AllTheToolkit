using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace AllTheToolkit.Core.Tools.Developer;

/// <summary>
/// Decodes JWT header and payload locally without verifying signatures.
/// 本地解码 JWT 头部和载荷（不验证签名）。
/// </summary>
public static class JwtDecoder
{
    public sealed record JwtDecodeResult(string HeaderJson, string PayloadJson, DateTimeOffset? ExpiresAt);

    public static JwtDecodeResult Decode(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new FormatException("Token is empty.");

        string[] parts = token.Trim().Split('.');
        if (parts.Length < 2)
            throw new FormatException("JWT must contain at least header and payload.");

        string headerRaw = Base64Codec.Decode(parts[0]);
        string payloadRaw = Base64Codec.Decode(parts[1]);

        string headerJson = PrettyJson(headerRaw);
        string payloadJson = PrettyJson(payloadRaw);

        DateTimeOffset? exp = null;
        using (var doc = JsonDocument.Parse(payloadRaw))
        {
            if (doc.RootElement.TryGetProperty("exp", out var expProp) && expProp.TryGetInt64(out long unix))
                exp = DateTimeOffset.FromUnixTimeSeconds(unix);
        }

        return new JwtDecodeResult(headerJson, payloadJson, exp);
    }

    private static string PrettyJson(string raw)
    {
        using var doc = JsonDocument.Parse(raw);
        return JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }
}
