using AllTheToolkit.Core.Tools.Network;
using AllTheToolkit.WinUI.Localization;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Network;

/// <summary>
/// Calculates IPv4 CIDR network range, masks and host counts.
/// 根据 IPv4 CIDR 计算网段、掩码、广播地址与主机数。
/// </summary>
public sealed partial class SubnetCalculatorPage : Page
{
    public sealed record SubnetRow(string Label, string Value);

    public SubnetCalculatorPage()
    {
        InitializeComponent();
        CidrInput.Text = "192.168.1.10/24";
    }

    private void Input_Changed(object sender, TextChangedEventArgs e)
    {
        ErrorBar.IsOpen = false;
        if (string.IsNullOrWhiteSpace(CidrInput.Text))
        {
            ResultsList.ItemsSource = null;
            return;
        }

        try
        {
            var info = SubnetCalculator.Calculate(CidrInput.Text);
            ResultsList.ItemsSource = new SubnetRow[]
            {
                new(Loc.Get("Subnet.Network"), info.NetworkAddress),
                new(Loc.Get("Subnet.Broadcast"), info.BroadcastAddress),
                new(Loc.Get("Subnet.Mask"), info.SubnetMask),
                new(Loc.Get("Subnet.Wildcard"), info.WildcardMask),
                new(Loc.Get("Subnet.Range"), $"{info.FirstUsable} – {info.LastUsable}"),
                new(Loc.Get("Subnet.Total"), info.TotalHosts.ToString("N0", Loc.Culture)),
                new(Loc.Get("Subnet.Usable"), info.UsableHosts.ToString("N0", Loc.Culture)),
            };
        }
        catch (Exception ex)
        {
            ResultsList.ItemsSource = null;
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    // Copy the result text to the clipboard.

    // 将结果文本复制到剪贴板。

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string value } btn)
            UiHelpers.Copy(value, btn);
    }
}
