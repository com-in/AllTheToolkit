using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace AllTheToolkit.Core.Tools.Documents;

/// <summary>
/// Converts between CSV and JSON arrays of objects.
/// 在 CSV 与 JSON 对象数组之间互转。
/// </summary>
public static class CsvJsonConverter
{
    public static string CsvToJson(string csv, char delimiter = ',')
    {
        var rows = ParseCsv(csv ?? "", delimiter);
        if (rows.Count == 0)
            return "[]";

        var headers = rows[0];
        var list = new List<Dictionary<string, string>>();

        for (int r = 1; r < rows.Count; r++)
        {
            var row = rows[r];
            var obj = new Dictionary<string, string>();
            for (int c = 0; c < headers.Count; c++)
            {
                string key = string.IsNullOrEmpty(headers[c]) ? $"Column{c + 1}" : headers[c];
                obj[key] = c < row.Count ? row[c] : "";
            }
            list.Add(obj);
        }

        return JsonSerializer.Serialize(list, new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        });
    }

    public static string JsonToCsv(string json, char delimiter = ',')
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.ValueKind != JsonValueKind.Array)
            throw new FormatException("JSON root must be an array of objects.");

        var headers = new List<string>();
        var headerSet = new HashSet<string>(StringComparer.Ordinal);
        var rows = new List<Dictionary<string, string>>();

        foreach (var item in doc.RootElement.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.Object)
                throw new FormatException("Every item in the JSON array must be an object.");

            var dict = new Dictionary<string, string>();
            foreach (var prop in item.EnumerateObject())
            {
                if (headerSet.Add(prop.Name))
                    headers.Add(prop.Name);

                dict[prop.Name] = prop.Value.ValueKind == JsonValueKind.String
                    ? prop.Value.GetString() ?? ""
                    : prop.Value.GetRawText();
            }
            rows.Add(dict);
        }

        if (headers.Count == 0)
            return "";

        var sb = new StringBuilder();
        sb.AppendLine(string.Join(delimiter, headers.Select(h => EscapeCsv(h, delimiter))));

        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(delimiter, headers.Select(h =>
                EscapeCsv(row.TryGetValue(h, out var v) ? v : "", delimiter))));
        }

        return sb.ToString().TrimEnd();
    }

    private static string EscapeCsv(string field, char delimiter)
    {
        if (field.Contains(delimiter) || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        return field;
    }

    private static List<List<string>> ParseCsv(string text, char delimiter)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var cell = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    cell.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == delimiter)
                {
                    row.Add(cell.ToString());
                    cell.Clear();
                }
                else if (c == '\r' || c == '\n')
                {
                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;

                    row.Add(cell.ToString());
                    cell.Clear();
                    if (row.Any(s => s.Length > 0))
                        rows.Add(row);
                    row = new List<string>();
                }
                else
                {
                    cell.Append(c);
                }
            }
        }

        if (cell.Length > 0 || row.Count > 0)
        {
            row.Add(cell.ToString());
            if (row.Any(s => s.Length > 0))
                rows.Add(row);
        }

        return rows;
    }
}
