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

        public static PathResult FindExitPath(LevelDefinition level, PuzzleState state, int carId)
        {
            if (state.Status != GameStatus.Playing)
                return new PathResult(MoveFailure.GameOver);

            CarDefinition car = level.Cars.FirstOrDefault(candidate => candidate.Id == carId);
            if (car == null)
                return new PathResult(MoveFailure.UnknownCar);
            if (!state.RemainingCarIds.Contains(carId))
                return new PathResult(MoveFailure.AlreadyRemoved);

            var exits = new HashSet<Cell>(level.Exits);
            var previous = new Cell[level.Width, level.Height];
            foreach (Cell current in Traverse(level, state, new[] { car.Position }, previous))
            {
                if (!exits.Contains(current))
                    continue;

                var path = new List<Cell> { current };
                Cell step = current;
                while (step != car.Position)
                {
                    step = previous[step.X, step.Y];
                    path.Add(step);
                }
                path.Reverse();
                return new PathResult(path);
            }

            return new PathResult(MoveFailure.Blocked);
        }

        public static IReadOnlyList<int> GetLegalMoves(LevelDefinition level, PuzzleState state)
        {
            if (state.Status != GameStatus.Playing || state.RemainingCarIds.Count == 0)
                return Array.Empty<int>();

            // Đường đi hai chiều. Xe thoát được khi kề vùng trống nối với ít nhất một exit.
            var reachable = new HashSet<Cell>(Traverse(level, state, level.Exits));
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

        private static IEnumerable<Cell> Traverse(LevelDefinition level, PuzzleState state,
            IReadOnlyList<Cell> starts, Cell[,] previous = null)
        {
            var closed = new bool[level.Width, level.Height];
            foreach (Cell wall in level.Walls)
                closed[wall.X, wall.Y] = true;
            foreach (int id in state.RemainingCarIds)
            {
                Cell position = level.GetCar(id).Position;
                closed[position.X, position.Y] = true;
            }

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
                    if (x < 0 || x >= level.Width || y < 0 || y >= level.Height || closed[x, y])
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
