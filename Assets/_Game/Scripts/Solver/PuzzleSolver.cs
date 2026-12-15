using System;
using System.Collections.Generic;
using System.Diagnostics;
using CarMatch.Domain;

namespace CarMatch.Solver
{
    public static class PuzzleSolver
    {
        // Mỗi phần tử lưu điểm tiếp tục DFS sau khi thử một nước con.
        private sealed class Frame
        {
            public readonly PuzzleState State;
            public readonly StateKey Key;
            public readonly IReadOnlyList<int> Moves;
            public int NextIndex;

            public Frame(LevelDefinition level, PuzzleState state, StateKey key)
            {
                State = state;
                Key = key;
                Moves = Pathfinder.GetLegalMoves(level, state);
            }
        }

        public static SolverResult Solve(LevelDefinition level, PuzzleState start, SearchOptions options)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            if (start == null) throw new ArgumentNullException(nameof(start));
            if (options == null) throw new ArgumentNullException(nameof(options));

            var timer = Stopwatch.StartNew();
            var lost = new HashSet<StateKey>();
            var path = new List<Frame>();
            int visited = 0;
            int hits = 0;
            PuzzleState state = start;

            SolverResult NoSolution(SolverStatus status) =>
                new SolverResult(status, Array.Empty<int>(), visited, hits, 0, timer.ElapsedMilliseconds);

            while (true)
            {
                if (state.Status == GameStatus.Win)
                {
                    var ids = new int[path.Count];
                    int peak = state.HolderCarIds.Count;
                    for (int i = 0; i < path.Count; i++)
                    {
                        Frame step = path[i];
                        ids[i] = step.Moves[step.NextIndex - 1];
                        peak = Math.Max(peak, step.State.HolderCarIds.Count);
                    }
                    return new SolverResult(SolverStatus.Solvable, ids, visited, hits, peak, timer.ElapsedMilliseconds);
                }

                // C04 đã xét các trạng thái kết thúc. Chỉ đếm lần mở rộng thực sự.
                if (state.Status == GameStatus.Playing)
                {
                    var key = new StateKey(level, state);
                    if (lost.Contains(key))
                    {
                        hits++;
                    }
                    else
                    {
                        if (visited >= options.MaxStates || timer.ElapsedMilliseconds >= options.TimeLimitMs)
                            return NoSolution(SolverStatus.LimitReached);

                        visited++;
                        path.Add(new Frame(level, state, key));
                    }
                }

                // Chỉ khi mọi nước con đều thua mới có thể lưu khóa của cha.
                while (path.Count > 0 && path[^1].NextIndex == path[^1].Moves.Count)
                {
                    lost.Add(path[^1].Key);
                    path.RemoveAt(path.Count - 1);
                }
                if (path.Count == 0)
                    return NoSolution(SolverStatus.Unsolvable);
                if (timer.ElapsedMilliseconds >= options.TimeLimitMs)
                    return NoSolution(SolverStatus.LimitReached);

                Frame parent = path[^1];
                int id = parent.Moves[parent.NextIndex++];
                MoveResult move = MoveResolver.TryApplyMove(level, parent.State, id);
                if (!move.Valid)
                    throw new InvalidOperationException($"Nước hợp lệ {id} bị từ chối: {move.Failure}");
                state = move.ResultingState;
            }
        }
    }
}
