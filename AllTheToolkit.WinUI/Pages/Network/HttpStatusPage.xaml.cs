using AllTheToolkit.WinUI.Localization;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Network;

/// <summary>
/// Searchable offline reference for standard HTTP status codes.
/// 可离线搜索的标准 HTTP 状态码速查页面。
/// </summary>
public sealed partial class HttpStatusPage : Page
{
    public sealed record StatusRow(string Code, string Name, string Meaning);

    private static readonly (string Code, string Name, string En, string Zh)[] AllCodes =
    {
        ("100", "Continue", "Client should continue sending the request.", "客户端应继续发送请求。"),
        ("101", "Switching Protocols", "Server is switching protocols (e.g. WebSocket).", "服务器正在切换协议（如 WebSocket）。"),
        ("200", "OK", "The request succeeded.", "请求成功。"),
        ("201", "Created", "A new resource was created.", "已成功创建新资源。"),
        ("204", "No Content", "Succeeded with no response body.", "请求成功，无返回内容。"),
        ("206", "Partial Content", "Returning part of the resource (Range request).", "返回部分内容（断点续传/分片）。"),
        ("301", "Moved Permanently", "Resource permanently moved to a new URL.", "资源已永久重定向到新 URL。"),
        ("302", "Found", "Temporary redirect.", "临时重定向。"),
        ("304", "Not Modified", "Cached version is still valid.", "资源未修改，可使用本地缓存。"),
        ("307", "Temporary Redirect", "Temporary redirect keeping HTTP method.", "临时重定向且保持原请求方法。"),
        ("308", "Permanent Redirect", "Permanent redirect keeping HTTP method.", "永久重定向且保持原请求方法。"),
        ("400", "Bad Request", "Malformed request syntax or parameters.", "请求语法或参数有误。"),
        ("401", "Unauthorized", "Authentication is required.", "需要身份认证。"),
        ("403", "Forbidden", "Server refuses to authorize the request.", "服务器拒绝访问（无权限）。"),
        ("404", "Not Found", "The requested resource does not exist.", "请求的资源不存在。"),
        ("405", "Method Not Allowed", "HTTP method not supported for this resource.", "不支持该 HTTP 请求方法。"),
        ("408", "Request Timeout", "Server timed out waiting for the request.", "请求超时。"),
        ("409", "Conflict", "Request conflicts with current resource state.", "请求与资源当前状态冲突。"),
        ("413", "Payload Too Large", "Request body exceeds server limit.", "请求体过大。"),
        ("418", "I'm a teapot", "RFC 2324 Easter egg.", "我是一个茶壶（RFC 2324 彩蛋）。"),
        ("422", "Unprocessable Entity", "Semantic / validation error.", "请求语义或校验失败。"),
        ("429", "Too Many Requests", "Rate limit exceeded.", "请求过于频繁（触发限流）。"),
        ("500", "Internal Server Error", "Unexpected server error.", "服务器内部错误。"),
        ("502", "Bad Gateway", "Invalid response from upstream server.", "网关错误（上游响应无效）。"),
        ("503", "Service Unavailable", "Server overloaded or under maintenance.", "服务暂不可用（过载或维护中）。"),
        ("504", "Gateway Timeout", "Upstream server timed out.", "网关超时。"),
    };

    public HttpStatusPage()
    {
        InitializeComponent();
        ApplyFilter("");
    }

    private void Filter_Changed(object sender, TextChangedEventArgs e) => ApplyFilter(FilterBox.Text);

    private void ApplyFilter(string query)
    {
        query = query.Trim();
        bool zh = Loc.IsChinese;

        CodesList.ItemsSource = AllCodes
            .Where(c => string.IsNullOrEmpty(query) ||
                        c.Code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.En.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Zh.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Select(c => new StatusRow(c.Code, c.Name, zh ? c.Zh : c.En))
            .ToArray();
    }
}
