using System;
using System.Linq;
using CarMatch.Domain;

namespace CarMatch.Application
{
    // Dữ liệu thử riêng của V02. Không nạp hoặc ghi bất kỳ màn Resources nào.
    internal static class BoardFixtures
    {
        internal static (LevelDefinition level, PuzzleState state) Create(bool wide)
        {
            LevelDefinition level = wide ? MultipleExits() : Corner();
            // Bàn rộng mô phỏng snapshot không còn nhóm xe đỏ.
            int[] remaining = level.Cars.Where(car => !wide || car.Color != CarColor.Red)
                .Select(car => car.Id).ToArray();
            return (level, new PuzzleState(remaining, Array.Empty<int>(), GameStatus.Playing, LoseReason.None));
        }

        private static LevelDefinition Corner()
        {
            return new LevelDefinition("corner", 1, "Bàn thử", 6, 6, 7,
                new[] { new Cell(0, 4), new Cell(4, 2), new Cell(5, 2) },
                new[] { new Cell(2, 0) },
                new[]
                {
                    // Xe đỏ 10 bị chặn ở góc. Xe xanh lá 105 phải rẽ để xuống cửa dưới.
                    new CarDefinition(10, CarColor.Red, new Cell(0, 5)),
                    new CarDefinition(51, CarColor.Blue, new Cell(1, 5)),
                    new CarDefinition(74, CarColor.Blue, new Cell(4, 5)),
                    new CarDefinition(127, CarColor.Yellow, new Cell(2, 4)),
                    new CarDefinition(105, CarColor.Green, new Cell(5, 4)),
                    new CarDefinition(151, CarColor.Purple, new Cell(0, 3)),
                    new CarDefinition(21, CarColor.Red, new Cell(2, 3)),
                    new CarDefinition(146, CarColor.Yellow, new Cell(0, 2)),
                    new CarDefinition(83, CarColor.Green, new Cell(1, 2)),
                    new CarDefinition(63, CarColor.Blue, new Cell(0, 1)),
                    new CarDefinition(131, CarColor.Yellow, new Cell(4, 1)),
                    new CarDefinition(34, CarColor.Red, new Cell(1, 0)),
                    new CarDefinition(175, CarColor.Purple, new Cell(3, 0)),
                    new CarDefinition(97, CarColor.Green, new Cell(4, 0)),
                    new CarDefinition(162, CarColor.Purple, new Cell(5, 0))
                });
        }

        private static LevelDefinition MultipleExits()
        {
            return new LevelDefinition("multiple_exits", 2, "Bàn thử", 9, 7, 7,
                new[] { new Cell(2, 3), new Cell(6, 3), new Cell(3, 4), new Cell(5, 4) },
                new[] { new Cell(0, 3), new Cell(8, 3), new Cell(4, 6) },
                new[]
                {
                    new CarDefinition(0, CarColor.Blue, new Cell(1, 5)),
                    new CarDefinition(5, CarColor.Blue, new Cell(5, 1)),
                    new CarDefinition(11, CarColor.Blue, new Cell(7, 4)),
                    new CarDefinition(20, CarColor.Green, new Cell(2, 1)),
                    new CarDefinition(27, CarColor.Green, new Cell(4, 3)),
                    new CarDefinition(33, CarColor.Green, new Cell(6, 5)),
                    new CarDefinition(45, CarColor.Yellow, new Cell(7, 1)),
                    new CarDefinition(50, CarColor.Yellow, new Cell(3, 5)),
                    new CarDefinition(71, CarColor.Yellow, new Cell(1, 3)),
                    new CarDefinition(80, CarColor.Red, new Cell(1, 4)),
                    new CarDefinition(94, CarColor.Red, new Cell(4, 5)),
                    new CarDefinition(99, CarColor.Red, new Cell(7, 3))
                });
        }
    }
}
