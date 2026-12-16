using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Local budget worksheets. Estimates use the entered assumptions, with no online rates.
// 本地预算工作表，仅按输入的假设估算，不获取在线费率。
internal static class Budgets
{
    public static void Register(ToolSet tools)
    {
        tools.Text("budget-split", "Shared expense settlement", "多人垫付结算",
            "One name and amount paid per line; equal shares rounded to cents", "每行输入姓名和垫付金额，按分均摊并列出转账方案",
            "Ada 60\nBo 10\nChen 30",
            Settle);

        tools.Pair("budget-weights", "Proportional allocation", "按比例分摊",
            "Integer cents distributed by largest remainder in input order", "按权重和最大余数法分配金额，精确到分且总额不变",
            "1 2 3", "Total", "总金额", "100",
            Allocate);

        tools.Pair("budget-plan", "Envelope budget", "信封预算",
            "Allocate monthly income and show an unassigned balance", "逐行输入类别和百分比，分配月收入并计算未分配余额",
            "Housing 30\nFood 20\nSavings 25", "Monthly income", "月收入", "6000",
            Envelopes);

        tools.Formula("budget-emergency", "Cash runway", "应急储备月数",
            "Estimate time before reaching a minimum reserve", "按每月必要支出和固定流入估算可维持时间",
            NonNeg("Cash", "现有资金", 30000),
            NonNeg("Reserve", "保留底线", 3000),
            Pos("Expenses/month", "每月支出", 4500),
            NonNeg("Income/month", "每月流入", 1500),
            (cash, floor, spend, income) =>
            {
                Require(cash >= floor, "Cash below reserve / 资金低于保留底线");
                var burn = spend - income;
                return burn <= 0 ? "No net draw / 无净消耗" : Report(("Monthly draw / 每月净支出", burn), ("Months / 可维持月数", (cash - floor) / burn));

            });

        tools.Formula("budget-goal", "Savings goal", "定期储蓄目标",
            "Required month-end deposit with constant monthly compounding", "按月复利估算达到储蓄目标的月末存入金额",
            NonNeg("Opening balance", "期初余额", 2000),
            Pos("Target", "目标", 20000),
            Whole("Months", "月数", 24, 1, 1200),
            Real("Nominal annual rate (%)", "名义年利率 (%)", 2, 0, 100),
            (start, goal, n, apr) =>
            {
                var r = apr / 1200;
                var g = Pow(1 + r, n);
                var f = r == 0 ? n : (g - 1) / r;
                return Report(("Deposit / 每月存入", Max(0, (goal - start * g) / f)), ("Without deposits / 不追加时余额", start * g));

            });

        tools.Formula("budget-installments", "Installment comparison", "分期与全款对比",
            "Upfront plus fixed installments against cash price", "比较首付加固定分期与一次付清的总支出差异",
            Pos("Cash price", "全款价", 5000),
            NonNeg("Upfront", "首付", 500),
            Pos("Installment", "每期金额", 400),
            Whole("Payments", "期数", 12),
            NonNeg("Setup fee", "一次性费用", 10),
            (cash, down, m, n, fee) =>
            {
                var total = down + m * n + fee;
                return Report(("Total / 合计", total), ("Difference / 差额", total - cash), ("Cash premium / 相对溢价 (%)", 100 * (total / cash - 1)));

            });

        tools.Formula("budget-paydown", "Balance payoff", "余额清偿计划",
            "Fixed monthly payment with interest before payment", "按月先计息后还款，估算期数、末期还款和总利息",
            Pos("Opening balance", "初始余额", 10000),
            Real("Annual rate (%)", "年利率 (%)", 6, 0, 100),
            Pos("Monthly payment", "月还款额", 900),
            (p, apr, m) => Paydown(p, apr / 1200, m));

        tools.Formula("budget-flat", "Equal principal schedule", "等额本金计划",
            "Declining payment schedule with a constant principal portion", "等额本金每期应付本金、利息及余额",
            Pos("Principal", "本金", 100000),
            Real("Annual rate (%)", "年利率 (%)", 3.5, 0, 100),
            Whole("Months", "月数", 12, 1, 600),
            (p, a, n) => Lines(Enumerable.Range(1, (int)n).Select(i => $"{i}: {p / n:F2} + {(n - i + 1) * p / n * a / 1200:F2} → {(n - i) * p / n:F2}")));

        tools.Pair("budget-npv", "Present value timeline", "净现值时间线",
            "Discount signed evenly spaced cash flows starting at period zero", "从第 0 期起，按等间隔折现正负现金流并求净现值",
            "-1000 350 400 500", "Discount per period (%)", "每期折现率 (%)", "5",
            Present);

        tools.Formula("budget-depreciation", "Asset depreciation", "资产直线折旧",
            "Straight-line book value with a residual floor", "按残值和使用年限计算直线折旧与期末账面价值",
            Pos("Purchase cost", "购置成本", 5000),
            NonNeg("Residual", "残值", 500),
            Whole("Useful months", "折旧月数", 36),
            Whole("Elapsed months", "已用月数", 12, 0),
            (c, r, life, age) =>
            {
                Require(r <= c, "Residual ≤ cost / 残值不得高于成本");
                var d = (c - r) / life;
                return Report(("Monthly / 每月折旧", d), ("Book value / 账面价值", c - d * Min(age, life)));

            });

        tools.Formula("budget-own", "Rent or buy equipment", "设备租购平衡",
            "Compare recurring rental with ownership and resale", "对比租用与购入转售成本，估算平衡使用天数",
            Pos("Price", "购置价", 3000),
            NonNeg("Resale", "转售价", 1800),
            Pos("Rent/day", "日租", 100),
            NonNeg("Upkeep/day", "日维护", 10),
            Whole("Use days", "使用天数", 15),
            (buy, resale, rent, own, days) =>
            {
                Require(resale <= buy, "Resale ≤ price / 转售价须不高于购置价");
                var message = rent > own ? N(Ceiling((buy - resale) / (rent - own))) : "—";
                return Report(("Rent / 租用", rent * days), ("Own / 持有", buy - resale + own * days)) + "\nBreak-even days / 平衡天数: " + message;

            });

        tools.Formula("budget-membership", "Membership threshold", "会员回本门槛",
            "How many uses cover an annual pass with per-use fees", "按单次原价和会员单次价计算年卡回本次数",
            NonNeg("Annual fee", "年费", 199),
            Pos("Normal use", "普通单价", 30),
            NonNeg("Member use", "会员单价", 18),
            Whole("Uses/year", "年使用次数", 20, 0),
            (annual, price, member, times) =>
            {
                Require(member < price, "Discount required / 会员单价应更低");
                return Report(("Uses / 回本次数", Ceiling(annual / (price - member))), ("Net saving / 年净节省", times * (price - member) - annual));

            });

        tools.Formula("budget-coupons", "Coupon optimizer", "满减与折扣择优",
            "Choose between threshold savings and a capped percentage coupon", "比较满减券与封顶折扣券，计算门槛差额",
            Pos("Subtotal", "订单金额", 230),
            NonNeg("Minimum", "满减门槛", 200),
            NonNeg("Reduction", "立减额", 30),
            Real("Discount (%)", "折扣优惠 (%)", 15, 0, 100),
            NonNeg("Discount cap", "封顶额", 40),
            (cart, threshold, off, pct, cap) =>
            {
                var a = cart >= threshold ? Min(cart, off) : 0;
                var b = Min(cap, cart * pct / 100);
                return Report(("Threshold / 满减后", cart - a), ("Percentage / 折扣后", cart - b), ("Best / 最低价", cart - Max(a, b)), ("Gap / 差门槛", Max(0, threshold - cart)));

            });

        tools.Pair("budget-bundles", "Pack-size optimizer", "包装采购优化",
            "Find cheapest integer pack combination. Each line: quantity price", "每行输入包装数量和价格，允许多购，按最低总价采购",
            "3 10\n5 14\n10 26", "Required units", "需求件数", "13",
            Packs);

        tools.Pair("budget-utilities", "Tiered meter bill", "阶梯计费",
            "Per line: tier width and rate. Last rate extends indefinitely", "每行输入阶梯用量和单价，末档无限延伸，输出明细",
            "100 0.5\n100 0.6\n100 0.8", "Metered usage", "用量", "250",
            Tiers);

        tools.Pair("budget-meter", "Shared meter proration", "合租水电分摊",
            "One household per row: people days. Split standing charges equally and usage by person-days.",
            "每行一户，输入人数及天数。固定费用按户均摊，用量按人天分摊。",
            "2 30\n1 16\n2 24", "Total bill, included standing charge", "总账单, 其中固定费用", "320,30",
            SharedMeter);

        tools.Text("budget-recurring", "Subscription audit", "订阅支出盘点",
            "Name, price and renewal months per row; annualize and rank", "每行输入名称、价格、续费月数，按年支出降序排列",
            "Cloud 20 1\nEditor 85 12\nMusic 30 3",
            Subscriptions);

        tools.Formula("budget-trip", "Trip cost sheet", "自驾出行预算",
            "Fuel, road charges, lodging and per-person cost", "合计燃油、过路费、住宿与人均费用",
            NonNeg("Distance (km)", "路程 (km)", 800),
            NonNeg("L/100 km", "百公里油耗", 7),
            NonNeg("Price/L", "每升价格", 8),
            NonNeg("Road charges", "路桥费", 150),
            NonNeg("Room/night", "每晚房价", 300),
            Whole("Nights", "住宿夜数", 2, 0),
            Whole("People", "人数", 3),
            (d, use, price, fees, room, n, people) =>
            {
                var fuel = d * use * price / 100;
                var total = fuel + fees + room * n;
                return Report(("Fuel / 油费", fuel), ("Total / 合计", total), ("Per person / 人均", total / people));

            });

        tools.Formula("budget-fx", "Exchange fees", "换汇实际到账",
            "Compare reference conversion with spread and a fixed source fee", "计算点差和原币手续费后的到账金额及有效汇率",
            Pos("Amount", "原币金额", 1000),
            Pos("Quoted rate", "基准汇率", 7.2),
            Real("Spread (%)", "点差 (%)", 1, 0, 100),
            NonNeg("Fee", "原币手续费", 5),
            (amount, rate, spread, fee) =>
            {
                Require(fee < amount, "Fee ≥ principal / 手续费不应超过金额");
                var received = (amount - fee) * rate * (1 - spread / 100);
                return Report(("Received / 到账", received), ("Effective rate / 有效汇率", received / amount), ("Cost / 折损", amount * rate - received));

            });

        tools.Pair("budget-ledger", "Running cash ledger", "流水余额核对",
            "Signed transactions → running total, lowest balance and shortfall", "逐笔输入收支，显示余额、最低余额和资金缺口",
            "100 -200 60 -10", "Opening balance", "期初余额", "50",
            Ledger);
    }

    private static string Settle(string text)
    {
        var rows = Rows(text, 200).Select(line =>
        {
            int i = line.LastIndexOf(' ');
            Require(i > 0, "Name amount / 请输入姓名和金额");
            return (Name: line[..i], Paid: Cents(line[(i + 1)..]));
        }).ToArray();
        Require(rows.Select(r => r.Name).Distinct().Count() == rows.Length, "Duplicate name / 姓名重复");
        long sum = rows.Sum(x => x.Paid);
        var net = rows.Select((r, i) => r.Paid - sum / rows.Length - (i < sum % rows.Length ? 1 : 0)).ToArray();
        var result = new List<string> { $"Total / 合计: {sum / 100m:F2}" };
        for (int i = 0; i < net.Length; i++)
        {
            if (net[i] >= 0) continue;
            for (int j = 0; j < net.Length && net[i] < 0; j++)
            {
                if (net[j] <= 0) continue;
                long amount = Min(-net[i], net[j]);
                net[i] += amount;
                net[j] -= amount;
                result.Add($"{rows[i].Name} → {rows[j].Name}: {amount / 100m:F2}");
            }
        }
        return Lines(result);
    }

    // Parse money directly as decimal and reject sub-cent precision rather than silently rounding it.
    // 直接用十进制读取金额，拒绝不足一分的精度，避免无提示舍入。
    private static long Cents(string text)
    {
        Require(decimal.TryParse(text, System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.InvariantCulture, out var amount) && amount is >= 0 and <= 1_000_000_000 && Round(amount, 2) == amount,
            "Use nonnegative amounts with up to two decimals / 金额须非负且至多两位小数");
        return (long)(amount * 100);
    }

    private static string Allocate(string values, string total)
    {
        var weights = Numbers(values).Select(x => (decimal)x).ToArray();
        var parts = Shares(weights, Cents(total.Trim()));
        return Lines(parts.Select((p, i) => $"{i + 1}: {p / 100m:F2}"));
    }

    private static long[] Shares(decimal[] weights, long cents)
    {
        Require(weights.Min() >= 0 && weights.Sum() > 0, "Invalid weights / 权重须非负且不能全为零");
        decimal sum = weights.Sum();
        var raw = weights.Select(x => cents * x / sum).ToArray();
        var parts = raw.Select(x => (long)Floor(x)).ToArray();
        // Give remaining cents to the largest fractions; ties preserve input order.
        // 剩余分币优先分给小数余量大的项，相同时保留输入顺序。
        foreach (int index in Enumerable.Range(0, parts.Length).OrderByDescending(i => raw[i] - parts[i]).Take((int)(cents - parts.Sum())))
            parts[index]++;
        return parts;
    }

    // Allocate both components separately in cents so the invoice always reconciles.
    // 固定和用量两部分分别按分取整，保证逐户合计等于账单金额。
    private static string SharedMeter(string households, string charges)
    {
        var bill = charges.Split(',', StringSplitOptions.TrimEntries);
        Require(bill.Length is 1 or 2, "Enter total,standing charge / 请输入总额,固定费用");
        long total = Cents(bill[0]), standing = bill.Length == 2 ? Cents(bill[1]) : 0;
        Require(standing <= total, "Standing charge exceeds bill / 固定费用超过总额");
        var days = Rows(households).Select(row =>
        {
            var parts = row.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            Require(parts.Length == 2, "Enter people days / 需要人数和天数");
            return (decimal)Int(parts[0], 1, 100000) * Int(parts[1], 0, 3660);
        }).ToArray();
        var fixedCosts = Shares(Enumerable.Repeat(1m, days.Length).ToArray(), standing);
        var usage = total == standing ? new long[days.Length] : Shares(days, total - standing);
        return "Household / 户\tPerson-days / 人天\tFixed / 固定\tUsage / 用量\tTotal / 总额\n" +
            Lines(days.Select((d, i) => $"{i + 1}\t{d}\t{fixedCosts[i] / 100m:F2}\t{usage[i] / 100m:F2}\t{(fixedCosts[i] + usage[i]) / 100m:F2}"));
    }

    private static string Envelopes(string text, string income)
    {
        var money = Cents(income.Trim()) / 100m;
        decimal total = 0;
        var output = new List<string>();
        foreach (var row in Rows(text))
        {
            int split = row.LastIndexOf(' ');
            Require(split > 0, "Category percent / 类别 百分比");
            decimal pct = (decimal)Scalar(row[(split + 1)..]);
            total += pct;
            Require(pct >= 0 && total <= 100, "Percent sum > 100 or negative / 比例不得为负或合计超过 100");
            output.Add($"{row[..split]}: {money * pct / 100:F2}");
        }
        return Lines(output) + $"\nFree / 剩余: {money * (100 - total) / 100:F2}";
    }

    // A payment no larger than the interest cannot reduce principal. Bound the schedule to 100 years.
    // 还款额不超过利息时本金不会减少，摊还期也限制在一百年内。
    private static string Paydown(double debt, double rate, double payment)
    {
        Require(payment > debt * rate, "Payment does not cover interest / 还款不足以覆盖利息");
        double interest = 0, last = 0;
        int n = 0;
        while (debt > 0 && n < 1200)
        {
            interest += debt * rate;
            debt *= 1 + rate;
            last = Min(debt, payment);
            debt -= last;
            ++n;
        }
        Require(debt <= 0, "More than 1200 months / 超过 1200 个月");
        return Report(("Months / 月数", n), ("Final / 末期", last), ("Interest / 利息", interest));
    }

    private static string Present(string data, string percent)
    {
        var r = Scalar(percent) / 100;
        Require(r > -1, "Rate > -100% / 折现率须大于 -100%");
        var pv = Numbers(data, 2, 1000).Select((x, i) => x / Pow(1 + r, i)).ToArray();
        return $"NPV: {N(pv.Sum())}\n" + Lines(pv.Select((x, i) => $"{i}: {N(x)}"));
    }

    private static string Packs(string data, string demand)
    {
        var packs = Rows(data, 50).Select(row =>
        {
            var p = row.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Require(p.Length == 2, "Count price / 件数 价格");
            return (Size: Int(p[0], 1, 1000000), Cost: Cents(p[1]));
        }).ToArray();
        int n = Int(demand, 1, 20000);
        // DP state is demand still unmet; over-buying is allowed and cost cannot be negative.
        // 动态规划状态为未满足需求；允许超购，不允许负价格。
        long[] costs = new long[n + 1];
        int[] pick = new int[n + 1], counts = new int[packs.Length];
        for (int i = 1; i <= n; i++)
        {
            costs[i] = long.MaxValue;
            for (int j = 0; j < packs.Length; j++)
            {
                var price = packs[j].Cost + costs[Max(0, i - packs[j].Size)];
                if (price < costs[i]) { costs[i] = price; pick[i] = j; }
            }
        }
        for (int i = n; i > 0; i -= packs[pick[i]].Size) counts[pick[i]]++;
        return $"Cost / 总价: {costs[n] / 100m:F2}\n" + Lines(packs.Select((p, i) => $"#{i + 1}: {p.Size} × {counts[i]}"));
    }

    private static string Tiers(string data, string usage)
    {
        var rates = Rows(data).Select(x => Numbers(x, 2, 2)).ToArray();
        double left = Scalar(usage), sum = 0;
        Require(left >= 0, "Usage ≥ 0 / 用量不能为负");
        var lines = new List<string>();
        foreach (var tier in rates)
        {
            Require(tier[0] > 0 && tier[1] >= 0, "Width > 0, price ≥ 0 / 用量须为正，单价非负");
            double units = tier == rates[^1] ? left : Min(left, tier[0]);
            left -= units;
            sum += units * tier[1];
            lines.Add($"{N(units)} × {N(tier[1])} = {N(units * tier[1])}");
        }
        return Lines(lines) + "\nTotal / 合计: " + N(sum);
    }

    private static string Subscriptions(string text)
    {
        var rows = Rows(text).Select(row =>
        {
            var parts = row.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Require(parts.Length >= 3, "Name price months / 名称 价格 月数");
            return (Name: string.Join(' ', parts[..^2]), Annual: Cents(parts[^2]) * 0.12m / Int(parts[^1], 1, 1200));
        }).OrderByDescending(x => x.Annual).ToArray();
        return $"Year / 年: {rows.Sum(x => x.Annual):F2}\n" + Lines(rows.Select(x => $"{x.Name}: {x.Annual:F2}"));
    }

    private static string Ledger(string data, string initial)
    {
        decimal balance = (decimal)Scalar(initial), min = balance;
        var output = new List<string>();
        foreach (var value in Numbers(data))
        {
            balance += (decimal)value;
            min = Min(min, balance);
            output.Add($"{value} → {balance:F2}");
        }
        return Lines(output) + $"\nMin / 最低: {min:F2}\nGap / 缺口: {Max(0, -min):F2}";
    }
}
