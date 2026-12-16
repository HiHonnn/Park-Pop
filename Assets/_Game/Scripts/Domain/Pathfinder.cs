using System;
using System.Collections.Generic;
using System.Linq;

namespace CarMatch.Domain
{
    public static class Pathfinder
    {
        private static readonly Cell[] Directions =
        {
            new Cell(0, 1), new Cell(1, 0), new Cell(0, -1), new Cell(-1, 0)
        };

        private static MoveFailure CheckSelection(LevelDefinition level, PuzzleState state, int carId,
            out CarDefinition car)
        {
            car = null;
            if (state.Status != GameStatus.Playing)
                return MoveFailure.GameOver;

            car = level.Cars.FirstOrDefault(candidate => candidate.Id == carId);
            if (car == null)
                return MoveFailure.UnknownCar;
            return state.RemainingCarIds.Contains(carId) ? MoveFailure.None : MoveFailure.AlreadyRemoved;
        }

        public static PathResult FindExitPath(LevelDefinition level, PuzzleState state, int carId)
        {
            var failure = CheckSelection(level, state, carId, out var car);
            if (failure != MoveFailure.None)
                return new PathResult(failure);

            var exits = new HashSet<Cell>(level.Exits);
            var previous = new Cell[level.Width, level.Height];
            var closed = CreateGrid(level, state);
            foreach (Cell current in Traverse(closed, new[] { car.Position }, previous))
            {
                if (exits.Contains(current))
                    return Trace(previous, car.Position, current);
            }
            return new PathResult(MoveFailure.Blocked);
        }

        /// <summary>Đường hiển thị tới ô đỗ, tính từ trạng thái trước nước đi.</summary>
        /// <exception cref="InvalidOperationException">
        /// Xe tới được cửa logic nhưng không có lối nối hợp lệ xuống làn.
        /// </exception>
        public static PathResult FindParkingPath(LevelDefinition level, PuzzleState state, int carId, int slotIndex)
        {
            var failure = CheckSelection(level, state, carId, out var car);
            if (failure != MoveFailure.None)
                return new PathResult(failure);

            var layout = new ParkingLayout(level.Width, level.Height);
            Cell start = layout.ToDisplay(car.Position);
            Cell slot = layout.Slot(slotIndex);
            var closed = CreateGrid(level, state, layout);
            for (int x = 0; x < layout.Width; x++)
                closed[x, slot.Y] = x != slot.X;

            var entries = LaneEntries(level, layout);
            var previous = new Cell[layout.Width, layout.Height];
            foreach (Cell current in Traverse(closed, new[] { start }, previous, entries))
            {
                if (current == slot)
                    return Trace(previous, start, slot);
            }

            // Khi BFS đã cạn, một exit trống được đánh dấu nghĩa là xe tới được cửa đó.
            foreach (Cell exit in level.Exits)
            {
                Cell display = layout.ToDisplay(exit);
                if (exit.Y != 0 && closed[display.X, display.Y])
                    throw new InvalidOperationException(
                        $"Màn {level.Id}, xe {carId} tới cửa ({exit.X},{exit.Y}) nhưng không có đường nối tới làn đỗ.");
            }
            return new PathResult(MoveFailure.Blocked);
        }

        private static bool[] LaneEntries(LevelDefinition level, ParkingLayout layout)
        {
            // Cả đoạn phải trống từ đầu. Xe chỉ bị lấy đi nên mọi điểm trên đoạn
            // luôn thông với cửa gốc, kể cả khi một xe vừa rời ô khác ở biên dưới.
            var blocked = new bool[level.Width];
            foreach (Cell wall in level.Walls)
                if (wall.Y == 0)
                    blocked[wall.X] = true;
            foreach (CarDefinition car in level.Cars)
                if (car.Position.Y == 0)
                    blocked[car.Position.X] = true;

            var entries = new bool[layout.Width];
            foreach (Cell exit in level.Exits)
            {
                if (exit.Y != 0 || entries[exit.X + layout.OffsetX])
                    continue;
                for (int x = exit.X; x >= 0 && !blocked[x]; x--)
                    entries[x + layout.OffsetX] = true;
                for (int x = exit.X + 1; x < level.Width && !blocked[x]; x++)
                    entries[x + layout.OffsetX] = true;
            }
            return entries;
        }

        private static PathResult Trace(Cell[,] previous, Cell start, Cell end)
        {
            var path = new List<Cell> { end };
            Cell step = end;
            while (step != start)
            {
                step = previous[step.X, step.Y];
                path.Add(step);
            }
            path.Reverse();
            return new PathResult(path);
        }

        public static IReadOnlyList<int> GetLegalMoves(LevelDefinition level, PuzzleState state)
        {
            if (state.Status != GameStatus.Playing || state.RemainingCarIds.Count == 0)
                return Array.Empty<int>();

            // Đường đi hai chiều. Xe thoát được khi kề vùng trống nối với ít nhất một exit.
            var reachable = new HashSet<Cell>(Traverse(CreateGrid(level, state), level.Exits));
            var legal = new List<int>();
            foreach (int id in state.RemainingCarIds)
            {
                Cell start = level.GetCar(id).Position;
                foreach (Cell delta in Directions)
                {
                    if (!reachable.Contains(new Cell(start.X + delta.X, start.Y + delta.Y)))
                        continue;

                    legal.Add(id);
                    break;
                }
            }
            return legal.AsReadOnly();
        }

        private static bool[,] CreateGrid(LevelDefinition level, PuzzleState state, ParkingLayout layout = null)
        {
            int width = layout?.Width ?? level.Width;
            int height = layout?.Height ?? level.Height;
            var closed = new bool[width, height];
            if (layout != null)
            {
                // Tường bù chỉ nằm hai bên và phía trên puzzle, không chắn làn.
                Cell origin = layout.ToDisplay(new Cell(0, 0));
                for (int y = origin.Y; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                        closed[x, y] = x < origin.X || x >= origin.X + level.Width || y >= origin.Y + level.Height;
                }
            }
            foreach (Cell wall in level.Walls)
            {
                Cell position = layout?.ToDisplay(wall) ?? wall;
                closed[position.X, position.Y] = true;
            }
            foreach (int id in state.RemainingCarIds)
            {
                Cell logical = level.GetCar(id).Position;
                Cell position = layout?.ToDisplay(logical) ?? logical;
                closed[position.X, position.Y] = true;
            }
            return closed;
        }

        private static IEnumerable<Cell> Traverse(bool[,] closed, IReadOnlyList<Cell> starts,
            Cell[,] previous = null, bool[] laneEntries = null)
        {
            int width = closed.GetLength(0);
            int height = closed.GetLength(1);
            // Ô xe được chọn có thể bắt đầu BFS nhưng không được đưa vào hàng đợi lần hai.
            var queue = new Queue<Cell>();
            foreach (Cell start in starts)
            {
                closed[start.X, start.Y] = true;
                queue.Enqueue(start);
            }

            while (queue.Count > 0)
            {
                Cell current = queue.Dequeue();
                yield return current;

                foreach (Cell delta in Directions)
                {
                    int x = current.X + delta.X;
                    int y = current.Y + delta.Y;
                    if (x < 0 || x >= width || y < 0 || y >= height || closed[x, y])
                        continue;
                    // Qua biên một chiều, không dùng làn để quay lại puzzle.
                    if (laneEntries != null && current.Y == ParkingLayout.PuzzleY &&
                        y == ParkingLayout.LaneY && !laneEntries[x])
                        continue;
                    if (laneEntries != null && current.Y == ParkingLayout.LaneY && y == ParkingLayout.PuzzleY)
                        continue;

                    closed[x, y] = true;
                    if (previous != null)
                        previous[x, y] = current;
                    queue.Enqueue(new Cell(x, y));
                }
            }
        }
    }
}
