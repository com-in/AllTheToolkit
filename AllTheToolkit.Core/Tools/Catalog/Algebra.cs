using System.Numerics;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Numerical algebra and bounded integer algorithms for interactive use.
// 数值代数和有规模限制的整数算法，适合实时交互。
internal static class Algebra
{
    public static void Register(ToolSet tools)
    {
        tools.Pair("alg-polynomial", "Polynomial analysis", "多项式求值与导数",
            "Descending coefficients → value, derivative and antiderivative", "按降幂输入系数，计算函数值、导数与原函数系数",
            "2 0 -3 1", "Evaluate at x", "代入 x", "2",
            Polynomial);

        tools.Pair("alg-product", "Polynomial product", "多项式乘法",
            "Convolve two descending coefficient lists", "按降幂输入两组系数，计算乘积多项式的系数",
            "1 1", "Second polynomial", "第二个多项式", "1 -1",
            Convolution);

        tools.Pair("alg-interpolate", "Polynomial interpolation", "多项式插值",
            "Lagrange interpolation from distinct x,y rows", "每行输入一对坐标，按拉格朗日公式估算目标点函数值",
            "0 0\n1 1\n2 4", "Target x", "目标横坐标", "1.5",
            Interpolate);

        tools.Text("alg-integral", "Tabulated integration", "离散数据积分",
            "Trapezoidal integral on an increasing irregular x grid", "每行输入 x,y，允许不等间距，计算梯形积分和区间平均值",
            "0 0\n1 2\n3 4",
            Integrate);

        tools.Formula("alg-series", "Series convergence", "等比级数",
            "Finite sum, nth term and infinite sum if convergent", "计算等比数列第 n 项、前 n 项和以及收敛时的无穷和",
            Real("First term", "首项", 3),
            Real("Ratio", "公比", 0.5),
            Whole("Terms", "项数", 8),
            (a, q, n) => Report(("aₙ", a * Pow(q, n - 1)), ("Sₙ", q == 1 ? a * n : a * (1 - Pow(q, n)) / (1 - q))) + "\nS∞: " + (Abs(q) < 1 ? N(a / (1 - q)) : a == 0 ? "0" : "Divergent / 发散"));

        tools.Text("alg-finite-diff", "Difference table", "差分表与外推",
            "Finite differences at uniform steps; extrapolate by polynomial assumption", "生成等距数列逐阶差分表，按多项式假设外推下一项",
            "1 4 9 16 25",
            Differences);

        tools.Text("alg-complex", "Complex arithmetic", "复数运算",
            "Two real/imaginary pairs → sum, product, quotient and modulus", "每行实部与虚部，求和、积、商及模",
            "3 4\n1 -2",
            ComplexMath);

        tools.Pair("alg-matrix", "Matrix multiplication", "矩阵乘法",
            "Multiply compatible rectangular matrices, one row per line", "每行输入一行数值，按内维度相同的条件计算矩阵乘积",
            "1 2 3\n4 5 6", "Right matrix", "右矩阵", "1 0\n0 1\n1 1",
            Multiply);

        tools.Text("alg-rref", "Row reduction", "阶梯矩阵与秩",
            "Reduced row echelon form, numerical rank and pivot columns", "带选主元的行最简变换，输出数值秩和主元列",
            "1 2 1 4\n2 4 2 8\n0 1 2 3",
            Reduce);

        tools.Pair("alg-cosine", "Vector similarity", "向量相似性",
            "Cosine, angle, Euclidean and Manhattan distances", "按等长数值向量比较余弦相似度、夹角及距离",
            "1 2 3", "Vector B", "向量 B", "4 5 6",
            Similarity);

        tools.Formula("alg-euclid", "Bézout identity", "裴蜀等式",
            "Extended Euclidean algorithm and modular inverse when possible", "扩展欧几里得算法求整数系数，并在互质时计算模逆",
            Whole("Positive integer a", "正整数 a", 17, 1, 1000000000),
            Whole("Modulus m", "模数 m", 43, 2, 1000000000),
            (a, m) => Bezout((long)a, (long)m));

        tools.Text("alg-crt", "Chinese remainder", "中国剩余定理",
            "Solve compatible simultaneous congruences, remainder and modulus per row", "每行余数和模数，合并相容同余式，支持不互质模数",
            "2 3\n3 5\n2 7",
            Remainders);

        tools.Formula("alg-divisors", "Divisor profile", "正因数分析",
            "List positive divisors, classify by proper divisor sum", "列出全部正因数并根据真因数和判断盈亏或完全数",
            Whole("Integer", "正整数", 28, 1, 1000000000),
            (n) => Divisors((int)n));

        tools.Formula("alg-totient", "Euler totient", "欧拉函数",
            "Count positive numbers up to n coprime with n", "计算 1 到 n 中与 n 互质的数的个数和比例",
            Whole("Integer", "正整数", 36, 1, 1000000000),
            (n) => Totient((int)n));

        tools.Text("alg-root", "Integer square root", "大整数平方根",
            "Exact floor, remainder and perfect-square test", "任意精度非负整数的平方根整数部分、余数与完全平方判定",
            "12345678987654321",
            Root);

        tools.Pair("alg-fraction", "Rational arithmetic", "分数四则运算",
            "Exact operations with signed integer fractions", "输入两个带符号分数，给出精确四则结果并自动约分",
            "3/4", "Second fraction", "第二个分数", "2/3",
            Rational);

        tools.Formula("alg-partitions", "Integer partitions", "整数拆分计数",
            "Count unordered partitions including or excluding repeated parts", "计算不计顺序的正整数拆分数与各部分互异的拆分数",
            Whole("Total", "待拆分整数", 12, 1, 500),
            (n) => Partitions((int)n));

        tools.Formula("alg-pascal", "Pascal triangle", "杨辉三角",
            "Exact binomial rows and row sums", "生成精确的二项式系数三角形及各行和",
            Whole("Rows", "行数", 8, 1, 60),
            (n) => Pascal((int)n));

        tools.Formula("alg-cf", "Continued fraction", "连分数展开",
            "Positive integer fraction → simple continued fraction and convergents", "正整数分子分母生成简单连分数及各阶渐近分数",
            Whole("Numerator", "分子", 355, 1, 1000000000),
            Whole("Denominator", "分母", 113, 1, 1000000000),
            (a, b) => Continued((long)a, (long)b));

        tools.Pair("alg-dft", "Discrete spectrum", "离散频谱",
            "One-sided rectangular-window DFT amplitude and phase", "实数样本的单边矩形窗离散傅里叶变换幅值与相位",
            "0 1 0 -1 0 1 0 -1", "Sample rate (Hz)", "采样率 (Hz)", "8000",
            Spectrum);
    }

    private static string Vector(IEnumerable<double> values) => string.Join(" ", values.Select(N));

    private static string Polynomial(string text, string point)
    {
        var a = Numbers(text);
        var x = Scalar(point);
        return $"P(x): {N(a.Aggregate(0d, (y, c) => y * x + c))}\nP′: " +
            (a.Length == 1 ? "0" : Vector(a.SkipLast(1).Select((v, i) => v * (a.Length - 1 - i)))) +
            "\n∫ P dx: " + Vector(a.Select((v, i) => v / (a.Length - i))) + " C";
    }

    private static string Convolution(string left, string right)
    {
        var a = Numbers(left, 1, 512);
        var b = Numbers(right, 1, 512);
        var c = new double[a.Length + b.Length - 1];
        for (int i = 0; i < a.Length; i++) for (int j = 0; j < b.Length; j++) c[i + j] += a[i] * b[j];
        return Vector(c);
    }

    private static string Interpolate(string data, string point)
    {
        var a = Rows(data, 32).Select(r => Numbers(r, 2, 2)).ToArray();
        Require(a.Select(p => p[0]).Distinct().Count() == a.Length, "Distinct x required / 横坐标不能重复");
        var x = Scalar(point);
        double y = 0;
        foreach (var p in a)
        {
            double t = p[1];
            foreach (var q in a) if (p != q) t *= (x - q[0]) / (p[0] - q[0]);
            y += t;
        }
        return N(y);
    }

    private static string Integrate(string text)
    {
        var a = Rows(text).Select(r => Numbers(r, 2, 2)).ToArray();
        Require(a.Length >= 2, "Need two points / 至少两个点");
        double area = 0;
        for (int i = 1; i < a.Length; i++)
        {
            var dx = a[i][0] - a[i - 1][0];
            Require(dx > 0, "x must increase / 横坐标必须递增");
            area += dx * (a[i][1] + a[i - 1][1]) / 2;
        }
        return Report(("Integral / 积分", area), ("Average / 平均值", area / (a[^1][0] - a[0][0])));
    }

    private static string Differences(string data)
    {
        var a = Numbers(data, 2, 32);
        double next = 0;
        var result = new List<string>();
        while (a.Length > 0)
        {
            next += a[^1];
            result.Add(Vector(a));
            a = a.Skip(1).Select((x, i) => x - a[i]).ToArray();
        }
        return Lines(result) + "\nNext / 外推: " + N(next);
    }

    private static string ComplexMath(string text)
    {
        var x = Numbers(text, 4, 4);
        var a = new Complex(x[0], x[1]);
        var b = new Complex(x[2], x[3]);
        string C(Complex z) => N(z.Real) + (z.Imaginary >= 0 ? " + " : " − ") + N(Abs(z.Imaginary)) + "i";
        return $"A+B: {C(a + b)}\nAB: {C(a * b)}\nA/B: {(b == Complex.Zero ? "—" : C(a / b))}\n|A|: {N(a.Magnitude)}\n|B|: {N(b.Magnitude)}";
    }

    private static double[][] Matrix(string data)
    {
        var a = Rows(data, 96).Select(row => Numbers(row, 1, 96)).ToArray();
        Require(a.All(r => r.Length == a[0].Length), "Ragged matrix / 每行列数须一致");
        return a;
    }

    private static string Multiply(string left, string right)
    {
        var a = Matrix(left);
        var b = Matrix(right);
        Require(a[0].Length == b.Length, "Incompatible sizes / 左列数必须等于右行数");
        return Lines(a.Select(row => Vector(Enumerable.Range(0, b[0].Length).Select(i => row.Select((x, k) => x * b[k][i]).Sum()))));
    }

    private static string Reduce(string input)
    {
        var rows = Matrix(input);
        int r = 0, n = rows[0].Length;
        var pivots = new List<int>();
        // Partial pivoting limits roundoff. Tiny columns relative to the data are treated as zero.
        // 部分选主元抑制舍入误差，相对数据量级极小的列按零处理。
        var tol = rows.Max(row => row.Max(Abs)) * 1e-12;
        for (int j = 0; j < n && r < rows.Length; j++)
        {
            int best = r;
            for (int k = r + 1; k < rows.Length; k++) if (Abs(rows[k][j]) > Abs(rows[best][j])) best = k;
            if (Abs(rows[best][j]) <= tol) continue;
            (rows[r], rows[best]) = (rows[best], rows[r]);
            var p = rows[r][j];
            for (int i = 0; i < n; i++) rows[r][i] /= p;
            for (int k = 0; k < rows.Length; k++)
            {
                if (k == r) continue;
                var factor = rows[k][j];
                for (int i = 0; i < n; i++) rows[k][i] -= factor * rows[r][i];
            }
            pivots.Add(j + 1);
            r++;
        }
        return $"Rank / 秩: {r}\nPivots / 主元列: {string.Join(",", pivots)}\n" + Lines(rows.Select(Vector));
    }

    private static string Similarity(string left, string right)
    {
        var a = Numbers(left);
        var b = Numbers(right, a.Length, a.Length);
        var d = a.Zip(b, (x, y) => x - y).ToArray();
        double c = Clamp(a.Zip(b, (x, y) => x * y).Sum() / Sqrt(a.Sum(x => x * x) * b.Sum(y => y * y)), -1, 1);
        return Report(("Cos", c), ("Angle / 夹角 (°)", Deg(Acos(c))), ("L1", d.Sum(Abs)), ("L2", Sqrt(d.Sum(x => x * x))));
    }

    private static (BigInteger G, BigInteger X, BigInteger Y) Egcd(BigInteger a, BigInteger b)
    {
        BigInteger x = 1, y = 0, u = 0, v = 1;
        while (!b.IsZero)
        {
            var q = a / b;
            (a, b) = (b, a % b);
            (x, u) = (u, x - q * u);
            (y, v) = (v, y - q * v);
        }
        return (a, x, y);
    }

    private static string Bezout(long a, long b)
    {
        var (g, x, y) = Egcd(a, b);
        return $"{a} × ({x}) + {b} × ({y}) = {g}\nInverse / 模逆: " + (g == 1 ? ((x % b + b) % b).ToString() : "—");
    }

    private static string Remainders(string text)
    {
        BigInteger x = 0, m = 1;
        foreach (var row in Rows(text, 128))
        {
            var p = row.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Require(p.Length == 2, "Remainder modulus / 余数 模数");
            int a = Int(p[0], int.MinValue, int.MaxValue), n = Int(p[1], 1, int.MaxValue);
            var (g, u, _) = Egcd(m, n);
            if ((a - x) % g != 0) return "Incompatible / 无解";
            x += m * ((a - x) / g * u % (n / g));
            m *= n / g;
            x = (x % m + m) % m;
        }
        return $"x ≡ {x} (mod {m})";
    }

    private static string Divisors(int n)
    {
        var list = new SortedSet<int>();
        for (int i = 1; i <= n / i; i++)
            if (n % i == 0) { list.Add(i); list.Add(n / i); }
        long sum = list.Sum(x => (long)x) - n;
        return string.Join(", ", list) + $"\nΣ: {sum}   " + (sum == n ? "Perfect / 完全数" : sum < n ? "Deficient / 亏数" : "Abundant / 盈数");
    }

    private static string Totient(int n)
    {
        int m = n, r = n;
        for (int i = 2; i <= m / i; i++)
        {
            if (m % i != 0) continue;
            while (m % i == 0) m /= i;
            r -= r / i;
        }
        if (m > 1) r -= r / m;
        return Report(("φ(n)", r), ("φ(n)/n", (double)r / n));
    }

    // Start above the root and stop when integer Newton iteration no longer decreases.
    // 从平方根上方开始，整数牛顿迭代不再下降时即得到向下取整的平方根。
    private static string Root(string text)
    {
        Require(text.Length <= 2048, "Up to 2048 characters / 最多 2048 字符");
        var n = BigInteger.Parse(text);
        Require(n >= 0, "n ≥ 0");
        if (n.IsZero) return "√0 = 0";
        var x = BigInteger.One << (int)((n.GetBitLength() + 1) / 2);
        while (true)
        {
            var y = (x + n / x) / 2;
            if (y >= x) break;
            x = y;
        }
        return $"⌊√n⌋ = {x}\nRemainder / 余数: {n - x * x}\nPerfect square / 完全平方: {n == x * x}";
    }

    private static string Rational(string left, string right)
    {
        (BigInteger, BigInteger) Split(string s)
        {
            var p = s.Split('/');
            Require(p.Length == 2 && s.Length <= 2048, "a/b");
            var d = BigInteger.Parse(p[1]);
            Require(!d.IsZero, "b ≠ 0");
            return (BigInteger.Parse(p[0]), d);
        }
        string F(BigInteger m, BigInteger n)
        {
            if (n.IsZero) return "—";
            var gcd = BigInteger.GreatestCommonDivisor(m, n) * n.Sign;
            return n == gcd ? (m / gcd).ToString() : $"{m / gcd}/{n / gcd}";
        }
        var (a, b) = Split(left);
        var (c, d) = Split(right);
        return $"+ {F(a * d + b * c, b * d)}\n− {F(a * d - b * c, b * d)}\n× {F(a * c, b * d)}\n÷ {F(a * d, b * c)}";
    }

    // Ascending updates allow repetition; descending updates consume a part at most once.
    // 正向更新允许重复使用同一加数，反向更新则限制每个加数至多使用一次。
    private static string Partitions(int n)
    {
        var all = new BigInteger[n + 1];
        var distinct = new BigInteger[n + 1];
        all[0] = distinct[0] = 1;
        for (int k = 1; k <= n; k++)
        {
            for (int i = k; i <= n; i++) all[i] += all[i - k];
            for (int i = n; i >= k; i--) distinct[i] += distinct[i - k];
        }
        return $"All / 全部: {all[n]}\nDistinct / 互异: {distinct[n]}";
    }

    private static string Pascal(int n)
    {
        var result = new List<string>();
        for (int i = 0; i < n; i++)
        {
            BigInteger c = 1;
            var row = new List<BigInteger> { c };
            for (int j = 1; j <= i; j++) { c = c * (i - j + 1) / j; row.Add(c); }
            result.Add(string.Join(" ", row) + $"   Σ {BigInteger.One << i}");
        }
        return Lines(result);
    }

    private static string Continued(long a, long b)
    {
        long p = 1, q = 0, x = 0, y = 1;
        var lines = new List<string>();
        while (b > 0)
        {
            long k = a / b;
            (x, p) = (p, k * p + x);
            (y, q) = (q, k * q + y);
            lines.Add($"{k} → {p}/{q}");
            (a, b) = (b, a % b);
        }
        return Lines(lines);
    }

    private static string Spectrum(string x, string rate)
    {
        var a = Numbers(x, 2, 512);
        double fs = Scalar(rate);
        Require(fs > 0, "fs > 0");
        var output = new List<string> { "Hz   Amplitude / 幅值   Phase / 相位 (°)" };
        for (int i = 0; i <= a.Length / 2; i++)
        {
            Complex z = Complex.Zero;
            for (int j = 0; j < a.Length; j++) z += a[j] * Complex.FromPolarCoordinates(1, -2 * PI * i * j / a.Length);
            var amp = z.Magnitude / a.Length * (i == 0 || i * 2 == a.Length ? 1 : 2);
            output.Add($"{N(fs * i / a.Length)}   {N(amp)}   {(amp < 1e-12 ? "—" : N(Deg(z.Phase)))}");
        }
        return Lines(output);
    }
}
