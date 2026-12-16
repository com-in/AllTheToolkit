using System.Text;

namespace AllTheToolkit.Core.Tools.Converters;

/// <summary>
/// Common physical unit converter (length, weight, temperature, speed, area).
/// 常用物理单位换算（长度、重量、温度、速度、面积）。
/// </summary>
public static class UnitConverter
{
    public static readonly IReadOnlyDictionary<string, Dictionary<string, double>> LinearCategories =
        new Dictionary<string, Dictionary<string, double>>
        {
            ["Length"] = new()
            {
                ["mm"] = 0.001,
                ["cm"] = 0.01,
                ["m"] = 1.0,
                ["km"] = 1000.0,
                ["in"] = 0.0254,
                ["ft"] = 0.3048,
                ["yd"] = 0.9144,
                ["mi"] = 1609.344
            },
            ["Weight"] = new()
            {
                ["mg"] = 0.000001,
                ["g"] = 0.001,
                ["kg"] = 1.0,
                ["t"] = 1000.0,
                ["oz"] = 0.028349523125,
                ["lb"] = 0.45359237
            },
            ["Speed"] = new()
            {
                ["m/s"] = 1.0,
                ["km/h"] = 1.0 / 3.6,
                ["mph"] = 0.44704,
                ["kn"] = 0.5144444444444445
            },
            ["Area"] = new()
            {
                ["cm²"] = 0.0001,
                ["m²"] = 1.0,
                ["km²"] = 1_000_000.0,
                ["ha"] = 10_000.0,
                ["ft²"] = 0.09290304,
                ["acre"] = 4046.8564224,
                ["市亩"] = 666.6666667
            },
            ["Volume"] = new()
            {
                ["mL"] = 0.001,
                ["L"] = 1.0,
                ["m³"] = 1000.0,
                ["fl oz"] = 0.0295735,
                ["cup"] = 0.236588,
                ["gal (US)"] = 3.785411784
            },
            ["Time"] = new()
            {
                ["ms"] = 0.001,
                ["s"] = 1.0,
                ["min"] = 60.0,
                ["h"] = 3600.0,
                ["day"] = 86400.0,
                ["week"] = 604800.0,
                ["year"] = 31536000.0
            },
            ["Pressure"] = new()
            {
                ["Pa"] = 1.0,
                ["kPa"] = 1000.0,
                ["MPa"] = 1_000_000.0,
                ["bar"] = 100_000.0,
                ["psi"] = 6894.757293,
                ["atm"] = 101325.0,
                ["mmHg"] = 133.322368
            },
            ["Energy"] = new()
            {
                ["J"] = 1.0,
                ["kJ"] = 1000.0,
                ["cal"] = 4.184,
                ["kcal"] = 4184.0,
                ["Wh"] = 3600.0,
                ["kWh"] = 3_600_000.0,
                ["BTU"] = 1055.05585
            },
            ["Power"] = new()
            {
                ["W"] = 1.0,
                ["kW"] = 1000.0,
                ["MW"] = 1_000_000.0,
                ["hp"] = 745.699872,
                ["PS"] = 735.49875
            },
            ["Frequency"] = new()
            {
                ["Hz"] = 1.0,
                ["kHz"] = 1000.0,
                ["MHz"] = 1_000_000.0,
                ["GHz"] = 1_000_000_000.0,
                ["RPM"] = 1.0 / 60.0
            },
            ["Angle"] = new()
            {
                ["deg (°)"] = 1.0,
                ["rad"] = 180.0 / Math.PI,
                ["grad"] = 0.9,
                ["turn"] = 360.0
            },
            ["Force"] = new()
            {
                ["N"] = 1.0,
                ["kN"] = 1000.0,
                ["kgf"] = 9.80665,
                ["lbf"] = 4.448221615
            }
        };

    public static readonly string[] TemperatureUnits = { "°C", "°F", "K" };

    public static IReadOnlyDictionary<string, double> ConvertAll(string category, double value, string fromUnit)
    {
        if (category == "Temperature")
        {
            double c = fromUnit switch
            {
                "°F" => (value - 32.0) * 5.0 / 9.0,
                "K" => value - 273.15,
                _ => value
            };

            return new Dictionary<string, double>
            {
                ["°C"] = c,
                ["°F"] = c * 9.0 / 5.0 + 32.0,
                ["K"] = c + 273.15
            };
        }

        var units = LinearCategories[category];
        double baseVal = value * units[fromUnit];
        return units.ToDictionary(kv => kv.Key, kv => baseVal / kv.Value);
    }
}

/// <summary>
/// Converts between Arabic integers (1..3999) and Roman numerals.
/// 阿拉伯数字（1..3999）与罗马数字互转。
/// </summary>
public static class RomanNumeralConverter
{
    private static readonly (int Value, string Symbol)[] Map =
    {
        (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"),
        (100, "C"), (90, "XC"), (50, "L"), (40, "XL"),
        (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I")
    };

    public static string ToRoman(int number)
    {
        if (number is < 1 or > 3999)
            throw new ArgumentOutOfRangeException(nameof(number), "Value must be between 1 and 3999.");

        var sb = new StringBuilder();
        foreach (var (val, sym) in Map)
        {
            while (number >= val)
            {
                sb.Append(sym);
                number -= val;
            }
        }
        return sb.ToString();
    }

    public static int FromRoman(string roman)
    {
        if (string.IsNullOrWhiteSpace(roman))
            throw new FormatException("Empty Roman numeral.");

        string s = roman.Trim().ToUpperInvariant();
        int total = 0;
        int i = 0;

        foreach (var (val, sym) in Map)
        {
            while (i + sym.Length <= s.Length && s.AsSpan(i, sym.Length).SequenceEqual(sym))
            {
                total += val;
                i += sym.Length;
            }
        }

        if (i != s.Length || total < 1 || ToRoman(total) != s)
            throw new FormatException($"Invalid Roman numeral: {roman}");

        return total;
    }
}
