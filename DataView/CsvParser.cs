#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace KMIDataViewer
{
    public static class CsvParser
    {
        public static List<Dictionary<string, object>> ParseCsvFile(string filePath)
        {
            var result = new List<Dictionary<string, object>>();
            if (!File.Exists(filePath)) throw new FileNotFoundException($"File not found: {filePath}");

            var lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0) return result;

            int dataStartIndex = -1;
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "[DATA]") { dataStartIndex = i + 1; break; }
            }

            if (dataStartIndex < 0 || dataStartIndex >= lines.Length)
                return ParseRegularCsv(lines);

            var headerLine = lines[dataStartIndex].Trim();
            if (string.IsNullOrWhiteSpace(headerLine))
            {
                dataStartIndex++;
                if (dataStartIndex >= lines.Length) return result;
                headerLine = lines[dataStartIndex].Trim();
            }

            var headers = ParseCsvLine(headerLine);

            for (int i = dataStartIndex + 1; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var values = ParseCsvLine(line);
                var row = new Dictionary<string, object>();
                for (int j = 0; j < Math.Min(headers.Count, values.Count); j++)
                {
                    var header = string.IsNullOrEmpty(headers[j]) ? $"Column{j + 1}" : headers[j];
                    row[header] = values[j];
                }
                for (int j = values.Count; j < headers.Count; j++)
                    row[headers[j]] = "";

                result.Add(row);
            }

            return result;
        }

        private static List<Dictionary<string, object>> ParseRegularCsv(string[] lines)
        {
            var result = new List<Dictionary<string, object>>();
            if (lines.Length == 0) return result;

            var headers = ParseCsvLine(lines[0]);
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var values = ParseCsvLine(lines[i]);
                var row = new Dictionary<string, object>();
                for (int j = 0; j < Math.Min(headers.Count, values.Count); j++)
                {
                    var header = string.IsNullOrEmpty(headers[j]) ? $"Column{j + 1}" : headers[j];
                    row[header] = values[j];
                }
                // 부족분은 굳이 채우지 않아도 DataGrid에서 안전
                result.Add(row);
            }
            return result;
        }

        public static List<Dictionary<string, object>> ParseMultipleFiles(List<string> filePaths)
        {
            var result = new List<Dictionary<string, object>>();
            if (filePaths.Count == 0) return result;

            var first = ParseCsvFile(filePaths[0]);
            if (first.Count == 0) return result;

            var baseColumns = new[] { "NO", "STEP", "ITEM", "SPEC" };
            // 초기 프레임
            for (int i = 0; i < first.Count; i++)
            {
                var row = new Dictionary<string, object>();
                foreach (var col in baseColumns)
                    row[col] = first[i].ContainsKey(col) ? first[i][col] : "";
                result.Add(row);
            }

            // 각 파일의 VALUE만 추가 (RESULT 제거)
            for (int fi = 0; fi < filePaths.Count; fi++)
            {
                var data = fi == 0 ? first : ParseCsvFile(filePaths[fi]);
                var valueKey = $"VALUE_{fi + 1}";

                for (int r = 0; r < Math.Min(result.Count, data.Count); r++)
                {
                    result[r][valueKey] = data[r].ContainsKey("VALUE") ? data[r]["VALUE"] : "";
                    // 첫 파일에서만 UNIT을 임시 저장
                    if (fi == 0 && data[r].ContainsKey("UNIT")) result[r]["__UNIT_TMP__"] = data[r]["UNIT"];
                }
            }

            // UNIT 마지막으로 이동/정리
            foreach (var row in result)
            {
                if (row.TryGetValue("__UNIT_TMP__", out var u))
                {
                    row.Remove("__UNIT_TMP__");
                    row["UNIT"] = u ?? "";
                }
                else row["UNIT"] = "";
            }

            return result;
        }

        private static List<string> ParseCsvLine(string line)
        {
            var fields = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            line = line.Replace('\t', ',');

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"') { sb.Append('"'); i++; }
                    else inQuotes = !inQuotes;
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(sb.ToString().Trim());
                    sb.Clear();
                }
                else sb.Append(c);
            }
            fields.Add(sb.ToString().Trim());
            return fields;
        }
    }
}
