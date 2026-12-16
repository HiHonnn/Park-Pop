using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Solver;

namespace CarMatch.Editor.Solver
{
    internal enum DashboardStatus
    {
        Valid, InvalidData, Pending, Solvable, Unsolvable, LimitReached, Cancelled, ReplayError, SolverError
    }

    // Bản ghi bất biến để chuyển cho phiên demo sau khi kiểm tra lại nguồn.
    internal sealed class DashboardSolution
    {
        internal const string CurrentRules = "carmatch-v1";
        internal string RulesVersion { get; } = CurrentRules;
        internal LevelRules Rules { get; }
        internal string ConfigSha256 { get; }
        internal string LevelsDirectory { get; }
        internal string Source { get; }
        internal string Sha256 { get; }
        internal LevelDefinition Level { get; }
        internal IReadOnlyList<int> Ids { get; }
        internal int Peak { get; }
        internal int MinimumMoves { get; }

        internal DashboardSolution(DashboardRow row, int minimum)
        {
            Source = row.Source;
            LevelsDirectory = row.LevelsDirectory;
            Sha256 = row.Sha256;
            Level = row.Level;
            Rules = row.Rules;
            ConfigSha256 = row.ConfigSha256;
            Ids = row.Result.SolutionCarIds;
            Peak = row.Result.PeakHolderUsage;
            MinimumMoves = minimum;
        }

        internal bool Matches(string id, string hash, string rules) =>
            Level.Id == id && Sha256 == hash && RulesVersion == rules;
    }

    internal sealed class DashboardRow
    {
        internal string LevelsDirectory { get; }
        internal string Source { get; }
        internal string Sha256 { get; }
        internal LevelDefinition Level { get; }
        internal DashboardStatus Status { get; private set; }
        internal LevelRules Rules { get; private set; }
        internal string ConfigSha256 { get; private set; }
        internal SolverResult Result { get; private set; }
        internal DashboardSolution Solution { get; private set; }
        internal SearchOptions Budget { get; private set; }
        internal string Detail { get; private set; }
        internal string Sequence => Solution == null ? "" : string.Join(", ", Solution.Ids);
        internal bool IsError => Status == DashboardStatus.InvalidData || Status == DashboardStatus.ReplayError ||
                                 Status == DashboardStatus.SolverError;

        internal string Label => Status switch
        {
            DashboardStatus.Valid => "Hợp lệ",
            DashboardStatus.InvalidData => "Lỗi dữ liệu",
            DashboardStatus.Pending => "Đang chờ",
            DashboardStatus.Solvable => "Có lời giải",
            DashboardStatus.Unsolvable => "Vô nghiệm",
            DashboardStatus.LimitReached => "Hết ngân sách",
            DashboardStatus.Cancelled => "Đã hủy",
            DashboardStatus.ReplayError => "Lỗi replay",
            _ => "Lỗi Solver"
        };

        internal DashboardRow(string source, string levelsDirectory)
        {
            LevelsDirectory = levelsDirectory;
            Source = source;
            try
            {
                byte[] bytes = File.ReadAllBytes(source);
                Sha256 = Hash(bytes);
                string json = new UTF8Encoding(false, true).GetString(bytes);
                if (json.StartsWith("\uFEFF", StringComparison.Ordinal))
                    json = json.Substring(1);

                // Tách lỗi từng nguồn để các màn độc lập vẫn có thể chạy.
                var loaded = LevelRepository.LoadFromJson(new Dictionary<string, string>
                {
                    [Path.GetFileNameWithoutExtension(source)] = json
                });
                if (!loaded.Success)
                {
                    Reject(string.Join("\n", loaded.Errors));
                    return;
                }
                Level = loaded.Levels[0];
                var start = PuzzleRules.CreateInitialState(Level);
                Detail = $"Ban đầu · {start.Status} / {start.LoseReason}";
                Status = DashboardStatus.Valid;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                                          error is DecoderFallbackException)
            {
                Reject(error.Message);
            }
        }

        internal void BindRules(LevelRules rules)
        {
            Rules = rules;
            // Dấu riêng theo ID, độc lập với thứ tự các dòng và cấu hình của màn khác.
            var t = rules.Traffic;
            string key = FormattableString.Invariant(
                $"{Level.Id}|{rules.ThreeStarCs}|{rules.TwoStarCs}|{rules.UsesDefault}|{t?.FirstWarningMs}|{t?.WarningMs}|{t?.CrossingMs}|{t?.OpenAfterCrossingMs}|{t?.Vehicle}|{t?.Direction}");
            ConfigSha256 = Hash(Encoding.UTF8.GetBytes(key));
        }

        internal static string Hash(byte[] bytes)
        {
            using var sha = SHA256.Create();
            return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
        }

        internal bool IsCurrent()
        {
            try
            {
                string hash = Hash(File.ReadAllBytes(Source));
                return hash == Sha256 && (Solution == null ||
                    Solution.Matches(Level.Id, hash, DashboardSolution.CurrentRules));
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                return Sha256 == null;
            }
        }

        internal void Reject(string error)
        {
            Detail = Status == DashboardStatus.InvalidData ? Detail + "\n" + error : error;
            Status = DashboardStatus.InvalidData;
        }

        internal void Queue(SearchOptions budget)
        {
            Budget = budget;
            Status = DashboardStatus.Pending;
            Solution = null;
            Result = null;
            Detail = null;
        }

        internal void Cancel()
        {
            Status = DashboardStatus.Cancelled;
            Detail = "Đã hủy trước khi giải màn này.";
        }

        internal void Solve()
        {
            try
            {
                ApplyResult(PuzzleSolver.Solve(Level, PuzzleRules.CreateInitialState(Level), Budget));
            }
            catch (Exception error)
            {
                Status = Result == null ? DashboardStatus.SolverError : DashboardStatus.ReplayError;
                Detail = error.Message;
            }
        }

        internal void ApplyResult(SolverResult result)
        {
            Result = result;
            Solution = null;
            Detail = null;
            if (result.Status == SolverStatus.LimitReached)
            {
                Status = DashboardStatus.LimitReached;
                Detail = "Chưa thể kết luận. Hãy tăng ngân sách và giải lại.";
                return;
            }
            if (result.Status == SolverStatus.Unsolvable)
            {
                Status = DashboardStatus.Unsolvable;
                Detail = "Không có nhánh hợp lệ nào dẫn đến thắng.";
                return;
            }

            Status = DashboardStatus.ReplayError;
            var check = SolverMenu.VerifySolution(Level, result.Status, result.SolutionCarIds, result.PeakHolderUsage,
                issue => Detail = "Cảnh báo đường đỗ · " + issue);
            if (!check.MinimumMoves.HasValue)
            {
                Detail = check.Error;
                return;
            }
            Solution = new DashboardSolution(this, check.MinimumMoves.Value);
            Status = DashboardStatus.Solvable;
        }
    }
}
