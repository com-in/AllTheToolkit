namespace AllTheToolkit.Core.Tools.Text;

public enum DiffKind
{
    Unchanged,
    Added,
    Removed
}

public sealed record DiffLine(DiffKind Kind, string Text);

/// <summary>
/// Line-by-line LCS text diff.
/// 基于 LCS 的逐行文本对比。
/// </summary>
public static class TextDiff
{
    public static IReadOnlyList<DiffLine> Compare(string left, string right)
    {
        string[] a = SplitLines(left);
        string[] b = SplitLines(right);
        int n = a.Length, m = b.Length;

        int[,] dp = new int[n + 1, m + 1];
        for (int i = n - 1; i >= 0; i--)
        {
            for (int j = m - 1; j >= 0; j--)
            {
                dp[i, j] = a[i] == b[j]
                    ? dp[i + 1, j + 1] + 1
                    : Math.Max(dp[i + 1, j], dp[i, j + 1]);
            }
        }

        var result = new List<DiffLine>();
        int x = 0, y = 0;

        while (x < n && y < m)
        {
            if (a[x] == b[y])
            {
                result.Add(new DiffLine(DiffKind.Unchanged, a[x]));
                x++;
                y++;
            }
            else if (dp[x + 1, y] >= dp[x, y + 1])
            {
                result.Add(new DiffLine(DiffKind.Removed, a[x]));
                x++;
            }
            else
            {
                result.Add(new DiffLine(DiffKind.Added, b[y]));
                y++;
            }
        }

        while (x < n) result.Add(new DiffLine(DiffKind.Removed, a[x++]));
        while (y < m) result.Add(new DiffLine(DiffKind.Added, b[y++]));

        return result;
    }

    private static string[] SplitLines(string text)
    {
        if (string.IsNullOrEmpty(text))
            return Array.Empty<string>();
        return text.Replace("\r\n", "\n").Split('\n');
    }
}
