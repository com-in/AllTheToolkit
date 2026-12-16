using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using AllTheToolkit.WinUI.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AllTheToolkit.WinUI.Pages.Documents;

/// <summary>
/// Converts between .env / KEY=VALUE files and JSON objects.
/// 在 .env / KEY=VALUE 配置文件与 JSON 对象之间互转。
/// </summary>
public sealed partial class EnvJsonPage : Page
{
    private bool _initialized;

    public EnvJsonPage()
    {
        InitializeComponent();
        InputBox.Text = "# App config\nAPP_NAME=AllTheToolkit\nAPP_PORT=8080\nOFFLINE_MODE=true";
        _initialized = true;
        Convert();
    }

    private void Changed(object sender, SelectionChangedEventArgs e) => Convert();
    private void Input_Changed(object sender, TextChangedEventArgs e) => Convert();

    private void Convert()
    {
        if (!_initialized) return;
        ErrorBar.IsOpen = false;

        if (string.IsNullOrWhiteSpace(InputBox.Text))
        {
            OutputBox.Text = "";
            return;
        }

        try
        {
            OutputBox.Text = ModeSelector.SelectedIndex == 0
                ? EnvToJson(InputBox.Text)
                : JsonToEnv(InputBox.Text);
        }
        catch (Exception ex)
        {
            OutputBox.Text = "";
            ErrorBar.Message = ex.Message;
            ErrorBar.IsOpen = true;
        }
    }

    private static string EnvToJson(string text)
    {
        var dict = new Dictionary<string, string>();
        foreach (string raw in text.Replace("\r\n", "\n").Split('\n'))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#') || line.StartsWith(';')) continue;
            int eq = line.IndexOf('=');
            if (eq <= 0) continue;
            string key = line[..eq].Trim();
            string val = line[(eq + 1)..].Trim().Trim('"');
            dict[key] = val;
        }
        return JsonSerializer.Serialize(dict, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    private static string JsonToEnv(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Object)
            throw new FormatException("JSON root must be an object.");

        var sb = new StringBuilder();
        foreach (var prop in doc.RootElement.EnumerateObject())
        {
            string v = prop.Value.ValueKind == JsonValueKind.String ? prop.Value.GetString() ?? "" : prop.Value.GetRawText();
            if (v.Contains(' ')) v = $"\"{v}\"";
            sb.AppendLine($"{prop.Name}={v}");
        }
        return sb.ToString().TrimEnd();
    }

    private void Swap_Click(object sender, RoutedEventArgs e)
    {
        string output = OutputBox.Text;
        ModeSelector.SelectedIndex = ModeSelector.SelectedIndex == 0 ? 1 : 0;
        InputBox.Text = output;
    }

    private void Copy_Click(object sender, RoutedEventArgs e) => UiHelpers.Copy(OutputBox.Text, sender as FrameworkElement);
    private void Clear_Click(object sender, RoutedEventArgs e) { InputBox.Text = ""; OutputBox.Text = ""; ErrorBar.IsOpen = false; }
}
