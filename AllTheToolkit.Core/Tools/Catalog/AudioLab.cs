using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Studio timing, tuning and mix calculations. Amplitudes use a linear reference.
// 录音室节拍、调音与混音计算；振幅按线性参考值处理。
internal static class AudioLab
{
    public static void Register(ToolSet tools)
    {
        tools.Formula("music-bars", "Bars to timeline", "乐段时长与卡点",
            "Quarter-note tempo, bar count and time signature → duration and beat grid", "按四分音符速度和拍号计算乐段长与每小节起点",
            Pos("BPM", "每分钟拍数", 116),
            Whole("Bars", "小节数", 4, 1, 512),
            Whole("Numerator", "拍号分子", 4, 1, 64),
            Whole("Denominator", "拍号分母", 4, 1, 64),
            (bpm, bars, top, bottom) => Bars(bpm, (int)bars, top, (int)bottom));

        tools.Text("music-tempo", "Tap tempo analysis", "敲击测速",
            "Derive BPM and timing consistency from tap times in seconds", "由一串递增的秒数估算速度及节奏稳定性",
            "0 0.5 1.02 1.5 1.99",
            Tempo);

        tools.Formula("music-delay", "Tempo sync chart", "节拍延迟表",
            "Straight, dotted and triplet effect times, in milliseconds", "计算各音符的标准、附点与三连音效果器延迟",
            Pos("BPM", "速度", 116),
            (bpm) => Lines(new[] { 1, 2, 4, 8, 16, 32, 64 }.Select(d => $"1/{d}: {N(240000 / bpm / d)} ms   · {N(360000 / bpm / d)} ms   3: {N(160000 / bpm / d)} ms")));

        tools.Formula("music-pitch", "Pitch detector (Hz)", "频率与音准",
            "Nearest equal-tempered note, MIDI number and detuning in cents", "由频率找最近的十二平均律音、MIDI 编号和音分偏差",
            Pos("Measured frequency (Hz)", "测量频率 (Hz)", 443),
            Pos("Concert A (Hz)", "标准音 A (Hz)", 440),
            (f, a) => Pitch(f, a));

        tools.Pair("music-scale", "Scale builder", "音阶生成",
            "Build notes and frequencies from semitone steps summing to 12", "输入总和为 12 的半音步距，生成各级音符和频率",
            "2 2 1 2 2 2 1", "Root MIDI note (0–115)", "根音 MIDI 编号 (0–115)", "60",
            Scale);

        tools.Pair("music-transpose", "MIDI transpose", "MIDI 移调",
            "Transpose a MIDI note sequence; flag out-of-range notes", "对整段音符编号移调并检查范围，输出音符名称",
            "64 67 69 67 71 67 62 67", "Semitones", "半音数", "-2",
            Transpose);

        tools.Text("music-chords", "Chord identifier", "和弦识别",
            "Find common triads and seventh chords in any inversion", "按 MIDI 音高识别常见三和弦、七和弦及转位",
            "64 67 72",
            Chords);

        tools.Formula("music-euclidean", "Euclidean rhythm", "欧几里得节奏",
            "Spread hits evenly over steps with rotation", "将重音均匀分布到步进网格并旋转",
            Whole("Steps", "总步数", 16, 1, 512),
            Whole("Hits", "击打数", 5, 0, 512),
            Whole("Rotate right", "右移步数", 0, 0, 512),
            (n, k, r) =>
            {
                Require(k <= n, "Hits ≤ steps / 击打数不得超过总步数");
                return string.Concat(Enumerable.Range(0, (int)n).Select(i => ((i - r % n + n) * k) % n < k ? "● " : "· "));

            });

        tools.Formula("music-swing", "Swing placement", "摇摆节拍定位",
            "Locate a delayed offbeat and calculate both eighth-note durations", "按摇摆比例计算一拍内两段八分音符时长和偏移",
            Pos("BPM", "速度", 120),
            Real("First eighth (%)", "前八分音符占比 (%)", 60, 1, 99),
            (bpm, s) => Report(("First / 前 (ms)", 600 * s / bpm), ("Second / 后 (ms)", 600 * (100 - s) / bpm), ("Offset / 偏移 (ms)", 600 * (s - 50) / bpm)));

        tools.Formula("music-loop-fit", "Loop tempo fit", "循环素材对拍",
            "Stretch an audio loop to a fixed bar count in 4/4", "按目标速度计算 4/4 素材的拉伸比例与变速音高差",
            Pos("Source (s)", "原时长 (秒)", 8),
            Whole("Bars", "小节数", 4),
            Pos("Target BPM", "目标速度", 116),
            (s, n, bpm) =>
            {
                var t = 240 * n / bpm;
                return Report(("Target / 目标 (s)", t), ("Stretch / 时长比例 (%)", 100 * t / s), ("Varispeed / 变速半音差", 12 * Log2(s / t)));

            });

        tools.Formula("audio-pcm", "PCM storage budget", "PCM 存储预算",
            "Raw audio size, bandwidth and complete frames", "估算未压缩 PCM 的完整采样帧数、带宽和空间",
            Whole("Sample rate (Hz)", "采样率 (Hz)", 48000),
            Whole("Bit depth", "位深", 24, 1, 64),
            Whole("Channels", "声道数", 2, 1, 256),
            Pos("Duration (s)", "时长 (秒)", 150),
            (rate, bits, ch, t) => Report(("Frames / 采样帧", Floor(rate * t)), ("Packed MiB / 紧凑存储 MiB", Ceiling(Floor(rate * t) * bits * ch / 8) / 1048576), ("kbit/s", rate * bits * ch / 1000)));

        tools.Formula("audio-latency", "Buffer latency", "声卡缓冲延迟",
            "One buffer, round trip and audio callbacks per second", "不含驱动附加时间的单程、往返延迟和每秒回调数",
            Whole("Buffer frames", "缓冲帧数", 256),
            Pos("Sample rate (Hz)", "采样率 (Hz)", 48000),
            (n, rate) => Report(("One-way / 单程 (ms)", 1000 * n / rate), ("Round trip / 往返 (ms)", 2000 * n / rate), ("Callbacks/s / 每秒回调", rate / n)));

        tools.Formula("audio-phase", "Track alignment", "音轨相位对齐",
            "Delay between paths in air and relative phase at frequency", "根据两条声程差、温度与频率计算补偿延迟和相位差",
            Real("Path difference (m)", "声程差 (米)", 0.34),
            Pos("Frequency (Hz)", "频率 (Hz)", 500),
            Real("Air temperature (°C)", "气温 (°C)", 20, -50, 60),
            (d, f, t) =>
            {
                var dt = d / (331.3 + 0.606 * t);
                return Report(("Delay / 延迟 (ms)", dt * 1000), ("Phase / 相位 (°)", IEEERemainder(-360 * f * dt, 360)));

            });

        tools.Formula("audio-pan", "Equal-power panning", "等功率声像",
            "Stereo coefficients with constant summed power", "计算恒定总功率下左右声道增益系数",
            Real("Pan (−100 L … 100 R)", "声像（左 −100 至右 100）", 30, -100, 100),
            (pan) => Report(("L / 左", Cos((pan + 100) * PI / 400)), ("R / 右", Sin((pan + 100) * PI / 400))));

        tools.Formula("audio-compress", "Compressor curve", "压缩器静态曲线",
            "Hard-knee level, gain reduction and makeup gain", "计算硬拐点压缩后的电平、衰减量和补偿后峰值",
            Real("Input (dB)", "输入 (dB)", -6),
            Real("Threshold (dB)", "阈值 (dB)", -18),
            Real("Ratio (x to 1)", "压缩比", 4, 1, 1000),
            Real("Makeup (dB)", "补偿 (dB)", 2),
            (input, threshold, ratio, makeup) =>
            {
                var cut = Max(0, input - threshold) * (1 - 1 / ratio);
                return Report(("Reduction / 衰减 (dB)", cut), ("Output / 输出 (dB)", input - cut + makeup));

            });

        tools.Formula("audio-loudness", "Loudness target", "响度目标增益",
            "Gain to target LUFS accounting for the true-peak ceiling", "依据实测 LUFS 与真峰值上限，计算无需限幅的增益",
            Real("Measured LUFS", "实测 LUFS", -20),
            Real("Target LUFS", "目标 LUFS", -14),
            Real("True peak (dBTP)", "真峰值 (dBTP)", -3),
            Real("Ceiling (dBTP)", "峰值上限 (dBTP)", -1),
            (current, target, peak, max) =>
            {
                var gain = Min(target - current, max - peak);
                return Report(("Gain / 可用增益 (dB)", gain), ("Expected / 预计 LUFS", current + gain), ("Shortfall / 差值 (LU)", target - current - gain));

            });

        tools.Text("audio-mix", "Uncorrelated level sum", "非相干声级叠加",
            "Add independent signal powers given levels in dB", "输入各独立信号的分贝值，计算总声级和相对提升",
            "60 60 54",
            s => { var a = Numbers(s); var m = a.Max(); var g = 10 * Log10(a.Sum(x => Pow(10, (x - m) / 10))); return Report(("Total / 总计 (dB)", m + g), ("Above loudest / 相对最大值 (dB)", g)); });

        tools.Formula("audio-sabine", "Room reverberation", "房间混响时间",
            "Sabine RT60 approximation and extra absorption needed", "根据房间体积和等效吸声面积估算混响及吸声需求",
            Pos("Room volume (m³)", "容积 (m³)", 60),
            Pos("Equivalent absorption (m²)", "等效吸声面积 (m²)", 15),
            Pos("Target RT60 (s)", "目标混响 (秒)", 0.4),
            (volume, absorption, target) => Report(("RT60 (s)", 0.161 * volume / absorption), ("More absorption / 需增加 (m²)", Max(0, 0.161 * volume / target - absorption))));

        tools.Formula("audio-eq", "Parametric EQ width", "参数均衡器带宽",
            "Center frequency and Q → band edges and octave span", "由中心频率和 Q 值求上下边界及倍频程宽度",
            Pos("Center (Hz)", "中心频率 (Hz)", 1000),
            Pos("Quality factor Q", "品质因数 Q", 1.4),
            (f, q) =>
            {
                var high = f * (Sqrt(1 + 1 / (4 * q * q)) + 1 / (2 * q));
                return Report(("Low / 下界 (Hz)", f * f / high), ("High / 上界 (Hz)", high), ("Width / 带宽 (Hz)", f / q), ("Octaves / 倍频程", 2 * Log2(high / f)));

            });

        tools.Formula("audio-alias", "Sampling alias", "采样混叠预测",
            "Find the audible foldback frequency of a sampled sine tone", "根据采样率预测正弦信号折叠后的频率",
            NonNeg("Input (Hz)", "原频率 (Hz)", 29000),
            Pos("Sample rate (Hz)", "采样率 (Hz)", 48000),
            (f, r) => Report(("Nyquist / 奈奎斯特 (Hz)", r / 2), ("Folded / 折叠频率 (Hz)", Abs(IEEERemainder(f, r)))));
    }

    private static readonly string[] Tones = ["C", "C♯", "D", "D♯", "E", "F", "F♯", "G", "G♯", "A", "A♯", "B"];
    private static string Tone(int n) => Tones[n % 12] + (n / 12 - 1);

    private static string Bars(double bpm, int n, double top, int bottom)
    {
        Require((bottom & (bottom - 1)) == 0, "Use a power of two / 分母须为 2 的幂");
        var seconds = 240 * top / (bpm * bottom);
        return Report(("Duration / 总时长 (s)", n * seconds), ("Bar / 单小节 (s)", seconds)) +
            "\n" + Lines(Enumerable.Range(0, n).Select(i => $"{i + 1}: {N(i * seconds)} s"));
    }

    // Estimate tempo from the mean interval, not the mean of individual BPM values.
    // 用平均拍间隔推算速度，避免对每拍 BPM 取平均带来的偏差。
    private static string Tempo(string text)
    {
        var taps = Numbers(text, 2);
        var gaps = taps.Skip(1).Select((x, i) => x - taps[i]).ToArray();
        Require(gaps.Min() > 0, "Taps must increase / 敲击时间必须递增");
        var avg = gaps.Average();
        return Report(("BPM", 60 / avg), ("Mean / 平均间隔 (ms)", 1000 * avg),
            ("Jitter / 时间抖动 (ms)", 1000 * Sqrt(gaps.Average(t => (t - avg) * (t - avg)))));
    }

    // One octave doubles frequency and advances the MIDI note number by twelve.
    // 每升一个八度频率翻倍，对应的 MIDI 编号加十二。
    private static string Pitch(double f, double a)
    {
        var p = 69 + 12 * Log2(f / a);
        Require(p >= -0.5 && p < 127.5, "Outside MIDI / 超出 MIDI 音域");
        var n = (int)Round(p);
        return $"{Tone(n)} (MIDI {n})\n" + Report(("Cents / 音分", 100 * (p - n)), ("Target / 目标 (Hz)", a * Pow(2, (n - 69) / 12d)));
    }

    private static string Scale(string steps, string root)
    {
        var notes = new List<int> { Int(root, 0, 115) };
        foreach (var s in Numbers(steps, 1, 12))
        {
            Require(s > 0 && s <= 12 && s == Floor(s), "Positive semitone counts / 半音数须为正整数");
            notes.Add(notes[^1] + (int)s);
        }
        Require(notes[^1] - notes[0] == 12, "Steps must sum to 12 / 步距总和应为 12");
        return Lines(notes.Select(n => $"{Tone(n)} (MIDI {n})   {N(440 * Pow(2, (n - 69) / 12d))} Hz"));
    }

    private static int[] Midi(string s) => Numbers(s).Select(n =>
    {
        Require(n >= 0 && n <= 127 && n == Floor(n), "MIDI: 0–127 / MIDI 编号为 0–127 整数");
        return (int)n;
    }).ToArray();

    private static string Transpose(string text, string offset)
    {
        var k = Int(offset, -127, 127);
        var notes = Midi(text).Select(n => n + k).ToArray();
        Require(notes.All(n => n is >= 0 and <= 127), "Out of range / 移调后超出 MIDI 音域");
        return string.Join(' ', notes) + "\n" + string.Join(' ', notes.Select(Tone));
    }

    private static string Chords(string text)
    {
        // Match pitch classes; octave doubles do not change the harmonic identity.
        // 匹配音级集合，八度重叠不改变和弦性质。
        var notes = Midi(text);
        int bass = notes.Min() % 12;
        var matches = new List<string>();
        foreach (var root in notes.Select(n => n % 12).Distinct())
        {
            var shape = string.Join(",", notes.Select(n => (n - root + 12) % 12).Distinct().Order());
            var suffix = shape switch
            {
                "0,4,7" => "",
                "0,3,7" => "m",
                "0,3,6" => "dim",
                "0,4,8" => "aug",
                "0,2,7" => "sus2",
                "0,5,7" => "sus4",
                "0,4,7,11" => "maj7",
                "0,4,7,10" => "7",
                "0,3,7,10" => "m7",
                "0,3,6,10" => "m7♭5",
                "0,3,6,9" => "dim7",
                _ => null
            };
            if (suffix != null) matches.Add(Tones[root] + suffix + (root == bass ? "" : "/" + Tones[bass]));
        }
        return matches.Count == 0 ? "No common match / 未匹配到常见和弦" : Lines(matches);
    }
}
