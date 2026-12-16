using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace CarMatch.Editor.Solver
{
    internal static class DashboardCsv
    {
        private static string Field(object value)
        {
            string text = System.Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
            // Ngoặc kép CSV không ngăn bảng tính thực thi công thức trong ID, tên hoặc lỗi.
            string trimmed = text.TrimStart();
            if (trimmed.Length > 0 && "=+-@".IndexOf(trimmed[0]) >= 0)
                text = "'" + text;
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        private static string Line(params object[] fields) => string.Join(",", fields.Select(Field));

        internal static void WriteNew(string path, IReadOnlyList<DashboardRow> rows)
        {
            string destination = LevelDraftFile.CheckPath(path, ".csv");
            using var file = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            using var csv = new StreamWriter(file, new UTF8Encoding(true)) { NewLine = "\r\n" };
            csv.WriteLine(Line("Source", "LevelId", "DisplayName", "Order", "Cars", "Status",
                "AcceptedMoves", "MinimumMoves", "MinimumVerified", "PeakHolderUsageAfterMatch",
                "Replay", "VisitedStates", "CacheHits", "ElapsedMs", "MaxStates", "TimeLimitMs",
                "SolutionCarIds", "Sha256", "RulesVersion", "Detail", "ConfigSha256"));
            foreach (var row in rows)
            {
                var level = row.Level;
                var result = row.Result;
                var solution = row.Solution;
                csv.WriteLine(Line(Path.GetFileName(row.Source), level?.Id, level?.DisplayName,
                    level?.Order, level?.Cars.Count, row.Status, solution?.Ids.Count, solution?.MinimumMoves,
                    solution != null, solution?.Peak, solution != null ? "Win" :
                        row.Status == DashboardStatus.ReplayError ? "Error" : "",
                    result?.VisitedStates, result?.CacheHits, result?.ElapsedMs,
                    row.Budget?.MaxStates, row.Budget?.TimeLimitMs, row.Sequence, row.Sha256,
                    DashboardSolution.CurrentRules, row.Detail, row.ConfigSha256));
            }
        }
    }
}
