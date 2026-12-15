using System;
using System.Collections.Generic;

namespace CarMatch.Domain
{
    public sealed class PathResult
    {
        public bool Found => Failure == MoveFailure.None;
        public MoveFailure Failure { get; }
        public IReadOnlyList<Cell> Path { get; }

        internal PathResult(MoveFailure failure)
        {
            Failure = failure;
            Path = Array.Empty<Cell>();
        }

        internal PathResult(IReadOnlyList<Cell> path)
        {
            Failure = MoveFailure.None;
            Path = new List<Cell>(path).AsReadOnly();
        }
    }
}
