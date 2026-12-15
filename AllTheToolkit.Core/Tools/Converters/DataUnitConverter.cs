
using System;
using System.Collections.Generic;

namespace AllTheToolkit.Core.Tools.Converters;

/// <summary>
/// Provides conversion between data sizes and transfer rates.
/// 提供数据大小与传输速率的单位转换功能。
/// </summary>
public static class DataUnitConverter
{
    // Transfer rate factors, using bits per second as the base unit.
    // 传输速率换算倍率，以比特每秒为基准单位。
    private static readonly Dictionary<string, double> RateUnits = new()
    {
        // Bit-based transfer rates.
        // 以比特为单位的传输速率。
        ["Tbps"] = 1_000_000_000_000,
        ["Gbps"] = 1_000_000_000,
        ["Mbps"] = 1_000_000,
        ["Kbps"] = 1_000,
        ["bps"] = 1,

        // Byte-based transfer rates.
        // 以字节为单位的传输速率。
        ["TB/s"] = 8_000_000_000_000,
        ["GB/s"] = 8_000_000_000,
        ["MB/s"] = 8_000_000,
        ["KB/s"] = 8_000,
        ["B/s"] = 8,
        ["Bps"] = 8
    };

    // Data size factors, using bytes as the base unit.
    // 数据大小换算倍率，以字节为基准单位。
    private static readonly Dictionary<string, double> SizeUnits = new()
    {
        // Binary units (IEC).
        // 二进制单位（IEC 标准）。
        ["TiB"] = 1_099_511_627_776,
        ["GiB"] = 1_073_741_824,
        ["MiB"] = 1_048_576,
        ["KiB"] = 1_024,

        // Decimal units (SI).
        // 十进制单位（SI 标准）。
        ["TB"] = 1_000_000_000_000,
        ["GB"] = 1_000_000_000,
        ["MB"] = 1_000_000,
        ["KB"] = 1_000,

        // Base unit.
        // 基准单位。
        ["B"] = 1
    };

    /// <summary>
    /// Converts a value between two transfer rate units.
    /// 在两个传输速率单位之间转换数值。
    /// </summary>
    public static double ConvertRate(
        double value,
        string from,
        string to)
    {
        return Convert(value, from, to, RateUnits);
    }

    /// <summary>
    /// Converts a value between two data size units.
    /// 在两个数据大小单位之间转换数值。
    /// </summary>
    public static double ConvertSize(
        double value,
        string from,
        string to)
    {
        return Convert(value, from, to, SizeUnits);
    }

    /// <summary>
    /// Returns all supported transfer rate units.
    /// 返回所有支持的传输速率单位。
    /// </summary>
    public static IReadOnlyCollection<string> GetRateUnits()
    {
        return RateUnits.Keys;
    }

    /// <summary>
    /// Returns all supported data size units.
    /// 返回所有支持的数据大小单位。
    /// </summary>
    public static IReadOnlyCollection<string> GetSizeUnits()
    {
        return SizeUnits.Keys;
    }

    /// <summary>
    /// Converts a transfer rate to all supported rate units.
    /// 将传输速率转换为所有支持的速率单位。
    /// </summary>
    public static IReadOnlyDictionary<string, double> ConvertAllRates(
        double value,
        string from)
    {
        return ConvertAll(value, from, RateUnits);
    }

    /// <summary>
    /// Converts a data size to all supported size units.
    /// 将数据大小转换为所有支持的大小单位。
    /// </summary>
    public static IReadOnlyDictionary<string, double> ConvertAllSizes(
        double value,
        string from)
    {
        return ConvertAll(value, from, SizeUnits);
    }

    /// <summary>
    /// Performs conversion using the specified unit factors.
    /// 使用指定的单位倍率执行转换。
    /// </summary>
    private static double Convert(
        double value,
        string from,
        string to,
        Dictionary<string, double> units)
    {
        // Reject negative, NaN and infinite values.
        // 拒绝负数、NaN 和无穷大数值。
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                "The value must be finite and non-negative.");
        }

        // Validate the source unit.
        // 验证源单位是否合法。
        if (from is null ||
            !units.TryGetValue(from, out double fromFactor))
        {
            throw new ArgumentException(
                $"Unsupported source unit: {from}",
                nameof(from));
        }

        // Validate the target unit.
        // 验证目标单位是否合法。
        if (to is null ||
            !units.TryGetValue(to, out double toFactor))
        {
            throw new ArgumentException(
                $"Unsupported target unit: {to}",
                nameof(to));
        }

        // Calculate the ratio first to reduce intermediate overflow.
        // 先计算倍率之比，降低中间计算溢出的风险。
        double result = value * (fromFactor / toFactor);

        // Ensure the result is representable.
        // 确保转换结果在可表示的范围内。
        if (!double.IsFinite(result))
        {
            throw new OverflowException(
                "The conversion result exceeds the supported range.");
        }

        return result;
    }

    /// <summary>
    /// Converts a value to every unit in the specified collection.
    /// 将数值转换为指定集合中的所有单位。
    /// </summary>
    private static IReadOnlyDictionary<string, double> ConvertAll(
        double value,
        string from,
        Dictionary<string, double> units)
    {
        var results = new Dictionary<string, double>(units.Count);

        // Convert the input value to each supported unit.
        // 将输入数值依次转换为每个支持的单位。
        foreach (string unit in units.Keys)
        {
            results.Add(
                unit,
                Convert(value, from, unit, units));
        }

        return results;
    }
}
