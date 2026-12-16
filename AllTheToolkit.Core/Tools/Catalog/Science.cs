using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Classroom models with explicit assumptions. All fields use the displayed SI units.
// 课堂模型明确列出假设；各参数采用标注的国际单位制单位。
internal static class Science
{
    public static void Register(ToolSet tools)
    {
        tools.Formula("sci-pendulum", "Simple pendulum", "单摆周期",
            "Small-angle period and beats per minute", "小角度近似下计算周期和每分钟摆动次数",
            Pos("Length (m)", "摆长 (m)", 1),
            Pos("Gravity (m/s²)", "重力加速度", 9.80665),
            (l, g) =>
            {
                var t = 2 * PI * Sqrt(l / g);
                return Report(("Period / 周期 (s)", t), ("Cycles/min / 每分钟次数", 60 / t));

            });

        tools.Formula("sci-spring", "Spring oscillator", "弹簧振子",
            "Natural frequency, elastic energy and peak speed", "理想简谐振动的固有频率、弹性势能与最大速度",
            Pos("Mass (kg)", "质量 (kg)", 1),
            Pos("Stiffness (N/m)", "劲度系数", 100),
            NonNeg("Amplitude (m)", "振幅 (m)", 0.1),
            (m, k, a) => Report(("f (Hz)", Sqrt(k / m) / (2 * PI)), ("E (J)", k * a * a / 2), ("v max (m/s)", a * Sqrt(k / m))));

        tools.Formula("sci-buoyancy", "Float or sink", "浮力与吃水",
            "Compare object and fluid density, weight and buoyancy", "估算全浸没浮力、重力与平衡浸没比例",
            Pos("Mass (kg)", "质量 (kg)", 2),
            Pos("Volume (L)", "体积 (L)", 3),
            Pos("Fluid density (kg/m³)", "流体密度", 1000),
            (m, v, rho) => Report(("Weight / 重力 (N)", m * 9.80665), ("Buoyancy / 浮力 (N)", rho * v * 0.00980665), ("Required submerged / 所需浸没比 (%)", 100000 * m / (rho * v))));

        tools.Formula("sci-pulley", "Pulley system", "滑轮组",
            "Estimate pull force and rope travel with efficiency", "按承重绳段数与效率计算拉力和绳端位移",
            Pos("Load (kg)", "负载质量", 5),
            Whole("Supporting strands", "承重绳段", 4),
            Real("Efficiency (%)", "效率 (%)", 85, double.Epsilon, 100),
            Pos("Lift (m)", "上升高度", 1),
            (m, n, e, h) => Report(("Pull / 拉力 (N)", 980.665 * m / n / e), ("Rope / 绳端距离 (m)", n * h), ("Work / 做功 (J)", 980.665 * m * h / e)));

        tools.Formula("sci-lever", "Lever balance", "杠杆平衡",
            "Balancing mass and torque about a fulcrum", "计算平衡所需质量以及支点处力矩",
            Pos("Mass (kg)", "质量 (kg)", 10),
            Pos("Load arm (m)", "阻力臂", 0.2),
            Pos("Effort arm (m)", "动力臂", 0.8),
            (m, a, b) => Report(("Mass / 平衡质量 (kg)", m * a / b), ("Torque / 力矩 (N·m)", m * 9.80665 * a), ("Advantage / 机械利益", b / a)));

        tools.Formula("sci-gears", "Gear train", "齿轮传动",
            "Single external gear pair with loss", "单对外啮合齿轮的减速比、转速和扭矩",
            Whole("Driver teeth", "主动轮齿数", 15),
            Whole("Driven teeth", "从动轮齿数", 45),
            NonNeg("Input RPM", "输入转速", 900),
            NonNeg("Input torque (N·m)", "输入扭矩", 2),
            Real("Efficiency (%)", "效率 (%)", 95, 0, 100),
            (a, b, n, t, e) => Report(("Ratio / 速比", b / a), ("Output / 反向 RPM", -n * a / b), ("Torque / 扭矩 (N·m)", t * b * e / a / 100)));

        tools.Formula("sci-wheel", "Rolling wheel", "无滑动滚轮",
            "Angular speed and travel from wheel radius and RPM", "由滚动半径和转速计算角速度、线速度与路程",
            Pos("Radius (m)", "半径", 0.3),
            NonNeg("RPM", "转速", 80),
            NonNeg("Elapsed (s)", "时间", 60),
            (r, n, t) => Report(("ω (rad/s)", n * PI / 30), ("v (m/s)", r * n * PI / 30), ("d (m)", r * n * PI * t / 30)));

        tools.Formula("sci-centripetal", "Circular motion", "圆周运动",
            "Radial acceleration, force and orbital period", "匀速圆周运动的向心加速度、向心力和周期",
            Pos("Radius (m)", "半径", 2),
            Pos("Mass (kg)", "质量", 0.5),
            Pos("Speed (m/s)", "速度", 3),
            (r, m, v) => Report(("a (m/s²)", v * v / r), ("F (N)", m * v * v / r), ("T (s)", 2 * PI * r / v)));

        tools.Formula("sci-heat", "Sensible heat", "显热与加热时长",
            "No phase change or losses, constant power", "忽略损耗和相变，计算加热所需热量及时间",
            Pos("Mass (kg)", "质量", 1),
            Pos("Specific heat (J/kg·K)", "比热容", 4184),
            NonNeg("Temperature rise (K)", "温升", 60),
            Pos("Power (W)", "加热功率", 1000),
            (m, c, d, p) => Report(("Energy / 热量 (kJ)", m * c * d / 1000), ("Time / 时长 (s)", m * c * d / p)));

        tools.Formula("sci-mix", "Thermal equilibrium", "混合平衡温度",
            "Two isolated bodies, constant heat capacities", "两个物体绝热交换、热容不变，计算终温和交换热量",
            Real("Temperature A (°C)", "温度 A", 70, -273.15),
            Real("Temperature B (°C)", "温度 B", 20, -273.15),
            Pos("Heat capacity A (J/K)", "热容 A", 100),
            Pos("Heat capacity B (J/K)", "热容 B", 300),
            (a, b, c, d) =>
            {
                var t = (a * c + b * d) / (c + d);
                return Report(("Final / 终温 (°C)", t), ("Transfer / 交换热量 (J)", Abs(t - a) * c));

            });

        tools.Formula("sci-expansion", "Thermal expansion", "热胀冷缩",
            "Linear expansion with constant coefficient", "按给定线膨胀系数计算长度变化和终长",
            Pos("Initial length (m)", "初始长度", 5),
            Real("Coefficient (ppm/K)", "膨胀系数", 12),
            Real("Change (K)", "温差", 40),
            (l, c, t) => Report(("ΔL (mm)", l * c * t / 1000), ("L (m)", l * (1 + c * t / 1e6))));

        tools.Formula("sci-dew", "Dew point", "露点与凝结",
            "Magnus approximation over water, 0–50°C", "水面上方的马格努斯近似，适用 0–50°C",
            Real("Temperature (°C)", "温度", 23, 0, 50),
            Real("Relative humidity (%)", "相对湿度", 65, 1, 100),
            (t, h) =>
            {
                var g = Log(h / 100) + 17.62 * t / (243.12 + t);
                var d = 243.12 * g / (17.62 - g);
                return Report(("Dew point / 露点 (°C)", d), ("Spread / 温露差 (K)", t - d));

            });

        tools.Pair("sci-heatloss", "Layered insulation", "多层隔热",
            "Steady-state conduction through flat layers; thickness m and k W/(m·K) per row", "每行输入厚度 m、导热系数 W/(m·K)，求单位面积热阻与热流",
            "0.1 0.04\n0.02 0.2", "Temperature difference (K)", "温差 (K)", "15",
            HeatFlow);

        tools.Formula("sci-reynolds", "Pipe regime", "管道流态",
            "Reynolds number and indicative circular-pipe regime", "按雷诺数粗略划分圆管流动状态",
            Pos("Diameter (m)", "管径", 0.01),
            NonNeg("Velocity (m/s)", "流速", 0.1),
            Pos("Density (kg/m³)", "密度", 1000),
            Pos("Dynamic viscosity (Pa·s)", "动力黏度", 0.001),
            (d, v, rho, mu) =>
            {
                var re = d * v * rho / mu;
                return "Re: " + N(re) + "\n" + (re < 2300 ? "Laminar / 层流" : re > 4000 ? "Turbulent / 湍流" : "Transition / 过渡");

            });

        tools.Formula("sci-flow", "Pipe continuity", "管径与流量",
            "Incompressible flow through two cross-sections", "由初始管径与流速计算体积流量和变径后流速",
            Pos("Input diameter (mm)", "进口直径", 20),
            NonNeg("Input speed (m/s)", "进口流速", 1),
            Pos("Output diameter (mm)", "出口直径", 10),
            (d, v, e) => Report(("Flow / 流量 (L/min)", PI * d * d * v * 0.015), ("Output / 出口 (m/s)", v * d * d / (e * e))));

        tools.Formula("sci-hydro", "Fluid column", "静水压强",
            "Gauge and absolute pressure versus depth", "由液体深度、密度与表面气压推算表压和绝对压力",
            NonNeg("Depth (m)", "液深", 3),
            Pos("Density (kg/m³)", "密度", 1000),
            NonNeg("Surface pressure (kPa)", "表面气压", 101.325),
            (h, rho, p) => Report(("Gauge / 表压 (kPa)", rho * h * 0.00980665), ("Absolute / 绝对压力 (kPa)", p + rho * h * 0.00980665)));

        tools.Formula("sci-snell", "Light refraction", "折射与全反射",
            "Snell refraction and critical angle", "按折射率与入射角判断全反射并计算折射角",
            Pos("Incident index", "入射介质折射率", 1.5),
            Pos("Exit index", "出射介质折射率", 1),
            Real("Incidence (°)", "入射角", 30, 0, 90),
            (n, m, a) =>
            {
                var s = Sin(Rad(a)) * n / m;
                return (s > 1 ? "Total reflection / 全反射" : "θ₂ (°): " + N(Deg(Asin(s)))) + (n > m ? "\nCritical / 临界角 (°): " + N(Deg(Asin(m / n))) : "");

            });

        tools.Formula("sci-lens", "Thin lens imaging", "薄透镜成像",
            "Signed image distance and magnification", "由带符号焦距和物距求像距、放大率和正倒立",
            Real("Focal length (cm)", "焦距", 10),
            Pos("Object distance (cm)", "物距", 25),
            (f, d) =>
            {
                Require(f != 0, "f ≠ 0");
                if (f == d) return "Image at infinity / 像在无穷远";
                var image = f * d / (d - f);
                return Report(("Image / 像距 (cm)", image), ("Magnification / 放大率", -image / d)) + "\n" + (image > 0 ? "Inverted / 倒立" : "Upright / 正立");

            });

        tools.Formula("sci-doppler", "Sound Doppler shift", "声波多普勒效应",
            "Radial speeds positive toward each other, subsonic", "相互接近为正，亚音速下求接收频率",
            Pos("Source (Hz)", "声源频率", 440),
            Pos("Sound speed (m/s)", "声速", 343),
            Real("Source speed (m/s)", "声源速度", 10),
            Real("Listener speed (m/s)", "听者速度", 0),
            (f, v, s, o) =>
            {
                Require(Abs(s) < v && Abs(o) < v, "Subsonic only / 仅限亚音速");
                var heard = f * (v + o) / (v - s);
                return Report(("Received / 接收 (Hz)", heard), ("Shift / 频移 (Hz)", heard - f));

            });

        tools.Formula("sci-beats", "Interference beats", "拍频分析",
            "Beat rate and envelope period of two pure tones", "求两纯音叠加产生的拍频和拍周期",
            Pos("Tone A (Hz)", "频率 A", 440),
            Pos("Tone B (Hz)", "频率 B", 442),
            (a, b) => a == b ? "No beats / 无拍频" : Report(("Beat / 拍频 (Hz)", Abs(a - b)), ("Period / 周期 (s)", 1 / Abs(a - b)), ("Center / 中心 (Hz)", (a + b) / 2)));
    }

    // Series layers add thermal resistance per unit area; invert only after summing.
    // 串联材料的单位面积热阻先相加，最后取倒数才是总传热系数。
    private static string HeatFlow(string input, string delta)
    {
        var resistance = Rows(input).Sum(line =>
        {
            var pair = Numbers(line, 2, 2);
            Require(pair.Min() > 0, "Thickness and k > 0 / 厚度和导热系数须为正");
            return pair[0] / pair[1];
        });
        return Report(("R (m²·K/W)", resistance), ("U (W/m²·K)", 1 / resistance), ("Flux / 热流密度 (W/m²)", Scalar(delta) / resistance));
    }
}
