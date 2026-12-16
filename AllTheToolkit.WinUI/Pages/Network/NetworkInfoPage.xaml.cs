using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using AllTheToolkit.WinUI.Localization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Network;

/// <summary>
/// Lists local network interfaces and tests TCP port connectivity.
/// 查看本机网络接口信息并测试 TCP 端口连通性。
/// </summary>
public sealed partial class NetworkInfoPage : Page
{
    public sealed record InterfaceRow(string Name, string Status, string Addresses, string Mac);

    public NetworkInfoPage()
    {
        InitializeComponent();
        LoadInterfaces();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => LoadInterfaces();

    private void LoadInterfaces()
    {
        var rows = new List<InterfaceRow>();

        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (nic.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                continue;

            var ips = nic.GetIPProperties().UnicastAddresses
                .Select(a => a.Address.ToString())
                .ToArray();

            if (ips.Length == 0)
                continue;

            string mac = string.Join(":", nic.GetPhysicalAddress().GetAddressBytes().Select(b => b.ToString("X2")));
            rows.Add(new InterfaceRow(
                nic.Name,
                $"{nic.OperationalStatus} · {nic.NetworkInterfaceType}",
                string.Join("   |   ", ips),
                string.IsNullOrEmpty(mac) ? "" : $"MAC: {mac}"));
        }

        InterfacesList.ItemsSource = rows;
    }

    private async void TestPort_Click(object sender, RoutedEventArgs e)
    {
        string host = HostBox.Text.Trim();
        int port = double.IsNaN(PortBox.Value) ? 80 : Math.Clamp((int)PortBox.Value, 1, 65535);

        if (string.IsNullOrEmpty(host))
            return;

        TestButton.IsEnabled = false;
        PortResultBar.IsOpen = false;

        try
        {
            var sw = Stopwatch.StartNew();
            using var client = new TcpClient();
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await client.ConnectAsync(host, port, cts.Token);
            sw.Stop();

            PortResultBar.Severity = InfoBarSeverity.Success;
            PortResultBar.Message = Loc.Format("Net.Open", port, host, sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            PortResultBar.Severity = InfoBarSeverity.Error;
            PortResultBar.Message = Loc.Format("Net.Closed", port, host, ex.Message);
        }
        finally
        {
            PortResultBar.IsOpen = true;
            TestButton.IsEnabled = true;
        }
    }
}
