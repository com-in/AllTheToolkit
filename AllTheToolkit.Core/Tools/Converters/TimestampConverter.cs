namespace AllTheToolkit.Core.Tools.Converters;

/// <summary>
/// Unit of a Unix timestamp.
/// Unix 时间戳的单位。
/// </summary>
public enum TimestampUnit
{
    Seconds,
    Milliseconds
}

/// <summary>
/// Converts between Unix timestamps and dates.
/// 在 Unix 时间戳与日期之间转换。
/// </summary>
public static class TimestampConverter
{
    /// <summary>
    /// Guesses the unit: 12+ digit values are treated as milliseconds.
    /// 猜测单位：12 位及以上的数值视为毫秒。
    /// </summary>
    public static TimestampUnit GuessUnit(long value)
    {
        return Math.Abs(value) >= 100_000_000_000
            ? TimestampUnit.Milliseconds
            : TimestampUnit.Seconds;
    }

    /// <summary>
    /// Converts a Unix timestamp to a UTC DateTimeOffset.
    /// 将 Unix 时间戳转换为 UTC DateTimeOffset。
    /// </summary>
    public static DateTimeOffset FromUnix(long value, TimestampUnit unit)
    {
        return unit == TimestampUnit.Seconds
            ? DateTimeOffset.FromUnixTimeSeconds(value)
            : DateTimeOffset.FromUnixTimeMilliseconds(value);
    }

    /// <summary>
    /// Converts a date to a Unix timestamp.
    /// 将日期转换为 Unix 时间戳。
    /// </summary>
    public static long ToUnix(DateTimeOffset date, TimestampUnit unit)
    {
        return unit == TimestampUnit.Seconds
            ? date.ToUnixTimeSeconds()
            : date.ToUnixTimeMilliseconds();
    }
}
