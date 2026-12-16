using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Ideal low-voltage circuits and digital design. SI units are labeled at each boundary.
// 理想低压电路与数字设计，输入输出明确标注单位。
internal static class Electronics
{
    public static void Register(ToolSet tools)
    {
        tools.Text("ee-resistors", "Resistor network", "串并联电阻网络",
            "Compute series and parallel equivalents for a list of Ω", "输入一组欧姆值，比较串联和并联等效阻值",
            "100 220 470",
            s => { var r = Numbers(s); Require(r.Min() > 0, "R > 0"); return Report(("Series / 串联 Ω", r.Sum()), ("Parallel / 并联 Ω", 1 / r.Sum(x => 1 / x))); });

        tools.Text("ee-bands", "Resistor band decoder", "电阻色环识别",
            "Read 4 or 5 English color bands including tolerance", "输入 4 或 5 个英文色环名称，解码电阻及误差范围",
            "brown black red gold",
            Bands);

        tools.Formula("ee-e-series", "Preferred component value", "标准阻值选型",
            "Nearest E12 and E24 values with deviation", "给出最接近的 E12 与 E24 标准值及偏差",
            Pos("Target Ω", "目标欧姆值", 3190),
            (r) => Nearest(r));

        tools.Formula("ee-wheatstone", "Wheatstone bridge", "惠斯通电桥",
            "Bridge imbalance and balancing resistor", "计算桥路差分电压和平衡所需的第四臂电阻",
            Pos("Supply (V)", "电源 (V)", 3.3),
            Pos("Top left Ω", "左上 Ω", 100),
            Pos("Bottom left Ω", "左下 Ω", 110),
            Pos("Top right Ω", "右上 Ω", 100),
            Pos("Bottom right Ω", "右下 Ω", 100),
            (v, a, b, c, d) => Report(("Left − right / 差压 (V)", v * (b / (a + b) - d / (c + d))), ("R4 at balance / 平衡 R4 (Ω)", b * c / a)));

        tools.Formula("ee-impedance", "Series RLC impedance", "串联阻抗",
            "Complex impedance magnitude and phase at one frequency", "给定频率下的实部、虚部、阻抗模及相位",
            Pos("R (Ω)", "电阻 (Ω)", 50),
            NonNeg("L (mH)", "电感 (mH)", 10),
            Pos("C (µF)", "电容 (µF)", 2),
            Pos("Frequency (Hz)", "频率 (Hz)", 1000),
            (r, l, c, f) =>
            {
                var x = 2 * PI * f * l / 1000 - 1e6 / (2 * PI * f * c);
                return Report(("R (Ω)", r), ("X (Ω)", x), ("Z (Ω)", double.Hypot(x, r)), ("φ (°)", Deg(Atan2(x, r))));

            });

        tools.Formula("ee-resonance", "LC tuning", "LC 谐振",
            "Ideal resonance, characteristic impedance and series Q", "理想谐振频率、特性阻抗及串联品质因数",
            Pos("Inductance (µH)", "电感 (µH)", 100),
            Pos("Capacitance (nF)", "电容 (nF)", 10),
            Pos("Series resistance Ω", "串联电阻 Ω", 2),
            (l, c, r) => Report(("f₀ (Hz)", 1 / (2 * PI * Sqrt(l * c * 1e-15))), ("Z₀ (Ω)", Sqrt(l * 1000 / c)), ("Q", Sqrt(l * 1000 / c) / r)));

        tools.Formula("ee-cap-charge", "RC step response", "RC 阶跃响应",
            "Transient capacitor voltage, current and settling time", "计算电容瞬时电压、电流及到达 99% 所需时间",
            Pos("Step (V)", "阶跃 (V)", 5),
            Pos("Resistance (kΩ)", "电阻 (kΩ)", 10),
            Pos("Capacitance (µF)", "电容 (µF)", 47),
            NonNeg("Elapsed (ms)", "时间 (ms)", 100),
            (v, r, c, t) =>
            {
                var k = Exp(-t / (r * c));
                return Report(("V", v * (1 - k)), ("mA", v * k / r), ("99% (ms)", Log(100) * r * c));

            });

        tools.Formula("ee-cap-ripple", "Supply droop budget", "储能电容压降预算",
            "Minimum ideal capacitance at constant load current", "恒流负载下按允许压降估算最小理想电容量",
            Pos("Load (mA)", "负载 (mA)", 60),
            Pos("Hold time (ms)", "保持时间 (ms)", 2),
            Pos("Allowed droop (mV)", "允许压降 (mV)", 100),
            (i, t, dv) => Report(("Minimum / 最少 (µF)", 1000 * i * t / dv), ("Charge / 电荷 (µC)", i * t)));

        tools.Formula("ee-opamp", "Op-amp gain", "运放闭环增益",
            "Ideal inverting and non-inverting gain and output", "比较理想反相与同相放大器的闭环增益和输出",
            Real("Input (V)", "输入 (V)", 0.1),
            Pos("Input Ω", "输入电阻 Ω", 1000),
            NonNeg("Feedback Ω", "反馈电阻 Ω", 10000),
            (vin, r, f) => Report(("A−", -f / r), ("V− (V)", -vin * f / r), ("A+", 1 + f / r), ("V+ (V)", vin * (1 + f / r))));

        tools.Formula("ee-555", "555 oscillator", "555 多谐振荡器",
            "Astable high/low times and duty cycle", "计算多谐振荡器的高低电平时间、频率与占空比",
            Pos("Ra (kΩ)", "电阻 A (kΩ)", 10),
            Pos("Rb (kΩ)", "电阻 B (kΩ)", 47),
            Pos("C (µF)", "电容 (µF)", 1),
            (a, b, c) => Report(("High / 高 (ms)", Log(2) * (a + b) * c), ("Low / 低 (ms)", Log(2) * b * c), ("Hz", 1000 / (Log(2) * (a + 2 * b) * c)), ("Duty / 占空比 (%)", 100 * (a + b) / (a + 2 * b))));

        tools.Formula("ee-diode", "Diode curve", "理想二极管曲线",
            "Shockley model at specified temperature without series resistance", "基于给定温度的肖克利模型，忽略串联电阻",
            Real("Voltage (V)", "正向电压 (V)", 0.6, -5, 1.5),
            Pos("Saturation current (pA)", "饱和电流 (pA)", 1),
            Pos("Ideality factor", "理想因子", 1.2),
            Pos("Temperature (K)", "温度 (K)", 298.15),
            (v, i, n, t) =>
            {
                var vt = 8.617333262e-5 * t;
                return Report(("Vt (mV)", vt * 1000), ("Current / 电流 (mA)", i * 1e-9 * (Exp(v / (vt * n)) - 1)));

            });

        tools.Formula("ee-regulator", "Linear regulator loss", "线性稳压器损耗",
            "Power loss and efficiency including quiescent current", "考虑静态电流的功耗与效率",
            Pos("Input (V)", "输入 (V)", 5),
            Pos("Output (V)", "输出 (V)", 3.3),
            Pos("Load (mA)", "负载 (mA)", 100),
            NonNeg("Quiescent (mA)", "静态电流 (mA)", 1),
            (vin, output, i, q) =>
            {
                Require(vin > output, "Vin > Vout");
                return Report(("Loss / 损耗 (mW)", vin * (i + q) - output * i), ("Efficiency / 效率 (%)", 100 * output * i / (vin * (i + q))));

            });

        tools.Formula("ee-thermistor", "NTC beta model", "热敏电阻测温",
            "Estimate temperature from NTC resistance using the beta equation", "通过标称阻值、B 值及实测电阻反算温度",
            Pos("Measured Ω", "实测 Ω", 8000),
            Pos("R25 (Ω)", "25°C 阻值 (Ω)", 10000),
            Pos("Beta (K)", "B 值 (K)", 3950),
            (r, r0, b) =>
            {
                var k = 1 / 298.15 + Log(r / r0) / b;
                Require(k > 0, "Outside model / 超出模型范围");
                return Report(("°C", 1 / k - 273.15));

            });

        tools.Formula("ee-thermal", "Junction temperature", "芯片结温估算",
            "Steady-state thermal resistance model", "稳态热阻模型下的温升和热余量",
            Real("Ambient (°C)", "环境温度 (°C)", 25),
            NonNeg("Power (W)", "功耗 (W)", 1),
            Pos("Thermal resistance (K/W)", "热阻 (K/W)", 35),
            Real("Limit (°C)", "温度上限 (°C)", 100),
            (a, p, r, m) => Report(("Junction / 结温 (°C)", a + p * r), ("Margin / 余量 (K)", m - a - p * r), ("Power budget / 功耗预算 (W)", Max(0, (m - a) / r))));

        tools.Formula("ee-adc", "ADC quantizer", "ADC 量化",
            "Unsigned ideal ADC code and bin midpoint error", "模拟无符号理想 ADC 的数字码与区间中点误差",
            NonNeg("Input (V)", "输入电压 (V)", 1.25),
            Pos("Reference (V)", "参考电压 (V)", 3.3),
            Whole("Bits", "位数", 12, 1, 32),
            (v, refV, n) =>
            {
                var levels = Pow(2, n);
                var code = Min(levels - 1, Floor(v / refV * levels));
                return Report(("Code / 码值", code), ("LSB (mV)", 1000 * refV / levels), ("Midpoint error / 中点误差 (mV)", 1000 * ((code + 0.5) * refV / levels - v)));

            });

        tools.Formula("ee-pwm", "PWM timer setup", "PWM 计数器配置",
            "Find period, compare ticks and achievable edge-aligned frequency", "边沿对齐模式下计算周期、比较计数和实际频率",
            Pos("Clock (MHz)", "时钟 (MHz)", 80),
            Whole("Clock divider", "分频", 8),
            Pos("Target (Hz)", "目标频率 (Hz)", 20000),
            Real("Duty (%)", "占空比 (%)", 37, 0, 100),
            (clock, divider, hz, d) =>
            {
                var ticks = Round(clock * 1e6 / (divider * hz));
                Require(ticks >= 1 && ticks <= 4294967296, "Timer out of range / 超出计数范围");
                return Report(("Period / 周期", ticks), ("High / 高电平计数", Round(ticks * d / 100)), ("Hz", clock * 1e6 / (divider * ticks)));

            });

        tools.Formula("ee-uart", "UART transfer budget", "串口传输估算",
            "Account for start, parity and stop bits per frame", "考虑起始位、校验位和停止位的实际吞吐量",
            Pos("Baud", "波特率", 115200),
            Whole("Data bits", "数据位", 8, 5, 9),
            Whole("Parity bits", "校验位", 0, 0, 1),
            Real("Stop bits", "停止位", 1, 1, 2),
            Whole("Data frames", "数据帧数", 1024),
            (baud, data, parity, stop, n) =>
            {
                var bits = 1 + data + parity + stop;
                return Report(("Data bit/s / 有效位速率", baud * data / bits), ("Time / 时间 (s)", n * bits / baud), ("Utilization / 利用率 (%)", 100 * data / bits));

            });

        tools.Formula("ee-i2c", "I²C pull-up range", "I²C 上拉范围",
            "Balance RC rise time against low-state sink current", "估算上拉电阻的时间上限与低电平灌电流下限",
            Pos("Supply (V)", "电源 (V)", 3.3),
            NonNeg("Low limit (V)", "低电平 (V)", 0.4),
            Pos("Sink (mA)", "灌电流 (mA)", 3),
            Pos("Bus (pF)", "总线电容 (pF)", 100),
            Pos("Rise (ns)", "上升时间 (ns)", 300),
            (v, low, i, c, rise) =>
            {
                Require(low < v, "VOL < VCC");
                return Report(("Min / 最小 (kΩ)", (v - low) / i), ("Max / 最大 (kΩ)", rise / (0.8473 * c)));

            });

        tools.Formula("ee-logic", "Logic-level margins", "逻辑电平裕量",
            "Check high and low noise margins between digital devices", "比较数字器件高低电平的噪声容限，负值表示不满足",
            Real("VOH min (V)", "最小输出高电平", 2.9),
            Real("VOL max (V)", "最大输出低电平", 0.3),
            Real("VIH min (V)", "最小输入高电平", 2.2),
            Real("VIL max (V)", "最大输入低电平", 0.8),
            (oh, ol, ih, il) =>
            {
                Require(oh > ol && ih > il, "Invalid thresholds / 阈值错误");
                return Report(("High / 高 (V)", oh - ih), ("Low / 低 (V)", il - ol));

            });

        tools.Formula("ee-crystal", "Crystal load", "晶振负载电容",
            "Equivalent load and equal external capacitors for a crystal", "根据寄生电容估算晶振两端对称负载电容",
            Pos("Rated load (pF)", "标称负载 (pF)", 12),
            NonNeg("Stray (pF)", "寄生电容 (pF)", 3),
            Pos("C1 (pF)", "电容一 (pF)", 18),
            Pos("C2 (pF)", "电容二 (pF)", 22),
            (load, stray, c1, c2) =>
            {
                Require(load > stray, "CL > Cstray");
                return Report(("Actual / 实际 (pF)", stray + c1 * c2 / (c1 + c2)), ("Symmetric / 对称选值 (pF)", 2 * (load - stray)));

            });
    }

    // Gold and silver are valid multipliers or tolerances, not significant digits.
    // 金、银可用作倍率或容差色环，不能作为有效数字。
    private static string Bands(string text)
    {
        string[] names = ["black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "gray", "white"];
        var bands = text.Trim().ToLowerInvariant().Replace("grey", "gray").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Require(bands.Length is 4 or 5, "Use 4/5 bands / 输入四或五种颜色");
        int Digit(string name)
        {
            var i = Array.IndexOf(names, name);
            Require(i >= 0, "Unknown color / 未知颜色: " + name);
            return i;
        }
        double value = 0;
        foreach (var s in bands[..^2]) value = 10 * value + Digit(s);
        value *= Pow(10, bands[^2] switch { "gold" => -1, "silver" => -2, var n => Digit(n) });
        var tolerance = bands[^1] switch
        {
            "brown" => 1,
            "red" => 2,
            "green" => 0.5,
            "blue" => 0.25,
            "violet" => 0.1,
            "gray" => 0.05,
            "gold" => 5,
            "silver" => 10,
            _ => throw new FormatException("Invalid tolerance band / 误差环颜色无效")
        };
        return Report(("Ω", value), ("± %", tolerance), ("Min Ω / 最小", value * (1 - tolerance / 100)), ("Max Ω / 最大", value * (1 + tolerance / 100)));
    }

    private static string Nearest(double value)
    {
        // Include neighboring decades so a target just below 10 Ω can still select 10 Ω.
        // 跨数量级查找，接近 10 Ω 时也能选中 10 Ω。
        double[] e24 = [10, 11, 12, 13, 15, 16, 18, 20, 22, 24, 27, 30, 33, 36, 39, 43, 47, 51, 56, 62, 68, 75, 82, 91];
        var scale = Pow(10, Floor(Log10(value)) - 1);
        string Match(int step)
        {
            var best = e24.Where((_, i) => i % step == 0).Append(100).Select(x => x * scale).MinBy(x => Abs(value - x));
            return $"E{24 / step}: {N(best)} Ω   {N(100 * (best / value - 1))}%";
        }
        return Match(2) + "\n" + Match(1);
    }
}
