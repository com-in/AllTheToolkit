using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Probability models use fractions in [0,1], with explicit ranges for finite sums.
// 概率参数使用 [0,1] 小数；有限求和显式限制规模。
internal static class Probability
{
    public static void Register(ToolSet tools)
    {
        tools.Formula("prob-bayes", "Bayes update", "贝叶斯更新",
            "Prior and conditional evidence → posterior plus evidence probability", "由先验概率和条件概率求后验与证据概率",
            Real("P(A)", "先验 P(A)", 0.1, 0, 1),
            Real("P(E given A)", "P(E 给定 A)", 0.9, 0, 1),
            Real("P(E given not A)", "P(E 给定非 A)", 0.2, 0, 1),
            (p, a, b) =>
            {
                var total = p * a + (1 - p) * b;
                Require(total > 0, "Impossible evidence / 证据概率为零");
                return Report(("P(E)", total), ("P(A given E)", p * a / total));

            });

        tools.Formula("prob-events", "Two-event table", "事件联合分布",
            "Unions, exclusive outcomes and covariance from event overlap", "由两事件概率和交集还原四格分布、并集及协方差",
            Real("P(A)", "P(A)", 0.4, 0, 1),
            Real("P(B)", "P(B)", 0.5, 0, 1),
            Real("P(A∩B)", "交集", 0.3, 0, 1),
            (p, q, r) =>
            {
                Require(r <= Min(p, q) && p + q - r <= 1 + 1e-14, "Incompatible probabilities / 概率不相容");
                return Report(("A only / 仅 A", p - r), ("B only / 仅 B", q - r), ("Neither / 都不", Max(0, 1 - p - q + r)), ("P(A∪B)", Min(1, p + q - r)), ("Cov", r - p * q));

            });

        tools.Formula("prob-binomial", "Binomial counts", "二项分布",
            "Exactly k and both inclusive tails of n identical trials", "独立重复试验中恰好、至多和至少 k 次成功的概率",
            Whole("Trials", "试验次数", 10, 1, 5000),
            Real("Success probability", "成功概率", 0.5, 0, 1),
            Whole("Successes", "成功次数", 5, 0, 5000),
            (n, p, k) => Binomial((int)n, p, (int)k));

        tools.Formula("prob-poisson", "Poisson count", "泊松分布",
            "Probability of k events in a fixed window", "给定窗口期望次数，计算恰好 k 次以及零次的概率",
            NonNeg("Expected count", "期望次数", 4),
            Whole("Observed count", "观测次数", 3, 0, 10000),
            (mean, k) => Report(("P(X=k)", mean == 0 ? (k == 0 ? 1 : 0) : Exp(-mean + k * Log(mean) - LogFact((int)k))), ("P(X=0)", Exp(-mean)), ("SD / 标准差", Sqrt(mean))));

        tools.Formula("prob-hyper", "Sampling without replacement", "超几何分布",
            "Marked objects among draws without replacement", "从有限总体不放回抽样，计算命中数的概率与期望",
            Whole("Population", "总体", 100, 1, 100000),
            Whole("Marked", "标记数量", 20, 0, 100000),
            Whole("Draws", "抽取次数", 10, 1, 100000),
            Whole("Matches", "抽中数", 2, 0, 100000),
            (n, m, draw, k) => Hyper((int)n, (int)m, (int)draw, (int)k));

        tools.Formula("prob-geometric", "First success", "首次成功等待",
            "Expected trials and chance of first success by a deadline", "计算首次成功所需的期望试验数，以及截止次数内成功概率",
            Real("Success probability", "成功概率", 0.2, double.Epsilon, 1),
            Whole("Trial count", "试验次数", 5),
            (p, n) => Report(("E[N]", 1 / p), ("P(N≤n)", 1 - Pow(1 - p, n)), ("P(N=n)", p * Pow(1 - p, n - 1))));

        tools.Formula("prob-exponential", "Exponential waiting", "指数等待时间",
            "Waiting-time tail and median for a constant event rate", "恒定事件率下，计算等待超过阈值的概率与中位等待时间",
            Pos("Events per hour", "每小时次数", 3),
            NonNeg("Minutes", "等待分钟", 15),
            (rate, t) => Report(("P(T>t)", Exp(-rate * t / 60)), ("Median / 中位数 (min)", 60 * Log(2) / rate), ("E[T] (min)", 60 / rate)));

        tools.Formula("prob-weibull", "Weibull reliability", "威布尔可靠度",
            "Survival probability, hazard and median lifetime", "按形状参数与尺度估算存活率、风险率和寿命中位数",
            Pos("Shape", "形状", 2),
            Pos("Scale", "尺度", 1000),
            Pos("Service time", "使用时间", 500),
            (k, scale, t) => Report(("Reliability / 可靠度", Exp(-Pow(t / scale, k))), ("Hazard / 风险率", k / scale * Pow(t / scale, k - 1)), ("Median / 中位数", scale * Pow(Log(2), 1 / k))));

        tools.Formula("prob-birthday", "Birthday collision", "生日碰撞",
            "Exact collision chance for independent uniform labels", "在均匀独立分配下计算至少一次标签重复的概率",
            Whole("Items", "样本数", 23, 1, 100000),
            Whole("Possible labels", "标签种类数", 365, 1, 1000000000),
            (people, labels) =>
            {
                double unique = 1;
                for (int i = 1; i < people && unique > 0; i++) unique *= 1 - i / labels;
                return Report(("Any collision / 发生重复", 1 - unique), ("Expected pairs / 期望重复对数", people * (people - 1) / 2 / labels));

            });

        tools.Formula("prob-collector", "Coupon collector", "集齐问题",
            "Expected draws and variability for equally likely types", "等概率有放回抽取，估算集齐所有种类的期望和标准差",
            Whole("Types", "种类数", 10, 1, 100000),
            (n) =>
            {
                double mean = 0, varSum = 0;
                for (int i = 1; i <= n; i++)
                {
                    mean += n / i;
                    varSum += n * (n - i) / i / i;
                }
                return Report(("Draws / 期望次数", mean), ("SD / 标准差", Sqrt(varSum)));

            });

        tools.Text("prob-reliability", "Independent components", "串并联系统可靠性",
            "Compare all-required versus any-sufficient availability", "逐项输入独立元件可靠度，比较串联与冗余并联",
            "0.99 0.95 0.98",
            s => { var p = Numbers(s); Require(p.Min() >= 0 && p.Max() <= 1, "0 ≤ p ≤ 1"); return Report(("Series / 串联", p.Aggregate(1d, (a, b) => a * b)), ("Parallel / 并联", 1 - p.Aggregate(1d, (a, b) => a * (1 - b)))); });

        tools.Text("prob-expected", "Discrete distribution", "离散随机变量",
            "Outcomes and weights per line; expectation, variance and SD", "每行输入结果和概率，计算期望、方差、标准差与累积分布",
            "-1 0.25\n0 0.5\n2 0.25",
            Discrete);

        tools.Text("prob-entropy", "Shannon entropy", "香农信息熵",
            "Normalize symbol counts to entropy, perplexity and coding bound", "输入符号计数，求熵、困惑度和编码理论下界",
            "50 25 25",
            Entropy);

        tools.Formula("prob-markov", "Two-state Markov chain", "两状态马尔可夫链",
            "State occupancy after n transitions and equilibrium", "按两状态转移概率推算指定步数后的分布和稳态",
            Real("Initial P(A)", "初始 P(A)", 1, 0, 1),
            Real("A → B", "A 转 B", 0.2, 0, 1),
            Real("B → A", "B 转 A", 0.4, 0, 1),
            Whole("Transitions", "步数", 5, 0),
            (p, ab, ba, n) => Markov(p, ab, ba, (int)n));

        tools.Formula("prob-wilson", "Wilson proportion interval", "威尔逊比例区间",
            "Estimate a binomial proportion interval at configurable z", "按给定 z 临界值估算二项比例区间",
            Whole("Positive count", "成功数", 43, 0),
            Whole("Observations", "总次数", 50),
            Pos("Critical z", "临界 z", 1.96),
            (yes, n, z) => Wilson(yes, n, z));

        tools.Formula("prob-size", "Proportion sample size", "比例调查样本量",
            "Fixed margin and finite-population correction for simple random sampling", "简单随机抽样下按误差界与有限总体修正估算样本量",
            Real("Expected proportion", "估计比例", 0.5, 0.000001, 0.999999),
            Real("Error margin", "误差范围", 0.05, 0.000001, 1),
            Pos("Critical z", "临界 z", 1.96),
            Whole("Population", "总体数量", 10000, 2, 1000000000),
            (p, e, z, total) =>
            {
                var m = z * z * p * (1 - p) / (e * e);
                return Report(("Unlimited / 大总体", Ceiling(m)), ("Finite / 有限总体", Ceiling(total * m / (total + m - 1))));

            });

        tools.Pair("prob-paired", "Paired mean interval", "配对差值置信区间",
            "Normal approximation using within-pair differences; one pair per row", "每行一对前后值，按差值和指定临界值近似估计均值区间",
            "1 3\n2 4\n4 5\n9 10", "Critical multiplier", "临界倍数", "1.96",
            Paired);

        tools.Text("prob-chi", "Contingency association", "列联表关联度",
            "Observed count matrix → Pearson χ², df and Cramér V", "输入计数矩阵，计算卡方统计量、自由度与克拉默 V",
            "10 20 30\n20 12 25",
            Chi);

        tools.Formula("prob-dice", "Dice sum distribution", "骰子和分布",
            "Exact convolution for independent fair equal-sided dice", "对相同面数的独立公平骰子进行离散卷积并显示各总和概率",
            Whole("Dice", "骰子数", 2, 1, 15),
            Whole("Sides", "面数", 6, 2, 50),
            (n, sides) => Dice((int)n, (int)sides));

        tools.Formula("prob-compete", "Best-of series", "系列赛获胜概率",
            "Win probability and expected games until one side clinches", "每局独立，计算先达到指定胜局的概率与预期场数",
            Real("Per-game win probability", "单局胜率", 0.55, 0, 1),
            Whole("Wins required", "目标胜局", 4, 1, 100),
            (p, wins) => Series(p, (int)wins));
    }

    private static double LogFact(int n)
    {
        double value = 0;
        for (int i = 2; i <= n; i++) value += Log(i);
        return value;
    }

    private static double Choose(int n, int k) => LogFact(n) - LogFact(k) - LogFact(n - k);

    private static string Binomial(int n, double p, int k)
    {
        Require(k <= n, "k ≤ n");
        if (p is 0 or 1)
        {
            var x = p * n;
            return Report(("P(X=k)", x == k ? 1 : 0), ("P(X≤k)", x <= k ? 1 : 0), ("P(X≥k)", x >= k ? 1 : 0));
        }
        // Update log masses recursively; summing tails directly avoids subtracting near-equal numbers.
        // 递推对数概率，并直接累加两侧尾概率，避免接近的数相减。
        double logP = n * Log(1 - p), ratio = Log(p) - Log(1 - p), left = 0, right = 0, exact = 0;
        for (int i = 0; i <= n; i++)
        {
            var probability = Exp(logP);
            if (i == k) exact = probability;
            if (i <= k) left += probability;
            if (i >= k) right += probability;
            if (i < n) logP += Log(n - i) - Log(i + 1) + ratio;
        }
        return Report(("P(X=k)", exact), ("P(X≤k)", Min(1, left)), ("P(X≥k)", Min(1, right)));
    }

    private static string Hyper(int n, int m, int d, int k)
    {
        Require(d <= n && m <= n && k <= d, "Check population and draws / 请检查总体与抽样数");
        double probability = k > m || d - k > n - m ? 0 : Exp(Choose(m, k) + Choose(n - m, d - k) - Choose(n, d));
        return Report(("P(X=k)", Min(1, probability)), ("E[X]", (double)d * m / n));
    }

    private static string Discrete(string text)
    {
        var rows = Rows(text).Select(s => Numbers(s, 2, 2)).OrderBy(r => r[0]).ToArray();
        Require(rows.All(r => r[1] >= 0) && Abs(rows.Sum(r => r[1]) - 1) < 1e-9, "Σp = 1, p ≥ 0");
        var mean = rows.Sum(r => r[0] * r[1]);
        var variance = rows.Sum(r => Pow(r[0] - mean, 2) * r[1]);
        double sum = 0;
        return Report(("E[X]", mean), ("Var", variance), ("SD", Sqrt(variance))) + "\n" +
            Lines(rows.GroupBy(r => r[0]).Select(g => $"P(X ≤ {N(g.Key)}) = {N(sum += g.Sum(r => r[1]))}"));
    }

    private static string Entropy(string text)
    {
        var a = Numbers(text);
        var sum = a.Sum();
        Require(a.Min() >= 0 && sum > 0 && double.IsFinite(sum) && a.All(x => Floor(x) == x), "Check counts / 请检查计数");
        var h = -a.Where(n => n > 0).Sum(n => n / sum * Log2(n / sum));
        return Report(("Bits/symbol / 每符号比特", h), ("Perplexity / 困惑度", Pow(2, h)), ("Bits / 理论总比特", sum * h));
    }

    private static string Markov(double p, double ab, double ba, int n)
    {
        if (ab + ba == 0) return Report(("P(A)", p), ("P(B)", 1 - p));
        double stable = ba / (ab + ba);
        double result = stable + (p - stable) * Pow(1 - ab - ba, n);
        return Report(("P(A)", result), ("P(B)", 1 - result), ("Stationary P(A) / 稳态", stable));
    }

    private static string Wilson(double yes, double n, double z)
    {
        Require(yes <= n, "Positive count > sample / 成功数超过总数");
        double p = yes / n, c = (p + z * z / (2 * n)) / (1 + z * z / n), r = z * Sqrt(p * (1 - p) / n + z * z / (4 * n * n)) / (1 + z * z / n);
        return Report(("p", p), ("Low / 下限", Max(0, c - r)), ("High / 上限", Min(1, c + r)));
    }

    private static string Paired(string input, string critical)
    {
        var d = Rows(input).Select(r => Numbers(r, 2, 2)).Select(p => p[1] - p[0]).ToArray();
        var z = Scalar(critical);
        Require(d.Length > 1 && z > 0, "Need positive multiplier and two pairs / 请填写正临界值和至少两对样本");
        double m = d.Average(), se = Sqrt(d.Sum(x => (x - m) * (x - m)) / (d.Length - 1) / d.Length);
        return Report(("Mean / 差值均值", m), ("SE", se), ("Low / 下限", m - se * z), ("High / 上限", m + se * z));
    }

    private static string Chi(string input)
    {
        var a = Rows(input, 256).Select(x => Numbers(x, 2, 256)).ToArray();
        int nr = a.Length, nc = a[0].Length;
        Require(nr >= 2 && a.All(r => r.Length == nc && r.All(x => x >= 0 && x == Floor(x))), "Check rectangular counts / 须为矩形计数表");
        var sums = a.Select(r => r.Sum()).ToArray();
        var cols = Enumerable.Range(0, nc).Select(j => a.Sum(r => r[j])).ToArray();
        Require(sums.Min() > 0 && cols.Min() > 0, "Empty margin / 存在全零行或列");
        double n = sums.Sum(), stat = 0;
        for (int i = 0; i < nr; i++)
            for (int j = 0; j < nc; j++)
            {
                var e = sums[i] * cols[j] / n;
                stat += Pow(a[i][j] - e, 2) / e;
            }
        return Report(("χ²", stat), ("df", (nr - 1) * (nc - 1)), ("V", Sqrt(stat / (n * Min(nr - 1, nc - 1)))));
    }

    private static string Dice(int n, int sides)
    {
        double[] a = [1];
        for (int i = 0; i < n; i++)
        {
            var b = new double[a.Length + sides];
            for (int j = 0; j < a.Length; j++)
                for (int face = 1; face <= sides; face++) b[j + face] += a[j] / sides;
            a = b;
        }
        return Lines(Enumerable.Range(n, a.Length - n).Select(i => $"{i}: {N(a[i])}"));
    }

    // Only live scores contribute another game. Boundary states are absorbing.
    // 只有尚未决出胜负的比分会继续比赛；达到目标后的状态不再转移。
    private static string Series(double p, int target)
    {
        var grid = new double[target + 1, target + 1];
        grid[0, 0] = 1;
        double games = 0;
        for (int i = 0; i < target; i++)
            for (int j = 0; j < target; j++)
            {
                games += grid[i, j];
                grid[i + 1, j] += p * grid[i, j];
                grid[i, j + 1] += (1 - p) * grid[i, j];
            }
        return Report(("P(win) / 获胜概率", Enumerable.Range(0, target).Sum(j => grid[target, j])), ("Games / 期望场次", games));
    }
}
