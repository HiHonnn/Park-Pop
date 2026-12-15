using System.Collections.Generic;

namespace CarMatch.Domain
{
    public enum GameStatus
    {
        Playing, Win, Lose
    }

    public enum LoseReason
    {
        None, HolderFull, Deadlock, ResidualHolder
    }

    public enum MoveFailure
    {
        None, GameOver, UnknownCar, AlreadyRemoved, Blocked
    }

    public sealed class PuzzleState
    {
        public IReadOnlyList<int> RemainingCarIds { get; }
        public IReadOnlyList<int> HolderCarIds { get; }
        public GameStatus Status { get; }
        public LoseReason LoseReason { get; }

        public PuzzleState(IReadOnlyList<int> remainingCarIds, IReadOnlyList<int> holderCarIds,
            GameStatus status, LoseReason loseReason)
        {
            var remaining = new List<int>(remainingCarIds);
            remaining.Sort();
            RemainingCarIds = remaining.AsReadOnly();
            HolderCarIds = new List<int>(holderCarIds).AsReadOnly();
            Status = status;
            LoseReason = loseReason;
        }
    }
}
