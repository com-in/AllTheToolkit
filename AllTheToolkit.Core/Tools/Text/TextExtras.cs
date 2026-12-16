using System.Text;

namespace AllTheToolkit.Core.Tools.Text;

/// <summary>
/// Text line operations (sort, dedupe, reverse, trim, number, shuffle).
/// 文本行处理工具（排序、去重、反转、去空行、加行号、随机打乱）。
/// </summary>
public static class LineTools
{
    private static string[] Lines(string text) => (text ?? "").Replace("\r\n", "\n").Split('\n');

    public static string SortAsc(string text) => string.Join(Environment.NewLine, Lines(text).OrderBy(l => l, StringComparer.CurrentCultureIgnoreCase));
    public static string SortDesc(string text) => string.Join(Environment.NewLine, Lines(text).OrderByDescending(l => l, StringComparer.CurrentCultureIgnoreCase));
    public static string SortByLength(string text) => string.Join(Environment.NewLine, Lines(text).OrderBy(l => l.Length));
    public static string Deduplicate(string text) => string.Join(Environment.NewLine, Lines(text).Distinct());
    public static string Reverse(string text) => string.Join(Environment.NewLine, Lines(text).Reverse());
    public static string RemoveEmpty(string text) => string.Join(Environment.NewLine, Lines(text).Where(l => !string.IsNullOrWhiteSpace(l)));
    public static string TrimLines(string text) => string.Join(Environment.NewLine, Lines(text).Select(l => l.Trim()));
    public static string NumberLines(string text) => string.Join(Environment.NewLine, Lines(text).Select((l, i) => $"{i + 1}. {l}"));
    public static string Shuffle(string text) => string.Join(Environment.NewLine, Lines(text).OrderBy(_ => Random.Shared.Next()));
}

/// <summary>
/// International Morse code encoder / decoder.
/// 国际摩尔斯电码编解码器。
/// </summary>
public static class MorseCodec
{
    private static readonly Dictionary<char, string> ToMorseMap = new()
    {
        ['A'] = ".-", ['B'] = "-...", ['C'] = "-.-.", ['D'] = "-..", ['E'] = ".",
        ['F'] = "..-.", ['G'] = "--.", ['H'] = "....", ['I'] = "..", ['J'] = ".---",
        ['K'] = "-.-", ['L'] = ".-..", ['M'] = "--", ['N'] = "-.", ['O'] = "---",
        ['P'] = ".--.", ['Q'] = "--.-", ['R'] = ".-.", ['S'] = "...", ['T'] = "-",
        ['U'] = "..-", ['V'] = "...-", ['W'] = ".--", ['X'] = "-..-", ['Y'] = "-.--",
        ['Z'] = "--..",
        ['0'] = "-----", ['1'] = ".----", ['2'] = "..---", ['3'] = "...--", ['4'] = "....-",
        ['5'] = ".....", ['6'] = "-....", ['7'] = "--...", ['8'] = "---..", ['9'] = "----.",
        ['.'] = ".-.-.-", [','] = "--..--", ['?'] = "..--..", ['!'] = "-.-.--", ['/'] = "-..-.",
        ['-'] = "-....-", ['@'] = ".--.-."
    };

    private static readonly Dictionary<string, char> FromMorseMap =
        ToMorseMap.ToDictionary(kv => kv.Value, kv => kv.Key);

    public static string Encode(string text)
    {
        var tokens = new List<string>();
        foreach (char raw in (text ?? "").ToUpperInvariant())
        {
            if (raw == ' ')
                tokens.Add("/");
            else if (ToMorseMap.TryGetValue(raw, out var code))
                tokens.Add(code);
        }
        return string.Join(' ', tokens);
    }

    public static string Decode(string morse)
    {
        var sb = new StringBuilder();
        foreach (string token in (morse ?? "").Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token == "/")
                sb.Append(' ');
            else if (FromMorseMap.TryGetValue(token, out char ch))
                sb.Append(ch);
            else
                sb.Append('?');
        }
        return sb.ToString();
    }
}

/// <summary>
/// Generates Latin or Chinese placeholder text.
/// 生成英文或中文占位文本。
/// </summary>
public static class LoremGenerator
{
    private static readonly string[] LatinSentences =
    {
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit.",
        "Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.",
        "Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris.",
        "Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore.",
        "Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia.",
        "Curabitur pretium tincidunt lacus, nulla gravida orci a odio."
    };

    private static readonly string[] ChineseSentences =
    {
        "本地就可以完成的事，为何要联网？",
        "所有数据处理均在您的设备上独立运行，无需上传至任何远程服务器。",
        "轻量级架构确保应用启动迅速、资源占用极低，关闭即退出不留后台。",
        "模块化设计让您可以按需扩展各类实用工具，随时应对日常开发与办公需求。",
        "清晰的界面布局与流畅的交互体验，帮助您更专注于手头的工作。"
    };

    public static string Generate(int paragraphs, bool chinese)
    {
        var pool = chinese ? ChineseSentences : LatinSentences;
        var list = new List<string>(paragraphs);

        for (int p = 0; p < paragraphs; p++)
        {
            var sb = new StringBuilder();
            for (int s = 0; s < 4; s++)
            {
                sb.Append(pool[(p * 2 + s) % pool.Length]);
                if (!chinese && s < 3) sb.Append(' ');
            }
            list.Add(sb.ToString());
        }

        return string.Join(Environment.NewLine + Environment.NewLine, list);
    }
}
