using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Solver;
using UnityEditor;
using UnityEngine;

[assembly: InternalsVisibleTo("CarMatch.Tests.EditMode.Solver")]

namespace CarMatch.Editor.Solver
{
    internal static class SolverMenu
    {
        private const string Menu = "Tools/Car Match/Solver/";
        private static readonly SearchOptions Budget = new SearchOptions(100000, 5000);

        [MenuItem(Menu + "Validate All Levels")]
        private static void ValidateAll()
        {
            var loaded = LevelRepository.LoadAll();
            if (!CheckData(loaded))
                return;

            foreach (var level in loaded.Levels)
            {
                var start = PuzzleRules.CreateInitialState(level);
                Debug.Log($"[Validate] {level.Id} · Dữ liệu hợp lệ · Order={level.Order} " +
                    $"Cars={level.Cars.Count} Status={start.Status} LoseReason={start.LoseReason}");
            }
        }

        [MenuItem(Menu + "Solve All Levels")]
        private static void SolveAll() => SolveLevels(LevelRepository.LoadAll(), Budget);

        private static bool CheckData(LevelLoadResult loaded)
        {
            foreach (string error in loaded.Errors)
                Debug.LogError($"[Car Match] {error}");
            return loaded.Success;
        }

        internal static void SolveLevels(LevelLoadResult loaded, SearchOptions options)
        {
            if (!CheckData(loaded))
                return;

            foreach (var level in loaded.Levels)
            {
                var start = PuzzleRules.CreateInitialState(level);
                var result = PuzzleSolver.Solve(level, start, options);
                string report = $"[Solve] {level.Id} · MaxStates={options.MaxStates} TimeLimitMs={options.TimeLimitMs} " +
                    $"Status={result.Status} SolutionCarIds=[{string.Join(", ", result.SolutionCarIds)}] " +
                    $"VisitedStates={result.VisitedStates} CacheHits={result.CacheHits} " +
                    $"PeakHolderUsage={result.PeakHolderUsage} ElapsedMs={result.ElapsedMs}";

                if (result.Status == SolverStatus.LimitReached)
                {
                    Debug.LogWarning($"{report} · Hết ngân sách, chưa thể kết luận.");
                    continue;
                }
                if (result.Status == SolverStatus.Unsolvable)
                {
                    Debug.LogWarning($"{report} · Vô nghiệm.");
                    continue;
                }

                string error = CheckReplay(level, result.SolutionCarIds, result.PeakHolderUsage,
                    warning => Debug.LogWarning($"[Solve] {level.Id} · {warning}"));
                if (error != null)
                    Debug.LogError($"{report} · Replay thất bại · {error}");
                else
                    Debug.Log($"{report} · Replay=Win Moves={result.SolutionCarIds.Count}");
            }
        }

        internal static string CheckReplay(LevelDefinition level, IReadOnlyList<int> ids, int expectedPeak,
            Action<string> reportParkingIssue = null)
        {
            var state = PuzzleRules.CreateInitialState(level);
            int peak = state.HolderCarIds.Count;
            for (int i = 0; i < ids.Count; i++)
            {
                var move = MoveResolver.TryApplyMove(level, state, ids[i]);
                if (!move.Valid)
                    return $"Lượt {i + 1}, ID {ids[i]} · {move.Failure}";
                // Đường đỗ dùng state trước lượt và vị trí sau chèn. Lỗi nối làn
                // được báo riêng, không đổi kết luận về lời giải logic của JSON cũ.
                if (reportParkingIssue != null)
                {
                    string issue = CheckParking(level, state, move);
                    if (issue != null)
                    {
                        reportParkingIssue($"Lượt {i + 1}, ID {ids[i]} · {issue}");
                        reportParkingIssue = null;
                    }
                }
                state = move.ResultingState;
                peak = Math.Max(peak, state.HolderCarIds.Count);
            }

            if (state.Status != GameStatus.Win)
                return $"Sau {ids.Count} lượt · Status={state.Status} LoseReason={state.LoseReason}";
            if (peak != expectedPeak)
                return $"Đỉnh khay sau ghép không khớp · Replay={peak} Solver={expectedPeak}";
            return null;
        }

        private static string CheckParking(LevelDefinition level, PuzzleState before, MoveResult move)
        {
            int slot = move.HolderAfterInsert.ToList().IndexOf(move.SelectedCarId);
            try
            {
                var path = Pathfinder.FindParkingPath(level, before, move.SelectedCarId, slot);
                return path.Found ? null : $"Không nối được tới ô đỗ {slot + 1} · {path.Failure}";
            }
            catch (InvalidOperationException error)
            {
                return error.Message;
            }
        }
    }
}
