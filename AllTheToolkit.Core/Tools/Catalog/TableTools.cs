using Microsoft.VisualBasic.FileIO;
using System.Globalization;
using System.Text;
using System.Net;
using static AllTheToolkit.Core.Tools.Catalog.Values;
using static System.Math;

namespace AllTheToolkit.Core.Tools.Catalog;

// Header-aware CSV operations preserve quoting and column order.
// 带表头的 CSV 处理，保留引号语义和列顺序。
internal static class TableTools
{
    public static void Register(ToolSet tools)
    {
        tools.Text("table-transpose", "CSV transpose", "CSV 行列转置",
            "Swap rows and columns including the header", "含表头一起转置",
            "metric,A,B\nprice,9,5\ncount,2,3",
            s => Parse(s).Transpose());

        tools.Pair("table-dedupe", "Deduplicate by key", "按主键去重",
            "Keep the first row for each key", "每个键保留第一条记录",
            "id,name\n1,apple\n2,pear\n1,banana", "Key column", "主键列", "id",
            (s, key) => Parse(s).ByKey(key));

        tools.Pair("table-sort", "Multi-column CSV sort", "CSV 多列排序",
            "Use column names; prefix with - for descending", "按列名排序，降序在列名前加减号",
            "team,score\nA,10\nB,2\nA,80", "Sort keys", "排序列", "team,-score",
            (s, keys) => Parse(s).Sort(keys));

        tools.Pair("table-filter", "CSV row filter", "CSV 行筛选",
            "Search one column for a literal substring ignoring case", "忽略大小写，筛选包含指定文本的行",
            "city,name\nParis,Cam\nPerth,Amy", "Column=substring", "列名=关键词", "city=ari",
            (s, rule) => Parse(s).Filter(rule));

        tools.Pair("table-join", "CSV left join", "CSV 左连接",
            "Match the first columns; right keys must be unique", "用两表首列关联，右表键不能重复",
            "id,name\n1,A\n2,B", "Lookup CSV", "查询表 CSV", "id,count\n1,42\n3,88",
            (s, other) => Parse(s).Join(Parse(other)));

        tools.Pair("table-changes", "Compare keyed tables", "主键表差异",
            "Find added, removed and edited rows by unique first column", "用首列唯一键识别新增、删除和更改行",
            "id,qty\n1,9\n2,2", "Revised CSV", "修改后 CSV", "id,qty\n1,5\n3,2",
            (s, other) => Parse(s).Compare(Parse(other)));

        tools.Text("table-pivot", "CSV pivot table", "CSV 透视表",
            "Sum three columns by row key and column key", "按行、列两个键汇总第三列数值",
            "team,item,qty\nA,pen,2\nB,book,7\nA,pen,8\nA,book,5",
            s => Parse(s).Pivot());

        tools.Text("table-melt", "Unpivot CSV", "宽表转长表",
            "Keep first column and expand remaining headings into rows", "保留首列，将其余各列标题展开为记录",
            "name,Jan,Feb\nA,1,2\nB,3,4",
            s => Parse(s).Melt());

        tools.Pair("table-group", "Grouped summary", "分组汇总",
            "Count, sum, mean and range per group", "按组统计条数、合计、均值和范围",
            "type,qty\nA,8\nB,10\nA,2", "Group,value", "分组列,数值列", "type,qty",
            (s, keys) => Parse(s).Group(keys));

        tools.Pair("table-fill", "Fill down blanks", "向下填充空单元格",
            "Carry the last observed value into gaps in one column", "用该列上一条已知值填空",
            "city,item\nBerlin,A\n,B\nParis,C", "Column", "列名", "city",
            (s, key) => Parse(s).Fill(key));

        tools.Text("table-schema", "Column type profiler", "字段类型分析",
            "Infer basic data types and report nulls and cardinality", "推断列类型，统计缺失值及不同值数量",
            "item,inStock,qty\npen,true,5\npencil,false,",
            s => Parse(s).Schema());

        tools.Pair("table-running", "CSV running balance", "CSV 余额流水",
            "Accumulate one signed amount column in row order", "依行序累计带正负号的金额",
            "day,change\n1,50\n2,-25\n3,5", "Amount column", "金额列", "change",
            (s, key) => Parse(s).Running(key));

        tools.Pair("table-asof", "As-of price lookup", "按日期匹配历史价格",
            "Match transaction dates to the most recent available price; use ISO dates in the first column",
            "按交易日匹配当时最新价格，两表首列用 ISO 日期",
            "day,item\n2026-02-02,pen\n2026-02-14,pen", "Dates and prices CSV", "日期与价格 CSV",
            "date,price\n2026-02-01,8\n2026-02-10,9",
            (s, other) => Parse(s).AsOf(Parse(other)));

        tools.Pair("table-explode", "Expand list cells", "展开列表单元格",
            "Split semicolon lists in one column into rows", "按分号将列内列表拆成多行",
            "name,tags\nAda,blue;green\nChris,black", "List column", "列表列名", "tags",
            (s, key) => Parse(s).Expand(key));

        tools.Pair("table-union", "Stack unequal CSVs", "异构 CSV 合并",
            "Append a second table by matching headers; missing cells stay empty", "按列名对齐并追加第二张表，缺少的列留空",
            "id,cost\n1,20", "Second CSV", "第二张表", "name,id\nAda,2",
            (s, other) => Parse(s).Append(Parse(other)));

        tools.Text("table-html", "Accessible HTML table", "无障碍 HTML 表格",
            "Build an escaped HTML table with column headers", "输出转义文本及带作用域的表头",
            "name,note\nA,<3\nB,R&D",
            s => Parse(s).Html());

        tools.Pair("table-template", "CSV mail merge", "CSV 模板套用",
            "Replace {column} per record locally; no messages sent", "逐行替换 {列名}，只在本地生成文本",
            "name,code\nAlex,A1\nSam,B2", "Template", "模板", "Hello {name}, your code is {code}.",
            (s, t) => Parse(s).Merge(t));

        tools.Pair("table-project", "CSV column reordering", "CSV 列选取重排",
            "Select columns and set their output order", "选择多列并指定导出顺序",
            "id,name,score\n1,A,100\n2,B,90", "Ordered headers", "按顺序输入列名", "score,name",
            (s, keys) => Parse(s).Project(keys));

        tools.Pair("table-foreign", "Foreign key audit", "外键完整性检查",
            "List missing references and unused parent keys in first columns", "按两张表的首列找出孤立引用和未用主键",
            "item\nA\nA\nC", "Parent table", "主表", "item\nA\nB",
            (s, other) => Parse(s).Foreign(Parse(other)));

        tools.Pair("table-segment", "Consecutive run summary", "连续分段统计",
            "Find runs of equal adjacent values with row ranges", "统计连续相同值的起止行及长度",
            "state,s\non,1\non,2\noff,3\non,4", "Column", "列名", "state",
            (s, key) => Parse(s).Runs(key));
    }

    // Parse quoted records, including escaped quotes and embedded line breaks.
    // 按完整记录解析引号，兼容连续双引号及字段中的换行符。
    // Each operation receives a fresh table, so filling cells never changes another tool's input.
    // 每次操作独立解析表格，填充单元格不会影响其他工具的输入。
    private static Table Parse(string text)
    {
        using var input = new TextFieldParser(new StringReader(text.TrimStart('\uFEFF')))
        {
            HasFieldsEnclosedInQuotes = true,
            TrimWhiteSpace = false
        };
        input.SetDelimiters(",");
        string[] header = input.ReadFields() ?? [];
        Require(header.Length is > 0 and <= 128 && !header.Any(string.IsNullOrWhiteSpace)
            && header.Distinct().Count() == header.Length, "Use 1–128 unique headers / 表头须有 1–128 个唯一列名");
        List<string[]> data = [];
        while (!input.EndOfData)
        {
            var row = input.ReadFields()!;
            Require(row.Length == header.Length && data.Count < 4096,
                $"Check record {data.Count + 2}; limit 4096 rows / 请检查第 {data.Count + 2} 条记录，最多 4096 行数据");
            data.Add(row);
        }
        Require(data.Count > 0, "Add at least one data row / 至少需要一行数据");
        return new(header, data);
    }

    private static string Cell(string s) => s.Length == 0 || s.IndexOfAny([',', '"', '\r', '\n']) >= 0 || s != s.Trim()
        ? "\"" + s.Replace("\"", "\"\"") + "\"" : s;

    // A small input can expand quadratically when a row is repeated, so cap during output.
    // 重复行可令小输入膨胀为平方级输出，在生成期间就限制大小。
    private static string Bounded(IEnumerable<string> lines)
    {
        StringBuilder sb = new();
        foreach (var line in lines)
        {
            Require(sb.Length + line.Length < 500_000, "Result too large / 结果过大");
            if (sb.Length != 0) sb.AppendLine();
            sb.Append(line);
        }
        return sb.ToString();
    }

    private static string Csv(string[] header, IEnumerable<string[]> rows) =>
        Bounded(rows.Prepend(header).Select(row => string.Join(',', row.Select(Cell))));

    private sealed class Table(string[] header, List<string[]> rows)
    {
        private string[] Header => header;
        private List<string[]> Data => rows;
        private int Col(string name)
        {
            int index = Array.IndexOf(header, name.Trim());
            Require(index >= 0, $"Unknown column / 列不存在: {name}");
            return index;
        }

        private void Unique() => Require(rows.DistinctBy(x => x[0]).Count() == rows.Count,
            "Expected unique first column / 首列必须唯一");
        private static bool Numeric(string value) =>
            double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double n) && double.IsFinite(n);
        public string Transpose() => Bounded(header.Select((h, i) => string.Join(',', rows.Select(r => Cell(r[i])).Prepend(Cell(h)))));
        public string ByKey(string key)
        {
            int k = Col(key);
            return Csv(header, rows.DistinctBy(r => r[k]));
        }
        public string Sort(string keys)
        {
            string[] rules = keys.Split(',', StringSplitOptions.TrimEntries);
            Require(rules.Length <= 16, "At most 16 sort keys / 最多 16 个排序键");
            IOrderedEnumerable<string[]> sorted = rows.OrderBy(_ => 0);
            foreach (string rule in rules)
            {
                bool desc = rule.StartsWith('-');
                int k = Col(desc ? rule[1..] : rule);
                if (rows.All(r => Numeric(r[k])))
                    sorted = desc ? sorted.ThenByDescending(r => Scalar(r[k])) : sorted.ThenBy(r => Scalar(r[k]));
                else sorted = desc ? sorted.ThenByDescending(r => r[k], StringComparer.Ordinal)
                    : sorted.ThenBy(r => r[k], StringComparer.Ordinal);
            }
            return Csv(header, sorted);
        }
        public string Filter(string rule)
        {
            string[] parts = rule.Split('=', 2);
            Require(parts.Length == 2, "Use column=keyword / 请使用 列名=关键词");
            int k = Col(parts[0]);
            return Csv(header, rows.Where(r => r[k].Contains(parts[1], StringComparison.OrdinalIgnoreCase)));
        }
        public string Join(Table other)
        {
            other.Unique();
            var index = other.Data.ToDictionary(r => r[0]);
            var blank = Enumerable.Repeat("", other.Header.Length - 1);
            return Csv([.. header, .. other.Header.Skip(1).Select(h => "right." + h)],
                rows.Select(r => r.Concat(index.TryGetValue(r[0], out var match) ? match.Skip(1) : blank).ToArray()));
        }
        public string Compare(Table other)
        {
            Unique();
            other.Unique();
            Require(header.SequenceEqual(other.Header), "Headers must match / 两表的表头须一致");
            var old = rows.ToDictionary(r => r[0]);
            var current = other.Data.ToDictionary(r => r[0]);
            List<string[]> changes = [];
            foreach (var row in rows)
            {
                if (!current.TryGetValue(row[0], out var next)) changes.Add(["removed", .. row]);
                else if (!row.SequenceEqual(next))
                {
                    changes.Add(["before", .. row]);
                    changes.Add(["after", .. next]);
                }
            }
            changes.AddRange(other.Data.Where(r => !old.ContainsKey(r[0])).Select(r => r.Prepend("added").ToArray()));
            return Csv(["change", .. header], changes);
        }
        public string Pivot()
        {
            Require(header.Length == 3, "Need three columns / 需要三列");
            var cols = rows.Select(r => r[1]).Distinct().ToArray();
            Require(cols.Length <= 128, "Too many output columns / 透视结果超过 128 列");
            var sums = rows.GroupBy(r => (r[0], r[1])).ToDictionary(g => g.Key, g => g.Sum(r => Scalar(r[2])));
            return Csv([header[0], .. cols], rows.Select(r => r[0]).Distinct().Select(k =>
                cols.Select(c => N(sums.GetValueOrDefault((k, c)))).Prepend(k).ToArray()));
        }
        public string Melt()
        {
            Require(header.Length > 1, "Need at least two columns / 至少需要两列");
            return Csv([header[0], "field", "value"], rows.SelectMany(r => header.Skip(1).Select((h, i) => new[] { r[0], h, r[i + 1] })));
        }
        public string Group(string keys)
        {
            var cols = keys.Split(',');
            Require(cols.Length == 2, "Use group,value / 请填写分组列和数值列");
            int k = Col(cols[0]), v = Col(cols[1]);
            return Csv([header[k], "count", "sum", "mean", "min", "max"], rows.GroupBy(r => r[k]).Select(g =>
            {
                var x = g.Select(r => Scalar(r[v])).ToArray();
                return new[] { g.Key, N(x.Length), N(x.Sum()), N(x.Average()), N(x.Min()), N(x.Max()) };
            }));
        }
        public string Fill(string key)
        {
            int k = Col(key);
            string last = "";
            foreach (var row in rows)
                if (string.IsNullOrWhiteSpace(row[k])) row[k] = last;
                else last = row[k];
            return Csv(header, rows);
        }
        public string Schema() => Csv(["name", "type", "empty", "distinct"], header.Select((name, i) =>
        {
            var x = rows.Select(r => r[i]).Where(v => !string.IsNullOrWhiteSpace(v)).ToArray();
            string type = x.Length == 0 ? "empty" : x.All(Numeric) ? "number" : x.All(v => bool.TryParse(v, out _)) ? "boolean"
                : x.All(v => DateOnly.TryParseExact(v, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)) ? "date" : "text";
            return new[] { name, type, N(rows.Count - x.Length), N(x.Distinct().Count()) };
        }));
        public string Running(string key)
        {
            int k = Col(key);
            decimal total = 0;
            return Csv([.. header, "balance"], rows.Select(r => r.Append((total += decimal.Parse(r[k], NumberStyles.Float, CultureInfo.InvariantCulture))
                .ToString(CultureInfo.InvariantCulture)).ToArray()));
        }
        // Binary search avoids matching a historical record to a future price.
        // 二分查找只取交易日及之前的价格，不使用未来数据。
        public string AsOf(Table history)
        {
            static DateOnly Day(string date) =>
                DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            Require(history.Header.Length == 2, "Use date,price / 请提供日期、价格两列");
            history.Unique();
            var sorted = history.Data.Select(r => (day: Day(r[0]), price: r[1])).OrderBy(p => p.day).ToArray();
            var dates = sorted.Select(p => p.day).ToArray();
            return Csv([.. header, "effective_date", "price"], rows.Select(r =>
            {
                int index = Array.BinarySearch(dates, Day(r[0]));
                if (index < 0) index = ~index - 1;
                return index < 0 ? r.Concat(["", ""]).ToArray()
                    : r.Concat([dates[index].ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), sorted[index].price]).ToArray();
            }));
        }
        public string Expand(string key)
        {
            int k = Col(key);
            return Csv(header, rows.SelectMany(r => r[k].Split(';', StringSplitOptions.TrimEntries).Select(value =>
            {
                var result = (string[])r.Clone();
                result[k] = value;
                return result;
            })));
        }
        public string Append(Table other)
        {
            var all = header.Union(other.Header).ToArray();
            IEnumerable<string[]> ProjectRows(Table t)
            {
                var indices = all.Select(h => Array.IndexOf(t.Header, h)).ToArray();
                return t.Data.Select(r => indices.Select(i => i < 0 ? "" : r[i]).ToArray());
            }
            return Csv(all, ProjectRows(this).Concat(ProjectRows(other)));
        }
        public string Html()
        {
            static string HtmlRow(string[] cells, bool headings = false) =>
                "<tr>" + string.Concat(cells.Select(x => headings ? "<th scope=\"col\">" + WebUtility.HtmlEncode(x) + "</th>" :
                    "<td>" + WebUtility.HtmlEncode(x) + "</td>")) + "</tr>";
            return "<table><thead>" + HtmlRow(header, true) + "</thead><tbody>\n" + Bounded(rows.Select(r => HtmlRow(r))) + "\n</tbody></table>";
        }
        public string Merge(string template)
        {
            // Tokenize once so inserted values cannot be interpreted as more placeholders.
            // 只拆解一次模板，防止替换后的值被再次当成占位符。
            List<(string text, int index)> parts = [];
            int start = 0;
            while (template.IndexOf('{', start) is int open && open >= 0)
            {
                int end = template.IndexOf('}', open);
                Require(end > open, "Unclosed placeholder / 占位符缺少右括号");
                parts.Add((template[start..open], Col(template[(open + 1)..end])));
                start = end + 1;
            }
            Require(parts.Count is > 0 and <= 128, "Use 1–128 placeholders / 请使用 1–128 个占位符");
            return Bounded(rows.Select(r => string.Concat(parts.Select(p => p.text + r[p.index])) + template[start..]));
        }
        public string Project(string keys)
        {
            int[] indices = keys.Split(',').Select(Col).Distinct().ToArray();
            return Csv(indices.Select(i => header[i]).ToArray(), rows.Select(r => indices.Select(i => r[i]).ToArray()));
        }
        public string Foreign(Table parent)
        {
            parent.Unique();
            var keys = rows.Select(r => r[0]).ToHashSet();
            var parents = parent.Data.Select(r => r[0]).ToHashSet();
            return Csv(["issue", "key"], keys.Except(parents).Select(k => new[] { "missing", k })
                .Concat(parents.Except(keys).Select(k => new[] { "unused", k })));
        }
        public string Runs(string key)
        {
            int k = Col(key);
            List<string[]> result = [];
            for (int start = 0; start < rows.Count;)
            {
                int end = start + 1;
                while (end < rows.Count && rows[start][k] == rows[end][k]) end++;
                result.Add([rows[start][k], N(start + 1), N(end), N(end - start)]);
                start = end;
            }
            return Csv([key, "start", "end", "count"], result);
        }
    }
}
