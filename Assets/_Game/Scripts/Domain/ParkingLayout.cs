using System;

namespace CarMatch.Domain
{
    public sealed class ParkingLayout
    {
        private const int SlotCount = 7;
        internal const int LaneY = 1;
        internal const int PuzzleY = LaneY + 1;

        public int Width { get; }
        public int Height { get; }
        public int OffsetX { get; }

        public ParkingLayout(int width, int height)
        {
            if (width <= 0)
                throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0)
                throw new ArgumentOutOfRangeException(nameof(height));

            Width = Math.Max(SlotCount, RoundUpToOdd(width));
            Height = RoundUpToOdd(height) + PuzzleY;
            OffsetX = (Width - width) / 2;
        }

        private static int RoundUpToOdd(int size) => size % 2 == 0 ? size + 1 : size;

        public Cell ToDisplay(Cell logical) => new Cell(logical.X + OffsetX, logical.Y + PuzzleY);

        public Cell Slot(int index)
        {
            if (index < 0 || index >= SlotCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            return new Cell((Width - SlotCount) / 2 + index, 0);
        }
    }
}
