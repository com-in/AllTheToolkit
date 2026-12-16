using System.Globalization;
using System.Text.RegularExpressions;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Video production, optical layout and subtitle timelines.
// 视频制作、镜头设计与字幕时间轴。
internal static class Studio
{
    public static void Register(ToolSet tools)
    {
        tools.Formula("video-retime", "Conform frame rate", "慢动作素材解释",
            "Find conformed duration without dropping source frames", "原始帧数不变时，计算解释帧率后的时长和回放速度",
            Pos("Source seconds", "源时长", 10),
            Pos("Camera fps", "拍摄帧率", 120),
            Pos("Timeline fps", "时间线帧率", 24),
            (s, a, b) => Report(("Seconds / 秒", Round(s * a) / b), ("Speed / 速度 (%)", 100 * b / a), ("Stretch / 时长倍率", a / b)));

        tools.Formula("video-shutter", "Shutter angle", "快门角度",
            "Calculate exposure and available readout interval", "按帧率和快门角计算曝光时长与剩余帧间隔",
            Pos("Frame rate", "帧率", 24),
            Real("Shutter angle (°)", "快门角 (°)", 180, double.Epsilon, 360),
            (fps, a) => Report(("Exposure / 曝光 (ms)", 1000 * a / (360 * fps)), ("1/s / 快门分母", 360 * fps / a), ("Remaining / 剩余 (ms)", 1000 * (360 - a) / (360 * fps))));

        tools.Formula("video-timelapse", "Timelapse planner", "延时摄影计划",
            "Shots, trigger interval and card space", "按实拍时长、成片长度与单张大小估算拍摄间隔及卡容量",
            Pos("Capture (min)", "拍摄分钟数", 120),
            Pos("Output (s)", "成片秒数", 10),
            Pos("Output fps", "输出帧率", 30),
            Pos("MiB per shot", "单张 MiB", 18),
            (m, t, fps, size) =>
            {
                var n = Ceiling(t * fps);
                Require(n >= 2, "At least two frames / 至少两帧");
                return Report(("Shots / 张数", n), ("Interval / 间隔 (s)", 60 * m / (n - 1)), ("GiB", size * n / 1024));

            });

        tools.Formula("video-render", "Render farm ETA", "渲染排期",
            "Estimate balanced whole-frame batches with scheduling overhead", "按整帧分配任务，估算并行渲染用时与空闲槽位",
            Whole("Total frames", "总帧数", 9000, 1, 100000000),
            Pos("Seconds per frame", "每帧秒数", 12),
            Whole("Workers", "并行数", 4),
            NonNeg("Per-batch overhead (s)", "每批开销 (秒)", 1),
            (frames, sec, nodes, extra) =>
            {
                var batches = Ceiling(frames / nodes);
                return Report(("Batches / 批次", batches), ("Hours / 小时", batches * (sec + extra) / 3600), ("Unused slots / 空闲槽位", batches * nodes - frames));

            });

        tools.Formula("video-raw", "Raw video throughput", "原始视频带宽",
            "Uncompressed packed pixels, including chroma subsampling", "按色度采样比例和位深估算紧凑存储带宽与单帧大小",
            Whole("Width", "宽度", 3840),
            Whole("Height", "高度", 2160),
            Pos("FPS", "帧率", 60),
            Whole("Bits per component", "每分量位深", 10, 1, 32),
            Whole("Chroma code 420, 422, 444", "色度采样 420、422、444", 420, 420, 444),
            (w, h, fps, bits, k) =>
            {
                var b = w * h * bits * (k switch { 420 => 1.5, 422 => 2, 444 => 3, _ => throw new FormatException("420 / 422 / 444") });
                return Report(("MiB/frame / 每帧 MiB", Ceiling(b / 8) / 1048576), ("Gbit/s", b * fps / 1e9));

            });

        tools.Formula("video-gop", "Keyframe spacing", "关键帧规划",
            "Choose fixed whole-frame GOP aligned to a segment", "按分段目标时长与每段关键帧数计算 GOP 和累计漂移",
            Pos("FPS", "帧率", 29.97),
            Pos("Segment seconds", "每段秒数", 6),
            Whole("GOPs per segment", "每段 GOP 数", 3),
            (fps, sec, count) =>
            {
                var frames = Max(1, Round(sec * fps / count));
                return Report(("GOP frames / 帧", frames), ("Actual / 实际 (s)", frames * count / fps), ("Drift per 100 / 百段偏差 (s)", 100 * (frames * count / fps - sec)));

            });

        tools.Formula("video-sar", "Anamorphic display", "非方形像素矫正",
            "Correct display dimensions from sample aspect ratio", "由采样宽高比计算方形像素显示尺寸与显示比例",
            Whole("Stored width", "存储宽度", 720),
            Whole("Stored height", "存储高度", 576),
            Pos("SAR numerator", "像素比分子", 16),
            Pos("SAR denominator", "像素比分母", 15),
            (w, h, a, b) => Report(("Square-pixel width / 校正宽度", Round(w * a / b)), ("DAR", w * a / b / h)));

        tools.Formula("video-letterbox", "Fit and crop guide", "画幅适配与裁切",
            "Fit or fill an output frame, centered, per-edge margins", "比较完整放入与铺满时的等比缩放、留白与裁切",
            Pos("Source width", "原宽", 1920),
            Pos("Source height", "原高", 1080),
            Pos("Frame width", "画框宽", 1080),
            Pos("Frame height", "画框高", 1920),
            (w, h, x, y) =>
            {
                var a = Min(x / w, y / h);
                var b = Max(x / w, y / h);
                return Report(("Fit / 完整缩放 (%)", a * 100), ("Pad X / 左右留白", (x - w * a) / 2), ("Pad Y / 上下留白", (y - h * a) / 2), ("Fill / 铺满缩放 (%)", b * 100), ("Crop X / 左右裁切", (w * b - x) / 2), ("Crop Y / 上下裁切", (h * b - y) / 2));

            });

        tools.Formula("video-safe", "Video safe areas", "字幕安全框",
            "Output title-safe and action-safe coordinate bounds", "按四边安全边距生成标题和动作安全框坐标",
            Whole("Width", "宽度", 1920),
            Whole("Height", "高度", 1080),
            Real("Title inset (%)", "标题边距 (%)", 10, 0, 49),
            Real("Action inset (%)", "动作边距 (%)", 5, 0, 49),
            (w, h, t, a) => SafeAreas(w, h, t, a));

        tools.Pair("video-crossfade", "Crossfade timeline", "交叉淡化排程",
            "Clip lengths in seconds → overlap-adjusted edit points", "输入各片段秒数和重叠时长，计算时间线起止点",
            "10 12 8 16", "Overlap (s)", "重叠秒数", "1",
            Transitions);

        tools.Pair("video-shift-srt", "Shift SRT timestamps", "字幕整体平移",
            "Move SubRip timing by signed milliseconds; preserve captions", "按正负毫秒偏移 SRT 时间码，保留字幕文本",
            "1\n00:00:01,200 --> 00:00:03,700\nHello", "Offset (ms)", "偏移 (毫秒)", "500",
            Shift);

        tools.Pair("video-srt-check", "Subtitle QC", "字幕质检",
            "Find overlaps, invalid spans and fast captions in SRT", "检测 SRT 时间重叠、时长异常及每秒字数超限",
            "1\n00:00:00,300 --> 00:00:02,000\nHi\n\n2\n00:00:01,900 --> 00:00:02,300\nWorld!", "Max characters/s", "每秒最大字符数", "12",
            Check);

        tools.Text("video-chapters", "Chapter sheet", "章节时间戳",
            "Convert labeled durations to cumulative start markers", "每行输入片段秒数和标题，生成累计章节时间戳",
            "30 Intro\n75 Tools\n45 Outro",
            Chapters);

        tools.Formula("video-dissolve", "Blend curve sampler", "转场透明度曲线",
            "Sample eased cross-dissolve opacity weights over frames", "生成缓入缓出交叉叠化的逐帧 A/B 透明度表",
            Whole("Transition frames", "过渡帧数", 12, 2, 1000),
            (n) => Lines(Enumerable.Range(0, (int)n).Select(i => Blend(i, n))));

        tools.Formula("video-focal", "Lens field of view", "镜头视场角",
            "Rectilinear lens: angular coverage and field dimensions", "按传感器尺寸、焦距与距离估算无畸变取景范围",
            Pos("Sensor width (mm)", "传感器宽 (mm)", 36),
            Pos("Sensor height (mm)", "传感器高 (mm)", 24),
            Pos("Focal length (mm)", "焦距 (mm)", 50),
            Pos("Distance (m)", "距离 (m)", 5),
            (w, h, f, d) => Report(("Horizontal / 水平 (°)", 2 * Deg(Atan(w / 2 / f))), ("Vertical / 垂直 (°)", 2 * Deg(Atan(h / 2 / f))), ("Width / 宽 (m)", d * w / f), ("Height / 高 (m)", d * h / f)));

        tools.Formula("video-dof", "Depth of field", "景深与超焦距",
            "Near and far focus limits for a thin lens", "薄透镜模型下估算前后景深边界及超焦距",
            Pos("Focal length (mm)", "焦距 (mm)", 50),
            Pos("F-number", "光圈值", 2.8),
            Pos("Circle of confusion (mm)", "弥散圆 (mm)", 0.03),
            Pos("Focus distance (m)", "对焦距离 (m)", 3),
            (f, n, c, d) => Depth(f, n, c, d * 1000));

        tools.Formula("video-ev", "Exposure value", "曝光值 EV100",
            "Equivalent shutter at another aperture with constant ISO", "按 ISO、快门和光圈计算 EV100 与等效快门",
            Pos("F-number", "光圈值", 4),
            Pos("Shutter (s)", "曝光秒数", 0.008),
            Pos("ISO", "感光度", 200),
            Pos("New F-number", "目标光圈值", 2.8),
            (n, t, iso, m) => Report(("EV100", Log2(100 * n * n / (t * iso))), ("New shutter / 新快门 (s)", t * m * m / (n * n))));

        tools.Formula("video-nd", "ND filter timing", "减光镜曝光",
            "Predict long exposure and optical density from stops", "按减光档数估算长曝光时长、透光率和光学密度",
            Pos("Unfiltered (s)", "原曝光 (秒)", 0.01),
            Real("Stops", "减光档数", 10, 0, 40),
            (t, s) => Report(("Filtered / 加镜 (s)", t * Pow(2, s)), ("Transmission / 透光率 (%)", 100 / Pow(2, s)), ("Density / 光学密度", s * Log10(2))));

        tools.Formula("video-dolly", "Dolly zoom", "滑动变焦",
            "Match subject scale after moving a thin-lens camera", "薄透镜近似下相机移位后保持主体大小所需焦距",
            Pos("Focal length (mm)", "原焦距 (mm)", 35),
            Pos("Initial distance (m)", "初始距离 (m)", 2),
            Pos("Final distance (m)", "最终距离 (m)", 4),
            Pos("Duration (s)", "运镜时长 (秒)", 5),
            (f, d, e, t) =>
            {
                Require(d * 1000 > f, "Focus beyond lens / 物距须大于焦距");
                return Report(("Final lens / 焦距 (mm)", f * e / d), ("Travel / 运镜 (m/s)", (e - d) / t), ("Zoom / 变焦倍率", e / d));

            });

        tools.Formula("video-sync", "Audio drift repair", "音画漂移校正",
            "Fit an affine timeline using two pairs of sync points", "输入两对同步点秒数，计算音频时间伸缩和起点偏移",
            Real("Audio start", "音轨同步点一", 1),
            Real("Audio end", "音轨同步点二", 120.8),
            Real("Video start", "画面同步点一", 1.2),
            Real("Video end", "画面同步点二", 121.2),
            (a, b, x, y) =>
            {
                Require(b > a && y > x, "Order the anchors / 同步点须递增");
                var k = (y - x) / (b - a);
                return Report(("Stretch / 时长 (%)", 100 * k), ("Speed / 速度 (%)", 100 / k), ("Offset / 偏移 (s)", x - a * k));

            });
    }

    private static string SafeAreas(double w, double h, double title, double action)
    {
        string Box(double pct) => $"{Ceiling(w * pct / 100)}, {Ceiling(h * pct / 100)} → {Floor(w * (1 - pct / 100))}, {Floor(h * (1 - pct / 100))}";
        return $"Title / 标题: {Box(title)}\nAction / 动作: {Box(action)}";
    }

    // Interior clips participate in two overlaps, while end clips participate in only one.
    // 中间片段两端都要留出重叠时间，首尾片段只需预留一端。
    private static string Transitions(string text, string offset)
    {
        var clips = Numbers(text, 2, 500);
        var d = Scalar(offset);
        Require(d >= 0 && clips.Min() > d && clips.Skip(1).SkipLast(1).All(t => t >= 2 * d), "Overlaps exceed clip / 重叠超过片段长度");
        double cursor = 0;
        var spans = new List<string>();
        foreach (var clip in clips)
        {
            spans.Add($"{N(cursor)} → {N(cursor + clip)}");
            cursor += clip - d;
        }
        return Lines(spans) + "\nTotal / 总计 (s): " + N(cursor + d);
    }

    // SubRip times use commas regardless of OS language. Never rewrite dialogue lines.
    // SRT 时间戳固定用逗号分隔毫秒，与系统语言无关，不改写对白。
    private static readonly Regex Cue = new(@"^(\d{2}:[0-5]\d:[0-5]\d,\d{3})\s+-->\s+(\d{2}:[0-5]\d:[0-5]\d,\d{3})",
        RegexOptions.Multiline, TimeSpan.FromMilliseconds(200));
    private static long Stamp(string t) => long.Parse(t[..2]) * 3600000 + int.Parse(t[3..5]) * 60000 + int.Parse(t[6..8]) * 1000 + int.Parse(t[9..]);
    private static string Time(long ms)
    {
        Require(ms >= 0 && ms < 360_000_000, "Time out of bounds / 时间码超出 00 至 99 小时");
        return FormattableString.Invariant($"{ms / 3600000:00}:{ms / 60000 % 60:00}:{ms / 1000 % 60:00},{ms % 1000:000}");
    }

    private static string Shift(string text, string offset)
    {
        int delta = Int(offset, -359999999, 359999999);
        var normalized = text.ReplaceLineEndings("\n");
        Require(Cue.IsMatch(normalized), "Missing SRT cue / 未找到 SRT 时间码");
        return Cue.Replace(normalized, m => Time(Stamp(m.Groups[1].Value) + delta) + " --> " + Time(Stamp(m.Groups[2].Value) + delta));
    }

    private static string Check(string text, string rate)
    {
        int limit = Int(rate, 1, 500), n = 0;
        long previous = 0;
        var issues = new List<string>();
        foreach (var block in text.Trim().ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries))
        {
            var match = Cue.Match(block);
            n++;
            if (!match.Success) { issues.Add($"{n}: Bad timestamp / 时间码错误"); continue; }
            var a = Stamp(match.Groups[1].Value);
            var b = Stamp(match.Groups[2].Value);
            if (a < previous) issues.Add($"{n}: Overlap / 重叠");
            if (a >= b) issues.Add($"{n}: Invalid duration / 时长错误");
            var body = block[(match.Index + match.Length)..].Replace("\n", "");
            if (new StringInfo(body).LengthInTextElements * 1000 > (b - a) * limit) issues.Add($"{n}: Too fast / 阅读过快");
            previous = Max(previous, b);
        }
        Require(n > 0, "No subtitles / 未输入字幕");
        return $"Cues / 字幕: {n}   Issues / 问题: {issues.Count}\n" + Lines(issues);
    }

    private static string Chapters(string text)
    {
        double sec = 0;
        var result = new List<string>();
        foreach (var row in Rows(text))
        {
            var pair = row.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            Require(pair.Length == 2 && Scalar(pair[0]) > 0, "seconds title / 秒数 标题");
            result.Add(Time(checked((long)Floor(sec) * 1000))[..8] + " " + pair[1]);
            sec += Scalar(pair[0]);
        }
        return Lines(result);
    }

    private static string Blend(int i, double n)
    {
        var t = i / (n - 1);
        double b = 100 * t * t * (3 - 2 * t);
        return $"{i}: A {100 - b:F2}%  B {b:F2}%";
    }

    // Keep optical calculations in millimetres and convert to metres only at the display boundary.
    // 光学公式统一使用毫米，只在展示结果时换成米。
    private static string Depth(double f, double aperture, double coc, double distance)
    {
        Require(distance > f, "Focus distance > focal length / 物距应大于焦距");
        var h = f * f / (aperture * coc);
        var near = h * distance / (h + distance - f);
        var far = distance >= h + f ? "∞" : N(h * distance / (h - distance + f) / 1000);
        return Report(("Hyperfocal / 超焦距 (m)", (h + f) / 1000), ("Near / 近界 (m)", near / 1000)) + "\nFar / 远界 (m): " + far;
    }
}
