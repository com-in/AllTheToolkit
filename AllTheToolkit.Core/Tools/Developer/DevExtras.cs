using System.Text;
using System.Text.RegularExpressions;

namespace AllTheToolkit.Core.Tools.Developer;

/// <summary>
/// Parses 5-field cron expressions and computes upcoming run times.
/// 解析 5 段 Cron 表达式并计算未来触发时间。
/// </summary>
public static class CronParser
{
    public static IReadOnlyList<DateTime> GetNextOccurrences(string expression, DateTime from, int count = 10)
    {
        string[] parts = (expression ?? "").Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 5)
            throw new FormatException("Cron expression must have 5 fields: minute hour day month weekday.");

        var minutes = ParseField(parts[0], 0, 59);
        var hours = ParseField(parts[1], 0, 23);
        var days = ParseField(parts[2], 1, 31);
        var months = ParseField(parts[3], 1, 12);
        var weekdays = ParseField(parts[4], 0, 7);
        if (weekdays.Contains(7)) weekdays.Add(0); // Sunday = 0 or 7

        var results = new List<DateTime>(count);
        var cursor = new DateTime(from.Year, from.Month, from.Day, from.Hour, from.Minute, 0).AddMinutes(1);
        var limit = from.AddYears(4);

        while (results.Count < count && cursor < limit)
        {
            if (!months.Contains(cursor.Month))
            {
                cursor = new DateTime(cursor.Year, cursor.Month, 1).AddMonths(1);
                continue;
            }

            if (!days.Contains(cursor.Day) || !weekdays.Contains((int)cursor.DayOfWeek))
            {
                cursor = cursor.Date.AddDays(1);
                continue;
            }

            if (!hours.Contains(cursor.Hour))
            {
                cursor = new DateTime(cursor.Year, cursor.Month, cursor.Day, cursor.Hour, 0, 0).AddHours(1);
                continue;
            }

            if (!minutes.Contains(cursor.Minute))
            {
                cursor = cursor.AddMinutes(1);
                continue;
            }

            results.Add(cursor);
            cursor = cursor.AddMinutes(1);
        }

        return results;
    }

    private static HashSet<int> ParseField(string field, int min, int max)
    {
        var set = new HashSet<int>();
        foreach (string part in field.Split(','))
        {
            int step = 1;
            string range = part;
            int slash = part.IndexOf('/');
            if (slash >= 0)
            {
                range = part[..slash];
                if (!int.TryParse(part[(slash + 1)..], out step) || step <= 0)
                    throw new FormatException($"Invalid step in '{part}'.");
            }

            int start = min, end = max;
            if (range != "*")
            {
                int dash = range.IndexOf('-');
                if (dash >= 0)
                {
                    if (!int.TryParse(range[..dash], out start) || !int.TryParse(range[(dash + 1)..], out end))
                        throw new FormatException($"Invalid range '{part}'.");
                }
                else
                {
                    if (!int.TryParse(range, out start))
                        throw new FormatException($"Invalid value '{part}'.");
                    end = slash >= 0 ? max : start;
                }
            }

            if (start < min || end > max || start > end)
                throw new FormatException($"Value out of range ({min}-{max}) in '{part}'.");

            for (int v = start; v <= end; v += step)
                set.Add(v);
        }
        return set;
    }
}

/// <summary>
/// Lightweight SQL formatter and minifier.
/// 轻量级 SQL 格式化与压缩器。
/// </summary>
public static partial class SqlFormatter
{
    private static readonly string[] NewLineKeywords =
    {
        "SELECT", "FROM", "WHERE", "INNER JOIN", "LEFT JOIN", "RIGHT JOIN", "FULL JOIN", "JOIN",
        "GROUP BY", "ORDER BY", "HAVING", "LIMIT", "OFFSET", "UNION ALL", "UNION",
        "INSERT INTO", "VALUES", "UPDATE", "SET", "DELETE FROM"
    };

    private static readonly string[] IndentKeywords = { "AND", "OR" };

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespaceRegex();

    public static string Format(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
            return "";

        string normalized = WhitespaceRegex().Replace(sql.Trim(), " ");

        foreach (string kw in NewLineKeywords)
        {
            normalized = Regex.Replace(
                normalized,
                $@"\b{Regex.Escape(kw)}\b",
                $"\n{kw}",
                RegexOptions.IgnoreCase);
        }

        foreach (string kw in IndentKeywords)
        {
            normalized = Regex.Replace(
                normalized,
                $@"\b{Regex.Escape(kw)}\b",
                $"\n  {kw}",
                RegexOptions.IgnoreCase);
        }

        var lines = normalized
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.TrimEnd());

        return string.Join(Environment.NewLine, lines);
    }

    public static string Minify(string sql)
    {
        if (string.IsNullOrWhiteSpace(sql))
            return "";
        return WhitespaceRegex().Replace(sql.Trim(), " ");
    }
}
