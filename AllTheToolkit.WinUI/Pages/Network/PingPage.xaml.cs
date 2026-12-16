using System.Net.NetworkInformation;
using AllTheToolkit.WinUI.Localization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Network;

/// <summary>
/// Sends ICMP Echo (Ping) requests to a target host and computes RTT statistics.
/// 向目标主机发送 ICMP Echo（Ping）请求并计算往返延迟统计。
/// </summary>
public sealed partial class PingPage : Page
{
    public PingPage()
    {
        InitializeComponent();
    }

    private async void Ping_Click(object sender, RoutedEventArgs e)
    {
        string host = HostBox.Text.Trim();
        if (string.IsNullOrEmpty(host)) return;
        int count = double.IsNaN(CountBox.Value) ? 4 : Math.Clamp((int)CountBox.Value, 1, 20);

        PingButton.IsEnabled = false;
        SummaryBar.IsOpen = false;
        LogBox.Text = "";

        var rtts = new List<long>();
        using var ping = new Ping();

        try
        {
            for (int i = 1; i <= count; i++)
            {
                var reply = await ping.SendPingAsync(host, 2000);
                if (reply.Status == IPStatus.Success)
                {
                    rtts.Add(reply.RoundtripTime);
                    LogBox.Text += $"[{i}/{count}] Reply from {reply.Address}: time={reply.RoundtripTime}ms TTL={reply.Options?.Ttl}\n";
                }
                else
                {
                    LogBox.Text += $"[{i}/{count}] {reply.Status}\n";
                }

                if (i < count) await Task.Delay(300);
            }

            int lost = count - rtts.Count;
            if (rtts.Count > 0)
            {
                SummaryBar.Severity = lost == 0 ? InfoBarSeverity.Success : InfoBarSeverity.Warning;
                SummaryBar.Message = Loc.Format("Ping.Summary", rtts.Count, count, rtts.Min(), rtts.Average(), rtts.Max());
            }
            else
            {
                SummaryBar.Severity = InfoBarSeverity.Error;
                SummaryBar.Message = Loc.Get("Ping.AllLost");
            }
            SummaryBar.IsOpen = true;
        }
        catch (Exception ex)
        {
            SummaryBar.Severity = InfoBarSeverity.Error;
            SummaryBar.Message = ex.Message;
            SummaryBar.IsOpen = true;
        }
        finally
        {
            PingButton.IsEnabled = true;
        }
    }
}
