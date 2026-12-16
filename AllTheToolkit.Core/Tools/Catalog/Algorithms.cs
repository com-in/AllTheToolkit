using System.Numerics;
using System.Text;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Small bounded solvers return a witness (path, assignment or schedule) as well as the score.
// 限制输入规模的求解器同时返回评分与对应的路径、分配或计划。
internal static class Algorithms
{
    public static void Register(ToolSet tools)
    {
        tools.Pair("algo-path", "Shortest weighted path", "带权最短路径",
            "Dijkstra on directed edges: from to nonnegative-cost", "按每行 起点 终点 非负权重 输入有向边",
            "A B 5\nA C 1\nC B 2\nB D 4", "Start end", "起点 终点", "A D",
            Shortest);

        tools.Text("algo-mst", "Minimum spanning tree", "最小生成树",
            "Connect an undirected weighted graph using minimum total cost", "输入每行 两端点 权重，求连通所有节点的最低总成本",
            "A B 3\nB C 1\nC A 2\nC D 4",
            Spanning);

        tools.Text("algo-scc", "Strongly connected components", "强连通分量",
            "Find mutually reachable groups in directed vertex pairs", "每行输入一对有向节点，列出相互可达的分组",
            "A B\nB C\nC A\nC D",
            Strong);

        tools.Text("algo-order", "Dependency layers", "依赖分层",
            "Group tasks that can start together; list blocked tasks on cycles", "每行输入 前置任务 后续任务，按可并行执行的层次分组，报告阻塞项",
            "prep build\nbuild test\nbuild docs\ntest release\ndocs release",
            Layers);

        tools.Text("algo-matching", "Maximum pair matching", "最大二分匹配",
            "Maximize disjoint assignments from allowed left-right pairs", "按每行一个允许配对，找出互不冲突的最大分配",
            "A 1\nA 2\nB 1\nC 2\nC 3",
            Matching);

        tools.Text("algo-critical", "Critical path schedule", "关键路径排程",
            "One task per line: name duration and optional prerequisites", "每行输入任务名、工时及可选前置任务，求项目工期和关键路径",
            "A 2\nB 4 A\nC 3 A\nD 1 B C",
            Critical);

        tools.Text("algo-euler", "Euler walk", "欧拉通路",
            "Find a walk using each undirected edge exactly once", "每行两个端点，寻找恰好经过每条无向边一次的通路",
            "A B\nB C\nC A\nA D",
            Euler);

        tools.Text("algo-grid", "Grid route solver", "网格寻路",
            "Find a four-neighbor route from S to E through dots; # denotes a wall", "在点号表示的空地中从 S 到 E 四向寻路，# 表示墙",
            "S..#.\n.#.#.\n.#..E",
            Grid);

        tools.Text("algo-lis", "Increasing subsequence", "最长递增子序列",
            "Recover one longest strictly increasing subsequence without reordering", "不改变原顺序，找出一条最长严格递增子序列",
            "3 1 5 2 6 4 9",
            Increasing);

        tools.Text("algo-kadane", "Maximum sum interval", "最大和连续区间",
            "Locate a nonempty contiguous range of maximum sum", "求和最大的非空连续段及其起止位置",
            "-2 3 -1 4 -7 2",
            BestRange);

        tools.Pair("algo-knapsack", "0/1 knapsack", "零一背包",
            "Pick each named item at most once; enter name weight value", "每行输入 名称 重量 价值，每件最多选一次",
            "A 3 4\nB 4 5\nC 2 3", "Integer capacity", "整数容量", "6",
            Pack);

        tools.Text("algo-weighted-time", "Weighted interval selection", "带权区间选择",
            "Choose nonoverlapping events for maximum value: name start end value", "每行输入 名称 开始 结束 价值，求互不重叠的最高总价值",
            "A 0 3 4\nB 1 5 7\nC 3 6 5",
            Events);

        tools.Text("algo-rooms", "Minimum meeting rooms", "最少会议室分配",
            "Assign named meetings to rooms, reusing rooms at exact end times", "每行输入 名称 起始时间 结束时间，结束时刻即能复用",
            "A 9 11\nB 10 11.5\nC 11 12",
            Rooms);

        tools.Text("algo-chain", "Matrix chain ordering", "矩阵链最优顺序",
            "Minimize scalar products using matrix dimensions d₀ d₁ … dₙ", "连续输入矩阵链维度，求标量乘法最少的括号顺序",
            "30 35 15 5 10 20 25",
            Chain);

        tools.Text("algo-huffman", "Huffman codebook", "哈夫曼编码表",
            "Construct a prefix code from Unicode symbol frequencies and report bit cost", "按 Unicode 码位频率生成前缀码并计算所需比特数",
            "banana bandana",
            Huffman);

        tools.Pair("algo-stable", "Stable preference matching", "稳定偏好匹配",
            "Each line lists a participant and every preferred partner in order", "两组各自每行填写参与者及其完整的偏好顺序",
            "A X Y Z\nB X Z Y\nC Y X Z", "Receiving side preferences", "接收组偏好", "X B C A\nY A C B\nZ C A B",
            Stable);

        tools.Text("algo-runoff", "Instant runoff tally", "排序投票计票",
            "One ranking per line; show transfers and stop rather than breaking ties arbitrarily", "每行一张排序票，显示逐轮转移，淘汰同票时停止",
            "Tea Coffee Milk\nCoffee Tea Milk\nMilk Tea Coffee\nTea Coffee\nCoffee Tea",
            Runoff);

        tools.Text("algo-sudoku", "Sudoku solver", "数独求解",
            "Solve a 9×9 puzzle using zero or a dot for blanks", "每行九格，用 0 或点表示空白",
            "530070000\n600195000\n098000060\n800060003\n400803001\n700020006\n060000280\n000419005\n000080079",
            Sudoku);

        tools.Formula("algo-queens", "N-queens solver", "N 皇后求解",
            "Count valid placements and render one solution on a board up to 12×12", "统计可行摆法并展示一组布局，最大 12×12",
            Whole("Board size", "棋盘大小", 8, 1, 12),
            (n) => Queens((int)n));

        tools.Pair("algo-cycle", "Circular elimination order", "环形报数出列",
            "List removals and final survivor for a circular list and step", "每行一个名称，按指定步长循环报数并列出出列顺序",
            "A\nB\nC\nD\nE", "Count interval", "报数间隔", "3",
            Circle);
    }

    private static string[] Parts(string s, int min = 2, int max = 2)
    {
        var words = s.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Require(words.Length >= min && words.Length <= max && words.All(w => w.Length <= 80),
            $"Expected {min}–{max} short fields / 需要 {min}–{max} 个短字段");
        return words;
    }

    private static string[][] Pairs(string s) => Rows(s, 512).Select(line => Parts(line)).ToArray();
    private sealed record Edge(string A, string B, double Weight);
    private static Edge[] Edges(string s) => Rows(s, 1024).Select(line =>
    {
        var p = Parts(line, 3, 3);
        return new Edge(p[0], p[1], Scalar(p[2]));
    }).ToArray();

    // A vertex can have several queued candidates; discard any superseded distance.
    // 同一顶点可能多次进入队列，弹出时丢弃已经过期的距离。
    private static string Shortest(string s, string ends)
    {
        var p = Parts(ends);
        var edges = Edges(s);
        Require(edges.All(e => e.Weight >= 0), "Weights must be nonnegative / 权重不能为负数");
        var next = edges.ToLookup(e => e.A);
        Dictionary<string, double> dist = new() { [p[0]] = 0 };
        Dictionary<string, string> previous = [];
        PriorityQueue<string, double> queue = new();
        queue.Enqueue(p[0], 0);
        while (queue.TryDequeue(out var v, out var score))
        {
            if (score > dist[v]) continue;
            if (v == p[1]) break;
            foreach (var edge in next[v])
            {
                double d = score + edge.Weight;
                Require(double.IsFinite(d), "Cost overflow / 成本超出范围");
                if (d >= dist.GetValueOrDefault(edge.B, double.PositiveInfinity)) continue;
                dist[edge.B] = d;
                previous[edge.B] = v;
                queue.Enqueue(edge.B, d);
            }
        }
        if (!dist.TryGetValue(p[1], out var cost)) return "No path / 路径不存在";
        Stack<string> path = new();
        for (string? v = p[1]; v != null; v = previous.GetValueOrDefault(v)) path.Push(v);
        return $"Cost / 权重: {N(cost)}\n" + string.Join(" → ", path);
    }

    // Kruskal adds an edge only when its endpoints belong to different connected components.
    // 按权重依次选边，仅当两端点属于不同连通分量时才加入生成树。
    private static string Spanning(string s)
    {
        var edges = Edges(s);
        var parent = edges.SelectMany(e => new[] { e.A, e.B }).Distinct().ToDictionary(v => v);
        string Root(string v)
        {
            while (parent[v] != v) v = parent[v] = parent[parent[v]];
            return v;
        }
        List<Edge> tree = [];
        foreach (var e in edges.OrderBy(e => e.Weight))
        {
            string x = Root(e.A), y = Root(e.B);
            if (x == y) continue;
            parent[y] = x; tree.Add(e);
        }
        Require(tree.Count == parent.Count - 1, "Graph is disconnected / 图不连通");
        return $"Cost / 总成本: {N(tree.Sum(e => e.Weight))}\n" + Lines(tree.Select(e => $"{e.A} — {e.B}: {N(e.Weight)}"));
    }

    // Visit the transpose in reverse finishing order to isolate one component per traversal.
    // 按首次搜索完成时间的逆序遍历反向图，每次提取一个强连通分量。
    private static string Strong(string s)
    {
        var edges = Pairs(s);
        var forward = edges.ToLookup(e => e[0], e => e[1]); var reverse = edges.ToLookup(e => e[1], e => e[0]);
        HashSet<string> seen = [];
        Stack<string> order = new();
        void Visit(string vertex)
        {
            if (!seen.Add(vertex)) return;
            foreach (var v in forward[vertex]) Visit(v);
            order.Push(vertex);
        }
        foreach (string v in edges.SelectMany(x => x)) Visit(v);
        seen.Clear();
        List<string> result = [];
        void Collect(string vertex, List<string> group)
        {
            if (!seen.Add(vertex)) return;
            group.Add(vertex);
            foreach (var v in reverse[vertex]) Collect(v, group);
        }
        while (order.TryPop(out var vertex))
        {
            List<string> group = [];
            Collect(vertex, group);
            if (group.Count > 0) result.Add(string.Join(", ", group));
        }
        return $"Groups / 分量: {result.Count}\n" + Lines(result);
    }

    private static string Layers(string s)
    {
        var edges = Pairs(s);
        var next = edges.ToLookup(e => e[0], e => e[1]);
        var incoming = edges.SelectMany(x => x).Distinct().ToDictionary(v => v, _ => 0);
        foreach (var e in edges) incoming[e[1]]++;
        List<string> result = [];
        while (incoming.Count > 0)
        {
            var ready = incoming.Where(p => p.Value == 0).Select(p => p.Key).ToArray();
            if (ready.Length == 0)
            {
                result.Add("Cycle or blocked / 成环或被阻塞: " + string.Join(", ", incoming.Keys));
                break;
            }
            result.Add($"{result.Count + 1}: " + string.Join(", ", ready));
            foreach (var v in ready)
            {
                incoming.Remove(v);
                foreach (var w in next[v]) incoming[w]--;
            }
        }
        return Lines(result);
    }

    // An augmenting path may reroute an earlier assignment to free a compatible partner.
    // 增广路可以调整之前的配对，从而腾出兼容的搭档。
    private static string Matching(string s)
    {
        var choices = Pairs(s).ToLookup(p => p[0], p => p[1]);
        Dictionary<string, string> partner = [];
        bool Augment(string x, HashSet<string> seen)
        {
            foreach (var y in choices[x])
            {
                if (!seen.Add(y)) continue;
                if (partner.TryGetValue(y, out var other) && !Augment(other, seen)) continue;
                partner[y] = x;
                return true;
            }
            return false;
        }
        foreach (var side in choices) Augment(side.Key, []);
        return $"Pairs / 配对数: {partner.Count}\n" + Lines(partner.Select(p => $"{p.Value} ↔ {p.Key}"));
    }

    private static string Critical(string s)
    {
        var jobs = Rows(s, 256).Select(line => Parts(line, 2, 258)).ToDictionary(p => p[0]);
        Dictionary<string, double> finish = [];
        Dictionary<string, string?> previous = [];
        List<string> report = [];
        while (finish.Count < jobs.Count)
        {
            int count = finish.Count;
            foreach (var (key, fields) in jobs)
            {
                if (finish.ContainsKey(key) || !fields.Skip(2).All(finish.ContainsKey)) continue;
                var critical = fields.Skip(2).MaxBy(k => finish[k]);
                double start = critical == null ? 0 : finish[critical], duration = Scalar(fields[1]);
                Require(duration >= 0, "Negative duration / 工时不能为负");
                previous[key] = critical;
                finish[key] = start + duration;
                report.Add($"{key}: {N(start)} → {N(finish[key])}");
            }
            Require(count != finish.Count, "Cyclic or unknown dependency / 前置任务成环或不存在");
        }
        var last = finish.MaxBy(p => p.Value);
        Stack<string> path = new();
        for (string? k = last.Key; k != null; k = previous[k]) path.Push(k);
        return $"Duration / 工期: {N(last.Value)}\n" + string.Join(" → ", path) + "\n" + Lines(report);
    }

    // Give each edge an ID so parallel edges and self-loops are handled correctly.
    // 每条边独立编号，平行边及自环都恰好使用一次。
    private static string Euler(string s)
    {
        var edges = Pairs(s);
        Dictionary<string, Stack<(int id, string to)>> graph = [];
        for (int i = 0; i < edges.Length; i++)
        {
            var p = edges[i];
            foreach (var v in p) graph.TryAdd(v, new());
            graph[p[0]].Push((i, p[1])); graph[p[1]].Push((i, p[0]));
        }
        var odd = graph.Where(p => p.Value.Count % 2 != 0).Select(p => p.Key).ToArray();
        const string none = "No Euler walk / 不存在欧拉通路";
        if (odd.Length is not (0 or 2)) return none;
        Stack<string> route = new(), stack = new();
        stack.Push(odd.FirstOrDefault() ?? edges[0][0]);
        bool[] used = new bool[edges.Length];
        while (stack.TryPeek(out var v))
        {
            if (!graph[v].TryPop(out var arc)) route.Push(stack.Pop());
            else if (!used[arc.id]) { used[arc.id] = true; stack.Push(arc.to); }
        }
        return route.Count == edges.Length + 1 ? string.Join(" → ", route) : none;
    }

    private static string Grid(string s)
    {
        var rows = Rows(s, 128);
        int width = rows[0].Length;
        string grid = string.Concat(rows);
        Require(width <= 128 && rows.All(r => r.Length == width) && grid.All(c => "SE.#".Contains(c))
            && grid.Count(c => c == 'S') == 1 && grid.Count(c => c == 'E') == 1, "Use a rectangle with one S and one E / 需要含一个 S 和一个 E 的矩形网格");
        int start = grid.IndexOf('S'), end = grid.IndexOf('E');
        var prev = Enumerable.Repeat(-1, grid.Length).ToArray();
        Queue<int> q = new();
        q.Enqueue(start); prev[start] = start;
        while (q.TryDequeue(out int v) && v != end)
        {
            void Push(int to)
            {
                if (to < 0 || to >= grid.Length || prev[to] != -1 || grid[to] == '#') return;
                prev[to] = v; q.Enqueue(to);
            }
            if (v % width > 0) Push(v - 1);
            if (v % width < width - 1) Push(v + 1);
            Push(v - width); Push(v + width);
        }
        if (prev[end] == -1) return "No route / 不存在通路";
        char[] board = grid.ToCharArray();
        int count = 1;
        for (int v = prev[end]; v != start; v = prev[v]) { board[v] = '*'; count++; }
        return $"Steps / 步数: {count}\n" + Lines(board.Chunk(width).Select(a => new string(a)));
    }

    // Store predecessor indices as well as minimal tails to reconstruct a valid subsequence.
    // 除各长度的最小末尾值外，还要保留前驱下标以还原真实子序列。
    private static string Increasing(string s)
    {
        var a = Numbers(s); int[] tails = new int[a.Length], prev = new int[a.Length];
        int size = 0;
        for (int i = 0; i < a.Length; i++)
        {
            int lo = 0, hi = size;
            while (lo < hi)
            {
                int mid = (lo + hi) / 2;
                if (a[tails[mid]] < a[i]) lo = mid + 1; else hi = mid;
            }
            prev[i] = lo == 0 ? -1 : tails[lo - 1];
            tails[lo] = i;
            if (lo == size) size++;
        }
        Stack<string> result = new();
        for (int i = tails[size - 1]; i >= 0; i = prev[i]) result.Push(N(a[i]));
        return $"Length / 长度: {size}\n" + string.Join(" ", result);
    }

    private static string BestRange(string s)
    {
        var a = Numbers(s);
        double best = a[0], sum = a[0];
        int left = 0, right = 0, current = 0;
        for (int i = 1; i < a.Length; i++)
        {
            if (sum < 0) { sum = 0; current = i; }
            sum += a[i];
            if (sum > best) (best, left, right) = (sum, current, i);
        }
        return $"Sum / 总和: {N(best)}\nRange / 区间: {left + 1}–{right + 1}";
    }

    // Scan capacities downwards so the same item cannot be selected twice within one row.
    // 容量按降序更新，避免在同一轮内重复选中同一件物品。
    private static string Pack(string s, string capacity)
    {
        int cap = Int(capacity, 1, 5000);
        var items = Rows(s, 256).Select(line => Parts(line, 3, 3)).Select(p => (name: p[0], weight: Int(p[1], 1, 1000000), value: Scalar(p[2]))).ToArray();
        var best = new double[cap + 1];
        bool[,] take = new bool[items.Length, cap + 1];
        for (int i = 0; i < items.Length; i++)
            for (int w = cap; w >= items[i].weight; w--)
            {
                double choice = items[i].value + best[w - items[i].weight];
                if (choice <= best[w]) continue;
                best[w] = choice; take[i, w] = true;
            }
        int remaining = cap;
        Stack<string> chosen = new();
        for (int i = items.Length - 1; i >= 0; i--)
            if (take[i, remaining]) { chosen.Push(items[i].name); remaining -= items[i].weight; }
        return $"Value / 价值: {N(best[cap])}\nWeight / 重量: {cap - remaining}\n" + string.Join(", ", chosen);
    }

    private sealed record Slot(string Name, double Start, double End, double Value);
    private static IEnumerable<Slot> Slots(string s, bool weighted)
    {
        foreach (var line in Rows(s, 1024))
        {
            int count = weighted ? 4 : 3;
            var p = Parts(line, count, count);
            var item = new Slot(p[0], Scalar(p[1]), Scalar(p[2]), weighted ? Scalar(p[3]) : 0);
            Require(item.End > item.Start, "End must follow start / 结束应晚于开始");
            yield return item;
        }
    }

    private static string Events(string s)
    {
        var items = Slots(s, true).OrderBy(x => x.End).ToArray();
        double[] best = new double[items.Length + 1];
        int[] back = new int[items.Length + 1];
        for (int i = 1; i <= items.Length; i++)
        {
            var e = items[i - 1];
            int j = i - 1;
            while (j > 0 && items[j - 1].End > e.Start) j--;
            back[i] = j; best[i] = Max(best[i - 1], best[j] + e.Value);
        }
        Stack<string> selected = new();
        for (int i = items.Length; i > 0;)
        {
            if (best[i] == best[i - 1]) i--;
            else { selected.Push(items[i - 1].Name); i = back[i]; }
        }
        return $"Value / 价值: {N(best[^1])}\n" + string.Join(", ", selected);
    }

    // Reuse the earliest finishing room, opening a room only when every current room is busy.
    // 优先复用最早空出的会议室，只有全部占用时才新增会议室。
    private static string Rooms(string s)
    {
        PriorityQueue<int, double> used = new();
        List<string> result = [];
        foreach (var item in Slots(s, false).OrderBy(x => x.Start))
        {
            int room = used.TryPeek(out _, out var end) && end <= item.Start ? used.Dequeue() : used.Count + 1;
            used.Enqueue(room, item.End);
            result.Add($"{item.Name}: #{room}");
        }
        return $"Rooms / 会议室数: {used.Count}\n" + Lines(result);
    }

    private static string Chain(string s)
    {
        var d = Numbers(s, 3, 101);
        Require(d.All(n => n == Truncate(n) && n >= 1 && n <= 10000), "Integer dimensions 1–10000 / 维度须为 1–10000 的整数");
        int n = d.Length - 1;
        var cost = new double[n, n]; var split = new int[n, n];
        for (int len = 2; len <= n; len++)
            for (int i = 0; i <= n - len; i++)
            {
                int j = i + len - 1;
                cost[i, j] = double.PositiveInfinity;
                for (int k = i; k < j; k++)
                {
                    double candidate = cost[i, k] + cost[k + 1, j] + d[i] * d[k + 1] * d[j + 1];
                    if (candidate < cost[i, j]) { cost[i, j] = candidate; split[i, j] = k; }
                }
            }
        string Show(int a, int b) => a == b ? $"A{a + 1}" : $"({Show(a, split[a, b])} × {Show(split[a, b] + 1, b)})";
        return $"Products / 乘法次数: {N(cost[0, n - 1])}\n" + Show(0, n - 1);
    }

    private sealed record Branch(Rune? Symbol, Branch? Left = null, Branch? Right = null);
    // Use insertion order as a secondary priority to make equal-frequency symbols deterministic.
    // 使用入队序号打破同频并列，保证同一输入生成稳定的编码表。
    private static string Huffman(string s)
    {
        var counts = s.EnumerateRunes().CountBy(c => c).ToDictionary();
        Require(counts.Count is > 0 and <= 2048, "Use 1–2048 distinct symbols / 不同符号数量限 1–2048");
        PriorityQueue<Branch, (int weight, int id)> q = new();
        int sequence = 0;
        foreach (var (symbol, count) in counts) q.Enqueue(new Branch(symbol), (count, sequence++));
        while (q.Count > 1)
        {
            q.TryDequeue(out var left, out var a); q.TryDequeue(out var right, out var b);
            q.Enqueue(new Branch(null, left, right), (a.weight + b.weight, sequence++));
        }
        List<string> result = [];
        int total = 0;
        void Walk(Branch node, string bits)
        {
            if (node.Symbol is Rune symbol)
            {
                if (bits == "") bits = "0";
                total += counts[symbol] * bits.Length;
                result.Add($"U+{symbol.Value:X4}\t{counts[symbol]}\t{bits}");
            }
            else { Walk(node.Left!, bits + "0"); Walk(node.Right!, bits + "1"); }
        }
        Walk(q.Dequeue(), "");
        return $"Payload / 数据位数: {total} bits\n" + Lines(result);
    }

    // Only unmatched proposers enter the queue; every proposal advances its sender’s cursor.
    // 只有未配对的提议方进入队列，每次提议都会推进其偏好游标。
    private static string Stable(string a, string b)
    {
        static Dictionary<string, string[]> ReadSide(string input) => Rows(input, 128).Select(line => Parts(line, 2, 129))
            .ToDictionary(p => p[0], p => p[1..]);
        var x = ReadSide(a); var y = ReadSide(b);
        bool Valid(Dictionary<string, string[]> first, Dictionary<string, string[]> other) => first.Values.All(list =>
            list.Length == other.Count && list.Distinct().Count() == other.Count && list.All(other.ContainsKey));
        Require(x.Count == y.Count && Valid(x, y) && Valid(y, x), "Both groups need complete rankings / 两组人数须相等且偏好表完整");
        var cursor = x.Keys.ToDictionary(k => k, _ => 0);
        Dictionary<string, string> pairs = [];
        Queue<string> free = new(x.Keys);
        while (free.TryDequeue(out var p))
        {
            string r = x[p][cursor[p]++];
            if (!pairs.TryGetValue(r, out var old)) pairs[r] = p;
            else if (Array.IndexOf(y[r], p) < Array.IndexOf(y[r], old)) { pairs[r] = p; free.Enqueue(old); }
            else free.Enqueue(p);
        }
        return Lines(pairs.Select(pair => $"{pair.Value} ↔ {pair.Key}"));
    }

    private static string Runoff(string s)
    {
        var ballots = Rows(s, 1024).Select(line => Parts(line, 1, 64).Distinct().ToArray()).ToArray();
        var remaining = ballots.SelectMany(r => r).ToHashSet();
        Require(remaining.Count <= 64, "Use at most 64 candidates / 最多 64 位候选人");
        List<string> results = [];
        while (remaining.Count > 0)
        {
            var counts = remaining.ToDictionary(k => k, _ => 0);
            foreach (var ballot in ballots)
                if (ballot.FirstOrDefault(remaining.Contains) is string choice) counts[choice]++;
            results.Add($"#{results.Count + 1}: " + string.Join(", ", counts.Select(p => $"{p.Key}={p.Value}")));
            var leader = counts.MaxBy(p => p.Value);
            if (leader.Value * 2 > counts.Values.Sum()) { results.Add("Winner / 当选: " + leader.Key); break; }
            int min = counts.Values.Min();
            var last = counts.Where(p => p.Value == min).ToArray();
            if (last.Length != 1) { results.Add("Elimination tie / 末位同票"); break; }
            remaining.Remove(last[0].Key);
        }
        return Lines(results);
    }

    // Choose the most constrained cell and cap search work on the interactive UI thread.
    // 每次选候选数最少的格子，并限制搜索开销，避免阻塞实时界面。
    private static string Sudoku(string s)
    {
        var grid = Rows(s).Select(r => r.Replace('.', '0').ToCharArray()).ToArray();
        Require(grid.Length == 9 && grid.All(r => r.Length == 9 && r.All(char.IsAsciiDigit)), "Expected a 9×9 board / 需要 9×9 网格");
        int[] row = new int[9], col = new int[9], box = new int[9];
        int visits = 0;
        static int Block(int i, int j) => i / 3 * 3 + j / 3;
        void Toggle(int i, int j, int bit) { row[i] ^= bit; col[j] ^= bit; box[Block(i, j)] ^= bit; }
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 9; j++)
            {
                if (grid[i][j] == '0') continue;
                int bit = 1 << (grid[i][j] - '1');
                Require(((row[i] | col[j] | box[Block(i, j)]) & bit) == 0, "Duplicate clues / 初始数字冲突");
                Toggle(i, j, bit);
            }
        bool Search()
        {
            Require(++visits < 100000, "Search limit reached / 达到搜索上限");
            int best = 10, r = -1, c = -1, mask = 0;
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                {
                    if (grid[i][j] != '0') continue;
                    int available = 511 & ~(row[i] | col[j] | box[Block(i, j)]);
                    int count = BitOperations.PopCount((uint)available);
                    if (count == 0) return false;
                    if (count < best) (best, r, c, mask) = (count, i, j, available);
                }
            if (r < 0) return true;
            while (mask != 0)
            {
                int bit = mask & -mask; mask -= bit;
                Toggle(r, c, bit);
                grid[r][c] = (char)('1' + BitOperations.TrailingZeroCount(bit));
                if (Search()) return true;
                Toggle(r, c, bit); grid[r][c] = '0';
            }
            return false;
        }
        return Search() ? Lines(grid.Select(r => new string(r))) : "No solution / 无解";
    }

    private static string Queens(int n)
    {
        int all = (1 << n) - 1, count = 0;
        int[] cols = new int[n];
        string first = "";
        void Solve(int i, int filled, int left, int right)
        {
            if (i == n)
            {
                if (++count == 1) first = Lines(cols.Select(k => new string('.', k) + "Q" + new string('.', n - k - 1)));
                return;
            }
            int free = all & ~(filled | left | right);
            while (free != 0)
            {
                int bit = free & -free;
                free -= bit;
                cols[i] = BitOperations.TrailingZeroCount(bit);
                Solve(i + 1, filled | bit, (left | bit) << 1, (right | bit) >> 1);
            }
        }
        Solve(0, 0, 0, 0);
        return $"Solutions / 解数: {count}\n" + first;
    }

    private static string Circle(string s, string step)
    {
        var names = Rows(s).ToList();
        int k = Int(step, 1, 1000000), i = 0;
        List<string> removed = [];
        while (names.Count > 1)
        {
            i = (i + k - 1) % names.Count;
            removed.Add(names[i]); names.RemoveAt(i);
        }
        return "Remaining / 留下: " + names[0] + "\n" + string.Join(" → ", removed);
    }
}
