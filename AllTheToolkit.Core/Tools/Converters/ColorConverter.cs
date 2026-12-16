namespace AllTheToolkit.Core.Tools.Converters;

/// <summary>
/// Converts colors between HEX, RGB, HSL and CMYK.
/// 在 HEX、RGB、HSL 和 CMYK 之间转换颜色。
/// </summary>
public static class ColorConverter
{
    public static bool TryParseHex(string hex, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        if (string.IsNullOrWhiteSpace(hex))
            return false;

        hex = hex.Trim().TrimStart('#');

        if (hex.Length == 3)
            hex = string.Concat(hex[0], hex[0], hex[1], hex[1], hex[2], hex[2]);

        if (hex.Length == 8)
            hex = hex[2..]; // Strip alpha if AARRGGBB

        if (hex.Length != 6)
            return false;

        return byte.TryParse(hex[0..2], System.Globalization.NumberStyles.HexNumber, null, out r)
            && byte.TryParse(hex[2..4], System.Globalization.NumberStyles.HexNumber, null, out g)
            && byte.TryParse(hex[4..6], System.Globalization.NumberStyles.HexNumber, null, out b);
    }

    public static string ToHex(byte r, byte g, byte b) => $"#{r:X2}{g:X2}{b:X2}";

    public static (double H, double S, double L) RgbToHsl(byte r, byte g, byte b)
    {
        double rf = r / 255.0, gf = g / 255.0, bf = b / 255.0;
        double max = Math.Max(rf, Math.Max(gf, bf));
        double min = Math.Min(rf, Math.Min(gf, bf));
        double l = (max + min) / 2.0;

        if (Math.Abs(max - min) < 1e-9)
            return (0, 0, l * 100);

        double d = max - min;
        double s = l > 0.5 ? d / (2.0 - max - min) : d / (max + min);

        double h = max == rf
            ? (gf - bf) / d + (gf < bf ? 6 : 0)
            : max == gf
                ? (bf - rf) / d + 2
                : (rf - gf) / d + 4;

        return (h * 60.0, s * 100.0, l * 100.0);
    }

    public static (double C, double M, double Y, double K) RgbToCmyk(byte r, byte g, byte b)
    {
        if (r == 0 && g == 0 && b == 0)
            return (0, 0, 0, 100);

        double rf = r / 255.0, gf = g / 255.0, bf = b / 255.0;
        double k = 1.0 - Math.Max(rf, Math.Max(gf, bf));
        double c = (1.0 - rf - k) / (1.0 - k);
        double m = (1.0 - gf - k) / (1.0 - k);
        double y = (1.0 - bf - k) / (1.0 - k);
        return (c * 100, m * 100, y * 100, k * 100);
    }
}
