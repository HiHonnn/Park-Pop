using System;
using System.Collections.Generic;

namespace CarMatch.Domain
{
    public static class PuzzleRules
    {
        public static PuzzleState CreateInitialState(LevelDefinition level)
        {
            var ids = new int[level.Cars.Count];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = level.Cars[i].Id;

            return CreateEvaluatedState(level, ids, Array.Empty<int>());
        }

        public static GameStatus EvaluateStatus(LevelDefinition level, PuzzleState state) =>
            Evaluate(level, state).status;

        internal static PuzzleState CreateEvaluatedState(LevelDefinition level,
            IReadOnlyList<int> remainingCarIds, IReadOnlyList<int> holderCarIds)
        {
            var candidate = new PuzzleState(remainingCarIds, holderCarIds, GameStatus.Playing, LoseReason.None);
            var (status, reason) = Evaluate(level, candidate);
            return status == GameStatus.Playing
                ? candidate
                : new PuzzleState(remainingCarIds, holderCarIds, status, reason);
        }

        private static (GameStatus status, LoseReason reason) Evaluate(LevelDefinition level, PuzzleState state)
        {
            bool boardEmpty = state.RemainingCarIds.Count == 0;
            if (boardEmpty && state.HolderCarIds.Count == 0)
                return (GameStatus.Win, LoseReason.None);
            if (state.HolderCarIds.Count >= level.HolderCapacity)
                return (GameStatus.Lose, LoseReason.HolderFull);
            if (boardEmpty)
                return (GameStatus.Lose, LoseReason.ResidualHolder);

            // Pathfinder bỏ qua state đã kết thúc. Khi đánh giá lại chỉ xét bàn và khay hiện tại.
            var playable = state.Status == GameStatus.Playing
                ? state
                : new PuzzleState(state.RemainingCarIds, state.HolderCarIds, GameStatus.Playing, LoseReason.None);
            if (Pathfinder.GetLegalMoves(level, playable).Count == 0)
                return (GameStatus.Lose, LoseReason.Deadlock);

            return (GameStatus.Playing, LoseReason.None);
        }
    }
}
