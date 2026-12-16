using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Data
{
    public class ParkingReplayTests
    {
        // Tám chuỗi trong Docs/LEVEL_RESULTS.md. Mỗi lần chạy bắt đầu từ JSON logic.
        [TestCase(1, "0 1 2 3 4 5", 2, 0)]
        [TestCase(2, "0 3 5 7 1 8 2 4 6", 3, 0)]
        [TestCase(3, "0 1 2 3 4 5 8 7 11 9 6 10", 6, 0)]
        [TestCase(3, "0 1 2 3 4 5 7", 7, 5)]
        [TestCase(4, "0 1 2 3 4 5 8 6 7 10 9 12 11 14 13 15 16 17", 6, 0)]
        [TestCase(4, "0 1 2 3 4 5 8 6 7 11", 7, 8)]
        [TestCase(5, "0 1 2 3 4 5 7 6 8 10 9 11 14 13 16 12 22 23 21 18 15 17 19 20", 6, 0)]
        [TestCase(5, "0 1 2 3 4 5 7 6 8 10 9 13 11", 7, 11)]
        public void K01_K02_K04_AllSlotsPreserveLegalMovesAndReplay(
            int order, string sequence, int peak, int remaining)
        {
            string name = $"level_{order:00}";
            string json = File.ReadAllText($"Assets/_Game/Resources/Levels/{name}.json");
            var load = LevelRepository.LoadFromJson(new Dictionary<string, string> { [name] = json });
            Assert.That(load.Success, Is.True, string.Join("\n", load.Errors));
            var level = load.Levels.Single();
            var layout = new ParkingLayout(level.Width, level.Height);
            Assert.That(level.Exits.Single().Y, Is.Zero);
            Assert.That(level.Walls.All(w => w.Y > 0), Is.True);
            Assert.That(level.Cars.All(c => c.Position.Y > 0), Is.True);
            var state = PuzzleRules.CreateInitialState(level);
            int[] initialCounts = { 6, 6, 4, 2, 3 };
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.EqualTo(Enumerable.Range(0, initialCounts[order - 1])));

            int maxHeld = 0;
            int steps = 0;
            var remainingIds = new HashSet<int>(level.Cars.Select(car => car.Id));
            foreach (int id in sequence.Split(' ').Select(int.Parse))
            {
                CheckAllSlots(level, layout, state);
                Assert.That(Pathfinder.GetLegalMoves(level, state), Does.Contain(id));
                var move = MoveResolver.TryApplyMove(level, state, id);
                Assert.That(move.Valid, Is.True, $"{name}, xe {id}");
                Assert.That(move.SelectedCarId, Is.EqualTo(id));
                Assert.That(remainingIds.Remove(id), Is.True);
                steps++;
                Assert.That(move.ResultingState.RemainingCarIds, Is.EquivalentTo(remainingIds));
                Assert.That(move.ResultingState.RemainingCarIds.Count, Is.EqualTo(level.Cars.Count - steps));
                Assert.That(state.RemainingCarIds, Does.Contain(id));
                if (order == 3 && state.RemainingCarIds.Count == 6)
                {
                    Assert.That(state.HolderCarIds, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 3 }));
                    CheckTurnSeven(level, move);
                }
                state = move.ResultingState;
                maxHeld = Math.Max(maxHeld, state.HolderCarIds.Count);
            }

            Assert.That(maxHeld, Is.EqualTo(peak));
            Assert.That(state.RemainingCarIds.Count, Is.EqualTo(remaining));
            Assert.That(state.HolderCarIds.Count, Is.EqualTo(remaining == 0 ? 0 : 7));
            Assert.That(state.Status, Is.EqualTo(remaining == 0 ? GameStatus.Win : GameStatus.Lose));
            Assert.That(state.LoseReason, Is.EqualTo(remaining == 0 ? LoseReason.None : LoseReason.HolderFull));
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.Empty);
            // G19. Khi thắng, S = N cho mọi ngưỡng hợp lệ, kể cả cặp mặc định.
            Assert.That(StarScoring.Calculate(state.Status, steps, level.Cars.Count, 0, 1),
                Is.EqualTo(remaining == 0 ? 3 : 0));
        }

        private static void CheckTurnSeven(LevelDefinition level, MoveResult move)
        {
            if (move.SelectedCarId == 8)
            {
                Assert.That(move.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 8, 1, 4, 2, 3 }));
                Assert.That(move.MatchedCarIds, Is.EqualTo(new[] { 0, 5, 8 }));
                Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
                Assert.That(move.Status, Is.EqualTo(GameStatus.Playing));
                return;
            }

            Assert.That(move.SelectedCarId, Is.EqualTo(7));
            Assert.That(move.MatchedCarIds, Is.Empty);
            Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 7, 3 }));
            var rejected = MoveResolver.TryApplyMove(level, move.ResultingState, 8);
            Assert.That(rejected.Failure, Is.EqualTo(MoveFailure.GameOver));
            Assert.That(rejected.ResultingState, Is.SameAs(move.ResultingState));
        }

        private static void CheckAllSlots(LevelDefinition level, ParkingLayout layout, PuzzleState state)
        {
            var legal = Pathfinder.GetLegalMoves(level, state);
            var occupied = new HashSet<Cell>(level.Walls);
            foreach (int id in state.RemainingCarIds)
                occupied.Add(level.GetCar(id).Position);

            foreach (int id in state.RemainingCarIds)
            {
                Cell start = level.GetCar(id).Position;
                var distances = DistancesToBottom(level, start, occupied);
                var exit = Pathfinder.FindExitPath(level, state, id);
                Assert.That(exit.Found, Is.EqualTo(legal.Contains(id)));
                Assert.That(exit.Found, Is.EqualTo(distances.Count > 0));
                for (int i = 0; i < 7; i++)
                {
                    string label = $"{level.Id}, còn {state.RemainingCarIds.Count}, xe {id}, slot {i}";
                    var result = Pathfinder.FindParkingPath(level, state, id, i);
                    Assert.That(result.Failure, Is.EqualTo(exit.Failure), label);
                    if (!exit.Found)
                    {
                        Assert.That(result.Path, Is.Empty, label);
                        continue;
                    }

                    Cell slot = layout.Slot(i);
                    // Từ mỗi ô đáy có thể đi thẳng xuống làn, đi ngang rồi rẽ vào ô.
                    int shortest = distances.Min(p => p.Value + Math.Abs(p.Key + layout.OffsetX - slot.X) + 2);
                    var path = result.Path;
                    Assert.That(path.Count, Is.EqualTo(shortest + 1), label);
                    Assert.That(path.First(), Is.EqualTo(layout.ToDisplay(start)), label);
                    Assert.That(path.Last(), Is.EqualTo(slot), label);
                    for (int j = 1; j < path.Count; j++)
                    {
                        Cell a = path[j - 1], b = path[j];
                        Assert.That(Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y), Is.EqualTo(1), label);
                        if (b.Y >= 2)
                        {
                            var logical = new Cell(b.X - layout.OffsetX, b.Y - 2);
                            Assert.That(a.Y >= 2 && Inside(level, logical) && !occupied.Contains(logical), Is.True, label);
                        }
                        else if (j < path.Count - 1)
                            Assert.That(b.Y == 1 && b.X >= 0 && b.X < layout.Width, Is.True, label);
                    }
                }
            }
        }

        // Đối chứng độc lập trên lưới gốc, không duyệt làn, hàng đỗ hay tường bù.
        private static Dictionary<int, int> DistancesToBottom(LevelDefinition level, Cell start, HashSet<Cell> occupied)
        {
            var bottom = new Dictionary<int, int>();
            var seen = new HashSet<Cell>(occupied);
            var queue = new Queue<(Cell cell, int distance)>();
            queue.Enqueue((start, 0));
            while (queue.Count > 0)
            {
                var (cell, distance) = queue.Dequeue();
                if (cell.Y == 0)
                    bottom[cell.X] = distance;
                Enqueue(cell.X - 1, cell.Y);
                Enqueue(cell.X + 1, cell.Y);
                Enqueue(cell.X, cell.Y - 1);
                Enqueue(cell.X, cell.Y + 1);

                void Enqueue(int x, int y)
                {
                    var next = new Cell(x, y);
                    if (Inside(level, next) && seen.Add(next))
                        queue.Enqueue((next, distance + 1));
                }
            }
            return bottom;
        }

        private static bool Inside(LevelDefinition level, Cell cell) =>
            cell.X >= 0 && cell.X < level.Width && cell.Y >= 0 && cell.Y < level.Height;
    }
}
