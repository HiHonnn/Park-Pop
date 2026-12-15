using System;

namespace CarMatch.Solver
{
    public sealed class SearchOptions
    {
        public int MaxStates { get; }
        public int TimeLimitMs { get; }

        public SearchOptions(int maxStates, int timeLimitMs)
        {
            if (maxStates <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxStates));
            if (timeLimitMs <= 0)
                throw new ArgumentOutOfRangeException(nameof(timeLimitMs));

            MaxStates = maxStates;
            TimeLimitMs = timeLimitMs;
        }
    }
}
