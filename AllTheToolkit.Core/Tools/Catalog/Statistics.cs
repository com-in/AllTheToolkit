using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Sample-based analyses. Each tool states its convention instead of hiding estimator choices.
// 样本分析显式说明估计量约定；数值序列使用空格或逗号分隔。
internal static class Statistics
{
    public static void Register(ToolSet tools)
    {
        tools.Pair("stat-quantile", "Empirical quantiles", "经验分位数",
            "Linear interpolation at position (n−1)p", "输入样本和所需的百分位列表，按 (n−1)p 位置线性插值",
            "1 2 3 4 5 7 10 20", "Percentiles (0–100)", "百分位列表 (0–100)", "5 25 50 75 95",
            Percentiles);

        tools.Pair("stat-histogram", "Frequency histogram", "等宽直方图",
            "Equal-width bins with the maximum included in the last bin", "将样本分入等宽区间，最后一组包含最大值，输出文本直方图",
            "0 1 1 3 4 5 2 1 4 6", "Bins", "分箱数", "4",
            Histogram);

        tools.Pair("stat-outliers", "Tukey fences", "箱线图异常值",
            "Identify observations outside the interquartile fences", "根据四分位距与指定倍数，列出可能的离群值和位置",
            "4 5 6 5 5 7 6 22", "IQR multiplier", "四分位距倍数", "1.5",
            Fences);

        tools.Text("stat-robust", "Robust spread", "稳健离散度",
            "Median absolute deviation and normal-consistent scale", "中位数绝对偏差和正态分布下的一致尺度估计",
            "2 4 5 5 8 120",
            Robust);

        tools.Text("stat-weight", "Weighted estimates", "加权统计",
            "Each row: value and nonnegative weight. Population variance", "每行数值和非负权重，计算加权均值、总体方差与有效样本量",
            "1 2\n3 4\n5 1",
            Weighted);

        tools.Text("stat-regression", "Linear regression", "一元线性回归",
            "Least squares slope, intercept, R² and residuals for x,y rows", "每行 x,y，求最小二乘直线、决定系数与残差",
            "1,2\n2,3\n3,5\n4,7",
            Regression);

        tools.Text("stat-correlation", "Paired correlation", "相关性分析",
            "Pearson and Spearman correlation with average tied ranks", "每行一对观测值，比较线性和秩相关，同值取平均秩",
            "10,5\n20,7\n20,6\n30,9",
            Correlations);

        tools.Pair("stat-trend", "Moving windows", "滚动统计",
            "Rolling mean, low and high over complete windows", "对完整滑动窗口计算均值、最低值与最高值",
            "5 6 4 7 9 8 6", "Window size", "窗口宽度", "3",
            Window);

        tools.Pair("stat-smooth", "Exponential smoother", "指数平滑",
            "One-step forecast with EWMA initialized at first sample", "首值作为初始水平，计算指数平滑序列与下一期预测",
            "10 20 15 25 22", "Alpha (0, 1]", "平滑系数 (0, 1]", "0.3",
            Smooth);

        tools.Text("stat-metrics", "Forecast errors", "预测误差",
            "Each row: actual prediction. MAE, RMSE, bias, nonzero MAPE", "每行实测值与预测值，计算误差指标，MAPE 排除实测零值",
            "10 12\n8 7\n5 6",
            Metrics);

        tools.Text("stat-ranking", "Competition ranks", "并列名次",
            "Compare competition, dense and average ranks, highest first", "按分数降序比较竞赛排名、稠密排名与平均排名",
            "95 82 100 95 78",
            Ranks);

        tools.Text("stat-lorenz", "Lorenz distribution", "洛伦兹曲线与基尼系数",
            "Nonnegative amounts → cumulative shares and uncorrected Gini", "非负数列生成累计占比和未经校正的基尼系数",
            "1 1 2 3 5 8",
            Lorenz);

        tools.Pair("stat-normalize", "Feature rescaling", "特征归一化",
            "Rescale a nonconstant series to any increasing interval", "将非恒定数列按极差映射到任意递增区间",
            "5 7 8 10", "Min and max", "新下界和上界", "-1 1",
            Normalize);

        tools.Text("stat-harmonic", "Means comparison", "多种平均数对比",
            "Compare RMS, arithmetic, geometric and harmonic means", "输入正样本，比较均方根、算术、几何和调和平均值",
            "1 2 4 8 16",
            Means);

        tools.Text("stat-index", "Index series", "定基环比指数",
            "Rebase to the first reading and compare successive changes", "以首项为 100，计算定基指数与逐期环比",
            "100 120 110 135",
            Index);

        tools.Text("stat-drawdown", "Peak drawdown", "峰谷回撤",
            "Identify worst peak-to-trough decline and recovery index", "对正数列找最大回落、峰谷位置和首次恢复点",
            "10 14 9 11 13 15 14",
            Drawdown);

        tools.Pair("stat-autocorr", "Autocorrelation", "序列自相关",
            "Biased autocorrelation at a range of lags, centered on global mean", "使用全局均值与固定分母，计算一系列滞后的有偏自相关",
            "1 2 1 2 1 2 1 2", "Maximum lag", "最大滞后", "4",
            Autocorrelation);

        tools.Text("stat-change", "Change point", "均值变点检测",
            "Best single split minimizing within-segment squared errors", "枚举单个切分点，最小化两段内的残差平方和",
            "2 3 2 3 8 7 9 8",
            Change);

        tools.Text("stat-moments", "Distribution shape", "样本形态",
            "Uncorrected moment skewness and excess kurtosis", "按总体中心矩计算未校正的偏度与超额峰度",
            "1 2 3 4 9 12",
            Shape);

        tools.Formula("stat-confusion", "Classifier metrics", "分类混淆矩阵",
            "Precision, recall, specificity, F1 and accuracy; missing ratios marked", "根据二分类混淆矩阵计算查准率、召回率、特异度、F1 和准确率",
            Whole("True positives", "真正例", 90, 0),
            Whole("False positives", "假正例", 8, 0),
            Whole("True negatives", "真负例", 80, 0),
            Whole("False negatives", "假负例", 12, 0),
            (tp, fp, tn, fn) => Classification(tp, fp, tn, fn));
    }

    private static (double[] X, double[] Y) Pairs(string text)
    {
        var matrix = Rows(text).Select(r => Numbers(r, 2, 2)).ToArray();
        return (matrix.Select(a => a[0]).ToArray(), matrix.Select(a => a[1]).ToArray());
    }

    private static double Q(double[] sorted, double p)
    {
        Require(p >= 0 && p <= 1, "Percentile / 百分位: 0–100");
        double x = (sorted.Length - 1) * p;
        int i = (int)x;
        return sorted[i] + (sorted[(int)Ceiling(x)] - sorted[i]) * (x - i);
    }

    private static string Percentiles(string s, string p)
    {
        var a = Numbers(s).Order().ToArray();
        return Lines(Numbers(p, 1, 128).Select(x => $"P{N(x)}: {N(Q(a, x / 100))}"));
    }

    private static string Histogram(string input, string count)
    {
        int k = Int(count, 1, 100);
        var a = Numbers(input);
        double min = a.Min(), max = a.Max(), width = (max - min) / k;
        if (min == max) return $"{min}: {a.Length}";
        int[] bins = new int[k];
        foreach (var x in a) bins[Clamp((int)((x - min) / width), 0, k - 1)]++;
        return Lines(bins.Select((n, i) => $"[{N(min + i * width)}, {N(min + (i + 1) * width)}{(i == k - 1 ? "]" : ")")}  {n}  " + new string('█', (int)Ceiling(30d * n / bins.Max()))));
    }

    private static string Fences(string text, string factor)
    {
        var data = Numbers(text, 3);
        var a = data.Order().ToArray();
        double q1 = Q(a, .25), q3 = Q(a, .75), k = Scalar(factor);
        Require(k >= 0, "k ≥ 0");
        double low = q1 - k * (q3 - q1), high = q3 + k * (q3 - q1);
        return $"[{N(low)}, {N(high)}]\n" + Lines(data.Select((x, i) => (x, i)).Where(p => p.x < low || p.x > high).Select(p => $"#{p.i + 1}: {N(p.x)}"));
    }

    private static string Robust(string text)
    {
        var a = Numbers(text).Order().ToArray();
        double median = Q(a, .5), mad = Q(a.Select(x => Abs(x - median)).Order().ToArray(), .5);
        return Report(("Median / 中位数", median), ("MAD", mad), ("σ ≈", 1.4826022185 * mad));
    }

    private static string Weighted(string s)
    {
        var (x, w) = Pairs(s);
        var total = w.Sum();
        Require(w.Min() >= 0 && total > 0, "Weights ≥ 0, Σ > 0 / 权重须非负且总和为正");
        var m = x.Zip(w, (a, b) => a * b).Sum() / total;
        return Report(("Mean / 均值", m), ("Variance / 方差", x.Zip(w, (a, b) => (a - m) * (a - m) * b).Sum() / total), ("ESS", total * total / w.Sum(v => v * v)));
    }

    private static double[] Center(double[] a)
    {
        var mean = a.Average();
        return a.Select(x => x - mean).ToArray();
    }

    private static double Dot(double[] a, double[] b) => a.Zip(b, (x, y) => x * y).Sum();

    // Centering the observations avoids subtracting large uncentred cross-products.
    // 先将观测值中心化，减少直接相减两个大交叉乘积时的精度损失。
    private static string Regression(string s)
    {
        var (x, y) = Pairs(s);
        var u = Center(x);
        var v = Center(y);
        double slope = Dot(u, v) / Dot(u, u), intercept = y.Average() - slope * x.Average();
        var e = x.Zip(y, (a, b) => b - slope * a - intercept).ToArray();
        return Report(("Slope / 斜率", slope), ("Intercept / 截距", intercept)) +
            "\nR²: " + (Dot(v, v) == 0 ? "—" : N(1 - Dot(e, e) / Dot(v, v))) + "\nResiduals / 残差: " + string.Join(", ", e.Select(N));
    }

    // Give tied values their mean rank before computing Spearman correlation.
    // 计算斯皮尔曼相关系数前，将并列样本的名次取平均。
    private static Dictionary<double, double> MidRanks(double[] a)
    {
        int index = 1;
        var map = new Dictionary<double, double>();
        foreach (var g in a.OrderDescending().GroupBy(x => x))
        {
            map[g.Key] = index + (g.Count() - 1) / 2d;
            index += g.Count();
        }
        return map;
    }

    private static string Correlations(string text)
    {
        var (x, y) = Pairs(text);
        var rx = MidRanks(x);
        var ry = MidRanks(y);
        double R(double[] a, double[] b) => Dot(a, b) / Sqrt(Dot(a, a) * Dot(b, b));
        return Report(("Pearson / 皮尔逊", R(Center(x), Center(y))),
            ("Spearman / 斯皮尔曼", R(Center(x.Select(t => rx[t]).ToArray()), Center(y.Select(t => ry[t]).ToArray()))));
    }

    private static string Window(string text, string size)
    {
        var a = Numbers(text);
        var k = Int(size, 1, Min(a.Length, 512));
        return Lines(Enumerable.Range(0, a.Length - k + 1).Select(i =>
        {
            var span = a[i..(i + k)];
            return $"{i + 1}–{i + k}: μ {N(span.Average())}   [{N(span.Min())}, {N(span.Max())}]";
        }));
    }

    private static string Smooth(string data, string alpha)
    {
        var a = Numbers(data);
        double k = Scalar(alpha), level = a[0];
        Require(k > 0 && k <= 1, "0 < α ≤ 1");
        var output = new List<string> { N(level) };
        foreach (var x in a.Skip(1)) { level += k * (x - level); output.Add(N(level)); }
        return Lines(output) + "\nNext / 预测: " + N(level);
    }

    private static string Metrics(string s)
    {
        var (x, y) = Pairs(s);
        var e = x.Zip(y, (a, b) => b - a).ToArray();
        var mape = x.Zip(e).Where(a => a.First != 0).Select(a => Abs(a.Second / a.First) * 100).ToArray();
        return Report(("MAE", e.Average(Abs)), ("RMSE", Sqrt(e.Average(t => t * t))), ("Bias / 偏差", e.Average())) +
            "\nMAPE (%): " + (mape.Length > 0 ? N(mape.Average()) : "—");
    }

    private static string Ranks(string s)
    {
        var a = Numbers(s).OrderDescending().ToArray();
        var ranks = MidRanks(a);
        int dense = 0, i = 1;
        var result = new List<string> { "Value / 分数   Competition / 竞赛   Dense / 稠密   Mean / 平均秩" };
        foreach (var g in a.GroupBy(x => x))
        {
            result.Add($"{N(g.Key)} × {g.Count()}    {i}    {++dense}    {N(ranks[g.Key])}");
            i += g.Count();
        }
        return Lines(result);
    }

    private static string Lorenz(string data)
    {
        var a = Numbers(data).Order().ToArray();
        double sum = a.Sum(), prev = 0, area = 0;
        Require(a[0] >= 0 && sum > 0, "Nonnegative amounts / 须非负且总和大于零");
        var lines = new List<string>();
        for (int i = 0; i < a.Length; i++)
        {
            double next = prev + a[i] / sum;
            area += (next + prev) / a.Length;
            prev = next;
            lines.Add($"{(i + 1d) / a.Length:P2}: {next:P2}");
        }
        return $"Gini: {N(Clamp(1 - area, 0, 1))}\n" + Lines(lines);
    }

    private static string Normalize(string data, string limits)
    {
        var a = Numbers(data);
        var p = Numbers(limits, 2, 2);
        double min = a.Min(), max = a.Max();
        Require(max > min && p[1] > p[0], "Nonzero ranges required / 区间宽度须为正");
        return Lines(a.Select(x => N(p[0] + (x - min) / (max - min) * (p[1] - p[0]))));
    }

    private static string Means(string text)
    {
        var a = Numbers(text);
        Require(a.Min() > 0, "Positive values only / 需要正数");
        return Report(("RMS / 均方根", Sqrt(a.Average(t => t * t))), ("Arithmetic / 算术", a.Average()),
            ("Geometric / 几何", Exp(a.Average(t => Log(t)))), ("Harmonic / 调和", 1 / a.Average(t => 1 / t)));
    }

    private static string Index(string s)
    {
        var a = Numbers(s, 2);
        Require(a.Min() > 0, "Positive series / 须为正数列");
        return Lines(a.Select((x, i) => $"{i + 1}: {N(100 * x / a[0])}  " + (i == 0 ? "—" : $"{(x / a[i - 1] - 1):P2}")));
    }

    private static string Drawdown(string data)
    {
        var a = Numbers(data, 2);
        Require(a.Min() > 0, "Positive values only / 需要正数");
        int peak = 0, from = 0, to = 0;
        double drop = 0;
        for (int i = 1; i < a.Length; i++)
        {
            if (a[i] > a[peak]) peak = i;
            var d = 1 - a[i] / a[peak];
            if (d > drop) { drop = d; from = peak; to = i; }
        }
        if (drop == 0) return "0%";
        int recovered = Array.FindIndex(a, to, x => x >= a[from]);
        return $"{drop:P4}   #{from + 1} → #{to + 1}\nRecovered / 恢复: " + (recovered < 0 ? "—" : $"#{recovered + 1}");
    }

    private static string Autocorrelation(string data, string size)
    {
        var a = Center(Numbers(data, 2));
        var k = Int(size, 1, Min(256, a.Length - 1));
        double ss = Dot(a, a);
        return Lines(Enumerable.Range(1, k).Select(lag => $"{lag}: {N(Enumerable.Range(lag, a.Length - lag).Sum(i => a[i] * a[i - lag]) / ss)}"));
    }

    private static string Change(string text)
    {
        // Maximizing between-group variation minimizes residual error, using a single pass.
        // 最大化组间离差等价于最小化组内残差，单次遍历即可完成。
        var a = Numbers(text, 2);
        double sum = a.Sum(), part = 0, score = -1;
        int cut = 0;
        for (int i = 1; i < a.Length; i++)
        {
            part += a[i - 1];
            var gain = i * (a.Length - i) * Pow(part / i - (sum - part) / (a.Length - i), 2);
            if (gain > score) { score = gain; cut = i; }
        }
        return Report(("Split after / 分段位置", cut), ("Before / 前段均值", a[..cut].Average()), ("After / 后段均值", a[cut..].Average()));
    }

    private static string Shape(string input)
    {
        var a = Center(Numbers(input, 2));
        double Moment(int k) => a.Average(x => Pow(x, k));
        double v = Moment(2);
        return Report(("Skewness / 偏度", Moment(3) / Pow(v, 1.5)), ("Excess / 超额峰度", Moment(4) / (v * v) - 3));
    }

    private static string Classification(double tp, double fp, double tn, double fn)
    {
        string P(double a, double b) => b == 0 ? "—" : (a / b).ToString("P3");
        return $"Precision / 查准率: {P(tp, tp + fp)}\nRecall / 召回率: {P(tp, tp + fn)}\nSpecificity / 特异度: {P(tn, tn + fp)}" +
            $"\nF1: {P(2 * tp, 2 * tp + fp + fn)}\nAccuracy / 准确率: {P(tp + tn, tp + tn + fp + fn)}";
    }
}
