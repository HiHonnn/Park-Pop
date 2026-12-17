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
                new[] { "level_01", "level_02", "level_03", "level_04", "level_05", "level_06" }));
        }

        // Mỗi số hex là tập ID hợp lệ ngay TRƯỚC lệnh, bit i cho xe i.
        // Mốc Domain 805ea93, chỉ dùng cho 5 màn thật có ID 0..23.
        // Đếm cạnh tới ô được cấp lúc nhận. Màn 4A và 5A đổi đích do đổi màu.
        [TestCase(1, "0 1 2 3 4 5", 2, 36,
            "3F 3E 3C 38 30 20")]
        [TestCase(2, "0 3 5 7 1 8 2 4 6", 3, 55,
            "3F 3E 36 96 156 154 54 50 40")]
        [TestCase(3, "0 1 2 3 4 5 8 7 11 9 6 10", 6, 105,
            "F 1E 3C 78 F0 1E0 3C0 2C0 A40 240 40 400")]
        [TestCase(3, "0 1 2 3 4 5 7", 7, 53,
            "F 1E 3C 78 F0 1E0 3C0")]
        [TestCase(4, "0 1 2 3 4 5 8 6 7 10 9 12 11 14 13 15 16 17", 6, 180,
            "3 6 C 18 30 E0 3C0 12C0 1680 1E00 5A00 7800 16800 1E000 1A000 38000 30000 20000")]
        [TestCase(4, "0 1 2 3 4 5 8 6 7 11 10 14 15", 7, 135,
            "3 6 C 18 30 E0 3C0 12C0 1680 1E00 9600 D200 9200")]
        [TestCase(5, "0 1 2 3 4 5 7 6 8 10 9 11 14 13 16 12 22 23 21 18 15 17 19 20", 6, 224,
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
            int[] lengths = { 6, 9, 12, 18, 24, 18 };
            var catalog = LevelRulesCatalog.Load(levels.Select(level => level.Id));
            for (int i = 0; i < levels.Count; i++)
            {
                var level = levels[i];
                Assert.That(level.Cars.Count, Is.EqualTo(lengths[i]));
                var rules = catalog.For(level.Id);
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
                    Assert.That(TimeStarPolicy.Calculate(state.Status, rules.ThreeStarCs,
                        rules.ThreeStarCs, rules.TwoStarCs),
                        Is.EqualTo(steps == lengths[i] ? 3 : 0));
                    count++;
                }
                Assert.That(state.Status, Is.EqualTo(GameStatus.Win));
                Assert.That(steps, Is.EqualTo(level.Cars.Count));
                if (i == 4) Assert.That(count, Is.EqualTo(69));
                Console.WriteLine($"G19 {level.Id} N={level.Cars.Count} S={steps} replay=Win");
            }
            Assert.That(count, Is.EqualTo(87));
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
                Assert.That(sample.steps, Is.EqualTo(minimum));
                int stars = TimeStarPolicy.Calculate(GameStatus.Win, 1600, 1600, 2600);
                Assert.That(stars, Is.EqualTo(3), $"simulated peak={sample.peak}");
            }
            Assert.That(TimeStarPolicy.Calculate(GameStatus.Lose, 0, 1600, 2600), Is.Zero);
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

        static readonly int[] SixWin = { 0, 1, 2, 3, 4, 5, 8, 6, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17 };

        [Test]
        public void T15_T21_SixthLevelSeventhChoiceDoesNotMutateParent()
        {
            var level = levels[5];
            var parent = PuzzleRules.CreateInitialState(level);
            Assert.That(Pathfinder.GetLegalMoves(level, parent), Is.EqualTo(new[] { 0, 1, 2 }));
            for (int id = 0; id < 6; id++)
            {
                var move = MoveResolver.TryApplyMove(level, parent, id);
                Assert.That(move.Valid, Is.True);
                parent = move.ResultingState;
            }
            Assert.That(Pathfinder.GetLegalMoves(level, parent), Is.EqualTo(new[] { 6, 7, 8 }));
            var winPath = MoveResolver.TryApplyMove(level, parent, 8);
            var loss = MoveResolver.TryApplyMove(level, parent, 6);
            Assert.That(parent.HolderCarIds, Is.EqualTo(new[] { 0, 4, 1, 5, 2, 3 }));
            Assert.That(parent.RemainingCarIds, Is.EquivalentTo(Enumerable.Range(6, 12)));
            Assert.That(winPath.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(winPath.HolderAfterInsert, Is.EqualTo(new[] { 0, 4, 8, 1, 5, 2, 3 }));
            Assert.That(winPath.MatchedCarIds, Is.EqualTo(new[] { 0, 4, 8 }));
            Assert.That(winPath.ResultingState.HolderCarIds, Is.EqualTo(new[] { 1, 5, 2, 3 }));
            Assert.That(loss.Status, Is.EqualTo(GameStatus.Lose));
            Assert.That(loss.LoseReason, Is.EqualTo(LoseReason.HolderFull));
            Assert.That(loss.MatchedCarIds, Is.Empty);
            Assert.That(loss.ResultingState.HolderCarIds, Is.EqualTo(new[] { 0, 4, 1, 5, 2, 6, 3 }));
            Assert.That(loss.ResultingState.RemainingCarIds.Count, Is.EqualTo(11));
            Assert.That(MoveResolver.TryApplyMove(level, loss.ResultingState, 8).Failure,
                Is.EqualTo(MoveFailure.GameOver));
        }

        static void ReplayWin(LevelDefinition level, int[] ids)
        {
            var state = PuzzleRules.CreateInitialState(level);
            foreach (int id in ids)
            {
                var move = MoveResolver.TryApplyMove(level, state, id);
                Assert.That(move.Valid, Is.True, $"car {id}");
                int slot = move.HolderAfterInsert.ToList().IndexOf(id);
                Assert.That(Pathfinder.FindParkingPath(level, state, id, slot).Found, Is.True);
                state = move.ResultingState;
            }
            Assert.That(state.Status, Is.EqualTo(GameStatus.Win));
            Assert.That(state.RemainingCarIds, Is.Empty);
            Assert.That(state.HolderCarIds, Is.Empty);
        }

        [TestCase(4, "0 2 4 6 7 10", 1, 11)]
        [TestCase(5, "1 2 4 5 7 22 23 20 19 17 14 21 18", 15, 8)]
        public void SameColorChoicesCanLeaveDifferentSolutions(int order, string prefix, int safe, int trap)
        {
            var level = levels[order - 1];
            var parent = PuzzleRules.CreateInitialState(level);
            foreach (int id in prefix.Split(' ').Select(int.Parse))
            {
                var step = MoveResolver.TryApplyMove(level, parent, id);
                Assert.That(step.Valid, Is.True);
                parent = step.ResultingState;
            }
            Assert.That(level.GetCar(safe).Color, Is.EqualTo(level.GetCar(trap).Color));
            foreach (int id in new[] { safe, trap })
            {
                var step = MoveResolver.TryApplyMove(level, parent, id);
                Assert.That(step.Valid, Is.True);
                Assert.That(step.Status, Is.EqualTo(GameStatus.Playing));
                Assert.That(step.MatchedCarIds.Count, Is.EqualTo(order == 4 ? 3 : 0));
                var result = PuzzleSolver.Solve(level, step.ResultingState, new SearchOptions(100000, 5000));
                Assert.That(result.Status, Is.EqualTo(id == safe ? SolverStatus.Solvable : SolverStatus.Unsolvable));
            }
        }

        [TestCase(17990000L, 1799, 3)]
        [TestCase(18000000L, 1800, 3)]
        [TestCase(18004000L, 1800, 3)]
        [TestCase(18005000L, 1801, 2)]
        [TestCase(18010000L, 1801, 2)]
        [TestCase(29990000L, 2999, 2)]
        [TestCase(30000000L, 3000, 2)]
        [TestCase(30004000L, 3000, 2)]
        [TestCase(30005000L, 3001, 1)]
        [TestCase(30010000L, 3001, 1)]
        public void T02_T03_SameSixthWinDifferentActiveTimes(long us, int cs, int stars)
        {
            ReplayWin(levels[5], SixWin);
            var rules = LevelRulesCatalog.Load(levels.Select(l => l.Id)).For("level_06");
            long actual = TimeStarPolicy.ToCentiseconds(us);
            Assert.That(actual, Is.EqualTo(cs));
            Assert.That(TimeStarPolicy.Calculate(GameStatus.Win, actual, rules.ThreeStarCs, rules.TwoStarCs),
                Is.EqualTo(stars));
        }

        static string Asset(string path) => UnityEngine.Resources.Load<UnityEngine.TextAsset>(path).text;

        static string AppendRow(string json, string row) => json.Insert(json.LastIndexOf(']'), "," + row);

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void T21_T23_SeventhJsonAndRulesStayInMemory(bool traffic, bool defaults)
        {
            var sources = levels.ToDictionary(l => l.Id, l => Asset("Levels/" + l.Id));
            sources.Add("00_qa", @"{""schemaVersion"":1,""id"":""qa_seven"",""order"":7,
                ""displayName"":""Seven"",""width"":3,""height"":3,""holderCapacity"":7,
                ""walls"":[],""exits"":[{""x"":1,""y"":0}],""cars"":[
                {""id"":42,""color"":""Green"",""x"":0,""y"":2},
                {""id"":7,""color"":""Green"",""x"":1,""y"":2},
                {""id"":81,""color"":""Green"",""x"":2,""y"":2}]}");
            var result = LevelRepository.LoadFromJson(sources);
            Assert.That(result.Success, Is.True, string.Join(", ", result.Errors));
            Assert.That(result.Levels.Count, Is.EqualTo(7));
            var seven = result.Levels.Last();
            Assert.That(seven.Id, Is.EqualTo("qa_seven"));
            string stars = Asset("Scoring/Stars"), road = Asset("Scoring/Traffic");
            if (!defaults) stars = AppendRow(stars,
                @"{""levelId"":""qa_seven"",""threeStarCs"":1100,""twoStarCs"":1700}");
            if (traffic) road = AppendRow(road,
                @"{""levelId"":""qa_seven"",""firstWarningMs"":1000,""warningMs"":500,""crossingMs"":900,
                   ""openAfterCrossingMs"":2000,""vehicle"":""Compact"",""direction"":""LeftToRight""}");
            var catalog = LevelRulesCatalog.Parse(stars, road, result.Levels.Select(l => l.Id));
            var rule = catalog.For(seven.Id);
            Assert.That(rule.UsesDefault, Is.EqualTo(defaults));
            Assert.That(rule.ThreeStarCs, Is.EqualTo(defaults ? 3000 : 1100));
            Assert.That(rule.TwoStarCs, Is.EqualTo(defaults ? 5000 : 1700));
            int a = rule.ThreeStarCs, b = rule.TwoStarCs;
            Assert.That(new[] { a, a + 1, b, b + 1 }.Select(cs => TimeStarPolicy.Calculate(GameStatus.Win, cs, a, b)),
                Is.EqualTo(new[] { 3, 2, 2, 1 }));
            if (traffic)
            {
                var cfg = rule.Traffic;
                Assert.That(cfg, Is.Not.Null);
                Assert.That(new[] { cfg.FirstWarningMs, cfg.WarningMs, cfg.CrossingMs, cfg.OpenAfterCrossingMs },
                    Is.EqualTo(new[] { 1000, 500, 900, 2000 }));
            }
            else Assert.That(rule.Traffic, Is.Null);
            Assert.That(catalog.For("level_06").Traffic.FirstWarningMs, Is.EqualTo(5000));
            ReplayWin(seven, new[] { 42, 7, 81 });
            var solved = PuzzleSolver.Solve(seven, PuzzleRules.CreateInitialState(seven), new SearchOptions(1000, 5000));
            Assert.That(solved.Status, Is.EqualTo(SolverStatus.Solvable));
            ReplayWin(seven, solved.SolutionCarIds.ToArray());
            Assert.That(LevelRepository.LoadAll().Levels.Select(l => l.Id), Is.EqualTo(levels.Select(l => l.Id)));
            Assert.Throws<FormatException>(() => LevelRulesCatalog.Load(levels.Select(l => l.Id)).For(seven.Id));
        }

        [Test]
        public void T23_ReleaseTablesRequireFullCatalogueAndRejectCorruption()
        {
            var ids = levels.Select(l => l.Id).ToArray();
            var catalog = LevelRulesCatalog.Load(ids);
            Assert.That(ids.Select(id => catalog.For(id).ThreeStarCs), Is.EqualTo(new[] { 800, 1200, 1600, 2300, 3200, 1800 }));
            Assert.That(ids.Select(id => catalog.For(id).TwoStarCs), Is.EqualTo(new[] { 1400, 2000, 2600, 3600, 4800, 3000 }));
            Assert.That(ids.All(id => !catalog.For(id).UsesDefault), Is.True);
            Assert.That(ids.Where(id => catalog.For(id).Traffic != null), Is.EqualTo(new[] { "level_06" }));
            var cfg = catalog.For("level_06").Traffic;
            Assert.That(new[] { cfg.FirstWarningMs, cfg.WarningMs, cfg.CrossingMs, cfg.OpenAfterCrossingMs },
                Is.EqualTo(new[] { 5000, 2000, 2000, 8000 }));
            Assert.That(cfg.Vehicle, Is.EqualTo("Compact"));
            Assert.That(cfg.Direction, Is.EqualTo("LeftToRight"));
            string stars = Asset("Scoring/Stars"), road = Asset("Scoring/Traffic");
            Assert.Throws<FormatException>(() => LevelRulesCatalog.Parse(stars, road, ids.Take(5)));
            Assert.Throws<FormatException>(() => LevelRulesCatalog.Parse(stars, null, ids));
            var duplicate = AppendRow(stars, @"{""levelId"":""level_06"",""threeStarCs"":1,""twoStarCs"":2}");
            Assert.That(Assert.Throws<FormatException>(() => LevelRulesCatalog.Parse(duplicate, road, ids)).Message,
                Does.Contain("level_06").And.Contain("Stars"));
            Assert.That(Assert.Throws<FormatException>(() =>
                LevelRulesCatalog.Parse(stars, road.Replace("LeftToRight", "Unknown"), ids)).Message,
                Does.Contain("direction").And.Contain("Traffic"));
        }
    }
}
