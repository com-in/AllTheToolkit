using System.Buffers;
using System.Security.Cryptography;
using System.Text;

namespace AllTheToolkit.Core.Tools.Developer;

/// <summary>
/// Calculates MD5 / SHA family checksums in a single pass.
/// 单次遍历计算 MD5 / SHA 系列校验值。
/// </summary>
public static class HashCalculator
{
    /// <summary>
    /// Supported algorithms, in display order.
    /// 支持的算法（按显示顺序）。
    /// </summary>
    public static readonly HashAlgorithmName[] Algorithms =
    {
        HashAlgorithmName.MD5,
        HashAlgorithmName.SHA1,
        HashAlgorithmName.SHA256,
        HashAlgorithmName.SHA384,
        HashAlgorithmName.SHA512
    };

    /// <summary>
    /// Hashes UTF-8 text with every supported algorithm.
    /// 使用所有支持的算法计算 UTF-8 文本的哈希。
    /// </summary>
    public static IReadOnlyDictionary<string, string> ComputeText(
        string text,
        bool upperCase = false)
    {
        byte[] data = Encoding.UTF8.GetBytes(text ?? string.Empty);
        var results = new Dictionary<string, string>(Algorithms.Length);

        foreach (var algorithm in Algorithms)
        {
            using var hash = IncrementalHash.CreateHash(algorithm);

            hash.AppendData(data);

            string hex = Convert.ToHexString(hash.GetHashAndReset());

            results.Add(
                algorithm.Name!,
                upperCase ? hex : hex.ToLowerInvariant());
        }

        return results;
    }

    /// <summary>
    /// Hashes a stream with every supported algorithm, reporting progress (0..1).
    /// 使用所有支持的算法计算流的哈希，并报告进度（0..1）。
    /// </summary>
    public static async Task<IReadOnlyDictionary<string, string>> ComputeAllAsync(
        Stream stream,
        bool upperCase = false,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        var hashes = Algorithms
            .Select(IncrementalHash.CreateHash)
            .ToArray();

        try
        {
            byte[] buffer = ArrayPool<byte>.Shared.Rent(1024 * 1024);
            long total = stream.CanSeek ? stream.Length : -1;
            long done = 0;
            int read;

            while ((read = await stream.ReadAsync(buffer, cancellationToken)
                .ConfigureAwait(false)) > 0)
            {
                foreach (var hash in hashes)
                    hash.AppendData(buffer, 0, read);

                done += read;

                if (total > 0)
                    progress?.Report((double)done / total);
            }

            var results = new Dictionary<string, string>(hashes.Length);

            for (int i = 0; i < hashes.Length; i++)
            {
                string hex = Convert.ToHexString(hashes[i].GetHashAndReset());
                results.Add(Algorithms[i].Name!, upperCase ? hex : hex.ToLowerInvariant());
            }

            progress?.Report(1);
            return results;
        }
        finally
        {
            foreach (var hash in hashes)
                hash.Dispose();
        }
    }
}
