using System.Globalization;
using AllTheToolkit.Core.Tools.Developer;
using AllTheToolkit.WinUI.Localization;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Developer;

/// <summary>
/// Decodes JWT header and payload locally and checks expiration.
/// 在本地解析 JWT 头部与载荷并检查过期时间。
/// </summary>
public sealed partial class JwtDecoderPage : Page
{
    public JwtDecoderPage()
    {
        InitializeComponent();
    }

    private void Token_Changed(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TokenInput.Text))
        {
            HeaderBox.Text = "";
            PayloadBox.Text = "";
            StatusBar.IsOpen = false;
            return;
        }

        try
        {
            var result = JwtDecoder.Decode(TokenInput.Text);
            HeaderBox.Text = result.HeaderJson;
            PayloadBox.Text = result.PayloadJson;

            if (result.ExpiresAt is DateTimeOffset exp)
            {
                string time = exp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss zzz", CultureInfo.InvariantCulture);
                bool expired = exp < DateTimeOffset.UtcNow;
                StatusBar.Severity = expired ? InfoBarSeverity.Warning : InfoBarSeverity.Success;
                StatusBar.Message = Loc.Format(expired ? "Jwt.Expired" : "Jwt.ValidUntil", time);
                StatusBar.IsOpen = true;
            }
            else
            {
                StatusBar.IsOpen = false;
            }
        }
        catch (Exception ex)
        {
            HeaderBox.Text = "";
            PayloadBox.Text = "";
            StatusBar.Severity = InfoBarSeverity.Error;
            StatusBar.Message = ex.Message;
            StatusBar.IsOpen = true;
        }
    }
}
