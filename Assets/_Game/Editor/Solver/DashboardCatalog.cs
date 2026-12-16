using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarMatch.Data;
using CarMatch.Solver;

namespace CarMatch.Editor.Solver
{
    internal sealed class DashboardCatalog
    {
        private readonly string directory;
        private readonly List<DashboardRow> rows;
        private readonly Queue<DashboardRow> pending = new Queue<DashboardRow>();
        private readonly (string stars, string traffic) tables;

        internal string RulesError { get; }
        internal IReadOnlyList<DashboardRow> Rows => rows;
        internal int Total { get; private set; }
        internal int Completed { get; private set; }
        internal bool Running => pending.Count > 0;
        internal bool Stale { get; private set; }

        internal DashboardCatalog(string directory)
        {
            this.directory = Path.GetFullPath(directory);
            rows = Files().Select(path => new DashboardRow(path, this.directory))
                .OrderBy(row => row.Level?.Order ?? int.MaxValue)
                .ThenBy(row => row.Source, StringComparer.Ordinal).ToList();
            if (rows.Count == 0)
                throw new InvalidDataException("Thư mục không có tệp JSON.");

            // LoadFromJson kiểm tra riêng từng nguồn. Loại cả hai phía của xung đột danh mục.
            var valid = rows.Where(row => row.Level != null).ToArray();
            RejectDuplicates(valid, row => row.Level.Id, "ID");
            RejectDuplicates(valid, row => row.Level.Order, "thứ tự");
            RejectDuplicates(rows, row => Path.GetFileNameWithoutExtension(row.Source), "tên nguồn");

            tables = ReadTables();
            if (tables == default)
                return;
            try
            {
                var rules = LevelRulesCatalog.Parse(tables.stars, tables.traffic,
                    valid.Select(row => row.Level.Id).Distinct(StringComparer.Ordinal));
                foreach (var row in valid)
                    row.BindRules(rules.For(row.Level.Id));
            }
            catch (FormatException error)
            {
                // Vẫn cho kiểm tra puzzle độc lập, nhưng không trình diễn sai cấu hình.
                RulesError = error.Message;
            }
        }

        private (string stars, string traffic) ReadTables()
        {
            var levels = new DirectoryInfo(directory);
            if (levels.Parent == null || !levels.Name.Equals("Levels", StringComparison.OrdinalIgnoreCase))
                return default;
            string scoring = Path.Combine(levels.Parent.FullName, "Scoring");
            // Bản nháp độc lập có thể chỉ gồm JSON màn. Resources bắt buộc đủ hai bảng.
            if (!levels.Parent.Name.Equals("Resources", StringComparison.OrdinalIgnoreCase) &&
                !Directory.Exists(scoring))
                return default;
            return (File.ReadAllText(Path.Combine(scoring, "Stars.json")),
                File.ReadAllText(Path.Combine(scoring, "Traffic.json")));
        }

        internal bool TablesCurrent() => ReadTables() == tables;

        private static void RejectDuplicates<T>(IEnumerable<DashboardRow> sources,
            Func<DashboardRow, T> key, string field)
        {
            foreach (var group in sources.GroupBy(key).Where(g => g.Count() > 1))
                foreach (var row in group)
                    row.Reject($"Trùng {field} · {group.Key}");
        }

        private IEnumerable<string> Files() =>
            Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
                .Where(path => string.Equals(Path.GetExtension(path), ".json", StringComparison.OrdinalIgnoreCase));

        // Luôn đọc byte trên đĩa, kể cả khi AssetDatabase chưa import thay đổi.
        internal bool CheckCurrent()
        {
            if (Stale)
                return false;
            try
            {
                if (new HashSet<string>(Files(), StringComparer.Ordinal).SetEquals(rows.Select(r => r.Source))
                    && rows.All(r => r.IsCurrent()) && TablesCurrent())
                    return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                // Thư mục có thể đã bị đổi tên hoặc mất quyền đọc.
            }
            Invalidate();
            return false;
        }

        private void Invalidate()
        {
            Stale = true;
            pending.Clear();
            rows.Clear();
            Completed = Total = 0;
        }

        private void RequireCurrent()
        {
            if (Running || !CheckCurrent())
                throw new InvalidOperationException("Hãy chờ xử lý xong hoặc nạp lại dữ liệu và giải lại.");
        }

        internal void Start(SearchOptions budget, DashboardRow selected = null)
        {
            RequireCurrent();
            if (selected != null && (!rows.Contains(selected) || selected.Status == DashboardStatus.InvalidData))
                throw new InvalidOperationException("Hãy chọn một màn hợp lệ trong danh mục hiện tại.");
            foreach (var row in rows)
            {
                if (row.Status == DashboardStatus.InvalidData || (selected != null && selected != row))
                    continue;
                row.Queue(budget);
                pending.Enqueue(row);
            }
            Total = pending.Count;
            Completed = 0;
        }

        // EditorWindow.Update chỉ chạy một màn mỗi lần, để nhận yêu cầu hủy giữa các màn.
        internal void Advance()
        {
            if (!Running)
                return;
            var row = pending.Dequeue();
            if (!row.IsCurrent())
            {
                Invalidate();
                return;
            }
            row.Solve();
            Completed++;
            if (!row.IsCurrent())
                Invalidate();
            else if (!Running)
                CheckCurrent();
        }

        internal void Cancel()
        {
            while (Running)
                pending.Dequeue().Cancel();
            CheckCurrent();
        }

        internal DashboardSolution GetSolution(DashboardRow selected)
        {
            RequireCurrent();
            if (!rows.Contains(selected) || selected.Solution == null)
                throw new InvalidOperationException("Cần lời giải đã replay thắng cho màn hiện tại.");
            return selected.Solution;
        }

        internal string CopySolution(DashboardRow selected) => string.Join(", ", GetSolution(selected).Ids);

        internal DashboardSolution PrepareReplay(DashboardRow selected)
        {
            GetSolution(selected);
            if (RulesError != null)
                throw new InvalidDataException(RulesError);
            selected.ApplyResult(selected.Result);
            if (selected.Solution == null)
                throw new InvalidDataException(selected.Detail);
            return GetSolution(selected);
        }

        internal void Export(string path)
        {
            RequireCurrent();
            DashboardCsv.WriteNew(path, rows);
        }
    }
}
