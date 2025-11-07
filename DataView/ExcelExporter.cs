#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Controls;
using System.Windows.Data;
using ClosedXML.Excel;

namespace KMIDataViewer
{
    public static class ExcelExporter
    {
        public static void Export(DataGrid dataGrid, string fileName)
        {
            var ext = Path.GetExtension(fileName)?.ToLowerInvariant();
            if (ext == ".xlsx") ExportToXlsx(dataGrid, fileName);
            else ExportToCsv(dataGrid, fileName);
        }

        public static void ExportToXlsx(DataGrid dataGrid, string fileName)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("Sheet1");

            var columns = dataGrid.Columns.Where(c => c.Visibility == System.Windows.Visibility.Visible).ToList();

            for (int c = 0; c < columns.Count; c++)
            {
                var header = columns[c].Header?.ToString() ?? $"Column{c + 1}";
                ws.Cell(1, c + 1).Value = header;
                ws.Cell(1, c + 1).Style.Font.Bold = true;
                ws.Cell(1, c + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F5");
            }

            var items = dataGrid.ItemsSource as System.Collections.IEnumerable;
            if (items != null)
            {
                int r = 2;
                foreach (var item in items)
                {
                    for (int c = 0; c < columns.Count; c++)
                    {
                        var text = GetCellText(item, columns[c]) ?? "";
                        ws.Cell(r, c + 1).Value = text;
                    }
                    r++;
                }
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(fileName);
        }

        public static void ExportToCsv(DataGrid dataGrid, string fileName)
        {
            var sb = new StringBuilder();
            sb.Append('\uFEFF'); // BOM

            var columns = dataGrid.Columns.Where(c => c.Visibility == System.Windows.Visibility.Visible).ToList();
            sb.AppendLine(string.Join(",", columns.Select(c => EscapeCsvValue(c.Header?.ToString()))));

            var items = dataGrid.ItemsSource as System.Collections.IEnumerable;
            if (items != null)
            {
                foreach (var item in items)
                {
                    var row = new List<string>();
                    foreach (var col in columns)
                        row.Add(EscapeCsvValue(GetCellText(item, col)));
                    sb.AppendLine(string.Join(",", row));
                }
            }

            File.WriteAllText(fileName, sb.ToString(), Encoding.UTF8);
        }

        // 바인딩 Path 우선 → 딕셔너리 인덱서([Key]) 지원 → 마지막에 헤더명 폴백
        private static string? GetCellText(object item, DataGridColumn column)
        {
            if (column is DataGridBoundColumn bound && bound.Binding is Binding b && b.Path != null)
            {
                var path = b.Path.Path;
                if (!string.IsNullOrEmpty(path))
                {
                    if (path.StartsWith("[") && path.EndsWith("]"))
                    {
                        var key = path.Trim('[', ']');

                        if (item is IDictionary<string, object> dict && dict.TryGetValue(key, out var dv))
                            return dv?.ToString();

                        var indexer = item.GetType().GetProperties().FirstOrDefault(p =>
                            p.GetIndexParameters().Length == 1 && p.GetIndexParameters()[0].ParameterType == typeof(string));
                        if (indexer != null)
                            return indexer.GetValue(item, new object[] { key })?.ToString() ?? "";

                        return "";
                    }
                    else
                    {
                        var prop = item.GetType().GetProperty(path, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        return prop?.GetValue(item, null)?.ToString() ?? "";
                    }
                }
            }

            if (item is IDictionary<string, object> dict2)
            {
                var header = column.Header?.ToString() ?? "";
                if (dict2.TryGetValue(header, out var v)) return v?.ToString();
                header = header.Trim('[', ']');
                if (dict2.TryGetValue(header, out v)) return v?.ToString();
            }

            return "";
        }

        private static string EscapeCsvValue(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r"))
            {
                value = value.Replace("\"", "\"\"");
                return $"\"{value}\"";
            }
            return value;
        }
    }
}
