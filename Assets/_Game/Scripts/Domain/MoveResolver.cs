using System.Collections.Generic;

namespace CarMatch.Domain
{
    public static class MoveResolver
    {
        public static MoveResult TryApplyMove(LevelDefinition level, PuzzleState state, int carId)
        {
            PathResult path = Pathfinder.FindExitPath(level, state, carId);
            if (!path.Found)
                return new MoveResult(carId, path.Failure, state);

            var remaining = new List<int>(state.RemainingCarIds);
            remaining.Remove(carId);
            HolderResult holder = HolderRules.Insert(level, state.HolderCarIds, carId);
            PuzzleState next = PuzzleRules.CreateEvaluatedState(level, remaining, holder.HolderAfterMatch);
            return new MoveResult(carId, path, holder, next);
        }
    }
}
