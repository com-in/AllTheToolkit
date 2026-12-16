using System.Globalization;
using System.Text;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Gregorian dates use ISO 8601 input. Spans are half-open unless specified.
// 公历日期采用 ISO 8601，除特别说明外，区间含起点、不含终点。
internal static class CalendarTools
{
    public static void Register(ToolSet tools)
    {
        tools.Text("date-month", "Month grid", "月历排版",
            "Build a Monday-first calendar from an ISO date", "输入任一公历日期，生成周一开头的当月日历",
            "2026-12-16",
            Month);

        tools.Pair("date-anniversary", "Next anniversary", "周年纪念日",
            "Find next anniversary and number of full years; Feb 29 clips to month end", "计算下个纪念日、剩余天数与已满年数；闰日按月底处理",
            "2020-02-29", "As of YYYY-MM-DD", "参考日期 YYYY-MM-DD", "2026-12-16",
            Anniversary);

        tools.Pair("date-recurrence", "Monthly recurrence", "每月重复日期",
            "Pin to the original day or last valid day without drift", "每次从原始日推算，短月取月底，后续不发生漂移",
            "2026-01-31", "Occurrences", "次数", "6",
            (text, n) =>
            {
                var start = Date(text);
                return Lines(Enumerable.Range(0, Int(n, 1, 1200)).Select(i => Iso(start.AddMonths(i))));

            });

        tools.Formula("date-nth", "Nth weekday", "每月第几个星期几",
            "List the selected weekday occurrence across all months of a year", "列出全年每月指定序号的星期几，−1 表示最后一个",
            Whole("Year", "年份", 2026, 1, 9999),
            Whole("Mon 1 to Sun 7", "周一为 1 至周日为 7", 5, 1, 7),
            Whole("Occurrence (−1 last)", "序号 (−1 为最后)", 3, -1, 5),
            (y, weekday, n) => Nth((int)y, (int)weekday, (int)n));

        tools.Pair("date-fiscal", "Fiscal quarter", "财务季度定位",
            "Find fiscal start, quarter, period and days remaining", "按财年起始月推算季度、会计月份与财年剩余天数",
            "2026-12-16", "Starting month", "起始月", "4",
            Fiscal);

        tools.Text("date-julian", "Julian day number", "儒略日数",
            "Gregorian midnight → astronomical JD and MJD", "输入公历日期，计算当日 UTC 零时的 JD 和 MJD",
            "2000-01-01",
            s => { var days = Date(s).DayNumber; return Report(("JD", days + 1721425.5), ("MJD", days - 678575)); });

        tools.Text("date-excel", "Excel serial date", "Excel 日期序号",
            "Decode Excel serial in the 1900 and 1904 systems, including fractional days", "比较 Excel 两套日期系统，保留小数时间，标明虚构闰日",
            "45000.5",
            Excel);

        tools.Text("date-union", "Merge date ranges", "日期区间合并",
            "One inclusive ISO date pair per row; merge adjacent spans", "每行输入起止日期（含首尾），合并相邻或重叠区间并统计总天数",
            "2026-01-01 2026-01-04\n2026-01-03 2026-01-08\n2026-01-11 2026-01-13",
            Merge);

        tools.Text("date-worklog", "Shift timesheet", "考勤工时表",
            "Clock-in, clock-out and break minutes per line; handle overnight shifts", "每行填上班、下班时间和休息分钟，自动跨午夜",
            "08:30 17:30 60\n21:00 03:15 15",
            Shifts);

        tools.Pair("date-free", "Free time slots", "空闲时段筛选",
            "Busy time pairs versus work window and minimum gap (same day)", "输入同日忙碌时段，查询指定窗口内可用的连续空档",
            "09:30 10:00\n11:00 12:15\n14:00 15:30", "Start end minimum-minutes", "起点 终点 最少分钟", "09:00 18:00 45",
            Free);

        tools.Pair("date-cycles", "Shift rotation", "轮班排班表",
            "List shifts from repeating labels, anchored to a given date", "按循环班次、起始日和天数生成排班表",
            "早 早 晚 晚 休 休", "Start date and days", "起始日期和天数", "2026-12-16 12",
            Rotation);

        tools.Pair("date-ical", "Calendar event ICS", "日历事件 ICS",
            "Create a UTC iCalendar event from title and two ISO timestamps", "输入标题和带时区的起止时间，生成 UTC 日历事件文本",
            "Release review", "Start and end ISO timestamps", "起止时间（含时区）", "2026-12-16T10:00+08:00 2026-12-16T11:00+08:00",
            Event);

        tools.Text("date-discord", "Discord timestamp", "Discord 时间标签",
            "Build all Discord timestamp markup styles from an offset timestamp", "输入含时区时间，生成 Discord 各样式的时间标签",
            "2026-12-16T10:30:00+08:00",
            s => Lines("tTdDfFR".Select(c => $"<t:{Instant(s).ToUnixTimeSeconds()}:{c}>")));

        tools.Pair("date-offset", "Clock offset change", "跨时区日期换算",
            "Convert a fixed-offset ISO timestamp to a UTC offset given in minutes", "按指定的 UTC 分钟偏移转换含时区的时间并标记跨日",
            "2026-12-16T23:30:00-08:00", "Target UTC offset in minutes", "目标 UTC 偏移分钟", "480",
            Offset);

        tools.Pair("date-intervals", "Interval schedule", "间歇时间表",
            "Cycle through work and rest from a clock time; no trailing break", "从指定时刻开始工作与休息交替，最后一轮不加休息",
            "09:00", "Work, break (minutes), rounds", "工作分钟、休息分钟、轮数", "25 5 4",
            Intervals);

        tools.Text("date-decimal", "Decimal year", "年内进度",
            "Fraction of calendar year and quarter elapsed at start of day", "计算当日零时本年和本季度已过比例，自动适应闰年",
            "2026-12-16",
            Progress);

        tools.Formula("date-leaps", "Leap years", "闰年列表",
            "Enumerate Gregorian leap years with century exceptions", "列出指定起止年份内的闰年并统计数量",
            Whole("First year", "开始年", 1896, 1, 9999),
            Whole("Last year", "结束年", 2028, 1, 9999),
            (a, b) =>
            {
                Require(a <= b, "Start ≤ end / 起止年份错误");
                var years = Enumerable.Range((int)a, (int)(b - a + 1)).Where(DateTime.IsLeapYear).ToArray();
                return $"Count / 数量: {years.Length}\n" + string.Join(", ", years);

            });

        tools.Pair("date-countdown", "Milestone countdowns", "里程碑倒计时",
            "Each line: ISO date and title. Sort by signed distance from reference", "每行输入日期和标题，按时间排序并标注距参考日期的天数",
            "2027-01-01 Launch\n2026-12-10 Beta", "As of YYYY-MM-DD", "参考日期", "2026-12-16",
            Milestones);

        tools.Pair("date-round", "Billable hours", "工时进位计价",
            "Round each session separately and compare with rounding once", "逐条输入分钟数，对比每次向上取整与合并后取整的费用",
            "22 16 63", "Billing quantum in minutes and hourly price", "计费粒度（分钟）和时价", "15 120",
            Billing);

        tools.Text("date-offsets", "Time zone meeting", "多地会议窗口",
            "Intersect daily UTC-offset working intervals on one reference day", "每行输入相对 UTC 的分钟偏移和当地工作起止时间，求共同 UTC 时段",
            "480 09:00 18:00\n60 09:00 17:00\n0 08:00 16:00",
            Meeting);
    }

    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private static DateOnly Date(string s) => DateOnly.ParseExact(s.Trim(), "yyyy-MM-dd", Inv);
    private static string Iso(DateOnly d) => d.ToString("yyyy-MM-dd", Inv);
    private static string[] Parts(string s, int n)
    {
        var p = s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Require(p.Length == n, $"Expected {n} entries / 需要 {n} 项");
        return p;
    }

    private static int Minutes(string s) => (int)TimeOnly.ParseExact(s, "HH:mm", Inv).ToTimeSpan().TotalMinutes;
    private static string Clock(int t) => $"{t / 60:00}:{t % 60:00}";
    // Require an explicit offset so moving a project to another time zone cannot shift its timestamps.
    // 强制指定时区偏移，避免换到其他时区的设备后时间戳发生变化。
    private static DateTimeOffset Instant(string s)
    {
        s = s.Trim();
        Require(s.EndsWith('Z') || s.Length >= 6 && s[^6] is '+' or '-' && s[^3] == ':', "Specify Z or ±HH:mm / 请指定时区");
        return DateTimeOffset.ParseExact(s.EndsWith('Z') ? s[..^1] + "+00:00" : s,
            ["yyyy-MM-dd'T'HH:mmzzz", "yyyy-MM-dd'T'HH:mm:sszzz"], Inv, DateTimeStyles.None);
    }

    private static string Month(string text)
    {
        var date = Date(text);
        var first = new DateOnly(date.Year, date.Month, 1);
        int offset = ((int)first.DayOfWeek + 6) % 7;
        var b = new StringBuilder(first.ToString("yyyy-MM", Inv) + "\nMo Tu We Th Fr Sa Su\n" + new string(' ', offset * 3));
        for (int i = 1; i <= DateTime.DaysInMonth(date.Year, date.Month); i++)
            b.Append($"{i,2}").Append((i + offset) % 7 == 0 ? '\n' : ' ');
        return b.ToString().TrimEnd();
    }

    private static string Anniversary(string start, string reference)
    {
        var a = Date(start);
        var b = Date(reference);
        Require(a <= b, "Check dates / 参考日期不可早于起始日");
        var years = b.Year - a.Year;
        if (a.AddYears(years) > b) years--;
        var next = a.AddYears(years + 1);
        return $"Years / 已满年数: {years}\nNext / 下次: {Iso(next)}\nDays / 剩余天数: {next.DayNumber - b.DayNumber}";
    }

    private static string Nth(int year, int weekday, int n)
    {
        Require(n != 0, "Use 1–5 or −1 / 请输入 1–5 或 −1");
        var days = new List<string>();
        for (int m = 1; m <= 12; m++)
        {
            int end = DateTime.DaysInMonth(year, m);
            var first = new DateOnly(year, m, 1);
            int d = 1 + (weekday - (int)first.DayOfWeek + 7) % 7;
            d += 7 * (n == -1 ? (end - d) / 7 : n - 1);
            if (d <= end) days.Add(Iso(first.AddDays(d - 1)));
        }
        return Lines(days);
    }

    private static string Fiscal(string input, string start)
    {
        var day = Date(input);
        int m = Int(start, 1, 12);
        var first = new DateOnly(day.Year - (day.Month < m ? 1 : 0), m, 1);
        int period = (day.Month + 12 - m) % 12;
        return $"{Iso(first)}   Q{1 + period / 3}   P{period + 1}\nRemaining / 剩余 (d): {first.AddYears(1).DayNumber - day.DayNumber - 1}";
    }

    private static string Excel(string text)
    {
        // Excel's 1900 system includes the fictitious February 29 at serial 60.
        // Excel 的 1900 系统在序号 60 处包含并不存在的 2 月 29 日。
        double s = Scalar(text);
        Require(s >= 0 && s < 2957000, "Outside Excel range / 超出支持的序号范围");
        const string fmt = "yyyy-MM-dd HH:mm:ss";
        var normal = s >= 60 && s < 61 ? "1900-02-29 (fictitious / 虚构日期)" : new DateTime(1899, 12, 31).AddDays(s >= 61 ? s - 1 : s).ToString(fmt, Inv);
        return $"1900: {normal}\n1904: {new DateTime(1904, 1, 1).AddDays(s).ToString(fmt, Inv)}";
    }

    private static string Merge(string text)
    {
        var intervals = Rows(text).Select(x => Parts(x, 2)).Select(p => (Start: Date(p[0]), End: Date(p[1]))).OrderBy(x => x.Start);
        var merged = new List<(DateOnly Start, DateOnly End)>();
        foreach (var span in intervals)
        {
            Require(span.Start <= span.End, "End before start / 结束早于开始");
            if (merged.Count == 0 || span.Start.DayNumber > merged[^1].End.DayNumber + 1) merged.Add(span);
            else if (span.End > merged[^1].End) merged[^1] = (merged[^1].Start, span.End);
        }
        return Lines(merged.Select(x => $"{Iso(x.Start)} → {Iso(x.End)}")) +
            $"\nDays / 总天数: {merged.Sum(x => x.End.DayNumber - x.Start.DayNumber + 1)}";
    }

    private static string Shifts(string data)
    {
        var minutes = Rows(data).Select(x =>
        {
            var p = Parts(x, 3);
            int n = (Minutes(p[1]) - Minutes(p[0]) + 1440) % 1440 - Int(p[2], 0, 1439);
            Require(n >= 0, "Break exceeds shift / 休息超出班次");
            return n;
        }).ToArray();
        return Lines(minutes.Select(Clock)) + "\nΣ: " + Clock(minutes.Sum());
    }

    private static string Free(string busy, string spec)
    {
        var p = Parts(spec, 3);
        int cursor = Minutes(p[0]), end = Minutes(p[1]), min = Int(p[2], 1, 1440);
        Require(cursor < end, "Same day only / 窗口限同一天");
        var result = new List<string>();
        foreach (var x in Rows(busy).Select(x => Parts(x, 2)).Select(a => (L: Minutes(a[0]), R: Minutes(a[1]))).OrderBy(x => x.L))
        {
            Require(x.L < x.R, "Invalid range / 时段无效");
            int limit = Min(end, x.L);
            if (limit - cursor >= min) result.Add($"{Clock(cursor)}–{Clock(limit)}");
            cursor = Max(cursor, x.R);
        }
        if (end - cursor >= min) result.Add($"{Clock(cursor)}–{Clock(end)}");
        return result.Count == 0 ? "None / 无空档" : Lines(result);
    }

    private static string Rotation(string pattern, string spec)
    {
        var p = Parts(spec, 2);
        var start = Date(p[0]);
        var shifts = pattern.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Require(shifts.Length > 0 && shifts.All(x => x.Length <= 64), "Check labels / 请填写短班次名");
        return Lines(Enumerable.Range(0, Int(p[1], 1, 3660)).Select(i => $"{Iso(start.AddDays(i))} {shifts[i % shifts.Length]}"));
    }

    private static string Event(string title, string times)
    {
        var p = Parts(times, 2);
        var a = Instant(p[0]);
        var b = Instant(p[1]);
        Require(a < b && !string.IsNullOrWhiteSpace(title) && title.Length <= 512, "Check title and times / 请检查标题和起止时间");
        const string fmt = "yyyyMMdd'T'HHmmss'Z'";
        var summary = title.Replace("\\", "\\\\").ReplaceLineEndings("\\n").Replace(";", "\\;").Replace(",", "\\,");
        var line = new StringBuilder("SUMMARY:");
        int bytes = 8;
        foreach (var rune in summary.EnumerateRunes())
        {
            if (bytes + rune.Utf8SequenceLength > 75) { line.Append("\r\n "); bytes = 1; }
            line.Append(rune.ToString());
            bytes += rune.Utf8SequenceLength;
        }
        return string.Join("\r\n", "BEGIN:VCALENDAR", "VERSION:2.0", "PRODID:-//ATT//Events//EN", "BEGIN:VEVENT",
            $"UID:{Guid.NewGuid()}@allthetoolkit.local", "DTSTAMP:" + DateTime.UtcNow.ToString(fmt, Inv),
            "DTSTART:" + a.UtcDateTime.ToString(fmt, Inv), "DTEND:" + b.UtcDateTime.ToString(fmt, Inv), line.ToString(),
            "END:VEVENT", "END:VCALENDAR", "");
    }

    private static string Offset(string time, string target)
    {
        var a = Instant(time);
        var b = a.ToOffset(TimeSpan.FromMinutes(Int(target, -840, 840)));
        return b.ToString("yyyy-MM-dd HH:mm:ss zzz", Inv) + $"\nΔ days / 日期偏移: {(b.Date - a.Date).Days}";
    }

    private static string Intervals(string time, string spec)
    {
        var p = Parts(spec, 3);
        int start = Minutes(time), work = Int(p[0], 1, 1440), rest = Int(p[1], 0, 1440);
        return Lines(Enumerable.Range(0, Int(p[2], 1, 256)).Select(i =>
        {
            var t = start + i * (work + rest);
            return $"{i + 1}: D+{t / 1440} {Clock(t % 1440)} → D+{(t + work) / 1440} {Clock((t + work) % 1440)}";
        }));
    }

    private static string Progress(string text)
    {
        var d = Date(text);
        var first = new DateOnly(d.Year, 1 + (d.Month - 1) / 3 * 3, 1);
        double year = (d.DayOfYear - 1) / (DateTime.IsLeapYear(d.Year) ? 366d : 365d);
        double fraction = (double)(d.DayNumber - first.DayNumber) / Enumerable.Range(first.Month, 3).Sum(m => DateTime.DaysInMonth(d.Year, m));
        return Report(("Decimal year / 小数年", d.Year + year), ("Year / 年度 (%)", year * 100), ("Quarter / 季度 (%)", fraction * 100));
    }

    private static string Milestones(string text, string reference)
    {
        var today = Date(reference);
        return Lines(Rows(text).Select(row =>
        {
            var pair = row.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            Require(pair.Length == 2, "Date title / 日期 标题");
            return (Day: Date(pair[0]), Title: pair[1]);
        }).OrderBy(x => x.Day).Select(x => $"{x.Day.DayNumber - today.DayNumber:+0;-0;0}d   {x.Title}"));
    }

    private static string Billing(string text, string config)
    {
        var list = Numbers(text);
        var p = Numbers(config, 2, 2);
        Require(list.Min() >= 0 && p[0] > 0 && p[1] >= 0, "Check rate and units / 请检查单价和时间");
        return Report(("Per session / 分笔", list.Sum(x => Ceiling(x / p[0])) * p[0] * p[1] / 60),
            ("Combined / 合并", Ceiling(list.Sum() / p[0]) * p[0] * p[1] / 60));
    }

    // Subtract each fixed UTC offset before intersecting the daily availability windows.
    // 先减去各自的固定 UTC 偏移，再求可用时间段的交集。
    private static string Meeting(string text)
    {
        int start = int.MinValue, end = int.MaxValue;
        foreach (var row in Rows(text))
        {
            var p = Parts(row, 3);
            int offset = Int(p[0], -840, 840), a = Minutes(p[1]), b = Minutes(p[2]);
            Require(a < b, "Same day only / 暂不支持跨日班次");
            start = Max(start, a - offset);
            end = Min(end, b - offset);
        }
        string Stamp(int m) => $"D{Floor(m / 1440d):+0;-0;0} {Clock((m + 1440) % 1440)}";
        return start < end ? $"UTC {Stamp(start)} → {Stamp(end)}" : "No overlap / 无交集";
    }
}
