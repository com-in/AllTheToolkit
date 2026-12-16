using System.Globalization;
using System.Numerics;
using System.Text;

namespace AllTheToolkit.Core.Tools;

/// <summary>
/// Batch C of 100: 25 distinct mathematics, physics, electronics and chemistry calculators.
/// 100 工具批次 C：25 个独立的数学、物理、电子电路与化学计算器。
/// </summary>
public static partial class DynamicToolCatalog
{
    private static void AddBatch100C(List<DynamicToolSpec> list)
    {
        // 51. Fibonacci Sequence Generator / 斐波那契数列生成器
        list.Add(new DynamicToolSpec
        {
            Id = "math-fibonacci",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Fibonacci Sequence",
            NameZh = "斐波那契数列生成",
            DescEn = "Compute the first N Fibonacci numbers using exact BigInteger",
            DescZh = "使用精确大整数计算前 N 项斐波那契数列",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Terms N (1–200)", "项数 N (1–200)", 20) },
            FormulaFunc = a =>
            {
                int n = Math.Clamp((int)a[0], 1, 200);
                var seq = new List<BigInteger>(n);
                BigInteger f0 = 0, f1 = 1;
                for (int i = 0; i < n; i++) { seq.Add(f0); (f0, f1) = (f1, f0 + f1); }
                return $"F({n - 1}) = {seq[^1]}\n\nSequence:\n{string.Join(", ", seq)}";
            }
        });

        // 52. Collatz (3n+1) Trajectory / 考拉兹猜想 (3n+1) 轨迹
        list.Add(new DynamicToolSpec
        {
            Id = "math-collatz",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Collatz (3n+1) Explorer",
            NameZh = "考拉兹 (3n+1) 序列计算",
            DescEn = "Trace stopping steps and peak value of the Collatz conjecture",
            DescZh = "计算任意正整数的 3n+1 步数、峰值与完整迭代序列",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Starting integer (> 0)", "起始正整数", 27) },
            FormulaFunc = a =>
            {
                long n = Math.Max(1, (long)a[0]);
                var seq = new List<long> { n };
                long peak = n;
                while (n != 1 && seq.Count < 1000)
                {
                    n = n % 2 == 0 ? n / 2 : 3 * n + 1;
                    if (n > peak) peak = n;
                    seq.Add(n);
                }
                return $"Steps: {seq.Count - 1}\nPeak Value: {peak:N0}\n\nTrajectory:\n{string.Join(" → ", seq)}";
            }
        });

        // 53. Arbitrary Base Converter (Base 2–36) / 任意进制转换 (2–36 进制)
        list.Add(new DynamicToolSpec
        {
            Id = "math-base-any",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Arbitrary Base (2–36)",
            NameZh = "任意进制转换 (2–36)",
            DescEn = "Convert an integer between any two bases from 2 to 36 (format: from->to)",
            DescZh = "在 2 到 36 任意进制间转换整数（参数格式：源进制->目标进制）",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Number",
            InputLabelZh = "待转换数字",
            Input2LabelEn = "FromBase->ToBase (e.g. 10->36)",
            Input2LabelZh = "源进制->目标进制（如 10->36）",
            DefaultInput = "20261216",
            DefaultInput2 = "10->36",
            TwoTextFunc = ConvertArbitraryBase
        });

        // 54. Decimal to Simplified Fraction / 小数化简分数
        list.Add(new DynamicToolSpec
        {
            Id = "math-fraction",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Decimal → Fraction",
            NameZh = "小数转最简分数",
            DescEn = "Convert a decimal number into its closest simplified fraction p/q",
            DescZh = "利用连分数将小数逼近并化简为最简分数 p/q",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Decimal value", "十进制小数", 0.375) },
            FormulaFunc = a => DecimalToFraction(a[0])
        });

        // 55. 2x2 Linear Equation Solver / 二元一次方程组求解
        list.Add(new DynamicToolSpec
        {
            Id = "math-linear-2x2",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "2×2 Linear System Solver",
            NameZh = "二元一次方程组求解",
            DescEn = "Solve a₁x + b₁y = c₁ and a₂x + b₂y = c₂ (paste 6 numbers)",
            DescZh = "求解 a₁x + b₁y = c₁ 与 a₂x + b₂y = c₂（按行输入系数）",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Equation 1: a1, b1, c1",
            InputLabelZh = "方程 1（a1, b1, c1）",
            Input2LabelEn = "Equation 2: a2, b2, c2",
            Input2LabelZh = "方程 2（a2, b2, c2）",
            DefaultInput = "2, 3, 13",
            DefaultInput2 = "5, -1, 7",
            TwoTextFunc = SolveLinearSystem2x2
        });

        // 56. 2D Line Slope & Distance / 两点直线方程与距离
        list.Add(new DynamicToolSpec
        {
            Id = "math-line-2pts",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Line & Distance (2 Points)",
            NameZh = "两点直线方程与距离",
            DescEn = "Slope, y-intercept, midpoint, Euclidean and Manhattan distance",
            DescZh = "根据两点坐标计算斜率、截距、中点、欧氏距离与曼哈顿距离",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("x1", "x1", 1), new FormulaField("y1", "y1", 2),
                new FormulaField("x2", "x2", 4), new FormulaField("y2", "y2", 6)
            },
            FormulaFunc = a =>
            {
                double dx = a[2] - a[0], dy = a[3] - a[1];
                double dist = Math.Sqrt(dx * dx + dy * dy);
                double manh = Math.Abs(dx) + Math.Abs(dy);
                string eq = Math.Abs(dx) < 1e-12 ? $"x = {a[0]:G6} (vertical)" : $"y = {dy / dx:G6}x + {a[1] - (dy / dx) * a[0]:+0.####;-0.####;0}";
                return $"Euclidean Distance: {dist:G10}\nManhattan Distance: {manh:G10}\nMidpoint:           ({(a[0] + a[2]) / 2:G6}, {(a[1] + a[3]) / 2:G6})\nLine Equation:      {eq}";
            }
        });

        // 57. Triangle SSS Solver (Heron) / 三角形三边求解（海伦公式）
        list.Add(new DynamicToolSpec
        {
            Id = "math-triangle-sss",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Triangle Solver (SSS)",
            NameZh = "三角形三边求解（海伦公式）",
            DescEn = "Compute area, perimeter and all three angles from side lengths a, b, c",
            DescZh = "已知三边长 a、b、c，计算面积、周长与三个内角度数",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Side a", "边长 a", 3), new FormulaField("Side b", "边长 b", 4), new FormulaField("Side c", "边长 c", 5) },
            FormulaFunc = a =>
            {
                double x = a[0], y = a[1], z = a[2];
                if (x <= 0 || y <= 0 || z <= 0 || x + y <= z || x + z <= y || y + z <= x)
                    return "Invalid triangle sides (violates triangle inequality).";
                double s = (x + y + z) / 2;
                double area = Math.Sqrt(s * (s - x) * (s - y) * (s - z));
                double A = Math.Acos((y * y + z * z - x * x) / (2 * y * z)) * 180 / Math.PI;
                double B = Math.Acos((x * x + z * z - y * y) / (2 * x * z)) * 180 / Math.PI;
                double C = 180 - A - B;
                return $"Area:      {area:G10}\nPerimeter: {x + y + z:G10}\nAngles:    A={A:F2}°, B={B:F2}°, C={C:F2}°";
            }
        });

        // 58. Regular Polygon Calculator / 正多边形计算器
        list.Add(new DynamicToolSpec
        {
            Id = "math-polygon",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Regular Polygon Calculator",
            NameZh = "正多边形计算器",
            DescEn = "Area, perimeter, interior angle and circumradius for n-sided polygons",
            DescZh = "计算正 n 边形的面积、周长、内角与外接圆半径",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Sides n (≥ 3)", "边数 n (≥ 3)", 6), new FormulaField("Side length s", "边长 s", 10) },
            FormulaFunc = a =>
            {
                int n = Math.Max(3, (int)a[0]);
                double s = a[1];
                double area = n * s * s / (4 * Math.Tan(Math.PI / n));
                double interior = (n - 2) * 180.0 / n;
                double circumR = s / (2 * Math.Sin(Math.PI / n));
                return $"Area:           {area:G10}\nPerimeter:      {n * s:G10}\nInterior Angle: {interior:F2}°\nCircumradius:   {circumR:G10}";
            }
        });

        // 59. Ellipse Area & Perimeter / 椭圆面积与周长
        list.Add(new DynamicToolSpec
        {
            Id = "math-ellipse",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Ellipse Calculator",
            NameZh = "椭圆面积与周长",
            DescEn = "Area, Ramanujan perimeter approximation and eccentricity",
            DescZh = "计算椭圆的面积、拉马努金近似周长与离心率",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Semi-major axis a", "长半轴 a", 8), new FormulaField("Semi-minor axis b", "短半轴 b", 5) },
            FormulaFunc = a =>
            {
                double x = Math.Max(a[0], a[1]), y = Math.Min(a[0], a[1]);
                double area = Math.PI * x * y;
                double h = Math.Pow((x - y) / (x + y), 2);
                double perim = Math.PI * (x + y) * (1 + 3 * h / (10 + Math.Sqrt(4 - 3 * h)));
                double ecc = x > 0 ? Math.Sqrt(1 - (y * y) / (x * x)) : 0;
                return $"Area:         {area:G10}\nPerimeter:    {perim:G10}\nEccentricity: {ecc:F6}";
            }
        });

        // 60. Trapezoid & Frustum Calculator / 梯形面积与圆台体积
        list.Add(new DynamicToolSpec
        {
            Id = "math-trapezoid",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Trapezoid & Frustum",
            NameZh = "梯形与圆台计算",
            DescEn = "Trapezoid area and conical frustum volume from top, bottom and height",
            DescZh = "计算梯形面积以及同参数圆台的体积",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Top (a / r1)", "上底 / 上半径", 4), new FormulaField("Bottom (b / r2)", "下底 / 下半径", 8), new FormulaField("Height (h)", "高 h", 5) },
            FormulaFunc = a =>
            {
                double trap = (a[0] + a[1]) * a[2] / 2.0;
                double frustum = Math.PI * a[2] / 3.0 * (a[0] * a[0] + a[0] * a[1] + a[1] * a[1]);
                return $"Trapezoid Area:  {trap:G10}\nFrustum Volume:  {frustum:G10}";
            }
        });

        // 61. Torus (Donut) Geometry / 圆环体体积与表面积
        list.Add(new DynamicToolSpec
        {
            Id = "math-torus",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Torus Calculator",
            NameZh = "圆环体 (Torus) 计算",
            DescEn = "Volume and surface area of a torus from major R and tube radius r",
            DescZh = "根据大半径 R 与管半径 r 计算圆环体体积与表面积",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Major radius R", "大半径 R", 10), new FormulaField("Minor radius r", "管半径 r", 3) },
            FormulaFunc = a =>
            {
                double vol = 2 * Math.PI * Math.PI * a[0] * a[1] * a[1];
                double area = 4 * Math.PI * Math.PI * a[0] * a[1];
                return $"Volume:       {vol:G10}\nSurface Area: {area:G10}";
            }
        });

        // 62. Logarithm & Nth Root Calculator / 对数与 N 次方根计算器
        list.Add(new DynamicToolSpec
        {
            Id = "math-log-root",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Logarithm & Nth Root",
            NameZh = "对数与 N 次方根",
            DescEn = "Compute log_b(x), ln(x), log10(x), log2(x) and b-th root of x",
            DescZh = "计算任意底数对数 log_b(x)、自然对数、常用对数与 b 次方根",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Value x (> 0)", "数值 x (> 0)", 1024), new FormulaField("Base / Root b", "底数 / 根次 b", 2) },
            FormulaFunc = a =>
            {
                if (a[0] <= 0 || a[1] <= 0 || Math.Abs(a[1] - 1) < 1e-12) return "Requires x > 0, b > 0 and b ≠ 1.";
                return $"log_{a[1]:G4}({a[0]:G6}) = {Math.Log(a[0], a[1]):G10}\nln(x)     = {Math.Log(a[0]):G10}\nlog10(x)  = {Math.Log10(a[0]):G10}\nlog2(x)   = {Math.Log2(a[0]):G10}\n{a[1]:G4}-th root = {Math.Pow(a[0], 1.0 / a[1]):G10}";
            }
        });

        // 63. Trigonometry Calculator / 三角函数计算器
        list.Add(new DynamicToolSpec
        {
            Id = "math-trig",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Trigonometry Calculator",
            NameZh = "三角函数计算器",
            DescEn = "Compute sin, cos, tan, sec, csc, cot and radians from angle in degrees",
            DescZh = "输入角度值，计算弧度与 sin、cos、tan、sec、csc、cot",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Angle (degrees)", "角度 (°)", 45) },
            FormulaFunc = a =>
            {
                double rad = a[0] * Math.PI / 180.0;
                double s = Math.Sin(rad), c = Math.Cos(rad), t = Math.Tan(rad);
                return $"Radians: {rad:G10} rad\nsin:     {s:G10}\ncos:     {c:G10}\ntan:     {(Math.Abs(c) < 1e-12 ? "∞" : t.ToString("G10"))}\ncsc:     {(Math.Abs(s) < 1e-12 ? "∞" : (1 / s).ToString("G10"))}\nsec:     {(Math.Abs(c) < 1e-12 ? "∞" : (1 / c).ToString("G10"))}";
            }
        });

        // 64. Z-Score & Normal Percentile / 标准分数 (Z-Score) 与正态百分位
        list.Add(new DynamicToolSpec
        {
            Id = "math-zscore",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Z-Score & Normal CDF",
            NameZh = "Z 分数与正态分布百分位",
            DescEn = "Calculate Z-score and cumulative normal probability from x, μ, σ",
            DescZh = "根据观测值 x、均值 μ 与标准差 σ 计算 Z 分数及正态累计概率",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Value x", "观测值 x", 85), new FormulaField("Mean μ", "均值 μ", 75), new FormulaField("Std Dev σ", "标准差 σ", 8) },
            FormulaFunc = a =>
            {
                if (a[2] <= 0) return "Standard deviation σ must be > 0.";
                double z = (a[0] - a[1]) / a[2];
                double cdf = 0.5 * (1.0 + Erf(z / Math.Sqrt(2)));
                return $"Z-Score:     {z:+0.####;-0.####;0}\nP(X ≤ x):    {cdf * 100:F4}%\nP(X > x):    {(1 - cdf) * 100:F4}%";
            }
        });

        // 65. 3D Vector Dot & Cross Product / 三维向量点积与叉积
        list.Add(new DynamicToolSpec
        {
            Id = "math-vector3d",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "3D Vector Calculator",
            NameZh = "三维向量点积与叉积",
            DescEn = "Dot product, cross product, magnitudes and angle between two 3D vectors",
            DescZh = "计算两个三维向量的点积、叉积、模长以及夹角",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Vector A (x, y, z)",
            InputLabelZh = "向量 A（x, y, z）",
            Input2LabelEn = "Vector B (x, y, z)",
            Input2LabelZh = "向量 B（x, y, z）",
            DefaultInput = "1, 2, 3",
            DefaultInput2 = "4, 5, 6",
            TwoTextFunc = ComputeVector3D
        });

        // 66. Free Fall & Impact Velocity / 自由落体计算器
        list.Add(new DynamicToolSpec
        {
            Id = "phys-freefall",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Free Fall Calculator",
            NameZh = "自由落体计算",
            DescEn = "Fall time and impact velocity from drop height (g = 9.80665 m/s²)",
            DescZh = "根据下落高度计算落地时间与着地速度（忽略空气阻力）",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Height (m)", "高度 (米)", 100) },
            FormulaFunc = a =>
            {
                if (a[0] < 0) return "Height must be ≥ 0.";
                const double g = 9.80665;
                double t = Math.Sqrt(2 * a[0] / g);
                double v = g * t;
                return $"Fall Time:       {t:F3} s\nImpact Velocity: {v:F2} m/s  ({v * 3.6:F2} km/h)";
            }
        });

        // 67. Projectile Motion Calculator / 抛体运动计算器
        list.Add(new DynamicToolSpec
        {
            Id = "phys-projectile",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Projectile Motion",
            NameZh = "斜抛运动计算",
            DescEn = "Max height, flight duration and horizontal range from speed and angle",
            DescZh = "根据初速度和发射仰角计算最大高度、飞行时间与水平射程",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Initial speed (m/s)", "初速度 (m/s)", 30), new FormulaField("Launch angle (°)", "发射仰角 (°)", 45) },
            FormulaFunc = a =>
            {
                const double g = 9.80665;
                double rad = a[1] * Math.PI / 180.0;
                double vx = a[0] * Math.Cos(rad), vy = a[0] * Math.Sin(rad);
                double tFlight = 2 * vy / g;
                double hMax = vy * vy / (2 * g);
                double range = vx * tFlight;
                return $"Flight Time:      {tFlight:F3} s\nMax Height:       {hMax:F3} m\nHorizontal Range: {range:F3} m";
            }
        });

        // 68. Ideal Gas Law (PV = nRT) / 理想气体状态方程
        list.Add(new DynamicToolSpec
        {
            Id = "phys-ideal-gas",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Ideal Gas Law (PV=nRT)",
            NameZh = "理想气体方程 (PV=nRT)",
            DescEn = "Compute gas pressure from moles (n), temperature (K) and volume (L)",
            DescZh = "根据物质的量 n、温度 K 与体积 L 计算气体压强（atm / kPa / bar）",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Moles n (mol)", "物质的量 n (mol)", 1), new FormulaField("Temperature T (K)", "温度 T (K)", 298.15), new FormulaField("Volume V (L)", "体积 V (L)", 22.4) },
            FormulaFunc = a =>
            {
                if (a[2] <= 0) return "Volume must be > 0.";
                double pAtm = a[0] * 0.082057366 * a[1] / a[2];
                return $"Pressure: {pAtm:F4} atm\n          {pAtm * 101.325:F2} kPa\n          {pAtm * 1.01325:F4} bar";
            }
        });

        // 69. Frequency to Wavelength / 频率与波长换算（电磁波/声波）
        list.Add(new DynamicToolSpec
        {
            Id = "phys-wavelength",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Frequency → Wavelength",
            NameZh = "频率与波长换算",
            DescEn = "Compute electromagnetic (light/radio) and sound wavelengths from frequency",
            DescZh = "根据频率（MHz）计算真空电磁波波长与空气中声波波长",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Frequency (MHz)", "频率 (MHz)", 100) },
            FormulaFunc = a =>
            {
                if (a[0] <= 0) return "Frequency must be > 0.";
                double hz = a[0] * 1_000_000.0;
                double em = 299_792_458.0 / hz;
                double snd = 343.0 / hz;
                return $"EM Wavelength (c):    {em:G8} m  ({em * 100:G6} cm)\nHalf-wave Dipole:     {em / 2:G8} m\nSound Wavelength:     {snd:G8} m";
            }
        });

        // 70. Decibel (dB) Ratio & dBm Converter / 分贝比率与 dBm 功率换算
        list.Add(new DynamicToolSpec
        {
            Id = "phys-decibel",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "Decibel (dB / dBm) Calculator",
            NameZh = "分贝 (dB / dBm) 换算",
            DescEn = "Convert dB to power/voltage ratios and dBm to milliwatts/watts",
            DescZh = "将分贝转换为功率比、电压比，以及将 dBm 换算为毫瓦/瓦特",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Value (dB / dBm)", "分贝值 (dB / dBm)", 20) },
            FormulaFunc = a =>
            {
                double pRatio = Math.Pow(10, a[0] / 10.0);
                double vRatio = Math.Pow(10, a[0] / 20.0);
                return $"Power Ratio (10^(dB/10)):   {pRatio:G8}×\nVoltage Ratio (10^(dB/20)): {vRatio:G8}×\ndBm → Power:                {pRatio:G8} mW ({pRatio / 1000:G8} W)";
            }
        });

        // 71. RC Filter Cutoff Frequency / RC 滤波器截止频率计算
        list.Add(new DynamicToolSpec
        {
            Id = "phys-rc-filter",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "RC Filter Cutoff",
            NameZh = "RC 滤波器截止频率",
            DescEn = "Compute cutoff frequency fc and time constant τ from R (Ω) and C (µF)",
            DescZh = "根据电阻 R (Ω) 与电容 C (µF) 计算一阶 RC 滤波器的截止频率与时间常数",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Resistance R (Ω)", "电阻 R (Ω)", 1000), new FormulaField("Capacitance C (µF)", "电容 C (µF)", 0.1) },
            FormulaFunc = a =>
            {
                double cF = a[1] * 1e-6;
                if (a[0] <= 0 || cF <= 0) return "R and C must be > 0.";
                double tau = a[0] * cF;
                double fc = 1.0 / (2 * Math.PI * tau);
                return $"Cutoff Frequency fc: {fc:G8} Hz\nTime Constant τ:     {tau * 1000:G8} ms";
            }
        });

        // 72. LED Series Resistor Calculator / LED 限流电阻计算器
        list.Add(new DynamicToolSpec
        {
            Id = "phys-led-resistor",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "LED Resistor Calculator",
            NameZh = "LED 限流电阻计算",
            DescEn = "Calculate series resistor Ω and wattage for an LED circuit",
            DescZh = "根据电源电压、LED 正向压降与工作电流计算限流电阻阻值与功耗",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Supply Vs (V)", "电源电压 Vs (V)", 5), new FormulaField("LED Vf (V)", "LED 压降 Vf (V)", 2.0), new FormulaField("Current (mA)", "电流 (mA)", 20) },
            FormulaFunc = a =>
            {
                double vDrop = a[0] - a[1];
                double i = a[2] / 1000.0;
                if (vDrop <= 0 || i <= 0) return "Supply voltage must exceed LED Vf and current > 0.";
                double r = vDrop / i;
                double p = vDrop * i;
                return $"Required Resistor: {r:F1} Ω\nPower Dissipated:  {p * 1000:F1} mW ({p:F4} W)\nRecommended Rating: {(p < 0.125 ? "1/4 W (0.25W)" : p < 0.25 ? "1/2 W (0.5W)" : "1 W+")}";
            }
        });

        // 73. Battery Runtime Estimator / 电池续航时间估算
        list.Add(new DynamicToolSpec
        {
            Id = "phys-battery-life",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Battery Runtime Estimator",
            NameZh = "电池续航时间估算",
            DescEn = "Estimate device runtime from battery mAh, load mA and efficiency %",
            DescZh = "根据电池容量 (mAh)、负载电流 (mA) 与转换效率估算续航时长",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Capacity (mAh)", "电池容量 (mAh)", 5000), new FormulaField("Load (mA)", "负载电流 (mA)", 250), new FormulaField("Efficiency (%)", "效率 (%)", 85) },
            FormulaFunc = a =>
            {
                if (a[1] <= 0) return "Load current must be > 0.";
                double hrs = (a[0] / a[1]) * (a[2] / 100.0);
                return $"Estimated Runtime: {hrs:F2} hours  ({hrs / 24:F2} days)";
            }
        });

        // 74. Solution Dilution (C1V1 = C2V2) / 化学溶液稀释计算
        list.Add(new DynamicToolSpec
        {
            Id = "phys-dilution",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Solution Dilution (C₁V₁=C₂V₂)",
            NameZh = "溶液稀释计算 (C₁V₁=C₂V₂)",
            DescEn = "Calculate stock solution volume and solvent needed for dilution",
            DescZh = "根据原液浓度、目标浓度和目标体积计算所需原液与溶剂体积",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Stock conc C1", "原液浓度 C1", 10), new FormulaField("Target conc C2", "目标浓度 C2", 2), new FormulaField("Final volume V2 (mL)", "目标体积 V2 (mL)", 500) },
            FormulaFunc = a =>
            {
                if (a[0] <= 0 || a[1] > a[0]) return "Requires C1 > 0 and C2 ≤ C1.";
                double v1 = a[1] * a[2] / a[0];
                return $"Stock Solution V1: {v1:G8} mL\nSolvent to Add:    {a[2] - v1:G8} mL";
            }
        });

        // 75. pH / pOH / [H+] Calculator / 酸碱度 pH / pOH 计算
        list.Add(new DynamicToolSpec
        {
            Id = "phys-ph",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "pH / pOH Calculator",
            NameZh = "pH / pOH 酸碱度计算",
            DescEn = "Compute pOH, [H+] and [OH-] molar concentrations from pH at 25°C",
            DescZh = "根据 pH 值计算 25°C 下的 pOH、氢离子与氢氧根浓度及酸碱性",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("pH (0–14)", "pH 值 (0–14)", 7) },
            FormulaFunc = a =>
            {
                double ph = a[0], poh = 14 - ph;
                string nature = Math.Abs(ph - 7) < 0.01 ? "Neutral / 中性" : ph < 7 ? "Acidic / 酸性" : "Basic (Alkaline) / 碱性";
                return $"Classification: {nature}\npOH:            {poh:F2}\n[H⁺]:           {Math.Pow(10, -ph):E3} mol/L\n[OH⁻]:          {Math.Pow(10, -poh):E3} mol/L";
            }
        });
    }

    // ── Batch C algorithm helpers / 批次 C 算法辅助实现 ──

    private static string ConvertArbitraryBase(string numStr, string basesSpec)
    {
        const string digits = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string[] parts = (basesSpec ?? "").Split("->", 2);
        if (parts.Length != 2 || !int.TryParse(parts[0].Trim(), out int fromB) || !int.TryParse(parts[1].Trim(), out int toB) || fromB is < 2 or > 36 || toB is < 2 or > 36)
            throw new FormatException("Use 'fromBase->toBase' with bases between 2 and 36 (e.g. 10->36).");

        string s = (numStr ?? "").Trim().ToUpperInvariant();
        if (s.Length == 0) return "";
        bool neg = s.StartsWith('-');
        if (neg) s = s[1..];

        BigInteger val = 0;
        foreach (char c in s)
        {
            int d = digits.IndexOf(c);
            if (d < 0 || d >= fromB) throw new FormatException($"Invalid digit '{c}' for base {fromB}.");
            val = val * fromB + d;
        }

        if (val.IsZero) return "0";
        var sb = new StringBuilder();
        while (val > 0) { val = BigInteger.DivRem(val, toB, out var rem); sb.Append(digits[(int)rem]); }
        if (neg) sb.Append('-');
        var arr = sb.ToString().ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    private static string DecimalToFraction(double x)
    {
        bool neg = x < 0;
        x = Math.Abs(x);
        const long maxDen = 1_000_000;
        long h1 = 1, h2 = 0, k1 = 0, k2 = 1;
        double b = x;
        for (int i = 0; i < 32; i++)
        {
            long a = (long)Math.Floor(b);
            long aux = h1; h1 = a * h1 + h2; h2 = aux;
            aux = k1; k1 = a * k1 + k2; k2 = aux;
            if (k1 > maxDen) { h1 = h2; k1 = k2; break; }
            double frac = b - a;
            if (frac < 1e-10) break;
            b = 1.0 / frac;
        }
        return $"{(neg ? "-" : "")}{h1} / {k1}  (≈ {(neg ? -1.0 : 1.0) * h1 / k1:G12})";
    }

    private static string SolveLinearSystem2x2(string eq1, string eq2)
    {
        static double[] Parse3(string s) => s.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(v => double.Parse(v, CultureInfo.InvariantCulture)).ToArray();
        var r1 = Parse3(eq1);
        var r2 = Parse3(eq2);
        if (r1.Length < 3 || r2.Length < 3) throw new FormatException("Each equation needs 3 numbers: a, b, c.");
        double det = r1[0] * r2[1] - r2[0] * r1[1];
        if (Math.Abs(det) < 1e-12) return "No unique solution (determinant = 0).";
        double x = (r1[2] * r2[1] - r2[2] * r1[1]) / det;
        double y = (r1[0] * r2[2] - r2[0] * r1[2]) / det;
        return $"x = {x:G10}\ny = {y:G10}\nDeterminant = {det:G10}";
    }

    private static double Erf(double x)
    {
        // Abramowitz & Stegun 7.1.26 approximation / 阿布拉莫维茨-斯蒂根误差函数近似
        double sign = x < 0 ? -1 : 1;
        x = Math.Abs(x);
        double t = 1.0 / (1.0 + 0.3275911 * x);
        double y = 1.0 - (((((1.061405429 * t - 1.453152027) * t) + 1.421413741) * t - 0.284496736) * t + 0.254829592) * t * Math.Exp(-x * x);
        return sign * y;
    }

    private static string ComputeVector3D(string aStr, string bStr)
    {
        static double[] Parse3(string s) => s.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(v => double.Parse(v, CultureInfo.InvariantCulture)).ToArray();
        var a = Parse3(aStr);
        var b = Parse3(bStr);
        if (a.Length < 3 || b.Length < 3) throw new FormatException("Enter 3 coordinates (x, y, z) for each vector.");

        double dot = a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
        double cx = a[1] * b[2] - a[2] * b[1];
        double cy = a[2] * b[0] - a[0] * b[2];
        double cz = a[0] * b[1] - a[1] * b[0];
        double magA = Math.Sqrt(a[0] * a[0] + a[1] * a[1] + a[2] * a[2]);
        double magB = Math.Sqrt(b[0] * b[0] + b[1] * b[1] + b[2] * b[2]);
        double angle = (magA > 0 && magB > 0) ? Math.Acos(Math.Clamp(dot / (magA * magB), -1, 1)) * 180 / Math.PI : 0;
        return $"Dot Product (A·B):   {dot:G10}\nCross Product (A×B): ({cx:G6}, {cy:G6}, {cz:G6})\n|A| = {magA:G8},  |B| = {magB:G8}\nAngle:               {angle:F2}°";
    }
}
