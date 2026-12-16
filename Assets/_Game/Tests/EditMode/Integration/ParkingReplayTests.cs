using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Solver;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Integration
{
    public class ParkingReplayTests
    {
        IReadOnlyList<LevelDefinition> levels;

        [OneTimeSetUp]
        public void LoadReleaseData()
        {
            var load = LevelRepository.LoadAll();
            Assert.That(load.Success, Is.True, string.Join("\n", load.Errors));
            levels = load.Levels;
            Assert.That(levels.Select(l => l.Id), Is.EqualTo(
                new[] { "level_01", "level_02", "level_03", "level_04", "level_05" }));
        }

        // Mỗi số hex là tập ID hợp lệ ngay TRƯỚC lệnh, bit i cho xe i.
        // Mốc Domain 805ea93, chỉ dùng cho 5 màn thật có ID 0..23.
        // Tổng số cạnh tới đích lúc nhận lấy từ bảng UPG-L trong LEVEL_RESULTS.
        [TestCase(1, "0 1 2 3 4 5", 2, 36,
            "3F 3E 3C 38 30 20")]
        [TestCase(2, "0 3 5 7 1 8 2 4 6", 3, 55,
            "3F 3E 36 96 156 154 54 50 40")]
        [TestCase(3, "0 1 2 3 4 5 8 7 11 9 6 10", 6, 105,
            "F 1E 3C 78 F0 1E0 3C0 2C0 A40 240 40 400")]
        [TestCase(3, "0 1 2 3 4 5 7", 7, 53,
            "F 1E 3C 78 F0 1E0 3C0")]
        [TestCase(4, "0 1 2 3 4 5 8 6 7 10 9 12 11 14 13 15 16 17", 6, 182,
            "3 6 C 18 30 E0 3C0 12C0 1680 1E00 5A00 7800 16800 1E000 1A000 38000 30000 20000")]
        [TestCase(4, "0 1 2 3 4 5 8 6 7 11", 7, 96,
            "3 6 C 18 30 E0 3C0 12C0 1680 1E00")]
        [TestCase(5, "0 1 2 3 4 5 7 6 8 10 9 11 14 13 16 12 22 23 21 18 15 17 19 20", 6, 226,
            "7 E 1C 38 70 E0 1C0 C00540 C00700 C00E00 C02A00 C03800 C07000 C23000 C31000 C21000 C28000 A28000 328000 168000 128000 120000 180000 100000")]
        [TestCase(5, "0 1 2 3 4 5 7 6 8 10 9 13 11", 7, 99,
            "7 E 1C 38 70 E0 1C0 C00540 C00700 C00E00 C02A00 C03800 C11800")]
        public void K01_K02_K03_LegalSetsAndDistances(int order, string route, int peak,
            int edges, string masks)
        {
            var level = levels[order - 1];
            var layout = new ParkingLayout(level.Width, level.Height);
            Assert.That(layout.Width, Is.EqualTo(order < 4 ? 7 : 9));
            Assert.That(layout.Height, Is.EqualTo(order == 1 ? 7 : order < 4 ? 9 : 11));
            var ids = route.Split(' ').Select(int.Parse).ToArray();
            var legal = masks.Split(' ').Select(m => Convert.ToInt32(m, 16)).ToArray();
            Assert.That(legal.Length, Is.EqualTo(ids.Length));
            var state = PuzzleRules.CreateInitialState(level);
            int distance = 0, high = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                var expected = Enumerable.Range(0, 24).Where(id => (legal[i] & (1 << id)) != 0).ToArray();
                Assert.That(Pathfinder.GetLegalMoves(level, state), Is.EqualTo(expected), $"step {i + 1}");
                var move = MoveResolver.TryApplyMove(level, state, ids[i]);
                Assert.That(move.Valid, Is.True);
                int destination = move.HolderAfterInsert.ToList().IndexOf(ids[i]);
                // Data.ParkingReplayTests kiểm từng ô. Ở đây so tổng quãng đường theo
                // slot đã cấp cho mỗi lệnh, độc lập với lựa chọn đường của Solver.
                var path = Pathfinder.FindParkingPath(level, state, ids[i], destination);
                Assert.That(path.Found, Is.True, $"step={i + 1}");
                Assert.That(path.Path.Last(), Is.EqualTo(layout.Slot(destination)));
                distance += path.Path.Count - 1;
                state = move.ResultingState;
                high = Math.Max(high, state.HolderCarIds.Count);
            }
            Assert.That(distance, Is.EqualTo(edges));
            Assert.That(high, Is.EqualTo(peak));
            bool lost = peak == 7;
            Assert.That(state.Status, Is.EqualTo(lost ? GameStatus.Lose : GameStatus.Win));
            Assert.That(state.LoseReason, Is.EqualTo(lost ? LoseReason.HolderFull : LoseReason.None));
            Assert.That(state.RemainingCarIds.Count, Is.EqualTo(level.Cars.Count - ids.Length));
            Assert.That(state.HolderCarIds.Count, Is.EqualTo(lost ? 7 : 0));
        }

        [Test]
        public void K03_SolverReplaysWithParkingPaths()
        {
            int count = 0;
            int[] lengths = { 6, 9, 12, 18, 24 };
            int[] a = { 0, 0, 0, 1, 2 };
            int[] b = { 1, 1, 2, 3, 4 };
            for (int i = 0; i < levels.Count; i++)
            {
                var level = levels[i];
                Assert.That(level.Cars.Count, Is.EqualTo(lengths[i]));
                var solved = PuzzleSolver.Solve(level, PuzzleRules.CreateInitialState(level),
                    new SearchOptions(100000, 5000));
                Assert.That(solved.Status, Is.EqualTo(SolverStatus.Solvable));
                var state = PuzzleRules.CreateInitialState(level);
                int steps = 0;
                foreach (int id in solved.SolutionCarIds)
                {
                    var move = MoveResolver.TryApplyMove(level, state, id);
                    Assert.That(move.Valid, Is.True);
                    int slot = move.HolderAfterInsert.ToList().IndexOf(id);
                    Assert.That(Pathfinder.FindParkingPath(level, state, id, slot).Found, Is.True);
                    state = move.ResultingState;
                    steps++;
                    Assert.That(state.RemainingCarIds.Count, Is.EqualTo(level.Cars.Count - steps),
                        $"G19 {level.Id} after {steps} accepted commands");
                    Assert.That(StarScoring.Calculate(state.Status, steps, lengths[i], a[i], b[i]),
                        Is.EqualTo(steps == lengths[i] ? 3 : 0));
                    count++;
                }
                Assert.That(state.Status, Is.EqualTo(GameStatus.Win));
                Assert.That(steps, Is.EqualTo(level.Cars.Count));
                Console.WriteLine($"G19 {level.Id} N={level.Cars.Count} S={steps} replay=Win");
            }
            Assert.That(count, Is.EqualTo(69));
        }

        // Hai kết quả minh họa theo II.D, không phải hai đường đi của DFS.
        [Test]
        public void G18_EqualWinningStepsIgnoreObservedPeak()
        {
            var samples = new[] { (steps: 12, peak: 3), (steps: 12, peak: 5) };
            int minimum = levels[2].Cars.Count;
            Assert.That(minimum, Is.EqualTo(12));
            foreach (var sample in samples)
            {
                int stars = StarScoring.Calculate(GameStatus.Win, sample.steps, minimum, 0, 2);
                Assert.That(stars, Is.EqualTo(3), $"simulated peak={sample.peak}");
            }
            Assert.That(StarScoring.Calculate(GameStatus.Lose, 7, minimum, 0, 2), Is.Zero);
        }

        [Test]
        public void K04_SeventhFromSameParent()
        {
            var level = levels[2];
            var parent = PuzzleRules.CreateInitialState(level);
            for (int id = 0; id < 6; id++) parent = MoveResolver.TryApplyMove(level, parent, id).ResultingState;
            var match = MoveResolver.TryApplyMove(level, parent, 8);
            var loss = MoveResolver.TryApplyMove(level, parent, 7);
            Assert.That(parent.HolderCarIds, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 3 }));
            Assert.That(match.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 8, 1, 4, 2, 3 }));
            Assert.That(match.MatchedCarIds, Is.EqualTo(new[] { 0, 5, 8 }));
            Assert.That(match.ResultingState.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
            Assert.That(match.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(loss.MatchedCarIds, Is.Empty);
            Assert.That(loss.ResultingState.HolderCarIds, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 7, 3 }));
            Assert.That(loss.ResultingState.RemainingCarIds.Count, Is.EqualTo(5));
            Assert.That(loss.Status, Is.EqualTo(GameStatus.Lose));
            Assert.That(loss.LoseReason, Is.EqualTo(LoseReason.HolderFull));
            Assert.That(MoveResolver.TryApplyMove(level, loss.ResultingState, 8).Failure,
                Is.EqualTo(MoveFailure.GameOver));
        }
    }
}
