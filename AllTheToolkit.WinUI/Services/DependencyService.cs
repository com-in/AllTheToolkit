using System.IO.Compression;
using System.Net.Http;
using AllTheToolkit.WinUI.Localization;

namespace AllTheToolkit.WinUI.Services;

/// <summary>
/// Describes an external CLI dependency that can be downloaded on demand.
/// 描述一个可按需下载的外部命令行依赖项。
/// </summary>
public sealed record DependencyInfo(
    string Id,
    string DownloadUrl,
    string MainExecutable,
    string[] ExtractFiles,
    bool IsZip)
{
    public string Name => Loc.Get($"Dep.{Id}.Name");
    public string Description => Loc.Get($"Dep.{Id}.Desc");
}

public enum DependencyPhase
{
    Downloading,
    Extracting
}

public sealed record DownloadProgress(
    DependencyPhase Phase,
    long BytesReceived,
    long? TotalBytes)
{
    public double? Percentage => TotalBytes is > 0
        ? Math.Clamp((double)BytesReceived / TotalBytes.Value * 100.0, 0, 100)
        : null;
}

/// <summary>
/// Manages downloading, extracting and locating optional external dependencies (e.g. FFmpeg).
/// 管理可选外部依赖项（如 FFmpeg）的下载、解压与路径查找。
/// </summary>
public static class DependencyService
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromMinutes(30)
    };

    static DependencyService()
    {
        Http.DefaultRequestHeaders.UserAgent.ParseAdd("AllTheToolkit/1.0");
    }

    public static string DependenciesFolder { get; } = Path.Combine(
        SettingsService.Folder,
        "dependencies");

    public static IReadOnlyList<DependencyInfo> All { get; } = new DependencyInfo[]
    {
        new(
            Id: "ffmpeg",
            DownloadUrl: "https://www.gyan.dev/ffmpeg/builds/ffmpeg-release-essentials.zip",
            MainExecutable: "ffmpeg.exe",
            ExtractFiles: new[] { "ffmpeg.exe", "ffprobe.exe" },
            IsZip: true),
        new(
            Id: "7zip",
            DownloadUrl: "https://www.7-zip.org/a/7zr.exe",
            MainExecutable: "7zr.exe",
            ExtractFiles: new[] { "7zr.exe" },
            IsZip: false),
        new(
            Id: "ytdlp",
            DownloadUrl: "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe",
            MainExecutable: "yt-dlp.exe",
            ExtractFiles: new[] { "yt-dlp.exe" },
            IsZip: false),
    };

    public static string GetInstallDir(DependencyInfo dep) => Path.Combine(DependenciesFolder, dep.Id);

    public static string GetExecutablePath(DependencyInfo dep) => Path.Combine(GetInstallDir(dep), dep.MainExecutable);

    /// <summary>
    /// Returns the full path to the dependency's main executable if installed, otherwise null.
    /// 如果依赖已安装则返回主可执行文件的完整路径，否则返回 null。
    /// </summary>
    public static string? FindExecutable(string id)
    {
        var dep = All.FirstOrDefault(d => d.Id == id);
        if (dep is null)
            return null;

        string path = GetExecutablePath(dep);
        return File.Exists(path) ? path : null;
    }

    public static bool IsInstalled(DependencyInfo dep) => File.Exists(GetExecutablePath(dep));

    public static async Task DownloadAsync(
        DependencyInfo dep,
        IProgress<DownloadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        string installDir = GetInstallDir(dep);
        Directory.CreateDirectory(installDir);

        string tempFile = Path.Combine(installDir, $"{dep.Id}.download.tmp");

        try
        {
            using var response = await Http.GetAsync(
                dep.DownloadUrl,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            long? totalBytes = response.Content.Headers.ContentLength;
            long received = 0;

            await using (var remote = await response.Content.ReadAsStreamAsync(cancellationToken))
            await using (var local = File.Create(tempFile))
            {
                byte[] buffer = new byte[81920];
                int read;

                while ((read = await remote.ReadAsync(buffer, cancellationToken)) > 0)
                {
                    await local.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    received += read;
                    progress?.Report(new DownloadProgress(DependencyPhase.Downloading, received, totalBytes));
                }
            }

            if (dep.IsZip)
            {
                progress?.Report(new DownloadProgress(DependencyPhase.Extracting, received, totalBytes));

                await Task.Run(() =>
                {
                    var wanted = new HashSet<string>(dep.ExtractFiles, StringComparer.OrdinalIgnoreCase);

                    using var archive = ZipFile.OpenRead(tempFile);
                    foreach (var entry in archive.Entries)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        if (wanted.Contains(entry.Name))
                        {
                            string dest = Path.Combine(installDir, entry.Name);
                            entry.ExtractToFile(dest, overwrite: true);
                        }
                    }
                }, cancellationToken);

                File.Delete(tempFile);
            }
            else
            {
                string dest = GetExecutablePath(dep);
                File.Move(tempFile, dest, overwrite: true);
            }
        }
        catch
        {
            TryDeleteFile(tempFile);
            throw;
        }
    }

    public static void Remove(DependencyInfo dep)
    {
        string dir = GetInstallDir(dep);
        if (Directory.Exists(dir))
            Directory.Delete(dir, recursive: true);
    }

    public static string FormatBytes(long bytes)
    {
        string[] units = { "B", "KB", "MB", "GB" };
        double size = bytes;
        int i = 0;

        while (size >= 1024 && i < units.Length - 1)
        {
            size /= 1024;
            i++;
        }

        return $"{size:0.##} {units[i]}";
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // Ignore cleanup errors.
        }
    }
}
