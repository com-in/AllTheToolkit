using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;
using AllTheToolkit.Core.Tools.Converters;

namespace AllTheToolkit.Core.Tools;

/// <summary>
/// Batch D of 100: 25 distinct finance, productivity, design, media and network engineering tools.
/// 100 工具批次 D：25 个独立的金融、效率、设计、媒体与网络工程工具。
/// </summary>
public static partial class DynamicToolCatalog
{
    private static void AddBatch100D(List<DynamicToolSpec> list)
    {
        // 76. Rule of 72 Doubling Time / 72 法则资产翻倍计算
        list.Add(new DynamicToolSpec
        {
            Id = "fin-rule72",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Rule of 72 (Doubling Time)",
            NameZh = "72 法则（资产翻倍年限）",
            DescEn = "Estimate years required to double an investment at an annual return rate",
            DescZh = "根据年化收益率计算资产翻倍所需的精确年限与 72 法则估算值",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Annual rate (%)", "年化收益率 (%)", 8) },
            FormulaFunc = a =>
            {
                if (a[0] <= 0) return "Rate must be > 0%.";
                double exact = Math.Log(2) / Math.Log(1 + a[0] / 100.0);
                return $"Exact Doubling Time:  {exact:F2} years\nRule of 72 Estimate:  {72.0 / a[0]:F2} years\nTripling Time:        {Math.Log(3) / Math.Log(1 + a[0] / 100.0):F2} years";
            }
        });

        // 77. Profit Margin & Markup / 毛利率与加价率计算
        list.Add(new DynamicToolSpec
        {
            Id = "fin-margin-markup",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Profit Margin & Markup",
            NameZh = "毛利率与加价率计算",
            DescEn = "Calculate gross profit, profit margin % and markup % from cost & price",
            DescZh = "根据成本与售价计算毛利润、毛利率 (Margin) 与加价率 (Markup)",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Cost", "成本价", 60), new FormulaField("Selling price", "销售价", 100) },
            FormulaFunc = a =>
            {
                if (a[0] <= 0 || a[1] <= 0) return "Cost and price must be > 0.";
                double profit = a[1] - a[0];
                return $"Gross Profit:   {profit:F2}\nProfit Margin:  {profit / a[1] * 100:F2}%\nMarkup:         {profit / a[0] * 100:F2}%";
            }
        });

        // 78. Break-Even Point Calculator / 盈亏平衡点计算
        list.Add(new DynamicToolSpec
        {
            Id = "fin-breakeven",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Break-Even Calculator",
            NameZh = "盈亏平衡点计算",
            DescEn = "Compute units and revenue required to cover fixed and variable costs",
            DescZh = "根据固定成本、单价与单位变动成本计算保本销量与保本营收",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Fixed costs", "固定成本", 50000), new FormulaField("Unit price", "单价", 120), new FormulaField("Variable cost / unit", "单位变动成本", 45) },
            FormulaFunc = a =>
            {
                double margin = a[1] - a[2];
                if (margin <= 0) return "Unit price must exceed unit variable cost.";
                double units = Math.Ceiling(a[0] / margin);
                return $"Contribution Margin: {margin:F2} / unit\nBreak-Even Units:    {units:N0}\nBreak-Even Revenue:  {units * a[1]:N2}";
            }
        });

        // 79. Inflation & Purchasing Power / 通货膨胀与购买力估算
        list.Add(new DynamicToolSpec
        {
            Id = "fin-inflation",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Inflation Calculator",
            NameZh = "通胀与购买力估算",
            DescEn = "Estimate future cost equivalent and purchasing power erosion over time",
            DescZh = "按年通胀率估算若干年后的等值金额与实际购买力缩水情况",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Amount today", "当前金额", 10000), new FormulaField("Annual inflation (%)", "年通胀率 (%)", 3), new FormulaField("Years", "年数", 10) },
            FormulaFunc = a =>
            {
                double factor = Math.Pow(1 + a[1] / 100.0, a[2]);
                return $"Equivalent needed in {a[2]:0} yrs: {a[0] * factor:F2}\nPurchasing power today's money: {a[0] / factor:F2} ({100 / factor:F1}%)";
            }
        });

        // 80. Annual Salary ⇄ Hourly Rate / 年薪与时薪换算
        list.Add(new DynamicToolSpec
        {
            Id = "fin-salary-hourly",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Salary ⇄ Hourly Rate",
            NameZh = "年薪 / 月薪 / 时薪换算",
            DescEn = "Break down annual salary into monthly, biweekly, weekly, daily and hourly rates",
            DescZh = "将年薪按每周工作时长换算为月薪、周薪、日薪与时薪",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Annual salary", "年薪", 240000), new FormulaField("Hours / week", "每周工时", 40) },
            FormulaFunc = a =>
            {
                double hrsYear = Math.Max(1, a[1]) * 52;
                return $"Monthly (÷12):  {a[0] / 12:N2}\nBiweekly (÷26): {a[0] / 26:N2}\nWeekly (÷52):   {a[0] / 52:N2}\nDaily (÷260):   {a[0] / 260:N2}\nHourly:         {a[0] / hrsYear:N2}";
            }
        });

        // 81. Tax / VAT Exclusive ⇄ Inclusive / 含税价与不含税价计算
        list.Add(new DynamicToolSpec
        {
            Id = "fin-vat",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "VAT / Sales Tax Calculator",
            NameZh = "增值税 / 含税价计算",
            DescEn = "Add tax to a net price or extract tax from a tax-inclusive total",
            DescZh = "同时给出「加税后含税总价」与「从含税价反推不含税原价及税额」",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Amount", "金额", 1000), new FormulaField("Tax rate (%)", "税率 (%)", 13) },
            FormulaFunc = a =>
            {
                double r = a[1] / 100.0;
                double incTotal = a[0] * (1 + r);
                double excBase = a[0] / (1 + r);
                return $"Add Tax (不含税 → 含税):\n  Tax: {incTotal - a[0]:F2}   Total: {incTotal:F2}\n\nExtract Tax (含税 → 不含税):\n  Base: {excBase:F2}   Tax: {a[0] - excBase:F2}";
            }
        });

        // 82. Average Buy Price (DCA) / 持仓补仓均价计算 (DCA)
        list.Add(new DynamicToolSpec
        {
            Id = "fin-dca-avg",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Average Cost (DCA) Calculator",
            NameZh = "补仓 / 定投成本均价计算",
            DescEn = "Calculate new weighted average cost after adding a second buy order",
            DescZh = "根据原有持仓与本次加仓的数量和单价计算最新摊薄成本均价",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("Existing Qty", "原有数量", 100), new FormulaField("Existing Avg Price", "原有均价", 50),
                new FormulaField("New Buy Qty", "加仓数量", 100), new FormulaField("New Buy Price", "加仓单价", 35)
            },
            FormulaFunc = a =>
            {
                double totalQty = a[0] + a[2];
                if (totalQty <= 0) return "Total quantity must be > 0.";
                double totalCost = a[0] * a[1] + a[2] * a[3];
                return $"Total Quantity: {totalQty:G10}\nTotal Cost:     {totalCost:F2}\nNew Avg Price:  {totalCost / totalQty:F4}";
            }
        });

        // 83. Time Duration Adder / 多段时长累加器
        list.Add(new DynamicToolSpec
        {
            Id = "time-duration-sum",
            Category = "Converters",
            Glyph = "\uEC92",
            NameEn = "Time Duration Adder",
            NameZh = "多段时长累加计算",
            DescEn = "Sum multiple HH:MM:SS or MM:SS durations (one per line)",
            DescZh = "将多行 HH:MM:SS 或 MM:SS 视频/音频/工时时长自动累加汇总",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "00:12:35\n01:05:20\n08:45\n00:42:10",
            TextFunc = SumDurations
        });

        // 84. ISO Week & Day-of-Year Inspector / ISO 周数与年内天数查询
        list.Add(new DynamicToolSpec
        {
            Id = "time-iso-week",
            Category = "Converters",
            Glyph = "\uEC92",
            NameEn = "ISO Week & Day-of-Year",
            NameZh = "ISO 周数与年度日历信息",
            DescEn = "Find ISO 8601 week number, day of year, days remaining, quarter and leap year",
            DescZh = "查询指定日期的 ISO 周数、当年第几天、剩余天数、季度与闰年判定",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = DateTime.Today.ToString("yyyy-MM-dd"),
            TextFunc = InspectDateCalendar
        });

        // 85. Business Days Deadline Calculator / 工作日截止日期推算
        list.Add(new DynamicToolSpec
        {
            Id = "time-workdays-add",
            Category = "Converters",
            Glyph = "\uEC92",
            NameEn = "Business Day Deadline",
            NameZh = "工作日截止日期推算",
            DescEn = "Add or subtract N weekdays (skipping weekends) from a start date",
            DescZh = "从起始日期顺延或倒推 N 个工作日（自动跳过周末）得出目标日期",
            Kind = DynamicToolKind.TwoTextInput,
            InputLabelEn = "Start Date (YYYY-MM-DD)",
            InputLabelZh = "起始日期（YYYY-MM-DD）",
            Input2LabelEn = "Business Days (can be negative)",
            Input2LabelZh = "工作日天数（支持负数）",
            DefaultInput = DateTime.Today.ToString("yyyy-MM-dd"),
            DefaultInput2 = "10",
            TwoTextFunc = AddBusinessDays
        });

        // 86. Daily Water & Protein Estimator / 每日饮水与蛋白质估算
        list.Add(new DynamicToolSpec
        {
            Id = "health-water-protein",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Water & Protein Intake",
            NameZh = "每日饮水与蛋白质估算",
            DescEn = "Estimate daily hydration (L) and protein (g) from body weight and exercise",
            DescZh = "根据体重和每日运动时长估算推荐饮水量（升）与蛋白质摄入区间（克）",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Body weight (kg)", "体重 (kg)", 70), new FormulaField("Exercise (min/day)", "每日运动 (分钟)", 45) },
            FormulaFunc = a =>
            {
                double waterL = a[0] * 0.033 + (a[1] / 30.0) * 0.35;
                return $"Recommended Water:   {waterL:F2} L / day  ({waterL * 1000:0} mL)\nProtein (General):   {a[0] * 0.8:0} – {a[0] * 1.2:0} g / day\nProtein (Active):    {a[0] * 1.4:0} – {a[0] * 2.0:0} g / day";
            }
        });

        // 87. Heart Rate Training Zones / 运动心率区间计算 (Karvonen)
        list.Add(new DynamicToolSpec
        {
            Id = "health-hr-zones",
            Category = "Converters",
            Glyph = "\uE8EF",
            NameEn = "Heart Rate Zones",
            NameZh = "运动心率训练区间",
            DescEn = "Compute max HR and Karvonen training zones 1–5 from age and resting HR",
            DescZh = "根据年龄与静息心率按卡氏公式计算最大心率及 1–5 级有氧/无氧训练区间",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Age", "年龄", 28), new FormulaField("Resting HR (bpm)", "静息心率 (bpm)", 62) },
            FormulaFunc = a =>
            {
                double maxHr = 220 - a[0];
                double hrr = maxHr - a[1];
                string Z(string name, double lo, double hi) => $"{name,-20} {a[1] + hrr * lo:0} – {a[1] + hrr * hi:0} bpm";
                return $"Estimated Max HR: {maxHr:0} bpm\n\n" +
                       Z("Zone 1 (Warm-up):", 0.5, 0.6) + "\n" +
                       Z("Zone 2 (Fat Burn):", 0.6, 0.7) + "\n" +
                       Z("Zone 3 (Aerobic):", 0.7, 0.8) + "\n" +
                       Z("Zone 4 (Threshold):", 0.8, 0.9) + "\n" +
                       Z("Zone 5 (Max/VO2):", 0.9, 1.0);
            }
        });

        // 88. CSS clamp() Fluid Typography Generator / CSS clamp() 流式响应式尺寸生成
        list.Add(new DynamicToolSpec
        {
            Id = "design-css-clamp",
            Category = "Developer",
            Glyph = "\uE943",
            NameEn = "CSS clamp() Generator",
            NameZh = "CSS clamp() 流式字号生成",
            DescEn = "Generate a fluid responsive CSS clamp(min, preferred, max) rule",
            DescZh = "根据最小/最大像素与视口宽度生成响应式 CSS clamp() 表达式",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[]
            {
                new FormulaField("Min size (px)", "最小尺寸 (px)", 16), new FormulaField("Max size (px)", "最大尺寸 (px)", 32),
                new FormulaField("Min viewport (px)", "最小视口 (px)", 375), new FormulaField("Max viewport (px)", "最大视口 (px)", 1440)
            },
            FormulaFunc = a =>
            {
                if (a[3] <= a[2]) return "Max viewport must exceed min viewport.";
                double slope = (a[1] - a[0]) / (a[3] - a[2]);
                double intercept = a[0] - slope * a[2];
                return $"font-size: clamp({a[0] / 16:0.###}rem, {intercept / 16:0.###}rem + {slope * 100:0.###}vw, {a[1] / 16:0.###}rem);";
            }
        });

        // 89. Golden Ratio Scale / 黄金比例 (φ) 排版字阶
        list.Add(new DynamicToolSpec
        {
            Id = "design-golden-ratio",
            Category = "Image",
            Glyph = "\uE790",
            NameEn = "Golden Ratio (φ) Scale",
            NameZh = "黄金比例 (1.618) 设计字阶",
            DescEn = "Compute upward and downward typography/layout sizes using φ = 1.618",
            DescZh = "以基准尺寸按黄金分割比 1.618 生成多级排版与布局尺寸阶梯",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Base size (px)", "基准尺寸 (px)", 16) },
            FormulaFunc = a =>
            {
                const double phi = 1.61803398875;
                return $"÷ φ²:  {a[0] / (phi * phi):F2} px\n÷ φ:   {a[0] / phi:F2} px\nBase:  {a[0]:F2} px\n× φ:   {a[0] * phi:F2} px\n× φ²:  {a[0] * phi * phi:F2} px\n× φ³:  {a[0] * phi * phi * phi:F2} px";
            }
        });

        // 90. Color Tint & Shade Scale (50–950) / 颜色明暗色阶生成 (50–950)
        list.Add(new DynamicToolSpec
        {
            Id = "design-color-shades",
            Category = "Image",
            Glyph = "\uE790",
            NameEn = "Color Tint & Shade Scale",
            NameZh = "颜色明暗色阶 (50–950)",
            DescEn = "Generate a 10-step Tailwind-style tint/shade palette from any HEX color",
            DescZh = "根据任意 HEX 主色自动生成类似 Tailwind 50–950 的 10 级明暗色阶",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "#0078D4",
            TextFunc = GenerateColorShades
        });

        // 91. Color Harmony Palette / 色彩搭配方案生成（互补/邻近/三元）
        list.Add(new DynamicToolSpec
        {
            Id = "design-color-harmony",
            Category = "Image",
            Glyph = "\uE790",
            NameEn = "Color Harmony Generator",
            NameZh = "色彩搭配方案生成",
            DescEn = "Compute Complementary, Analogous, Triadic and Split-Complementary HEX colors",
            DescZh = "根据基色计算互补色、邻近色、三元配色与分裂互补色 HEX 值",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "#0078D4",
            TextFunc = GenerateColorHarmony
        });

        // 92. Print Size ⇄ Pixel DPI Calculator / 印刷物理尺寸与像素换算
        list.Add(new DynamicToolSpec
        {
            Id = "design-print-dpi",
            Category = "Image",
            Glyph = "\uEB9F",
            NameEn = "Print Size & DPI Calculator",
            NameZh = "印刷尺寸与 DPI 换算",
            DescEn = "Compute physical print dimensions (cm & inches) from pixel size and DPI",
            DescZh = "根据图像像素宽高和印刷 DPI 计算实际打印厘米/英寸尺寸",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Width (px)", "宽度 (px)", 3508), new FormulaField("Height (px)", "高度 (px)", 2480), new FormulaField("DPI", "印刷分辨率 (DPI)", 300) },
            FormulaFunc = a =>
            {
                if (a[2] <= 0) return "DPI must be > 0.";
                double wIn = a[0] / a[2], hIn = a[1] / a[2];
                return $"Inches: {wIn:F2} × {hIn:F2} in\nCentimeters: {wIn * 2.54:F2} × {hIn * 2.54:F2} cm\nMegapixels: {a[0] * a[1] / 1_000_000.0:F2} MP";
            }
        });

        // 93. Video / Audio File Size Estimator / 音视频码率与体积估算
        list.Add(new DynamicToolSpec
        {
            Id = "media-bitrate-size",
            Category = "Video",
            Glyph = "\uE714",
            NameEn = "Media File Size Estimator",
            NameZh = "音视频码率体积估算",
            DescEn = "Estimate output file size from duration, video Mbps and audio kbps",
            DescZh = "根据时长、视频码率 (Mbps) 与音频码率 (kbps) 估算输出文件体积",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Duration (minutes)", "时长 (分钟)", 10), new FormulaField("Video bitrate (Mbps)", "视频码率 (Mbps)", 8), new FormulaField("Audio bitrate (kbps)", "音频码率 (kbps)", 192) },
            FormulaFunc = a =>
            {
                double secs = a[0] * 60.0;
                double totalBytes = secs * (a[1] * 1_000_000.0 + a[2] * 1000.0) / 8.0;
                return $"Estimated Size:\n  {totalBytes / 1_000_000.0:F2} MB (SI)\n  {totalBytes / (1024.0 * 1024.0):F2} MiB\n  {totalBytes / 1_000_000_000.0:F3} GB";
            }
        });

        // 94. SMPTE Timecode ⇄ Frame Counter / 视频帧号与时间码换算
        list.Add(new DynamicToolSpec
        {
            Id = "media-timecode",
            Category = "Video",
            Glyph = "\uE714",
            NameEn = "Video Timecode & Frames",
            NameZh = "视频帧号与时间码换算",
            DescEn = "Convert total frames and FPS into SMPTE HH:MM:SS:FF timecode and seconds",
            DescZh = "根据总帧数与帧率 (FPS) 换算 SMPTE 时间码（HH:MM:SS:FF）与秒数",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Frame number", "帧号", 1850), new FormulaField("FPS (e.g. 24, 30, 60)", "帧率 (FPS)", 30) },
            FormulaFunc = a =>
            {
                int fps = Math.Max(1, (int)Math.Round(a[1]));
                long f = Math.Max(0, (long)Math.Round(a[0]));
                long totalSec = f / fps;
                long remF = f % fps;
                return $"SMPTE Timecode: {totalSec / 3600:D2}:{(totalSec % 3600) / 60:D2}:{totalSec % 60:D2}:{remF:D2}\nExact Seconds:  {(double)f / fps:F3} s";
            }
        });

        // 95. File Download / Transfer Time Estimator / 文件下载与传输耗时估算
        list.Add(new DynamicToolSpec
        {
            Id = "media-download-time",
            Category = "Network",
            Glyph = "\uE896",
            NameEn = "Download Time Estimator",
            NameZh = "文件下载耗时估算",
            DescEn = "Estimate transfer duration from file size (GB) and bandwidth (Mbps)",
            DescZh = "根据文件大小 (GB) 与网络带宽 (Mbps) 计算理论与实际下载耗时",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("File size (GB)", "文件大小 (GB)", 50), new FormulaField("Bandwidth (Mbps)", "带宽 (Mbps)", 500) },
            FormulaFunc = a =>
            {
                if (a[1] <= 0) return "Bandwidth must be > 0.";
                double secIdeal = (a[0] * 8000.0) / a[1];
                var ts = TimeSpan.FromSeconds(secIdeal);
                var tsReal = TimeSpan.FromSeconds(secIdeal / 0.85);
                return $"Speed:            {a[1] / 8.0:F2} MB/s\nIdeal (100%):     {(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}\nRealistic (~85%): {(int)tsReal.TotalHours:D2}:{tsReal.Minutes:D2}:{tsReal.Seconds:D2}";
            }
        });

        // 96. IPv4 to Integer / Hex / IPv6-Mapped / IPv4 转整数、十六进制与 IPv6 映射
        list.Add(new DynamicToolSpec
        {
            Id = "net-ipv4-int",
            Category = "Network",
            Glyph = "\uE968",
            NameEn = "IPv4 → Int / Hex / IPv6",
            NameZh = "IPv4 转整数 / 十六进制 / IPv6",
            DescEn = "Convert IPv4 dotted quad into 32-bit decimal, hex, binary and IPv6-mapped address",
            DescZh = "将点分十进制 IPv4 转换为 32 位整数、十六进制、二进制与 IPv6 映射地址",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "192.168.1.1",
            TextFunc = ConvertIpv4Formats
        });

        // 97. IPv6 Expand & Compress / IPv6 地址展开与压缩
        list.Add(new DynamicToolSpec
        {
            Id = "net-ipv6-expand",
            Category = "Network",
            Glyph = "\uE968",
            NameEn = "IPv6 Expand & Compress",
            NameZh = "IPv6 地址展开与压缩",
            DescEn = "Expand shortened IPv6 (2001:db8::1) to full 32-hex form and canonical compressed form",
            DescZh = "将简写 IPv6 地址完整展开为 8 组 4 位十六进制并输出规范压缩形式",
            Kind = DynamicToolKind.TextTransform,
            DefaultInput = "2001:db8::8a2e:370:7334",
            TextFunc = ExpandAndCompressIpv6
        });

        // 98. SLA Uptime & Downtime Calculator / SLA 可用性与停机时长计算
        list.Add(new DynamicToolSpec
        {
            Id = "net-sla-uptime",
            Category = "Network",
            Glyph = "\uEC92",
            NameEn = "SLA Uptime Calculator",
            NameZh = "SLA 可用性与停机时间",
            DescEn = "Calculate allowed downtime per day, week, month and year from SLA % (e.g. 99.95)",
            DescZh = "根据 SLA 可用性百分比（如 99.95%）计算每日/每周/每月/每年允许停机时长",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("SLA Uptime (%)", "SLA 可用性 (%)", 99.95) },
            FormulaFunc = a =>
            {
                double downRatio = Math.Clamp(1.0 - a[0] / 100.0, 0, 1);
                static string F(double sec) { var t = TimeSpan.FromSeconds(sec); return t.Days > 0 ? $"{t.Days}d {t.Hours}h {t.Minutes}m {t.Seconds}s" : $"{t.Hours}h {t.Minutes}m {t.Seconds}.{t.Milliseconds / 100}s"; }
                return $"Allowed Downtime:\n  Daily:   {F(86400 * downRatio)}\n  Weekly:  {F(604800 * downRatio)}\n  Monthly: {F(2629746 * downRatio)}\n  Yearly:  {F(31556952 * downRatio)}";
            }
        });

        // 99. RAID Storage Capacity Calculator / RAID 磁盘阵列容量计算
        list.Add(new DynamicToolSpec
        {
            Id = "net-raid-calc",
            Category = "Developer",
            Glyph = "\uE8EF",
            NameEn = "RAID Capacity Calculator",
            NameZh = "RAID 磁盘阵列容量计算",
            DescEn = "Compare usable capacity and fault tolerance across RAID 0, 1, 5, 6 and 10",
            DescZh = "根据硬盘数量和单盘容量对比 RAID 0/1/5/6/10 的可用空间与容错盘数",
            Kind = DynamicToolKind.FormulaCalculator,
            Fields = new[] { new FormulaField("Number of drives", "硬盘数量", 4), new FormulaField("Drive size (TB)", "单盘容量 (TB)", 4) },
            FormulaFunc = a =>
            {
                int n = Math.Max(1, (int)a[0]);
                double s = Math.Max(0, a[1]);
                return $"Raw Total: {n * s:F2} TB\n\n" +
                       $"RAID 0  (0 fault):   {n * s:F2} TB  (100%)\n" +
                       $"RAID 1  (n-1 fault): {(n >= 2 ? s : 0):F2} TB\n" +
                       $"RAID 5  (1 fault):   {(n >= 3 ? (n - 1) * s : 0):F2} TB  (min 3 drives)\n" +
                       $"RAID 6  (2 faults):  {(n >= 4 ? (n - 2) * s : 0):F2} TB  (min 4 drives)\n" +
                       $"RAID 10 (1/pair):    {(n >= 4 && n % 2 == 0 ? (n / 2) * s : 0):F2} TB  (even ≥ 4)";
            }
        });

        // 100. Git / Docker / Linux CLI Quick Reference / Git、Docker 与 Linux 常用命令速查
        list.Add(new DynamicToolSpec
        {
            Id = "dev-cli-cheatsheet",
            Category = "Developer",
            Glyph = "\uE946",
            NameEn = "Git / Docker / Linux Reference",
            NameZh = "Git / Docker / Linux 命令速查",
            DescEn = "Searchable offline reference for everyday Git, Docker and Linux commands",
            DescZh = "离线搜索常用 Git、Docker 与 Linux 终端命令速查",
            Kind = DynamicToolKind.TextTransform,
            InputLabelEn = "Filter (e.g. git, docker, rebase, port, tar)",
            InputLabelZh = "筛选关键词（如 git、docker、rebase、port）",
            DefaultInput = "",
            TextFunc = FilterCliReference
        });
    }

    // ── Batch D algorithm helpers / 批次 D 算法辅助实现 ──

    private static string SumDurations(string text)
    {
        TimeSpan total = TimeSpan.Zero;
        int count = 0;
        foreach (string raw in (text ?? "").Replace("\r\n", "\n").Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] p = raw.Trim().Split(':');
            if (p.Length == 2 && int.TryParse(p[0], out int m) && double.TryParse(p[1], CultureInfo.InvariantCulture, out double s))
            { total += TimeSpan.FromMinutes(m) + TimeSpan.FromSeconds(s); count++; }
            else if (p.Length == 3 && int.TryParse(p[0], out int h) && int.TryParse(p[1], out int mm) && double.TryParse(p[2], CultureInfo.InvariantCulture, out double ss))
            { total += TimeSpan.FromHours(h) + TimeSpan.FromMinutes(mm) + TimeSpan.FromSeconds(ss); count++; }
        }
        return $"Entries:       {count}\nTotal:         {(int)total.TotalHours:D2}:{total.Minutes:D2}:{total.Seconds:D2}\nTotal Minutes: {total.TotalMinutes:F2} min\nTotal Seconds: {total.TotalSeconds:F1} s";
    }

    private static string InspectDateCalendar(string input)
    {
        if (!DateTime.TryParse((input ?? "").Trim(), out var dt))
            throw new FormatException("Use valid date format (e.g. 2026-12-16).");
        int isoWeek = ISOWeek.GetWeekOfYear(dt);
        int daysInYear = DateTime.IsLeapYear(dt.Year) ? 366 : 365;
        int quarter = (dt.Month - 1) / 3 + 1;
        return $"Date:         {dt:yyyy-MM-dd (dddd)}\nISO Week:     {ISOWeek.GetYear(dt)}-W{isoWeek:D2}\nQuarter:      Q{quarter}\nDay of Year:  {dt.DayOfYear} / {daysInYear} ({daysInYear - dt.DayOfYear} remaining)\nLeap Year:    {(DateTime.IsLeapYear(dt.Year) ? "Yes" : "No")}";
    }

    private static string AddBusinessDays(string dateStr, string daysStr)
    {
        if (!DateTime.TryParse((dateStr ?? "").Trim(), out var dt))
            throw new FormatException("Use valid date format (e.g. 2026-12-16).");
        if (!int.TryParse((daysStr ?? "").Trim(), out int n))
            throw new FormatException("Enter an integer number of business days.");

        int dir = n >= 0 ? 1 : -1;
        int left = Math.Abs(n);
        var cur = dt.Date;
        while (left > 0)
        {
            cur = cur.AddDays(dir);
            if (cur.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)) left--;
        }
        return $"Target Date:   {cur:yyyy-MM-dd (dddd)}\nCalendar Days: {(cur - dt.Date).Days:+#;-#;0}";
    }

    private static string GenerateColorShades(string hex)
    {
        if (!ColorConverter.TryParseHex(hex, out byte r, out byte g, out byte b))
            throw new FormatException("Enter a valid HEX color (e.g. #0078D4).");
        var steps = new (int Label, double Mix, bool Light)[]
        {
            (50, 0.92, true), (100, 0.82, true), (200, 0.65, true), (300, 0.45, true), (400, 0.22, true),
            (500, 0.0, true), (600, 0.18, false), (700, 0.36, false), (800, 0.54, false), (900, 0.72, false)
        };
        var sb = new StringBuilder();
        foreach (var (lbl, m, light) in steps)
        {
            byte nr = (byte)Math.Round(light ? r + (255 - r) * m : r * (1 - m));
            byte ng = (byte)Math.Round(light ? g + (255 - g) * m : g * (1 - m));
            byte nb = (byte)Math.Round(light ? b + (255 - b) * m : b * (1 - m));
            sb.AppendLine($"{lbl,3}:  #{nr:X2}{ng:X2}{nb:X2}   rgb({nr}, {ng}, {nb})");
        }
        return sb.ToString().TrimEnd();
    }

    private static string GenerateColorHarmony(string hex)
    {
        if (!ColorConverter.TryParseHex(hex, out byte r, out byte g, out byte b))
            throw new FormatException("Enter a valid HEX color (e.g. #0078D4).");
        var (h, s, l) = ColorConverter.RgbToHsl(r, g, b);
        string Shift(double deg) => HslToHex((h + deg + 360) % 360, s, l);
        return $"Base:                {ColorConverter.ToHex(r, g, b)}\nComplementary:       {Shift(180)}\nAnalogous:           {Shift(-30)},  {Shift(30)}\nTriadic:             {Shift(120)},  {Shift(240)}\nSplit Complementary: {Shift(150)},  {Shift(210)}";
    }

    private static string HslToHex(double h, double sPct, double lPct)
    {
        double s = sPct / 100.0, l = lPct / 100.0;
        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs((h / 60.0) % 2 - 1));
        double m = l - c / 2.0;
        var (rf, gf, bf) = h switch
        {
            < 60 => (c, x, 0.0),
            < 120 => (x, c, 0.0),
            < 180 => (0.0, c, x),
            < 240 => (0.0, x, c),
            < 300 => (x, 0.0, c),
            _ => (c, 0.0, x)
        };
        return $"#{(byte)Math.Round((rf + m) * 255):X2}{(byte)Math.Round((gf + m) * 255):X2}{(byte)Math.Round((bf + m) * 255):X2}";
    }

    private static string ConvertIpv4Formats(string input)
    {
        if (!IPAddress.TryParse((input ?? "").Trim(), out var ip) || ip.AddressFamily != AddressFamily.InterNetwork)
            throw new FormatException("Enter a valid IPv4 address (e.g. 192.168.1.1).");
        byte[] b = ip.GetAddressBytes();
        uint val = ((uint)b[0] << 24) | ((uint)b[1] << 16) | ((uint)b[2] << 8) | b[3];
        return $"Decimal Int: {val}\nHex:         0x{val:X8}\nBinary:      {string.Join('.', b.Select(x => Convert.ToString(x, 2).PadLeft(8, '0')))}\nIPv6-Mapped: ::ffff:{ip}\nIPv6-Hex:    ::ffff:{b[0]:x2}{b[1]:x2}:{b[2]:x2}{b[3]:x2}";
    }

    private static string ExpandAndCompressIpv6(string input)
    {
        if (!IPAddress.TryParse((input ?? "").Trim(), out var ip) || ip.AddressFamily != AddressFamily.InterNetworkV6)
            throw new FormatException("Enter a valid IPv6 address (e.g. 2001:db8::1).");
        byte[] b = ip.GetAddressBytes();
        string full = string.Join(':', Enumerable.Range(0, 8).Select(i => $"{(b[i * 2] << 8) | b[i * 2 + 1]:x4}"));
        return $"Compressed (Canonical): {ip}\nFull Expanded:          {full}";
    }

    private static string FilterCliReference(string query)
    {
        var cmds = new (string Cmd, string Desc)[]
        {
            ("git status -sb", "Compact branch & working tree status / 精简状态"),
            ("git log --oneline --graph -n 20", "Visual commit graph / 图形化提交记录"),
            ("git reset --soft HEAD~1", "Undo last commit keeping staged changes / 撤销提交保留暂存"),
            ("git stash push -u -m 'msg'", "Stash tracked & untracked files / 暂存含未跟踪文件"),
            ("git rebase -i HEAD~3", "Interactive rebase last 3 commits / 交互式变基"),
            ("docker ps -a", "List all containers / 列出所有容器"),
            ("docker logs -f --tail 100 <id>", "Follow last 100 log lines / 实时查看容器日志"),
            ("docker exec -it <id> sh", "Open interactive shell in container / 进入容器终端"),
            ("docker system prune -af", "Remove unused images & containers / 清理无用镜像容器"),
            ("ss -tulpn / netstat -ano", "List listening TCP/UDP ports / 查看监听端口"),
            ("tar -czvf out.tar.gz dir/", "Create gzip tar archive / 打包为 tar.gz"),
            ("find . -name '*.log' -mtime +7", "Find log files older than 7 days / 查找 7 天前日志"),
            ("curl -I https://example.com", "Fetch HTTP response headers only / 仅获取响应头")
        };
        string q = (query ?? "").Trim();
        return string.Join(Environment.NewLine, cmds
            .Where(c => q.Length == 0 || c.Cmd.Contains(q, StringComparison.OrdinalIgnoreCase) || c.Desc.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(c => $"{c.Cmd,-34} {c.Desc}"));
    }
}
