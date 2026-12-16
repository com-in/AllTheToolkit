using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Planning for recipes, crafts, travel and home projects.
// 食谱调整、手工制作、旅行与家装规划。
internal static class Everyday
{
    public static void Register(ToolSet tools)
    {
        tools.Pair("home-recipe", "Recipe scaler", "食谱等比调整",
            "Each line: grams then ingredient name. Multiply by the serving ratio", "每行输入克数与食材，按目标份数与原份数的比例换算",
            "250 Flour\n170 Water\n5 Salt", "Original and target servings", "原份数和目标份数", "4 6",
            Recipe);

        tools.Formula("home-dough", "Baker percentages", "烘焙百分比",
            "Split total dough mass by flour-relative baker percentages", "以面粉为基准，按烘焙百分比分配总面团质量",
            Pos("Total dough (g)", "总面团 (克)", 500),
            NonNeg("Water (% of flour)", "水 (%)", 65),
            NonNeg("Salt (%)", "盐 (%)", 2),
            NonNeg("Yeast (%)", "酵母 (%)", 1),
            NonNeg("Fat (%)", "油脂 (%)", 4),
            NonNeg("Sugar (%)", "糖 (%)", 6),
            (size, water, salt, yeast, fat, sugar) =>
            {
                var x = size / (100 + water + salt + yeast + fat + sugar);
                return Report(("Flour / 面粉 (g)", 100 * x), ("Water / 水 (g)", water * x), ("Salt / 盐 (g)", salt * x), ("Yeast / 酵母 (g)", yeast * x), ("Fat / 油脂 (g)", fat * x), ("Sugar / 糖 (g)", sugar * x));

            });

        tools.Formula("home-pan", "Cake tin swap", "蛋糕模具替换",
            "Round tin to rectangular tin by equal fill depth or volume", "圆模换方模，计算等高度配方倍率和等体积新高度",
            Pos("Original diameter (cm)", "原模直径", 18),
            Pos("Original fill (cm)", "原面糊高度", 4),
            Pos("New length (cm)", "新模长", 22),
            Pos("New width (cm)", "新模宽", 15),
            (d, h, l, w) =>
            {
                var k = 4 * l * w / (PI * d * d);
                return Report(("Scale / 配方倍率", k), ("Same amount / 新高度 (cm)", h / k), ("Original / 原体积 (mL)", PI * d * d * h / 4));

            });

        tools.Formula("home-coffee", "Pour-over plan", "手冲注水计划",
            "Calculate brew water, bloom and equal remaining pours", "按粉水比、闷蒸用水与次数计算累计注水刻度",
            Pos("Coffee (g)", "咖啡粉 (克)", 15),
            Pos("Water per gram", "水粉比", 16),
            NonNeg("Bloom water (g)", "闷蒸用水", 30),
            Whole("Remaining pours", "后续次数", 3, 1, 30),
            (g, ratio, bloom, n) =>
            {
                Require(bloom <= g * ratio, "Bloom exceeds total / 闷蒸水量超过总量");
                return Lines(Enumerable.Range(0, (int)n + 1).Select(i => $"{i}: {N(bloom + (g * ratio - bloom) * i / n)} g"));

            });

        tools.Text("home-groceries", "Ingredient consolidator", "食材清单汇总",
            "Combine duplicate items by unit. Format: amount unit name", "每行输入用量、单位和名称，仅合并同名同单位食材",
            "200 g flour\n2 pcs eggs\n100 g flour",
            Groceries);

        tools.Formula("home-rack", "Shelf spacing", "层板等距布局",
            "Divide the inner opening between shelf boards evenly", "考虑层板厚度，计算净空及各层板下缘位置",
            Pos("Inside height (mm)", "内部高度 (mm)", 1800),
            Whole("Inserted boards", "层板数", 4, 1, 100),
            Pos("Board thickness (mm)", "板厚 (mm)", 18),
            (h, n, t) =>
            {
                var gap = (h - n * t) / (n + 1);
                Require(gap > 0, "Boards do not fit / 层板放不下");
                return $"Gap / 净空: {N(gap)} mm\n" + Lines(Enumerable.Range(1, (int)n).Select(i => $"{i}: {N(gap * i + t * (i - 1))} mm"));

            });

        tools.Formula("home-paint", "Paint coverage", "涂料采购量",
            "Net wall area, coats, coverage and can rounding", "扣除门窗，按涂刷遍数和覆盖率计算涂料桶数",
            Pos("Perimeter (m)", "周长", 18),
            Pos("Height (m)", "高度", 2.7),
            NonNeg("Openings (m²)", "门窗面积", 4),
            Whole("Coats", "遍数", 2),
            Pos("Coverage (m²/L)", "每升覆盖面积", 11),
            Pos("Can (L)", "每桶升数", 5),
            (p, h, skip, n, cov, can) =>
            {
                var area = p * h - skip;
                Require(area > 0, "Check openings / 门窗面积过大");
                return Report(("Net / 净面积 (m²)", area), ("L", area * n / cov), ("Cans / 桶数", Ceiling(area * n / cov / can)));

            });

        tools.Formula("home-tile", "Tile layout", "瓷砖铺贴",
            "Grid dimensions with grout, waste and box rounding", "按砖缝、损耗和每箱片数计算行列布局与箱数",
            Pos("Room width (mm)", "房间宽", 3500),
            Pos("Room length (mm)", "房间长", 5000),
            Pos("Tile width (mm)", "砖宽", 600),
            Pos("Tile length (mm)", "砖长", 600),
            NonNeg("Joint (mm)", "砖缝", 3),
            NonNeg("Waste (%)", "损耗 (%)", 8),
            Whole("Tiles/box", "每箱片数", 4),
            (x, y, a, b, gap, extra, box) =>
            {
                var cols = Ceiling((x + gap) / (a + gap));
                var rows = Ceiling((y + gap) / (b + gap));
                return Report(("Columns / 列", cols), ("Rows / 行", rows), ("Boxes / 箱", Ceiling(cols * rows * (1 + extra / 100) / box)));

            });

        tools.Formula("home-wallpaper", "Wallpaper drops", "墙纸对花排版",
            "Plan complete strips respecting pattern repeats", "按花纹重复长度计算每卷可裁整条和所需卷数",
            Pos("Wall length (m)", "墙面总长", 10),
            Pos("Drop with trim (m)", "含余量条长", 2.65),
            Pos("Roll length (m)", "卷长", 10),
            Pos("Roll width (m)", "卷宽", 0.53),
            NonNeg("Pattern repeat (m)", "花距", 0.32),
            (w, h, roll, width, repeat) =>
            {
                var d = repeat > 0 ? Ceiling(h / repeat) * repeat : h;
                var n = Floor(roll / d);
                Require(n >= 1, "Drop exceeds roll / 单条长度超过卷长");
                return Report(("Drop / 裁切长度 (m)", d), ("Per roll / 每卷条数", n), ("Rolls / 卷数", Ceiling(Ceiling(w / width) / n)));

            });

        tools.Pair("home-cut", "One-dimensional cut list", "一维下料排版",
            "First-fit decreasing with cut allowance per piece", "按长料优先排布，每件计一次锯缝，不保证最优",
            "700 600 400 350 200 150", "Stock length and kerf", "原料长度与锯缝", "1200 3",
            Cut);

        tools.Formula("home-curtain", "Curtain fabric", "窗帘用布",
            "Estimate panels and fabric by fullness and hems", "按褶皱倍数、幅宽和上下折边估算用布",
            Pos("Track width (m)", "轨道宽", 3),
            Pos("Fullness", "褶皱倍数", 2),
            Pos("Usable width (m)", "有效幅宽", 1.4),
            Pos("Drop (m)", "成品高", 2.4),
            NonNeg("Total hems (m)", "单幅上下折边之和", 0.25),
            (rod, factor, width, drop, hem) =>
            {
                var n = Ceiling(rod * factor / width);
                return Report(("Panels / 幅数", n), ("Length / 需布长 (m)", n * (drop + hem)));

            });

        tools.Formula("home-knit", "Knitting gauge", "编织密度与起针",
            "Round stitches up to a pattern multiple", "按样片密度计算针数与行数，起针向上取整到花样倍数",
            Pos("Width (cm)", "织物宽", 45),
            Pos("Height (cm)", "织物高", 55),
            Whole("Stitches/10 cm", "每十厘米针数", 21),
            Whole("Rows/10 cm", "每十厘米行数", 28),
            Whole("Repeat stitches", "花样针数", 6),
            (w, h, x, y, k) =>
            {
                var n = Ceiling(w * x / (10 * k)) * k;
                return Report(("Stitches / 起针数", n), ("Rows / 行数", Round(h * y / 10)), ("Width / 实际宽 (cm)", 10 * n / x));

            });

        tools.Formula("home-garden", "Garden grid", "菜畦株距布局",
            "Plant counts with edge clearance and row spacing", "按边界留空、行距和株距计算种植数量",
            Pos("Bed width (cm)", "畦宽", 120),
            Pos("Bed length (cm)", "畦长", 500),
            NonNeg("Edge margin (cm)", "边界", 10),
            Pos("Row pitch (cm)", "行距", 40),
            Pos("Plant spacing (cm)", "株距", 25),
            (w, l, edge, row, gap) =>
            {
                var n = Max(0, Floor((w - 2 * edge) / row) + 1);
                var m = Max(0, Floor((l - 2 * edge) / gap) + 1);
                return Report(("Rows / 行数", n), ("Per row / 每行", m), ("Total / 总株数", n * m));

            });

        tools.Formula("home-rain", "Rainwater yield", "雨水收集量",
            "Roof runoff, available storage and overflow", "由降雨、屋顶面积与损耗估算蓄水及溢出量",
            Pos("Catchment (m²)", "汇水面积", 80),
            NonNeg("Rain (mm)", "降雨量", 15),
            Real("Collected (%)", "收集率 (%)", 80, 0, 100),
            NonNeg("Tank space (L)", "剩余容量", 500),
            (area, rain, eff, free) =>
            {
                var v = area * rain * eff / 100;
                return Report(("Yield / 收集 (L)", v), ("Stored / 新增蓄水 (L)", Min(v, free)), ("Overflow / 溢出 (L)", Max(0, v - free)));

            });

        tools.Text("home-fuel", "Fuel log", "加油记录油耗",
            "Odometer km and liters per fill; first row is a full-tank baseline", "每行输入里程表公里数和加满升数，首行作为满油基准",
            "12000 0\n12480 34.2\n13000 36.2",
            Fuel);

        tools.Formula("home-charge", "EV charging window", "电车充电时长",
            "Constant power estimate with charging loss", "按恒功率和效率估算补能量、用电量和时间",
            Pos("Usable kWh", "可用容量", 60),
            Real("Initial (%)", "起始 (%)", 20, 0, 100),
            Real("Target (%)", "目标 (%)", 80, 0, 100),
            Pos("Charger kW", "充电功率", 7),
            Real("Efficiency (%)", "充电效率 (%)", 90, double.Epsilon, 100),
            (k, a, b, p, e) =>
            {
                Require(a < b, "Target > initial / 目标须大于起始值");
                var input = k * (b - a) / e;
                return Report(("Battery / 补能 (kWh)", k * (b - a) / 100), ("Grid / 用电 (kWh)", input), ("Hours / 小时", input / p));

            });

        tools.Pair("home-power", "Appliance audit", "家电用电清单",
            "Per row: watts, hours per day, quantity", "逐行输入瓦数、日用小时和台数，统计月耗电和电费",
            "120 5 2\n12 8 4", "Days and price per kWh", "天数与每度价格", "30 0.6",
            Energy);

        tools.Formula("home-commute", "Commute comparison", "通勤方案比较",
            "Compare two round trips using the value of travel time", "分别输入往返分钟和费用，以时间价值对比月成本",
            NonNeg("Minutes A", "甲时长", 60),
            NonNeg("Cost A", "甲费用", 12),
            NonNeg("Minutes B", "乙时长", 45),
            NonNeg("Cost B", "乙费用", 20),
            NonNeg("Value per hour", "每小时时间价值", 30),
            Whole("Days per month", "每月天数", 22, 1, 31),
            (a, b, x, y, value, n) => Report(("A", n * (b + value * a / 60)), ("B", n * (y + value * x / 60)), ("A − B (h)", n * (a - x) / 60), ("A − B / 现金差", n * (b - y))));

        tools.Pair("home-bags", "Packing checklist", "出行行李核算",
            "Items: quantity, grams each and label; compare with baggage limit", "每行输入件数、单件克数和名称，比较总重与限额",
            "2 280 Shirt\n1 1650 Laptop\n1 2300 Case", "Limit (kg)", "限重 (kg)", "7",
            Bags);

        tools.Text("home-bracket", "Knockout bracket", "淘汰赛对阵",
            "Seed entrants in listed order with a minimal bye round", "每行一名选手，按输入顺序生成单败淘汰赛首轮对阵与轮空",
            "Ava\nBo\nChen\nDee\nEvan",
            Bracket);
    }

    private static string Recipe(string input, string sizes)
    {
        var a = Numbers(sizes, 2, 2);
        Require(a.Min() > 0, "Positive servings / 份数须为正");
        return Lines(Rows(input).Select(row =>
        {
            int i = row.IndexOf(' ');
            Require(i > 0 && Scalar(row[..i]) >= 0, "grams ingredient / 克数 食材");
            return $"{N(Scalar(row[..i]) * a[1] / a[0])} g {row[(i + 1)..]}";
        }));
    }

    private static string Groceries(string data)
    {
        var sums = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var row in Rows(data))
        {
            var p = row.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            Require(p.Length == 3 && Scalar(p[0]) >= 0, "amount unit item / 数量 单位 食材");
            var key = p[1] + " " + p[2];
            sums[key] = sums.GetValueOrDefault(key) + (decimal)Scalar(p[0]);
        }
        return Lines(sums.Select(x => $"{x.Value} {x.Key}"));
    }

    // Descending piece lengths make this a packing heuristic, not a proof of optimality.
    // 按长度降序尝试装入原料，属于启发式方案，并不保证最优。
    private static string Cut(string text, string spec)
    {
        var dims = Numbers(spec, 2, 2);
        Require(dims[0] > 0 && dims[1] >= 0, "Stock > 0, kerf ≥ 0 / 原料为正，锯缝非负");
        var boards = new List<List<double>>();
        var available = new List<double>();
        foreach (var piece in Numbers(text, 1, 500).OrderDescending())
        {
            double need = piece + dims[1];
            Require(piece > 0 && need <= dims[0], "Piece does not fit / 单件含锯缝放不下");
            int i = available.FindIndex(x => x >= need);
            if (i < 0) { i = boards.Count; boards.Add([]); available.Add(dims[0]); }
            boards[i].Add(piece);
            available[i] -= need;
        }
        return Lines(boards.Select((b, i) => $"#{i + 1}: {string.Join(" + ", b.Select(N))}   Left / 余料: {N(available[i])}"));
    }

    // The first fill establishes the odometer baseline; only subsequent purchases count toward consumption.
    // 第一次加满仅建立里程基线，从第二条记录起才统计区间油耗。
    private static string Fuel(string data)
    {
        var rows = Rows(data).Select(line => Numbers(line, 2, 2)).ToArray();
        Require(rows.Length >= 2, "Two or more stops / 至少两次记录");
        double liters = 0;
        var results = new List<string>();
        for (int i = 1; i < rows.Length; i++)
        {
            var dist = rows[i][0] - rows[i - 1][0];
            Require(dist > 0 && rows[i][1] > 0, "Check mileage or fuel / 里程须递增，油量须为正");
            liters += rows[i][1];
            results.Add($"{i}: {N(100 * rows[i][1] / dist)} L/100 km");
        }
        return Lines(results) + "\nAverage / 平均: " + N(100 * liters / (rows[^1][0] - rows[0][0])) + " L/100 km";
    }

    private static string Energy(string data, string spec)
    {
        var p = Numbers(spec, 2, 2);
        Require(p[0] > 0 && p[1] >= 0, "Days, price / 天数和价格无效");
        var kwh = Rows(data).Sum(row =>
        {
            var v = Numbers(row, 3, 3);
            Require(v.Min() >= 0 && v[1] <= 24 && v[2] == Floor(v[2]), "Watts hours quantity / 瓦数 小时 台数");
            return v[0] * v[1] * v[2] / 1000;
        });
        return Report(("kWh/day / 日耗电", kwh), ("kWh / 总耗电", kwh * p[0]), ("Cost / 电费", kwh * p[0] * p[1]));
    }

    private static string Bags(string text, string limit)
    {
        double max = Scalar(limit), total = 0;
        Require(max > 0, "Limit > 0 / 限重须为正");
        var rows = new List<string>();
        foreach (var row in Rows(text))
        {
            var p = row.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            Require(p.Length == 3 && Scalar(p[1]) >= 0, "count grams item / 件数 克数 名称");
            double kg = Int(p[0], 1, 100000) * Scalar(p[1]) / 1000;
            total += kg;
            rows.Add(p[2] + ": " + N(kg) + " kg");
        }
        return Lines(rows) + "\n" + Report(("Total / 合计 (kg)", total), ("Remaining / 余量 (kg)", max - total));
    }

    private static string Bracket(string data)
    {
        var p = Rows(data, 512);
        Require(p.Length >= 2 && p.Distinct().Count() == p.Length, "Need unique names / 至少两个不同的名字");
        int size = 2;
        while (size < p.Length) size *= 2;
        int byes = size - p.Length;
        var result = new List<string> { $"Matches / 总场次: {p.Length - 1}" };
        for (int i = 0; i < byes; i++) result.Add($"Bye / 轮空: {p[i]}");
        for (int i = byes; i < p.Length; i += 2) result.Add($"{p[i]} vs {p[i + 1]}");
        return Lines(result);
    }
}
