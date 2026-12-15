using System.Security.Cryptography;

namespace AllTheToolkit.Core.Tools.Developer;

/// <summary>
/// Character sets available to the password generator.
/// 密码生成器可用的字符集。
/// </summary>
[Flags]
public enum PasswordCharSets
{
    None = 0,
    Upper = 1,
    Lower = 2,
    Digits = 4,
    Symbols = 8
}

/// <summary>
/// Cryptographically secure password generator.
/// 基于加密安全随机数的密码生成器。
/// </summary>
public static class PasswordGenerator
{
    private const string Upper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Lower = "abcdefghijklmnopqrstuvwxyz";
    private const string Digits = "0123456789";
    private const string Symbols = "!@#$%^&*()-_=+[]{};:,.<>?/~";
    private const string Ambiguous = "Il1O0o|`'\"";

    /// <summary>
    /// Generates a password containing at least one char from each selected set.
    /// 生成密码，保证每个选中的字符集至少出现一次。
    /// </summary>
    public static string Generate(int length, PasswordCharSets sets, bool excludeAmbiguous = false)
    {
        var groups = GetGroups(sets, excludeAmbiguous);

        if (groups.Count == 0)
            throw new ArgumentException("At least one character set is required.", nameof(sets));

        if (length < groups.Count || length > 1024)
            throw new ArgumentOutOfRangeException(nameof(length));

        string pool = string.Concat(groups);
        char[] result = new char[length];

        // One guaranteed character per group, rest from the full pool.
        // 每组先保证一个字符，其余从完整字符池中抽取。
        for (int i = 0; i < length; i++)
        {
            string source = i < groups.Count ? groups[i] : pool;
            result[i] = source[RandomNumberGenerator.GetInt32(source.Length)];
        }

        RandomNumberGenerator.Shuffle(result.AsSpan());
        return new string(result);
    }

    /// <summary>
    /// Estimated entropy in bits for the given settings.
    /// 估算给定设置下的熵（比特）。
    /// </summary>
    public static double EstimateEntropy(int length, PasswordCharSets sets, bool excludeAmbiguous = false)
    {
        int poolSize = GetGroups(sets, excludeAmbiguous).Sum(g => g.Length);
        return poolSize <= 1 ? 0 : length * Math.Log2(poolSize);
    }

    private static List<string> GetGroups(PasswordCharSets sets, bool excludeAmbiguous)
    {
        var groups = new List<string>(4);

        void Add(PasswordCharSets flag, string chars)
        {
            if (!sets.HasFlag(flag))
                return;

            if (excludeAmbiguous)
                chars = new string(chars.Where(c => !Ambiguous.Contains(c)).ToArray());

            if (chars.Length > 0)
                groups.Add(chars);
        }

        Add(PasswordCharSets.Upper, Upper);
        Add(PasswordCharSets.Lower, Lower);
        Add(PasswordCharSets.Digits, Digits);
        Add(PasswordCharSets.Symbols, Symbols);
        return groups;
    }
}
