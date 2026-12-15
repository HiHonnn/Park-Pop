using System;
using System.Collections.Generic;

namespace CarMatch.Domain
{
    public sealed class MoveResult
    {
        public bool Valid => Failure == MoveFailure.None;
        public MoveFailure Failure { get; }
        public int SelectedCarId { get; }
        public IReadOnlyList<Cell> Path { get; }
        public IReadOnlyList<int> HolderAfterInsert { get; }
        public IReadOnlyList<int> MatchedCarIds { get; }
        public PuzzleState ResultingState { get; }
        public GameStatus Status => ResultingState.Status;
        public LoseReason LoseReason => ResultingState.LoseReason;

        internal MoveResult(int carId, MoveFailure failure, PuzzleState state)
        {
            SelectedCarId = carId;
            Failure = failure;
            Path = Array.Empty<Cell>();
            HolderAfterInsert = Array.Empty<int>();
            MatchedCarIds = Array.Empty<int>();
            ResultingState = state;
        }

        internal MoveResult(int carId, PathResult path, HolderResult holder, PuzzleState resultingState)
        {
            SelectedCarId = carId;
            Failure = MoveFailure.None;
            // PathResult và HolderResult đã sao chép phòng vệ các danh sách chỉ đọc.
            Path = path.Path;
            HolderAfterInsert = holder.HolderAfterInsert;
            MatchedCarIds = holder.MatchedCarIds;
            ResultingState = resultingState;
        }
    }
}
