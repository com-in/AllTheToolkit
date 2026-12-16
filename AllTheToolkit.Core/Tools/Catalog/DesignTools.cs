using System.Globalization;
using System.Text;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Color calculations distinguish display-encoded sRGB from linear light.
// 色彩计算区分编码后的 sRGB 与线性光强。
internal static class DesignTools
{
    public static void Register(ToolSet tools)
    {
        tools.Pair("design-gradient", "Linear-light gradient", "线性光渐变",
            "Interpolate two hex colors in linear RGB, output stops and CSS", "输入两个十六进制颜色，用线性 RGB 混合并输出 CSS 色标",
            "#1262E2 #FFBD55", "Stops including endpoints", "色标数（含端点）", "6",
            Gradient);

        tools.Text("design-deltae", "Color difference ΔE76", "色差 ΔE76",
            "Compare two sRGB values in CIELAB with D65 white", "按 D65 白点将两个 sRGB 色值转为 Lab 并计算色差",
            "#2255EE #3366DD",
            Delta);

        tools.Pair("design-nearest", "Nearest palette color", "调色板近似匹配",
            "Rank HEX swatches by CIE76 distance to the target", "按 Lab 色差对输入的色板进行排序，寻找最接近目标的颜色",
            "#002244 #0088EE #8877DD #112299", "Target #RRGGBB", "目标颜色 #RRGGBB", "#1077EF",
            Nearest);

        tools.Pair("design-alpha", "Alpha compositing", "透明色叠加",
            "Source over opaque backdrop using encoded sRGB channels", "按前景、背景顺序输入两个色值，以指定透明度合成",
            "#FF8800 #FFFFFF", "Opacity (%)", "不透明度 (%)", "35",
            Composite);

        tools.Text("design-palette-css", "CSS token palette", "CSS 色板变量",
            "Name and HEX per line → validated CSS custom properties", "每行输入变量名称和色值，生成 CSS 自定义属性声明",
            "accent #2288ff\nsurface #f5f5f5",
            Tokens);

        tools.Text("design-swatch", "SVG swatch strip", "色板 SVG 预览",
            "Export a labeled SVG strip from hexadecimal colors", "输入十六进制色值，输出带色号的 SVG 色板",
            "#0F172A #38BDF8 #F97316",
            Swatch);

        tools.Pair("design-ink", "CMYK ink coverage", "印刷总墨量",
            "Inspect ink limit and reduce CMY proportionally, keeping K", "按输入的 CMYK 百分比和墨量限制等比缩减彩墨，保留黑版",
            "80 60 55 70", "Ink limit (%)", "墨量上限 (%)", "240",
            Ink);

        tools.Formula("design-bitmap", "BMP row stride", "BMP 行对齐",
            "DIB data bytes with four-byte padding, excluding headers", "计算四字节对齐的位图行跨度、填充量与像素区大小",
            Whole("Width", "宽度", 641),
            Whole("Height", "高度", 480),
            Whole("Bits/pixel", "每像素位数", 24, 1, 64),
            (w, h, b) =>
            {
                var bytes = Ceiling(w * b / 8);
                var stride = Ceiling(bytes / 4) * 4;
                return Report(("Stride / 行跨度 (B)", stride), ("Padding / 行填充 (B)", stride - bytes), ("Data / 像素区 (B)", stride * h));

            });

        tools.Formula("design-mipmap", "Texture mip chain", "纹理多级渐远",
            "List all mip dimensions and uncompressed memory cost", "逐级列出纹理降采样尺寸及未压缩显存占用",
            Whole("Width", "宽", 1024),
            Whole("Height", "高", 768),
            Whole("Bytes per pixel", "每像素字节数", 4, 1, 32),
            (w, h, channels) => Mip((int)w, (int)h, (int)channels));

        tools.Formula("design-sprite", "Sprite atlas positions", "精灵图坐标生成",
            "Generate rectangles from cell size, count, gap and margin", "根据单元格尺寸、列数和留白计算精灵图矩形坐标表",
            Whole("Cell width", "单元宽", 32),
            Whole("Cell height", "单元高", 32),
            Whole("Sprites", "精灵数", 12, 1, 2048),
            Whole("Columns", "列数", 4),
            Whole("Gutter", "间隙", 2, 0),
            Whole("Margin", "外边距", 1, 0),
            (w, h, n, c, gap, pad) => Atlas(w, h, (int)n, (int)c, gap, pad));

        tools.Formula("design-grid", "Layout column grid", "版面分栏网格",
            "Compute content columns and every guide coordinate", "给出版心列宽和各列边线坐标，考虑边距与栏间距",
            Pos("Canvas width", "画布宽", 1440),
            NonNeg("Side margin", "两侧边距", 72),
            Whole("Columns", "列数", 12, 1, 256),
            NonNeg("Gutter", "栏间距", 24),
            (w, m, c, g) => Columns(w, m, (int)c, g));

        tools.Formula("design-bleed", "Print bleed", "印刷出血与裁切",
            "Bleed dimensions, crop guides and raster pixel requirements", "按成品毫米、出血量和 DPI 给出画布尺寸及裁切线",
            Pos("Trim width (mm)", "成品宽", 90),
            Pos("Trim height (mm)", "成品高", 54),
            NonNeg("Bleed (mm)", "出血", 3),
            Pos("DPI", "分辨率", 300),
            (w, h, b, dpi) => Report(("Width / 画布宽 (mm)", w + 2 * b), ("Height / 画布高 (mm)", h + 2 * b), ("Width / 宽 (px)", Ceiling((w + 2 * b) * dpi / 25.4)), ("Height / 高 (px)", Ceiling((h + 2 * b) * dpi / 25.4)), ("Inset / 切线内缩 (px)", b * dpi / 25.4)));

        tools.Formula("design-imposition", "Sheet imposition", "纸张拼版",
            "Best uniform orientation on a sheet with gutters and margins", "比较两种统一朝向，以页边距和间隔估算单张拼数",
            Pos("Sheet width", "纸宽", 210),
            Pos("Sheet height", "纸高", 297),
            Pos("Card width", "卡片宽", 85),
            Pos("Card height", "卡片高", 55),
            NonNeg("Margin", "页边距", 5),
            NonNeg("Gap", "间隔", 3),
            (w, h, a, b, m, g) =>
            {
                Require(2 * m < Min(w, h), "Excess margin / 边距过大");
                var x = w - 2 * m + g;
                var y = h - 2 * m + g;
                return Report(("0°", Floor(x / (a + g)) * Floor(y / (b + g))), ("90°", Floor(x / (b + g)) * Floor(y / (a + g))));

            });

        tools.Formula("design-booklet", "Booklet pagination", "骑马钉页序",
            "Pad page count and generate front/back imposed page pairs", "补足空白页并输出对折小册子每张纸正反面页序",
            Whole("Pages", "总页数", 14, 1, 4096),
            (n) => Booklet((int)n));

        tools.Text("design-favicon", "ICO image directory budget", "ICO 资源预算",
            "Estimate ICO directory offsets using supplied embedded image lengths", "逐行输入各图像宽、高、字节数，计算 ICO 索引偏移",
            "16 16 225\n32 32 510\n256 256 9180",
            Ico);

        tools.Formula("design-corner", "CSS radius normalization", "圆角重叠修正",
            "Scale four circular CSS radii to fit an element", "按 CSS 半径重叠规则等比缩小四角圆角值",
            Pos("Width", "宽", 120),
            Pos("Height", "高", 60),
            NonNeg("Top left", "左上", 50),
            NonNeg("Top right", "右上", 20),
            NonNeg("Bottom right", "右下", 25),
            NonNeg("Bottom left", "左下", 40),
            (w, h, a, b, c, d) => Corners(w, h, a, b, c, d));

        tools.Formula("design-svg-transform", "SVG viewBox matrix", "SVG 视口矩阵",
            "Compute centered meet transform from viewBox to viewport", "按 xMidYMid meet 规则求 SVG 视口变换矩阵",
            Real("Min X", "左边界", -10),
            Real("Min Y", "上边界", -20),
            Pos("Box width", "内容宽", 100),
            Pos("Box height", "内容高", 120),
            Pos("Viewport width", "视口宽", 300),
            Pos("Viewport height", "视口高", 240),
            (x, y, w, h, a, b) =>
            {
                var k = Min(a / w, b / h);
                return $"matrix({N(k)} 0 0 {N(k)} {N((a - w * k) / 2 - k * x)} {N((b - h * k) / 2 - k * y)})";

            });

        tools.Formula("design-star", "SVG star polygon", "SVG 星形路径",
            "Generate editable star points with inner radius and phase", "按内外半径和旋转角生成可编辑的星形多边形",
            Whole("Points", "星角数", 5, 3, 128),
            Pos("Outer radius", "外半径", 100),
            Pos("Inner radius", "内半径", 40),
            Real("Rotation (°)", "旋转角度", -90),
            (n, r, s, a) => Star((int)n, r, s, a));

        tools.Formula("design-arc", "SVG progress ring", "SVG 进度圆环",
            "Compute dash pattern and export a ring SVG", "按进度计算描边虚线参数并输出 SVG 圆环",
            Pos("Radius", "半径", 48),
            Pos("Stroke width", "线宽", 8),
            Real("Progress (%)", "进度 (%)", 70, 0, 100),
            (r, w, p) => Ring(r, w, p));

        tools.Text("design-spark", "SVG sparkline", "SVG 迷你趋势图",
            "Normalize a time series into a scalable polyline", "将数值序列归一化为自适应折线，输出 SVG",
            "5 8 4 3 8 9 7 10",
            Spark);
    }

    private readonly record struct Rgb(double R, double G, double B)
    {
        private static int Byte(double v) => (int)Clamp(Round(v * 255, MidpointRounding.AwayFromZero), 0, 255);
        public override string ToString() => $"#{Byte(R):X2}{Byte(G):X2}{Byte(B):X2}";
        public Rgb Linear() => new(Decode(R), Decode(G), Decode(B));
        public Rgb Encoded() => new(Encode(R), Encode(G), Encode(B));
        public Rgb Mix(Rgb other, double a) => new(R + (other.R - R) * a, G + (other.G - G) * a, B + (other.B - B) * a);
        private static double Decode(double u) => u <= .04045 ? u / 12.92 : Pow((u + .055) / 1.055, 2.4);
        private static double Encode(double u) => u <= .0031308 ? 12.92 * u : 1.055 * Pow(u, 1 / 2.4) - .055;
        public (double L, double A, double B) Lab()
        {
            var (r, g, b) = Linear();
            static double F(double v) => v > 216d / 24389 ? Cbrt(v) : (24389d / 27 * v + 16) / 116;
            var x = F((.4124564 * r + .3575761 * g + .1804375 * b) / .95047);
            var y = F(.2126729 * r + .7151522 * g + .072175 * b);
            var z = F((.0193339 * r + .119192 * g + .9503041 * b) / 1.08883);
            return (116 * y - 16, 500 * (x - y), 200 * (y - z));
        }
        public double Distance(Rgb target)
        {
            var a = Lab();
            var b = target.Lab();
            return Sqrt(Pow(a.L - b.L, 2) + Pow(a.A - b.A, 2) + Pow(a.B - b.B, 2));
        }
    }

    private static Rgb Color(string input)
    {
        string s = input.Trim();
        if (s.StartsWith('#')) s = s[1..];
        Require(s.Length == 6 && s.All(char.IsAsciiHexDigit), "Use #RRGGBB / 请用六位颜色值");
        var b = Convert.FromHexString(s);
        return new Rgb(b[0] / 255d, b[1] / 255d, b[2] / 255d);
    }

    private static Rgb[] Colors(string input, int count = 2)
    {
        var parts = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Require(count == 0 ? parts.Length is > 0 and <= 256 : parts.Length == count, "Check color count / 请检查色值个数");
        return parts.Select(Color).ToArray();
    }

    private static string Gradient(string input, string stops)
    {
        var p = Colors(input);
        int n = Int(stops, 2, 256);
        var a = p[0].Linear();
        var b = p[1].Linear();
        return "linear-gradient(90deg, " + string.Join(", ", Enumerable.Range(0, n).Select(i => a.Mix(b, (double)i / (n - 1)).Encoded())) + ")";
    }

    private static string Delta(string input)
    {
        var pair = Colors(input);
        return "ΔE76: " + N(pair[0].Distance(pair[1]));
    }

    private static string Nearest(string text, string target)
    {
        var goal = Color(target);
        return Lines(Colors(text, 0).Select(c => (c, d: c.Distance(goal))).OrderBy(x => x.d).Select(x => $"{x.c} ΔE76: {N(x.d)}"));
    }

    private static string Composite(string text, string alpha)
    {
        var p = Colors(text);
        var a = Scalar(alpha);
        Require(a >= 0 && a <= 100, "0–100%");
        return p[1].Mix(p[0], a / 100).ToString();
    }

    private static string Tokens(string data)
    {
        var names = new HashSet<string>();
        var lines = Rows(data).Select(row =>
        {
            var p = row.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            Require(p.Length == 2 && p[0].All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_') && names.Add(p[0]), "Invalid or repeated key / 名称无效或重复");
            return $"  --{p[0]}: {Color(p[1])};";
        });
        return ":root {\n" + Lines(lines) + "\n}";
    }

    private static string Swatch(string text)
    {
        var colors = Colors(text, 0);
        return Svg(120 * colors.Length, 110, Lines(colors.Select((c, i) =>
            $"<rect x='{i * 120}' width='120' height='80' fill='{c}'/><text x='{i * 120 + 12}' y='102'>{c}</text>")));
    }

    private static string Ink(string text, string cap)
    {
        var p = Numbers(text, 4, 4);
        double limit = Scalar(cap), sum = p[0] + p[1] + p[2];
        Require(p.Min() >= 0 && p.Max() <= 100 && limit >= p[3] && limit <= 400, "Check percentages and K limit / 检查百分比，上限不得小于 K");
        double k = sum == 0 ? 1 : Min(1, (limit - p[3]) / sum);
        return $"TAC: {N(p.Sum())}%\nCMYK: {N(k * p[0])}, {N(k * p[1])}, {N(k * p[2])}, {N(p[3])}";
    }

    private static string Mip(int w, int h, int bytes)
    {
        long total = 0;
        var rows = new List<string>();
        while (true)
        {
            long n = (long)w * h * bytes;
            rows.Add($"{w} × {h} = {n} B");
            total += n;
            if (w == 1 && h == 1) break;
            w = Max(1, w / 2); h = Max(1, h / 2);
        }
        return Lines(rows) + $"\nΣ: {total} B";
    }

    private static string Atlas(double w, double h, int n, int cols, double gap, double pad) =>
        "index,x,y,w,h\n" + Lines(Enumerable.Range(0, n).Select(i => $"{i},{pad + i % cols * (w + gap)},{pad + i / cols * (h + gap)},{w},{h}"));
    private static string Columns(double width, double margin, int n, double gap)
    {
        var cell = (width - 2 * margin - gap * (n - 1)) / n;
        Require(cell > 0, "No usable width / 可用宽度不足");
        return $"Width / 栏宽: {N(cell)}\n" + Lines(Enumerable.Range(0, n).Select(i => $"{N(margin + i * (cell + gap))} → {N(margin + i * (cell + gap) + cell)}"));
    }

    // Pad to a multiple of four, then pair outer and inner pages on opposite faces of each sheet.
    // 先补到四的倍数，再按由外至内的顺序为每张纸的正反面配页。
    private static string Booklet(int pages)
    {
        int total = 4 * ((pages + 3) / 4);
        string P(int i) => i > pages ? "—" : i.ToString();
        return Lines(Enumerable.Range(0, total / 4).Select(i => $"#{i + 1}   {P(total - 2 * i)} | {P(2 * i + 1)}    ↔    {P(2 * i + 2)} | {P(total - 2 * i - 1)}"));
    }

    private static string Ico(string text)
    {
        var rows = Rows(text, 256);
        long offset = 6 + rows.Length * 16;
        var result = new List<string>();
        foreach (var row in rows)
        {
            var p = row.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Require(p.Length == 3, "Width height length / 宽 高 长度");
            result.Add($"{Int(p[0], 1, 256)} × {Int(p[1], 1, 256)}: {offset}");
            offset += Int(p[2], 1, 16777215);
        }
        Require(offset <= uint.MaxValue, "ICO too large / 文件过大");
        return Lines(result) + $"\nΣ: {offset} B";
    }

    // A single common scale preserves corner proportions when adjacent radii would overlap.
    // 相邻半径重叠时使用统一的缩放系数，从而保留四角比例。
    private static string Corners(double w, double h, double a, double b, double c, double d)
    {
        var ratio = Min(1, Min(w / Max(a + b, c + d), h / Max(a + d, b + c)));
        return "border-radius: " + string.Join(' ', new[] { a, b, c, d }.Select(x => N(x * ratio) + "px")) + ";";
    }

    // Only normalized numbers and validated colors enter generated markup.
    // 输出标记中只嵌入已规范化的数值和校验后的颜色。
    private static string Svg(double w, double h, string body) =>
        $"<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 {N(w)} {N(h)}'>\n{body}\n</svg>";
    private static string Star(int n, double r, double s, double a)
    {
        Require(s < r, "Inner < outer / 内半径须小于外半径");
        var pts = Enumerable.Range(0, n * 2).Select(i =>
        {
            double t = Rad(a) + PI * i / n, v = i % 2 == 0 ? r : s;
            return $"{N(r + v * Cos(t))},{N(r + v * Sin(t))}";
        });
        return Svg(2 * r, 2 * r, $"<polygon points='{string.Join(" ", pts)}' fill='#ec9700'/>");
    }

    private static string Ring(double r, double w, double p)
    {
        string center = N(r + w / 2);
        return Svg(2 * r + w, 2 * r + w, $"<circle cx='{center}' cy='{center}' r='{N(r)}' fill='none' stroke='#1677dc' stroke-width='{N(w)}'" +
            $" stroke-dasharray='{N(2 * PI * r * p / 100)} {N(2 * PI * r * (1 - p / 100))}' transform='rotate(-90 {center} {center})'/>");
    }

    private static string Spark(string data)
    {
        var a = Numbers(data, 2, 2048);
        double min = a.Min(), span = a.Max() - min;
        var points = a.Select((x, i) => $"{N(2 + 196d * i / (a.Length - 1))},{N(span == 0 ? 25 : 48 - 46 * (x - min) / span)}");
        return Svg(200, 50, $"<polyline points='{string.Join(" ", points)}' fill='none' stroke='#2277dd' stroke-width='2'/>");
    }
}
