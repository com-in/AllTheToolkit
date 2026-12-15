using System.Globalization;
using Microsoft.UI.Xaml.Markup;

namespace AllTheToolkit.WinUI.Localization;

/// <summary>
/// Simple runtime localization (English / Simplified Chinese).
/// 简单的运行时本地化（英文 / 简体中文）。
/// </summary>
public static class Loc
{
    /// <summary>
    /// Supported language setting values.
    /// 支持的语言设置值。
    /// </summary>
    public const string System = "system";
    public const string English = "en-US";
    public const string Chinese = "zh-CN";

    /// <summary>
    /// True when the effective UI language is Chinese.
    /// 当前实际界面语言是否为中文。
    /// </summary>
    public static bool IsChinese { get; private set; }

    /// <summary>
    /// Culture matching the effective UI language.
    /// 与当前界面语言对应的区域性。
    /// </summary>
    public static CultureInfo Culture { get; private set; } = CultureInfo.CurrentUICulture;

    /// <summary>
    /// Applies a language setting ("system", "en-US" or "zh-CN").
    /// 应用语言设置（"system"、"en-US" 或 "zh-CN"）。
    /// </summary>
    public static void Initialize(string? setting)
    {
        IsChinese = setting switch
        {
            Chinese => true,
            English => false,
            _ => CultureInfo.CurrentUICulture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase)
        };

        Culture = CultureInfo.GetCultureInfo(IsChinese ? Chinese : English);
    }

    /// <summary>
    /// Returns the localized string for a key (the key itself if missing).
    /// 返回键对应的本地化字符串（缺失时返回键本身）。
    /// </summary>
    public static string Get(string key)
    {
        return Strings.Table.TryGetValue(key, out var value)
            ? (IsChinese ? value.Zh : value.En)
            : key;
    }

    /// <summary>
    /// Returns a localized, formatted string.
    /// 返回格式化后的本地化字符串。
    /// </summary>
    public static string Format(string key, params object?[] args)
    {
        return string.Format(Culture, Get(key), args);
    }
}

/// <summary>
/// XAML markup extension: Text="{l:L Key=Some.Key}".
/// XAML 标记扩展：Text="{l:L Key=Some.Key}"。
/// </summary>
[MarkupExtensionReturnType(ReturnType = typeof(string))]
public sealed partial class L : MarkupExtension
{
    public string Key { get; set; } = "";

    protected override object ProvideValue() => Loc.Get(Key);
}
