using System.Numerics;
using System.Text;

namespace AllTheToolkit.Core.Tools.Converters;

/// <summary>
/// Converts arbitrary-size integers between base 2, 8, 10 and 16.
/// 在二进制、八进制、十进制和十六进制之间转换任意大小整数。
/// </summary>
public static class NumberBaseConverter
{
    private const string Digits = "0123456789ABCDEF";

    public static BigInteger Parse(string input, int fromBase)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new FormatException("Empty input.");

        string s = input.Trim().Replace("_", "").Replace(" ", "");
        bool negative = s.StartsWith('-');
        if (negative || s.StartsWith('+'))
            s = s[1..];

        if (fromBase == 16 && (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase)))
            s = s[2..];
        else if (fromBase == 2 && (s.StartsWith("0b", StringComparison.OrdinalIgnoreCase)))
            s = s[2..];
        else if (fromBase == 8 && (s.StartsWith("0o", StringComparison.OrdinalIgnoreCase)))
            s = s[2..];

        if (s.Length == 0)
            throw new FormatException("Invalid number.");

        BigInteger value = BigInteger.Zero;
        foreach (char ch in s)
        {
            int d = Digits.IndexOf(char.ToUpperInvariant(ch));
            if (d < 0 || d >= fromBase)
                throw new FormatException($"Invalid digit '{ch}' for base {fromBase}.");

            value = value * fromBase + d;
        }

        return negative ? -value : value;
    }

    public static string Format(BigInteger value, int toBase)
    {
        if (value.IsZero)
            return "0";

        bool negative = value < 0;
        BigInteger n = BigInteger.Abs(value);
        var sb = new StringBuilder();

        while (n > 0)
        {
            n = BigInteger.DivRem(n, toBase, out BigInteger rem);
            sb.Append(Digits[(int)rem]);
        }

        if (negative)
            sb.Append('-');

        var chars = sb.ToString().ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}
