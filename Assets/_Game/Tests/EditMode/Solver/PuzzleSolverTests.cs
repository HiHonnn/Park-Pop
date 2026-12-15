using System;
using System.Collections.Generic;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Solver;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Solver
{
    public class PuzzleSolverTests
    {
        private static readonly SearchOptions Budget = new SearchOptions(100000, 5000);

        private static LevelDefinition TwoColumns(int capacity)
        {
            // Hai xe đầu 10 và 20 có thể lấy theo cả hai thứ tự.
            // Mỗi cột xen kẽ màu nên không thể ghép ở lượt ba.
            var cars = new[]
            {
                new CarDefinition(10, CarColor.Red, new Cell(0, 1)),
                new CarDefinition(20, CarColor.Blue, new Cell(1, 1)),
                new CarDefinition(0, CarColor.Blue, new Cell(0, 2)),
                new CarDefinition(1, CarColor.Red, new Cell(1, 2)),
                new CarDefinition(2, CarColor.Red, new Cell(0, 3)),
                new CarDefinition(3, CarColor.Blue, new Cell(1, 3))
            };
            return new LevelDefinition("columns", 1, "Test", 2, 4, capacity,
                Array.Empty<Cell>(), new[] { new Cell(0, 0) }, cars);
        }

        private static LevelDefinition SparseLevel(int count)
        {
            const int width = 11;
            var cars = new CarDefinition[count];
            for (int i = 0; i < count; i++)
            {
                int id = i == count - 1 ? int.MaxValue : 64 * i;
                cars[i] = new CarDefinition(id, CarColor.Purple, new Cell(i % width, 1 + i / width));
            }
            return new LevelDefinition("sparse", 1, "Test", width, 2 + (count - 1) / width, 7,
                Array.Empty<Cell>(), new[] { new Cell(0, 0) }, cars);
        }

        private static PuzzleState Apply(LevelDefinition level, PuzzleState state, int id)
        {
            MoveResult move = MoveResolver.TryApplyMove(level, state, id);
            Assert.That(move.Valid, Is.True, $"{level.Id} / {id} / {move.Failure}");
            return move.ResultingState;
        }

        private static void Replay(LevelDefinition level, PuzzleState state, SolverResult result)
        {
            Assert.That(result.Status, Is.EqualTo(SolverStatus.Solvable), level.Id);
            Assert.That(result.SolutionCarIds.Count, Is.EqualTo(state.RemainingCarIds.Count));
            int peak = state.HolderCarIds.Count;
            foreach (int id in result.SolutionCarIds)
            {
                state = Apply(level, state, id);
                peak = Math.Max(peak, state.HolderCarIds.Count);
            }
            Assert.That(state.Status, Is.EqualTo(GameStatus.Win));
            Assert.That(result.PeakHolderUsage, Is.EqualTo(peak));
            Assert.That(result.ElapsedMs, Is.GreaterThanOrEqualTo(0L));
        }

        private static void AssertNoSolution(SolverResult result, SolverStatus expected)
        {
            Assert.That(result.Status, Is.EqualTo(expected));
            Assert.That(result.SolutionCarIds, Is.Empty);
            Assert.That(result.PeakHolderUsage, Is.Zero);
        }

        [TestCase(0, 1)]
        [TestCase(-1, 1)]
        [TestCase(1, 0)]
        [TestCase(1, -1)]
        public void U20_BudgetsMustBePositive(int maxStates, int timeLimitMs)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new SearchOptions(maxStates, timeLimitMs));
        }

        [Test]
        public void U18_BacktracksFromLosingFirstMoveAndKeepsOnlyWinningPath()
        {
            var cars = new[]
            {
                new CarDefinition(0, CarColor.Red, new Cell(0, 1)),
                new CarDefinition(1, CarColor.Blue, new Cell(1, 1)),
                new CarDefinition(2, CarColor.Blue, new Cell(0, 2)),
                new CarDefinition(3, CarColor.Blue, new Cell(1, 2)),
                new CarDefinition(4, CarColor.Red, new Cell(0, 3)),
                new CarDefinition(5, CarColor.Red, new Cell(1, 3))
            };
            var level = new LevelDefinition("branch", 1, "Test", 2, 4, 3,
                Array.Empty<Cell>(), new[] { new Cell(0, 0) }, cars);
            var start = PuzzleRules.CreateInitialState(level);
            var result = PuzzleSolver.Solve(level, start, Budget);

            Replay(level, start, result);
            Assert.That(result.VisitedStates, Is.GreaterThan(cars.Length));
            Assert.That(result.SolutionCarIds[0], Is.EqualTo(1));
            Assert.That(result.PeakHolderUsage, Is.EqualTo(2));
            Assert.That(start.RemainingCarIds, Is.EqualTo(new[] { 0, 1, 2, 3, 4, 5 }));
            Assert.That(start.HolderCarIds, Is.Empty);
            Assert.Throws<NotSupportedException>(() => ((IList<int>)result.SolutionCarIds)[0] = 0);
        }

        [Test]
        public void U18_SparseIdsBeyondOneWordReplayToWinAtExactBudget()
        {
            var level = SparseLevel(66);
            var start = PuzzleRules.CreateInitialState(level);
            var result = PuzzleSolver.Solve(level, start, new SearchOptions(66, 5000));

            Replay(level, start, result);
            Assert.That(result.VisitedStates, Is.EqualTo(66));
            Assert.That(result.PeakHolderUsage, Is.EqualTo(2));
            Assert.That(result.SolutionCarIds, Does.Contain(int.MaxValue));
        }

        [Test]
        public void U18_PeakIncludesStartAndExcludesPreMatchHolder()
        {
            var level = SparseLevel(3);
            var state = Apply(level, PuzzleRules.CreateInitialState(level), 0);
            state = Apply(level, state, 64);
            var result = PuzzleSolver.Solve(level, state, new SearchOptions(1, 5000));

            Replay(level, state, result);
            Assert.That(result.SolutionCarIds, Is.EqualTo(new[] { int.MaxValue }));
            Assert.That(result.PeakHolderUsage, Is.EqualTo(2));
        }

        [Test]
        public void U19_U20_U22_CacheHitNeedsNoExpansionEvenAtExactBudget()
        {
            var level = TwoColumns(3);
            var start = PuzzleRules.CreateInitialState(level);
            var left = Apply(level, Apply(level, start, 10), 20);
            var right = Apply(level, Apply(level, start, 20), 10);
            Assert.That(left.RemainingCarIds, Is.EqualTo(right.RemainingCarIds));
            Assert.That(left.HolderCarIds, Is.Not.EqualTo(right.HolderCarIds));

            // Gốc, hai cách lấy một xe và ba tập hai xe. Lượt ba luôn thua.
            var limited = PuzzleSolver.Solve(level, start, new SearchOptions(5, 5000));
            AssertNoSolution(limited, SolverStatus.LimitReached);
            Assert.That(limited.VisitedStates, Is.EqualTo(5));
            var full = PuzzleSolver.Solve(level, start, new SearchOptions(6, 5000));
            AssertNoSolution(full, SolverStatus.Unsolvable);
            Assert.That(full.VisitedStates, Is.EqualTo(6));
            Assert.That(full.CacheHits, Is.EqualTo(1));

            // Cùng ID màn và xe, khác sức chứa. Không dùng lại kết luận cũ.
            var other = TwoColumns(7);
            var fresh = PuzzleRules.CreateInitialState(other);
            Replay(other, fresh, PuzzleSolver.Solve(other, fresh, Budget));
        }

        [Test]
        public void U19_TerminalStartsNeedNoExpansion()
        {
            var level = TwoColumns(3);
            var state = PuzzleRules.CreateInitialState(level);
            foreach (int id in new[] { 10, 20, 0 })
                state = Apply(level, state, id);
            Assert.That(state.Status, Is.EqualTo(GameStatus.Lose));
            var lost = PuzzleSolver.Solve(level, state, Budget);
            AssertNoSolution(lost, SolverStatus.Unsolvable);
            Assert.That(lost.VisitedStates, Is.Zero);

            level = SparseLevel(3);
            state = PuzzleRules.CreateInitialState(level);
            foreach (int id in new[] { 0, 64, int.MaxValue })
                state = Apply(level, state, id);
            var won = PuzzleSolver.Solve(level, state, Budget);
            Replay(level, state, won);
            Assert.That(won.VisitedStates, Is.Zero);
        }

        [Test]
        public void U20_StateLimitDoesNotDiscardUnknownWinningBranch()
        {
            var level = SparseLevel(3);
            var start = PuzzleRules.CreateInitialState(level);
            var result = PuzzleSolver.Solve(level, start, new SearchOptions(1, 5000));
            AssertNoSolution(result, SolverStatus.LimitReached);
            Assert.That(result.VisitedStates, Is.EqualTo(1));
            Replay(level, start, PuzzleSolver.Solve(level, start, Budget));
        }

        [Test]
        public void U20_TimeLimitInterruptsLargeSearch()
        {
            var level = SparseLevel(660);
            var result = PuzzleSolver.Solve(level, PuzzleRules.CreateInitialState(level),
                new SearchOptions(1000, 1));
            AssertNoSolution(result, SolverStatus.LimitReached);
            Assert.That(result.ElapsedMs, Is.GreaterThanOrEqualTo(1L));
            Assert.That(result.VisitedStates, Is.LessThan(1000));
        }

        [TestCase("level_01")]
        [TestCase("level_02")]
        [TestCase("level_03")]
        public void U21_ReplayFromFreshResourcesState(string levelId)
        {
            var loaded = LevelRepository.LoadAll();
            Assert.That(loaded.Success, Is.True, string.Join("\n", loaded.Errors));
            LevelDefinition level = System.Linq.Enumerable.Single(loaded.Levels, item => item.Id == levelId);
            var result = PuzzleSolver.Solve(level, PuzzleRules.CreateInitialState(level), Budget);
            Replay(level, PuzzleRules.CreateInitialState(level), result);
            UnityEngine.Debug.Log($"{level.Id} Win [{string.Join(", ", result.SolutionCarIds)}] " +
                $"VisitedStates={result.VisitedStates} CacheHits={result.CacheHits} " +
                $"PeakHolderUsage={result.PeakHolderUsage} ElapsedMs={result.ElapsedMs}");
        }
    }
}
