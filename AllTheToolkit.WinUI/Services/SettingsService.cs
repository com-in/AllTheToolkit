using AllTheToolkit.Core.Tools;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AllTheToolkit.WinUI.Services;

/// <summary>
/// User settings persisted as JSON.
/// 以 JSON 形式持久化的用户设置。
/// </summary>
public sealed class AppSettings
{
    public string Language { get; set; } = "system";      // system | en-US | zh-CN
    public string Theme { get; set; } = "system";         // system | light | dark
    public string Backdrop { get; set; } = "mica";        // mica | micaalt | acrylic | none
    public string NavPane { get; set; } = "left";         // left | compact | top
    public bool ShowWelcomeBanner { get; set; } = true;
    public bool ShowCopyNotification { get; set; } = true;
    public int MaxRecent { get; set; } = 8;
    public List<string> Recent { get; set; } = new();
    public List<string> Favorites { get; set; } = new();
}

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(AppSettings))]
internal sealed partial class SettingsJsonContext : JsonSerializerContext;

/// <summary>
/// Loads and saves settings under %LocalAppData%\AllTheToolkit.
/// 在 %LocalAppData%\AllTheToolkit 下读写设置。
/// </summary>
public static class SettingsService
{
    public static string Folder { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AllTheToolkit");

    private static string FilePath => Path.Combine(Folder, "settings.json");

    public static AppSettings Current { get; private set; } = Load();

    private static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                var settings = JsonSerializer.Deserialize(json, SettingsJsonContext.Default.AppSettings) ?? new();
                // Normalize aliases in memory only. Preserve order; the first recent result wins.
                // 只在内存中合并历史别名，保留原有顺序并优先保留最近访问项。
                settings.Favorites = Normalize(settings.Favorites);
                settings.Recent = Normalize(settings.Recent);
                return settings;
            }
        }
        catch (Exception)
        {
            // Corrupted file: fall back to defaults.
            // 文件损坏：回退到默认设置。
        }

        return new AppSettings();
    }

    private static List<string> Normalize(List<string>? ids) =>
        (ids ?? []).Where(s => !string.IsNullOrWhiteSpace(s)).Select(ToolIds.Canonical).Distinct().ToList();

    public static void Save()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Current, SettingsJsonContext.Default.AppSettings));
        }
        catch (Exception)
        {
            // Settings are non-critical; ignore IO errors.
            // 设置不是关键数据，忽略 IO 错误。
        }
    }

    public static void Reset()
    {
        Current = new AppSettings();
        Save();
    }

    public static void AddRecent(string id)
    {
        var recent = Current.Recent;
        recent.Remove(id);

        if (Current.MaxRecent <= 0)
            return;

        recent.Insert(0, id);

        if (recent.Count > Current.MaxRecent)
            recent.RemoveRange(Current.MaxRecent, recent.Count - Current.MaxRecent);

        Save();
    }

    public static bool IsFavorite(string id) => Current.Favorites.Contains(id);

    public static void ToggleFavorite(string id)
    {
        if (!Current.Favorites.Remove(id))
            Current.Favorites.Add(id);

        Save();
    }
}
