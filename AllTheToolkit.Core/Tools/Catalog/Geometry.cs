using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Plane, solid and coordinate geometry. Angles are shown in degrees.
// 平面、立体与坐标几何；角度均按度数输入和显示。
internal static class Geometry
{
    public static void Register(ToolSet tools)
    {
        tools.Formula("geo-sector", "Circular sector", "扇形与弓形",
            "Arc, chord, sector and segment areas", "计算弧长、弦长、扇形和弓形面积",
            Pos("Radius", "半径", 5),
            Real("Central angle (°)", "圆心角 (°)", 90, 0, 360),
            (r, a) =>
            {
                var t = Rad(a);
                return Report(("Arc / 弧长", r * t), ("Chord / 弦长", 2 * r * Sin(t / 2)), ("Sector / 扇形面积", r * r * t / 2), ("Segment / 弓形面积", r * r * (t - Sin(t)) / 2));

            });

        tools.Formula("geo-annulus", "Annular ring", "圆环截面",
            "Area, both boundaries and second moment of area", "计算圆环面积、内外周长和截面惯性矩",
            Pos("Outer radius", "外半径", 8),
            NonNeg("Inner radius", "内半径", 6),
            (r, s) =>
            {
                Require(s < r, "Inner < outer / 内半径必须小于外半径");
                return Report(("Area / 面积", PI * (r - s) * (r + s)), ("Boundaries / 总周长", 2 * PI * (r + s)), ("Ix = Iy", PI * (Pow(r, 4) - Pow(s, 4)) / 4));

            });

        tools.Formula("geo-capsule", "Capsule tank", "胶囊形容器",
            "Cylinder with two hemispherical ends", "两端为半球，中间为圆柱；计算容量和表面积",
            Pos("Radius", "半径", 3),
            NonNeg("Straight length", "直筒长度", 10),
            (r, h) => Report(("Volume / 体积", PI * r * r * (h + 4 * r / 3)), ("Area / 表面积", 2 * PI * r * (h + 2 * r)), ("Length / 总长", h + 2 * r)));

        tools.Formula("geo-box", "Rectangular prism", "长方体",
            "Volume, surface area, edge sum and space diagonal", "计算体积、表面积、棱长总和与空间对角线",
            Pos("Width", "宽", 3),
            Pos("Height", "高", 4),
            Pos("Length", "长", 12),
            (w, h, l) => Report(("Volume / 体积", w * h * l), ("Area / 表面积", 2 * (w * h + w * l + h * l)), ("Edges / 棱长总和", 4 * (w + h + l)), ("Diagonal / 对角线", Sqrt(w * w + h * h + l * l))));

        tools.Formula("geo-cone", "Right circular cone", "直圆锥",
            "Slant height, cone development and volume", "求母线、展开扇形角和体积",
            Pos("Radius", "底面半径", 3),
            Pos("Height", "高", 4),
            (r, h) =>
            {
                var l = Sqrt(r * r + h * h);
                return Report(("Slant / 母线", l), ("Angle / 展开角 (°)", 360 * r / l), ("Area / 表面积", PI * r * (l + r)), ("Volume / 体积", PI * r * r * h / 3));

            });

        tools.Formula("geo-spherical-cap", "Spherical cap", "球冠与球缺",
            "Find the curved surface, base and volume", "由球半径和截高求曲面面积、底面半径与球缺体积",
            Pos("Sphere radius", "球半径", 5),
            NonNeg("Cap height", "截高", 2),
            (r, h) =>
            {
                Require(h <= 2 * r, "Height ≤ diameter / 截高不得超过直径");
                return Report(("Volume / 体积", PI * h * h * (r - h / 3)), ("Area / 曲面面积", 2 * PI * r * h), ("Base radius / 底半径", Sqrt(h * (2 * r - h))));

            });

        tools.Formula("geo-pyramid", "Rectangular pyramid", "直四棱锥",
            "Net dimensions, lateral area and volume", "由矩形底面计算两种斜高、侧面积和体积",
            Pos("Length", "底长", 8),
            Pos("Width", "底宽", 6),
            Pos("Height", "垂直高度", 4),
            (a, b, h) =>
            {
                var u = Sqrt(h * h + b * b / 4);
                var v = Sqrt(h * h + a * a / 4);
                return Report(("Slant A / 斜高 A", u), ("Slant B / 斜高 B", v), ("Lateral area / 侧面积", a * u + b * v), ("Volume / 体积", a * b * h / 3));

            });

        tools.Formula("geo-ellipsoid", "Ellipsoid", "椭球体",
            "Volume, projected areas and equivalent sphere", "体积、三个主投影面积及等体积球半径",
            Pos("Semi-axis X", "X 半轴", 3),
            Pos("Semi-axis Y", "Y 半轴", 4),
            Pos("Semi-axis Z", "Z 半轴", 5),
            (a, b, c) => Report(("Volume / 体积", 4 * PI * a * b * c / 3), ("XY", PI * a * b), ("YZ", PI * b * c), ("XZ", PI * a * c), ("Equivalent radius / 等体积半径", Cbrt(a * b * c))));

        tools.Formula("geo-disk-intersection", "Overlapping disks", "双圆交叠",
            "Common and union areas including containment", "计算两个圆的交集和并集面积，包含内含情况",
            Pos("Radius A", "半径 A", 5),
            Pos("Radius B", "半径 B", 3),
            NonNeg("Center distance", "圆心距", 5),
            (r, s, d) => DiskOverlap(r, s, d));

        tools.Formula("geo-circumcenter", "Circle through 3 points", "三点定圆",
            "Find the circumcenter and radius", "求过三个不共线点的圆心与半径",
            Real("Ax", "点 A 横坐标", 0),
            Real("Ay", "点 A 纵坐标", 0),
            Real("Bx", "点 B 横坐标", 4),
            Real("By", "点 B 纵坐标", 0),
            Real("Cx", "点 C 横坐标", 0),
            Real("Cy", "点 C 纵坐标", 3),
            (ax, ay, bx, by, cx, cy) => Circumcircle(ax, ay, bx - ax, by - ay, cx - ax, cy - ay));

        tools.Formula("geo-reflection", "Reflect across a line", "点关于直线对称",
            "Mirror a point across Ax + By + C = 0", "求点关于直线的镜像和垂足",
            Real("X", "X 坐标", 3),
            Real("Y", "Y 坐标", 2),
            Real("A", "系数 A", 1),
            Real("B", "系数 B", 0),
            Real("C", "常数 C", 0),
            (x, y, a, b, c) =>
            {
                Require(a != 0 || b != 0, "Invalid line / 直线系数无效");
                var k = (a * x + b * y + c) / (a * a + b * b);
                return Report(("X′", x - 2 * a * k), ("Y′", y - 2 * b * k), ("Foot / 垂足 X", x - a * k), ("Foot / 垂足 Y", y - b * k));

            });

        tools.Formula("geo-rotate", "Rotate about a pivot", "绕点旋转",
            "Rotate counterclockwise in Cartesian coordinates", "笛卡尔坐标系下绕任意中心逆时针旋转",
            Real("X", "原点横坐标", 1),
            Real("Y", "原点纵坐标", 0),
            Real("Pivot X", "旋转中心 X", 0),
            Real("Pivot Y", "旋转中心 Y", 0),
            Real("Angle (°)", "角度 (°)", 90),
            (x, y, cx, cy, a) => Report(("X′", cx + (x - cx) * Cos(Rad(a)) - (y - cy) * Sin(Rad(a))), ("Y′", cy + (x - cx) * Sin(Rad(a)) + (y - cy) * Cos(Rad(a)))));

        tools.Text("geo-polygon-centroid", "Polygon by vertices", "多边形顶点分析",
            "Simple polygon area, perimeter, centroid and winding; x,y per line", "输入简单多边形顶点，每行 x,y；求周长、面积、重心和绕序",
            "0,0\n4,0\n4,3\n0,3",
            Polygon);

        tools.Text("geo-hull", "Convex hull", "二维凸包",
            "Smallest convex boundary around a point cloud, x,y per line", "每行输入 x,y，按顺序列出最小凸边界的顶点",
            "0,0\n2,2\n1,1\n0,2\n2,0",
            Hull);

        tools.Text("geo-segments", "Segment intersection", "线段相交",
            "Two endpoint pairs per line: x1 y1 x2 y2", "每行一条线段的两端坐标，检测交点或共线重叠",
            "0 0 4 4\n0 4 4 0",
            Intersection);

        tools.Formula("geo-great-circle", "Great-circle route", "球面最短航线",
            "Spherical distance and initial compass bearing", "根据经纬度估算球面距离与初始方位角",
            Real("Latitude A", "纬度 A", 31.23, -90, 90),
            Real("Longitude A", "经度 A", 121.47, -180, 180),
            Real("Latitude B", "纬度 B", 35.68, -90, 90),
            Real("Longitude B", "经度 B", 139.69, -180, 180),
            (lat, lon, lat2, lon2) => Route(Rad(lat), Rad(lon2 - lon), Rad(lat2)));

        tools.Formula("geo-mercator", "Web Mercator tile", "地图瓦片定位",
            "Find XYZ tile, pixel and geographic center at zoom", "按坐标与缩放级别定位 XYZ 瓦片、像素及瓦片中心",
            Real("Latitude", "纬度", 31.23, -85.05112877, 85.05112877),
            Real("Longitude", "经度", 121.47, -180, 180),
            Whole("Zoom", "缩放", 12, 0, 24),
            (lat, lon, z) => Tile(lat, lon, z));

        tools.Pair("geo-bezier", "Cubic Bézier sampler", "三次贝塞尔曲线",
            "Four x,y control points, one per line; sample and measure", "每行输入一个控制点，共四个；采样坐标并估算弧长",
            "0,0\n0,1\n1,1\n1,0", "Segments", "分段数", "16",
            Bezier);

        tools.Formula("geo-tangent", "Tangents from a point", "圆外点切线",
            "Find both points of tangency to a circle at origin", "圆心位于原点，由外点求两个切点和切线长",
            Real("Point X", "外点 X", 5),
            Real("Point Y", "外点 Y", 0),
            Pos("Radius", "半径", 3),
            (x, y, r) =>
            {
                var d = x * x + y * y;
                Require(d >= r * r, "Point inside circle / 点在圆内");
                var t = Sqrt(d - r * r);
                return Report(("Length / 切线长", t), ("X₁", r * (r * x - t * y) / d), ("Y₁", r * (r * y + t * x) / d), ("X₂", r * (r * x + t * y) / d), ("Y₂", r * (r * y - t * x) / d));

            });

        tools.Formula("geo-polar", "Polar coordinates", "极坐标分析",
            "Radius, azimuth and normalized direction vector", "由平面坐标求极径、极角与单位方向向量",
            Real("X", "X 坐标", 3),
            Real("Y", "Y 坐标", 4),
            (x, y) =>
            {
                var r = double.Hypot(x, y);
                Require(r > 0, "Origin has no angle / 原点极角未定义");
                return Report(("r", r), ("θ (°)", (360 + Deg(Atan2(y, x))) % 360), ("ux", x / r), ("uy", y / r));

            });
    }

    private static string DiskOverlap(double r, double s, double d)
    {
        double Area(double a, double b)
        {
            var angle = 2 * Acos(Clamp((a * a + d * d - b * b) / (2 * a * d), -1, 1));
            return a * a * (angle - Sin(angle)) / 2;
        }
        double common = d >= r + s ? 0 : d <= Abs(r - s) ? PI * Pow(Min(r, s), 2) : Area(r, s) + Area(s, r);
        return Report(("Intersection / 交集", common), ("Union / 并集", PI * (r * r + s * s) - common));
    }

    private static string Circumcircle(double x, double y, double a, double b, double c, double d)
    {
        var det = 2 * (a * d - b * c);
        Require(det != 0, "Collinear points / 三点共线");
        double u = ((a * a + b * b) * d - (c * c + d * d) * b) / det, v = ((c * c + d * d) * a - (a * a + b * b) * c) / det;
        return Report(("X", u + x), ("Y", v + y), ("r", double.Hypot(u, v)));
    }

    private readonly record struct Point(double X, double Y)
    {
        public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
        public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
        public static Point operator *(Point a, double t) => new(a.X * t, a.Y * t);
        public double Cross(Point b) => X * b.Y - Y * b.X;
        public double Length => double.Hypot(X, Y);
        public override string ToString() => $"{N(X)}, {N(Y)}";
    }

    private static Point[] Points(string s) => Rows(s).Select(line =>
    {
        var p = Numbers(line, 2, 2);
        return new Point(p[0], p[1]);
    }).ToArray();

    private static string Polygon(string input)
    {
        var p = Points(input);
        // The signed double area weights the centroid, independent of vertex winding.
        // 有向二倍面积用作重心权重，顺时针与逆时针输入都适用。
        double area = 0, length = 0;
        var center = new Point(0, 0);
        for (int i = 0; i < p.Length; i++)
        {
            var a = p[i];
            var b = p[(i + 1) % p.Length];
            area += a.Cross(b);
            length += (a - b).Length;
            center += (a + b) * a.Cross(b);
        }
        Require(area != 0, "Degenerate polygon / 多边形退化");
        return Report(("Area / 面积", Abs(area) / 2), ("Perimeter / 周长", length)) +
            $"\nCentroid / 重心: {center * (1 / (3 * area))}\n" + (area > 0 ? "CCW / 逆时针" : "CW / 顺时针");
    }

    private static string Hull(string input)
    {
        var p = Points(input).Distinct().OrderBy(t => t.X).ThenBy(t => t.Y).ToArray();
        if (p.Length < 3) return Lines(p.Select(t => t.ToString()));
        // Monotone chain: collinear interior points are not boundary corners.
        // 单调链算法中，共线边的中间点不计为凸包顶点。
        static List<Point> Chain(IEnumerable<Point> points)
        {
            var result = new List<Point>();
            foreach (var p in points)
            {
                while (result.Count > 1 && (result[^1] - result[^2]).Cross(p - result[^1]) <= 0)
                    result.RemoveAt(result.Count - 1);
                result.Add(p);
            }
            result.RemoveAt(result.Count - 1);
            return result;
        }
        return Lines(Chain(p).Concat(Chain(p.Reverse())).Select(t => t.ToString()));
    }

    // A zero cross product needs a separate collinearity test, not division by a tiny denominator.
    // 叉积为零时须另行检查共线重叠，不能直接求交点参数。
    private static string Intersection(string input)
    {
        var a = Numbers(input, 8, 8);
        Point p = new(a[0], a[1]), r = new Point(a[2], a[3]) - p;
        Point q = new(a[4], a[5]), s = new Point(a[6], a[7]) - q;
        Require(r.Length > 0 && s.Length > 0, "Zero length / 线段长度不能为零");
        const string none = "Disjoint / 不相交";
        var d = r.Cross(s);
        if (d == 0)
        {
            if ((q - p).Cross(r) != 0) return none;
            double T(Point x) => r.X != 0 ? (x.X - p.X) / r.X : (x.Y - p.Y) / r.Y;
            var start = Max(0, Min(T(q), T(q + s)));
            var end = Min(1, Max(T(q), T(q + s)));
            return start > end ? none : start == end ? (p + r * start).ToString() : $"{p + r * start} → {p + r * end}";
        }
        double t = (q - p).Cross(s) / d, u = (q - p).Cross(r) / d;
        return t >= 0 && t <= 1 && u >= 0 && u <= 1 ? (p + r * t).ToString() : none;
    }

    // Clamp the haversine to absorb rounding near antipodal points; the bearing there is undefined.
    // 在对跖点附近夹紧半正矢以消除舍入误差；此时初始方位没有唯一定义。
    private static string Route(double a, double d, double b)
    {
        var h = Pow(Sin((a - b) / 2), 2) + Cos(a) * Cos(b) * Pow(Sin(d / 2), 2);
        var distance = 2 * 6371.0088 * Asin(Sqrt(Clamp(h, 0, 1)));
        var y = Sin(d) * Cos(b);
        var x = Cos(a) * Sin(b) - Sin(a) * Cos(b) * Cos(d);
        return $"km: {N(distance)}\nBearing / 方位 (°): " + (double.Hypot(x, y) < 1e-14 ? "—" : N((Deg(Atan2(y, x)) + 360) % 360));
    }

    private static string Tile(double lat, double lon, double z)
    {
        var n = Pow(2, z);
        var x = (lon + 180) % 360 / 360 * n;
        var y = (1 - Asinh(Tan(Rad(lat))) / PI) / 2 * n;
        return $"XYZ: {Floor(x)}/{Floor(y)}/{z}\nPixel / 像素: {Floor(x % 1 * 256)}, {Floor(y % 1 * 256)}\n" +
            $"Center / 中心: {N(Deg(Atan(Sinh(PI * (1 - 2 * (Floor(y) + .5) / n)))))}, {N((Floor(x) + .5) / n * 360 - 180)}";
    }

    private static string Bezier(string text, string count)
    {
        var p = Points(text);
        Require(p.Length == 4, "Need 4 points / 需要四个控制点");
        var steps = Int(count, 2, 1000);
        double length = 0;
        var last = p[0];
        var output = new List<string>();
        for (int i = 0; i <= steps; i++)
        {
            double t = (double)i / steps, u = 1 - t;
            var current = p[0] * (u * u * u) + p[1] * (3 * t * u * u) + p[2] * (3 * u * t * t) + p[3] * (t * t * t);
            length += (current - last).Length;
            last = current;
            output.Add(current.ToString());
        }
        return $"Length ≈ {N(length)}\n" + Lines(output);
    }
}
