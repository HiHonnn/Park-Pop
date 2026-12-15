using System.Collections.Generic;

namespace CarMatch.Domain
{
    public sealed class HolderResult
    {
        public IReadOnlyList<int> HolderAfterInsert { get; }
        public IReadOnlyList<int> MatchedCarIds { get; }
        public IReadOnlyList<int> HolderAfterMatch { get; }

        internal HolderResult(IReadOnlyList<int> holderAfterInsert, IReadOnlyList<int> matchedCarIds,
            IReadOnlyList<int> holderAfterMatch)
        {
            HolderAfterInsert = new List<int>(holderAfterInsert).AsReadOnly();
            MatchedCarIds = new List<int>(matchedCarIds).AsReadOnly();
            HolderAfterMatch = new List<int>(holderAfterMatch).AsReadOnly();
        }
    }
}
