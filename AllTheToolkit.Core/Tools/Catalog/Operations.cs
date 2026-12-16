using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Operational planning from local counts, durations and costs. No external data source is assumed.
// 基于本地数量、工时和成本的运营规划，不依赖外部数据源。
internal static class Operations
{
    public static void Register(ToolSet tools)
    {
        tools.Formula("ops-eoq", "Economic order quantity", "经济订购批量",
            "Balance setup and carrying costs under steady demand", "稳定需求下平衡每次订货与年持有成本",
            Pos("Annual demand", "年需求量", 12000),
            Pos("Cost per order", "每次订购成本", 80),
            Pos("Holding cost per unit/year", "单位年持有成本", 12),
            (d, s, h) =>
            {
                var q = Sqrt(2 * d * s / h);
                return Report(("Lot / 理论批量", q), ("Orders/year / 年订货次数", d / q), ("Relevant cost / 年相关成本", d * s / q + h * q / 2));

            });

        tools.Formula("ops-reorder", "Reorder point", "再订货点",
            "Independent daily demand variation with fixed lead time", "固定交期下，按独立日需求波动估算安全库存与补货点",
            Pos("Mean units/day", "平均日需求", 50),
            NonNeg("Daily standard deviation", "日需求标准差", 8),
            Whole("Lead days", "交期天数", 7),
            NonNeg("Service z score", "服务水平 z 值", 1.65),
            (d, sd, l, z) =>
            {
                var safety = z * sd * Sqrt(l);
                return Report(("Safety / 安全库存", Ceiling(safety)), ("Reorder / 补货点", Ceiling(l * d + safety)));

            });

        tools.Formula("ops-stock", "Inventory turnover", "存货周转",
            "Average inventory, turnover and holding days", "由期初、期末库存价值和销售成本估算周转",
            NonNeg("Opening stock", "期初库存", 5000),
            NonNeg("Closing stock", "期末库存", 7500),
            Pos("Cost of goods sold", "销售成本", 25000),
            Whole("Period days", "周期天数", 365),
            (open, close, cost, days) =>
            {
                var average = (open + close) / 2;
                Require(average > 0, "No stock / 无库存");
                return Report(("Average / 平均库存", average), ("Turns / 周转次数", cost / average), ("Days / 周转天数", days * average / cost));

            });

        tools.Formula("ops-cash-cycle", "Cash conversion cycle", "现金周转周期",
            "Inventory days plus collection time less supplier terms", "库存和回款天数减供应商账期，估算资金占用",
            NonNeg("Inventory days", "存货天数", 30),
            NonNeg("Receivable days", "回款天数", 45),
            NonNeg("Payable days", "付款账期", 20),
            NonNeg("Daily spend", "日均支出", 300),
            (stock, collect, pay, daily) => Report(("Cycle / 周期 (d)", stock + collect - pay), ("Working cash / 占用资金", daily * (stock + collect - pay))));

        tools.Formula("ops-oee", "Equipment effectiveness", "设备综合效率",
            "Availability × performance × quality with count validation", "按计划工时、停机、理想节拍和良品数计算 OEE",
            Pos("Planned (min)", "计划分钟数", 480),
            NonNeg("Downtime (min)", "停机分钟数", 30),
            Pos("Ideal seconds/unit", "理想单件秒数", 30),
            Whole("Output", "总产量", 800),
            Whole("Good units", "良品数", 780, 0),
            (time, stop, cycle, count, good) =>
            {
                Require(stop < time && good <= count && cycle * count <= (time - stop) * 60, "Check time and counts / 请检查时间和数量");
                return Report(("Availability / 时间开动率 (%)", 100 * (time - stop) / time), ("Performance / 性能 (%)", 100 * count * cycle / 60 / (time - stop)), ("Quality / 良品率 (%)", 100 * good / count), ("OEE (%)", 100 * cycle * good / 60 / time));

            });

        tools.Text("ops-bottleneck", "Line bottleneck", "生产瓶颈",
            "Per station: seconds per unit and parallel positions", "每行输入工位单件秒数和并行位数，定位瓶颈及产能",
            "10 1\n30 2\n8 1",
            Bottleneck);

        tools.Pair("ops-yield", "Process yield", "多工序直通率",
            "Compound pass rates and required starting units", "输入各工序合格率百分比，从目标良品数反推投料量",
            "99 95 98", "Target good units", "目标良品数", "1000",
            Yield);

        tools.Formula("ops-takt", "Takt time", "需求节拍",
            "Net productive time per customer order and staffing floor", "计算单位需求允许的净工时和最低理论并行人力",
            Pos("Shift (min)", "班次时长", 480),
            NonNeg("Breaks (min)", "休息时长", 45),
            Whole("Demand", "需求数量", 200),
            Pos("Labor (min/unit)", "单件人工分钟数", 7),
            (work, rest, units, labor) =>
            {
                Require(rest < work, "Breaks ≥ shift / 休息时长超限");
                return Report(("Takt / 需求节拍 (s)", 60 * (work - rest) / units), ("People / 至少人数", Ceiling(labor * units / (work - rest))));

            });

        tools.Formula("ops-queue", "Single-server queue", "单服务台排队",
            "Stable M/M/1 queue, Poisson arrivals and exponential service", "泊松到达、指数服务时间的稳态排队估算",
            Pos("Arrivals per hour", "每小时到达数", 8),
            Pos("Service per hour", "每小时服务量", 12),
            (a, s) =>
            {
                Require(a < s, "Unstable queue / 到达率不低于服务率，队列无稳态");
                return Report(("Busy / 忙碌率 (%)", a * 100 / s), ("Waiting / 等待 (min)", 60 * a / s / (s - a)), ("In system / 系统人数", a / (s - a)), ("Total time / 总时间 (min)", 60 / (s - a)));

            });

        tools.Formula("ops-pert", "PERT schedule estimate", "PERT 工期估算",
            "Three-point weighted duration and estimated standard deviation", "按乐观、最可能和悲观工期估算期望和标准差",
            NonNeg("Optimistic", "乐观", 4),
            NonNeg("Most likely", "最可能", 6),
            NonNeg("Pessimistic", "悲观", 14),
            (a, m, b) =>
            {
                Require(a <= m && m <= b, "Check order / 工期应递增");
                return Report(("Expected / 期望", (a + 4 * m + b) / 6), ("SD / 标准差", (b - a) / 6));

            });

        tools.Formula("ops-evm", "Earned value", "项目挣值分析",
            "Cost/schedule variance, efficiency and forecast final cost", "按计划值、挣值和实际成本计算偏差、效率与预计成本",
            Pos("Planned value", "计划值", 4000),
            Pos("Earned value", "挣值", 3600),
            Pos("Actual cost", "实际成本", 4200),
            Pos("Total budget", "项目预算", 12000),
            (pv, ev, ac, bac) =>
            {
                Require(Max(pv, ev) <= bac, "Budget exceeded / 计划值或挣值超出预算");
                return Report(("CV", ev - ac), ("SV", ev - pv), ("CPI", ev / ac), ("SPI", ev / pv), ("EAC (CPI)", bac * ac / ev));

            });

        tools.Formula("ops-capacity", "Sprint capacity", "迭代容量",
            "Convert team availability to planned story points", "按可用人数、请假和历史效率估算迭代容量",
            Whole("People", "人数", 5),
            Whole("Working days", "工作天数", 10),
            NonNeg("Leave (person-days)", "请假人日", 3),
            Real("Focus (%)", "专注率 (%)", 75, 0, 100),
            Pos("Points per focused day", "每专注人日点数", 2),
            (people, days, leave, focus, rate) =>
            {
                var available = people * days - leave;
                Require(available >= 0, "Excess leave / 请假时间超出总工时");
                return Report(("Focused days / 专注人日", available * focus / 100), ("Points / 计划点数", Floor(available * focus * rate / 100)));

            });

        tools.Formula("ops-packing", "Pallet layers", "托盘整层码放",
            "Compare two uniform orientations without overhang", "比较两种整齐摆向，不允许悬挑或混排",
            Pos("Pallet length", "托盘长", 120),
            Pos("Pallet width", "托盘宽", 100),
            Pos("Usable height", "可用高度", 150),
            Pos("Carton length", "箱长", 35),
            Pos("Carton width", "箱宽", 25),
            Pos("Carton height", "箱高", 22),
            (l, w, h, a, b, c) =>
            {
                var x = Floor(l / a) * Floor(w / b);
                var y = Floor(l / b) * Floor(w / a);
                return Report(("A / 层装 A", x), ("B / 层装 B", y), ("Layers / 层数", Floor(h / c)), ("Total / 总箱数", Max(x, y) * Floor(h / c)));

            });

        tools.Formula("ops-freight", "Shipping quote", "快递计费重量",
            "Compare volumetric and actual weight with stepped pricing", "比较体积重和实重，按首重与续重计价",
            Pos("Length (cm)", "长", 40),
            Pos("Width (cm)", "宽", 30),
            Pos("Height (cm)", "高", 20),
            Pos("Weight (kg)", "重量", 2),
            Pos("Divisor (cm³/kg)", "体积系数", 6000),
            NonNeg("First kg", "首公斤", 12),
            NonNeg("Each extra kg", "续公斤", 3),
            (l, w, h, mass, div, first, next) =>
            {
                var vol = l * w * h / div;
                var billed = Ceiling(Max(vol, mass));
                return Report(("Volumetric / 体积重 (kg)", vol), ("Billed / 计费重 (kg)", billed), ("Total / 运费", first + (billed - 1) * next));

            });

        tools.Formula("ops-ads", "Campaign economics", "投放效果分析",
            "Impressions to orders funnel and revenue per ad spend", "由展示、点击、订单、广告费与收入计算转化指标",
            Whole("Impressions", "展示数", 10000),
            Whole("Clicks", "点击数", 400),
            Whole("Orders", "订单数", 20),
            Pos("Ad spend", "广告费", 500),
            NonNeg("Revenue", "收入", 1200),
            (views, clicks, orders, cost, revenue) =>
            {
                Require(views >= clicks && clicks >= orders, "Invalid funnel / 转化漏斗数量错误");
                return Report(("CTR (%)", 100 * clicks / views), ("CVR (%)", 100 * orders / clicks), ("CPC", cost / clicks), ("CPA", cost / orders), ("ROAS", revenue / cost));

            });

        tools.Formula("ops-retention", "Customer retention", "客户留存",
            "Separate new customers from retained customers and churn", "剔除新增客户后计算存量留存与流失",
            Whole("Initial customers", "期初人数", 1000),
            Whole("Final customers", "期末人数", 1200, 0),
            Whole("New at end", "期末新增人数", 300, 0),
            (start, end, added) =>
            {
                var kept = end - added;
                Require(kept >= 0 && kept <= start, "Invalid cohort / 人数关系错误");
                return Report(("Retained / 留存", kept), ("Retention / 留存率 (%)", 100 * kept / start), ("Churn / 流失率 (%)", 100 * (start - kept) / start));

            });

        tools.Formula("ops-pricing", "Marketplace price floor", "平台定价下限",
            "Price covering fixed cost, proportional fees and target margin", "按固定成本、平台费率和目标毛利率确定最低售价",
            Pos("Unit cost", "单位成本", 60),
            NonNeg("Other cost", "其他成本", 8),
            Real("Platform fee (%)", "平台费率 (%)", 6, 0, 100),
            Real("Target margin (%)", "目标毛利率 (%)", 20, 0, 100),
            (cost, shipping, fee, margin) =>
            {
                Require(fee + margin < 100, "No finite price / 不存在有限售价");
                var price = Ceiling(10000 * (cost + shipping) / (100 - fee - margin)) / 100;
                return Report(("Minimum / 最低价", price), ("Net profit / 净收益", price * (1 - fee / 100) - cost - shipping));

            });

        tools.Pair("ops-votes", "Seat apportionment", "席位分配",
            "D’Hondt highest averages; ties use input order", "按各组票数用最高平均数法分席，同分按输入顺序",
            "1000 800 450 120", "Seats", "总席位", "12",
            Seats);

        tools.Text("ops-pareto", "Pareto prioritization", "帕累托分析",
            "Labels and nonnegative weights, cumulative 80% cut", "每行输入项目与权重，按贡献排序并标记累计 80% 分界",
            "A 40\nB 10\nC 30\nD 5",
            Pareto);

        tools.Pair("ops-balance", "Greedy workload planner", "任务均衡调度",
            "Assign longest jobs first to the least loaded worker", "输入各项耗时，按长任务优先分配给当前负载最小的成员",
            "4 9 2 6 5 8", "Workers", "成员数", "3",
            Balance);
    }

    private static string Bottleneck(string text)
    {
        var capacities = Rows(text).Select(row =>
        {
            var p = Numbers(row, 2, 2);
            Require(p[0] > 0 && p[1] > 0 && p[1] == Truncate(p[1]), "seconds positions / 秒数和正整数岗位数");
            return p[1] * 3600 / p[0];
        }).ToArray();
        return Report(("Station / 瓶颈工位", Array.IndexOf(capacities, capacities.Min()) + 1), ("Units per hour / 时产", capacities.Min()));
    }

    private static string Yield(string text, string demand)
    {
        var stages = Numbers(text);
        Require(stages.Min() > 0 && stages.Max() <= 100, "0 < yield ≤ 100 / 合格率应在 (0, 100] 内");
        var pass = stages.Aggregate(1d, (acc, x) => acc * x / 100);
        return Report(("Combined / 直通率 (%)", 100 * pass), ("Start / 预计投料", Ceiling(Int(demand, 1, 10000000) / pass)));
    }

    // Each assigned seat increases that list's divisor for the next round of the D’Hondt method.
    // 按最高平均数法分配，每获得一个席位，该名单下一轮的除数就加一。
    private static string Seats(string votes, string seats)
    {
        var counts = Numbers(votes, 1, 200);
        Require(counts.Min() >= 0 && counts.Max() > 0 && counts.All(x => x == Floor(x)), "Invalid votes / 请输入非负整数票数");
        var assigned = new int[counts.Length];
        var n = Int(seats, 1, 2000);
        for (int i = 0; i < n; i++)
        {
            int best = 0;
            for (int j = 1; j < counts.Length; j++)
                if (counts[j] / (assigned[j] + 1) > counts[best] / (assigned[best] + 1)) best = j;
            assigned[best]++;
        }
        return Lines(assigned.Select((x, i) => $"{i + 1}: {x}"));
    }

    // Mark the item that crosses the threshold as well as all higher-ranked contributors.
    // 标出使累计占比首次达到阈值的项目以及排在它前面的项目。
    private static string Pareto(string data)
    {
        var rows = Rows(data).Select(row =>
        {
            int i = row.LastIndexOf(' ');
            Require(i > 0, "Label value / 项目 数值");
            return (Name: row[..i], Value: Scalar(row[(i + 1)..]));
        }).OrderByDescending(x => x.Value).ToArray();
        var total = rows.Sum(x => x.Value);
        Require(rows[^1].Value >= 0 && total > 0 && double.IsFinite(total), "Invalid weights / 权重无效");
        double current = 0;
        return Lines(rows.Select(row =>
        {
            var marker = current < 0.8 * total ? "★" : " ";
            current += row.Value;
            return $"{marker} {row.Name}   {row.Value / total:P2}   Σ {current / total:P2}";
        }));
    }

    private static string Balance(string jobs, string workers)
    {
        // Longest processing time (LPT) is a heuristic, not an optimality certificate.
        // 最长处理时间优先是启发式排程，不保证全局最优。
        int n = Int(workers, 1, 100);
        var loads = new double[n];
        var lists = Enumerable.Range(0, n).Select(_ => new List<int>()).ToArray();
        foreach (var job in Numbers(jobs).Select((t, i) => (t, i)).OrderByDescending(p => p.t))
        {
            Require(job.t > 0, "Time > 0 / 工时须为正");
            int k = Array.IndexOf(loads, loads.Min());
            loads[k] += job.t;
            lists[k].Add(job.i + 1);
        }
        return Lines(lists.Select((ids, i) => $"#{i + 1}: {string.Join(", ", ids)}   Σ {N(loads[i])}"));
    }
}
