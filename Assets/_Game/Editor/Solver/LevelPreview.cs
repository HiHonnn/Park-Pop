using System;
using CarMatch.Domain;

namespace CarMatch.Editor.Solver
{
    // Chỉ dùng cho hiển thị và chọn ô. Bản nháp luôn giữ tọa độ puzzle.
    internal sealed class LevelPreview
    {
        private readonly LevelDraft draft;
        private readonly Cell origin;
        private readonly Cell firstSlot;
        private readonly Cell lastSlot;

        internal ParkingLayout Layout { get; }

        internal LevelPreview(LevelDraft draft)
        {
            this.draft = draft;
            Layout = new ParkingLayout(draft.Width, draft.Height);
            origin = Layout.ToDisplay(new Cell(0, 0));
            firstSlot = Layout.Slot(0);
            lastSlot = Layout.Slot(6);
        }

        internal bool TryLogical(Cell display, out Cell logical)
        {
            logical = new Cell(display.X - origin.X, display.Y - origin.Y);
            return logical.X >= 0 && logical.X < draft.Width &&
                   logical.Y >= 0 && logical.Y < draft.Height;
        }

        internal bool TryPaint(Cell display, LevelDraft.Brush brush, CarColor color)
        {
            if (!TryLogical(display, out Cell logical))
                return false;
            draft.Paint(logical.X, logical.Y, brush, color);
            return true;
        }

        internal bool IsLane(Cell display) => display.Y == origin.Y - 1 &&
            display.X >= 0 && display.X < Layout.Width;

        internal int SlotNumber(Cell display) =>
            display.Y == firstSlot.Y && display.X >= firstSlot.X && display.X <= lastSlot.X
                ? display.X - firstSlot.X + 1 : 0;

        internal string SizeAdvice
        {
            get
            {
                // 64 là giới hạn schema v1. Khi làm tròn lên thành 65, gợi ý 63.
                int width = Math.Min(63, Layout.Width);
                int height = Math.Min(63, Layout.Height - origin.Y);
                if (draft.Width == width && draft.Height == height)
                    return null;
                return $"Màn mới nên dùng puzzle {width} × {height} (rộng lẻ từ 7, cao lẻ).";
            }
        }
    }
}
