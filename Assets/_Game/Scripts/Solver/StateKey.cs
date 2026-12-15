using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Domain;

namespace CarMatch.Solver
{
    internal sealed class StateKey : IEquatable<StateKey>
    {
        private readonly IReadOnlyList<int> remaining;
        private readonly int[] counts = new int[(int)CarColor.Purple + 1];
        private readonly int hashCode;

        public StateKey(LevelDefinition level, PuzzleState state)
        {
            // PuzzleState đã sao chép, sắp tăng dần và giữ danh sách chỉ đọc.
            remaining = state.RemainingCarIds;
            foreach (int id in state.HolderCarIds)
                counts[(int)level.GetCar(id).Color]++;

            var hash = new HashCode();
            foreach (int id in remaining)
                hash.Add(id);
            foreach (int count in counts)
                hash.Add(count);
            hashCode = hash.ToHashCode();
        }

        public bool Equals(StateKey other) =>
            other != null && remaining.SequenceEqual(other.remaining) && counts.SequenceEqual(other.counts);

        public override bool Equals(object obj) => Equals(obj as StateKey);
        public override int GetHashCode() => hashCode;
    }
}
