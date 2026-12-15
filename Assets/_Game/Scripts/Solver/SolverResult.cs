using System.Collections.Generic;

namespace CarMatch.Solver
{
    public enum SolverStatus
    {
        Solvable, Unsolvable, LimitReached
    }

    public sealed class SolverResult
    {
        public SolverStatus Status { get; }
        public IReadOnlyList<int> SolutionCarIds { get; }
        public int VisitedStates { get; }
        public int CacheHits { get; }
        public int PeakHolderUsage { get; }
        public long ElapsedMs { get; }

        internal SolverResult(SolverStatus status, IReadOnlyList<int> solutionCarIds,
            int visitedStates, int cacheHits, int peakHolderUsage, long elapsedMs)
        {
            Status = status;
            SolutionCarIds = new List<int>(solutionCarIds).AsReadOnly();
            VisitedStates = visitedStates;
            CacheHits = cacheHits;
            PeakHolderUsage = peakHolderUsage;
            ElapsedMs = elapsedMs;
        }
    }
}
