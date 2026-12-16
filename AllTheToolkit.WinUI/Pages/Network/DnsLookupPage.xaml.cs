using System.Net;
using System.Net.Sockets;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Network;

/// <summary>
/// Resolves hostnames to IPv4/IPv6 addresses using local DNS.
/// 使用本地 DNS 解析域名对应的 IPv4/IPv6 地址。
/// </summary>
public sealed partial class DnsLookupPage : Page
{
    public sealed record DnsRow(string Type, string Value);

    public DnsLookupPage()
    {
        InitializeComponent();
    }

    private async void Lookup_Click(object sender, RoutedEventArgs e)
    {
        string host = HostBox.Text.Trim();
        if (string.IsNullOrEmpty(host)) return;

        LookupButton.IsEnabled = false;
        ErrorBar.IsOpen = false;
        ResultsList.ItemsSource = null;

        try
        {
            var entry = await Dns.GetHostEntryAsync(host);
            var rows = new List<DnsRow> { new("HostName", entry.HostName) };

            foreach (var addr in entry.AddressList)
            {
                string type = addr.AddressFamily == AddressFamily.InterNetworkV6 ? "AAAA" : "A";
                rows.Add(new DnsRow(type, addr.ToString()));
            }

            ResultsList.ItemsSource = rows;
        }
        catch (Exception ex)
        {
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
        finally
        {
            LookupButton.IsEnabled = true;
        }
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string v } btn)
            UiHelpers.Copy(v, btn);
    }
}
