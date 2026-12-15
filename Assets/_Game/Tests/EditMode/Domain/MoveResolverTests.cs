using System;
using System.Collections.Generic;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Domain
{
    public class MoveResolverTests
    {
        private static readonly LevelDefinition BranchLevel = OpenLevel(
            (0, CarColor.Red), (1, CarColor.Blue), (2, CarColor.Green), (3, CarColor.Yellow),
            (4, CarColor.Blue), (5, CarColor.Red), (6, CarColor.Yellow), (7, CarColor.Green),
            (8, CarColor.Red), (9, CarColor.Green), (10, CarColor.Yellow), (11, CarColor.Blue));

        // Hàng dưới thông đến exit, nên có thể kiểm tra khay độc lập với thứ tự mở đường.
        private static LevelDefinition OpenLevel(params (int id, CarColor color)[] entries)
        {
            var cars = new CarDefinition[entries.Length];
            for (int i = 0; i < cars.Length; i++)
                cars[i] = new CarDefinition(entries[i].id, entries[i].color, new Cell(i, 1));

            return new LevelDefinition("open", 1, "Test", cars.Length, 2, 7,
                Array.Empty<Cell>(), new[] { new Cell(0, 0) }, cars);
        }

        private static LevelDefinition Corridor(int capacity, bool separated)
        {
            var walls = separated ? new[] { new Cell(2, 0) } : Array.Empty<Cell>();
            var cars = new[]
            {
                new CarDefinition(30, CarColor.Blue, new Cell(3, 0)),
                new CarDefinition(10, CarColor.Red, new Cell(1, 0))
            };
            return new LevelDefinition("corridor", 1, "Test", 4, 1, capacity,
                walls, new[] { new Cell(0, 0) }, cars);
        }

        private static PuzzleState BeforeSeventhPick()
        {
            var state = PuzzleRules.CreateInitialState(BranchLevel);
            for (int id = 0; id < 6; id++)
            {
                var move = MoveResolver.TryApplyMove(BranchLevel, state, id);
                AssertAccepted(move, id, GameStatus.Playing, LoseReason.None);
                state = move.ResultingState;
            }
            Assert.That(state.HolderCarIds, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 3 }));
            return state;
        }

        private static void AssertAccepted(MoveResult move, int id, GameStatus status, LoseReason reason)
        {
            Assert.That(move.Valid, Is.True);
            Assert.That(move.Failure, Is.EqualTo(MoveFailure.None));
            Assert.That(move.SelectedCarId, Is.EqualTo(id));
            Assert.That(move.Status, Is.EqualTo(status));
            Assert.That(move.LoseReason, Is.EqualTo(reason));
            Assert.That(move.ResultingState.Status, Is.EqualTo(status));
            Assert.That(move.ResultingState.LoseReason, Is.EqualTo(reason));
        }

        private static void AssertRejected(LevelDefinition level, PuzzleState state, int id, MoveFailure failure)
        {
            var move = MoveResolver.TryApplyMove(level, state, id);

            Assert.That(move.Valid, Is.False);
            Assert.That(move.Failure, Is.EqualTo(failure));
            Assert.That(move.SelectedCarId, Is.EqualTo(id));
            Assert.That(move.ResultingState, Is.SameAs(state));
            Assert.That(move.Status, Is.EqualTo(state.Status));
            Assert.That(move.LoseReason, Is.EqualTo(state.LoseReason));
            Assert.That(move.Path, Is.Empty);
            Assert.That(move.HolderAfterInsert, Is.Empty);
            Assert.That(move.MatchedCarIds, Is.Empty);
        }

        [Test]
        public void CreateInitialState_IncludesAllSparseIdsAndStartsFresh()
        {
            var level = OpenLevel((int.MaxValue, CarColor.Red), (0, CarColor.Red), (42, CarColor.Red));
            var start = PuzzleRules.CreateInitialState(level);
            Assert.That(start.RemainingCarIds, Is.EqualTo(new[] { 0, 42, int.MaxValue }));
            Assert.That(start.HolderCarIds, Is.Empty);
            Assert.That(start.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(start.LoseReason, Is.EqualTo(LoseReason.None));

            var move = MoveResolver.TryApplyMove(level, start, int.MaxValue);
            AssertAccepted(move, int.MaxValue, GameStatus.Playing, LoseReason.None);
            Assert.That(move.ResultingState.RemainingCarIds, Is.EqualTo(new[] { 0, 42 }));
            Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(new[] { int.MaxValue }));

            var restart = PuzzleRules.CreateInitialState(level);
            Assert.That(restart, Is.Not.SameAs(start));
            Assert.That(restart.RemainingCarIds, Is.EqualTo(start.RemainingCarIds));
            Assert.That(restart.HolderCarIds, Is.Empty);
        }

        [TestCase(-1)]
        [TestCase(12)]
        public void U06_UnknownIdKeepsOriginalState(int id)
        {
            AssertRejected(BranchLevel, BeforeSeventhPick(), id, MoveFailure.UnknownCar);
        }

        [TestCase(1)]
        [TestCase(8)]
        public void U06_HeldAndMatchedCarsAreAlreadyRemoved(int id)
        {
            var state = MoveResolver.TryApplyMove(BranchLevel, BeforeSeventhPick(), 8).ResultingState;
            AssertRejected(BranchLevel, state, id, MoveFailure.AlreadyRemoved);
            Assert.That(state.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
        }

        [Test]
        public void U09_SeventhPickMatchesBeforeCapacityCheck()
        {
            var move = MoveResolver.TryApplyMove(BranchLevel, BeforeSeventhPick(), 8);

            AssertAccepted(move, 8, GameStatus.Playing, LoseReason.None);
            Assert.That(move.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 8, 1, 4, 2, 3 }));
            Assert.That(move.MatchedCarIds, Is.EqualTo(new[] { 0, 5, 8 }));
            Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
            Assert.That(move.ResultingState.RemainingCarIds, Is.EqualTo(new[] { 6, 7, 9, 10, 11 }));
        }

        [Test]
        public void U10_SeventhPickWithoutMatchLosesWithFiveCarsRemaining()
        {
            var move = MoveResolver.TryApplyMove(BranchLevel, BeforeSeventhPick(), 7);

            AssertAccepted(move, 7, GameStatus.Lose, LoseReason.HolderFull);
            Assert.That(move.MatchedCarIds, Is.Empty);
            Assert.That(move.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 7, 3 }));
            Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(move.HolderAfterInsert));
            Assert.That(move.ResultingState.RemainingCarIds, Is.EqualTo(new[] { 6, 8, 9, 10, 11 }));
        }

        [Test]
        public void U11_LastTripleEmptiesBothListsAndWins()
        {
            var level = OpenLevel((90, CarColor.Purple), (0, CarColor.Purple), (12, CarColor.Purple));
            var start = PuzzleRules.CreateInitialState(level);
            var first = MoveResolver.TryApplyMove(level, start, 90);
            var second = MoveResolver.TryApplyMove(level, first.ResultingState, 12);
            var final = MoveResolver.TryApplyMove(level, second.ResultingState, 0);

            AssertAccepted(final, 0, GameStatus.Win, LoseReason.None);
            Assert.That(final.MatchedCarIds, Is.EqualTo(new[] { 90, 12, 0 }));
            Assert.That(final.ResultingState.RemainingCarIds, Is.Empty);
            Assert.That(final.ResultingState.HolderCarIds, Is.Empty);
            AssertRejected(level, final.ResultingState, 0, MoveFailure.GameOver);
        }

        [Test]
        public void U12_RemovingOnlyReachableCarLeavesDeadlock()
        {
            var level = Corridor(7, true);
            var start = PuzzleRules.CreateInitialState(level);
            Assert.That(start.Status, Is.EqualTo(GameStatus.Playing));

            var move = MoveResolver.TryApplyMove(level, start, 10);
            AssertAccepted(move, 10, GameStatus.Lose, LoseReason.Deadlock);
            Assert.That(move.ResultingState.RemainingCarIds, Is.EqualTo(new[] { 30 }));
            Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(new[] { 10 }));
        }

        [TestCase(-1)]
        [TestCase(7)]
        [TestCase(8)]
        public void U13_GameOverPrecedesUnknownRemovedAndReachableIds(int id)
        {
            var lost = MoveResolver.TryApplyMove(BranchLevel, BeforeSeventhPick(), 7).ResultingState;
            AssertRejected(BranchLevel, lost, id, MoveFailure.GameOver);
        }

        [Test]
        public void U14_ParentAndSiblingAreIndependentAcrossFurtherMoves()
        {
            var parent = BeforeSeventhPick();
            var left = MoveResolver.TryApplyMove(BranchLevel, parent, 8).ResultingState;
            var right = MoveResolver.TryApplyMove(BranchLevel, parent, 7).ResultingState;
            var next = MoveResolver.TryApplyMove(BranchLevel, left, 7);

            AssertAccepted(next, 7, GameStatus.Playing, LoseReason.None);
            Assert.That(next.ResultingState.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 7, 3 }));
            Assert.That(parent.RemainingCarIds, Is.EqualTo(new[] { 6, 7, 8, 9, 10, 11 }));
            Assert.That(parent.HolderCarIds, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 3 }));
            Assert.That(parent.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(left.RemainingCarIds, Is.EqualTo(new[] { 6, 7, 9, 10, 11 }));
            Assert.That(left.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
            Assert.That(right.RemainingCarIds, Is.EqualTo(new[] { 6, 8, 9, 10, 11 }));
            Assert.That(right.HolderCarIds, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 7, 3 }));
            Assert.That(right.LoseReason, Is.EqualTo(LoseReason.HolderFull));
        }

        [Test]
        public void U25_IsolatedBoardIsDeadlockedAtCreation()
        {
            var level = new LevelDefinition("isolated", 1, "Test", 3, 1, 7,
                new[] { new Cell(1, 0) }, new[] { new Cell(0, 0) },
                new[] { new CarDefinition(99, CarColor.Red, new Cell(2, 0)) });
            var state = PuzzleRules.CreateInitialState(level);

            Assert.That(state.Status, Is.EqualTo(GameStatus.Lose));
            Assert.That(state.LoseReason, Is.EqualTo(LoseReason.Deadlock));
            Assert.That(state.RemainingCarIds, Is.EqualTo(new[] { 99 }));
            Assert.That(state.HolderCarIds, Is.Empty);
            AssertRejected(level, state, 99, MoveFailure.GameOver);
        }

        [TestCase(1, LoseReason.HolderFull)]
        [TestCase(7, LoseReason.ResidualHolder)]
        public void U25_EmptyBoardWithUnmatchedCarChecksCapacityFirst(int capacity, LoseReason reason)
        {
            var level = new LevelDefinition("single", 1, "Test", 2, 1, capacity,
                Array.Empty<Cell>(), new[] { new Cell(0, 0) },
                new[] { new CarDefinition(42, CarColor.Red, new Cell(1, 0)) });

            var move = MoveResolver.TryApplyMove(level, PuzzleRules.CreateInitialState(level), 42);
            AssertAccepted(move, 42, GameStatus.Lose, reason);
            Assert.That(move.ResultingState.RemainingCarIds, Is.Empty);
            Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(new[] { 42 }));
        }

        [Test]
        public void U25_HolderFullPrecedesSimultaneousDeadlock()
        {
            var level = Corridor(1, true);
            var move = MoveResolver.TryApplyMove(level, PuzzleRules.CreateInitialState(level), 10);

            AssertAccepted(move, 10, GameStatus.Lose, LoseReason.HolderFull);
            var board = new PuzzleState(new[] { 30 }, Array.Empty<int>(), GameStatus.Playing, LoseReason.None);
            Assert.That(Pathfinder.GetLegalMoves(level, board), Is.Empty);
        }

        [Test]
        public void U26_BlockedMoveHasNoEffectsAndRemovingBlockerOpensPath()
        {
            var level = Corridor(7, false);
            var start = PuzzleRules.CreateInitialState(level);
            AssertRejected(level, start, 30, MoveFailure.Blocked);
            var first = MoveResolver.TryApplyMove(level, start, 10);
            var second = MoveResolver.TryApplyMove(level, first.ResultingState, 30);

            AssertAccepted(first, 10, GameStatus.Playing, LoseReason.None);
            Assert.That(second.Valid, Is.True);
            Assert.That(second.Path, Is.EqualTo(new[]
            {
                new Cell(3, 0), new Cell(2, 0), new Cell(1, 0), new Cell(0, 0)
            }));
            AssertRejected(level, start, 30, MoveFailure.Blocked);
        }

        [Test]
        public void U26_MatchSnapshotsStayReadOnlyAfterFurtherMoves()
        {
            var before = BeforeSeventhPick();
            var matched = MoveResolver.TryApplyMove(BranchLevel, before, 8);
            var next = MoveResolver.TryApplyMove(BranchLevel, matched.ResultingState, 7);
            Assert.That(next.Valid, Is.True);

            Assert.That(matched.Path, Is.EqualTo(Pathfinder.FindExitPath(BranchLevel, before, 8).Path));
            Assert.That(matched.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 8, 1, 4, 2, 3 }));
            Assert.That(matched.MatchedCarIds, Is.EqualTo(new[] { 0, 5, 8 }));
            Assert.That(matched.ResultingState.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
            AssertReadOnly(matched.Path);
            AssertReadOnly(matched.HolderAfterInsert);
            AssertReadOnly(matched.MatchedCarIds);
            AssertReadOnly(matched.ResultingState.RemainingCarIds);
            AssertReadOnly(matched.ResultingState.HolderCarIds);
        }

        private static void AssertReadOnly<T>(IReadOnlyList<T> values)
        {
            if (values is IList<T> list)
                Assert.Throws<NotSupportedException>(() => list[0] = default);
            if (values is System.Collections.IList untyped)
                Assert.Throws<NotSupportedException>(() => untyped.Clear());
        }

        [TestCase(GameStatus.Win, LoseReason.None)]
        [TestCase(GameStatus.Lose, LoseReason.Deadlock)]
        public void EvaluateStatus_RechecksOpenBoardButResolverHonorsTerminalFlag(
            GameStatus oldStatus, LoseReason oldReason)
        {
            var level = Corridor(7, false);
            var stale = new PuzzleState(new[] { 30 }, new[] { 10 }, oldStatus, oldReason);

            Assert.That(PuzzleRules.EvaluateStatus(level, stale), Is.EqualTo(GameStatus.Playing));
            Assert.That(stale.Status, Is.EqualTo(oldStatus));
            Assert.That(stale.LoseReason, Is.EqualTo(oldReason));
            AssertRejected(level, stale, 30, MoveFailure.GameOver);
        }

        [Test]
        public void EvaluateStatus_RechecksTerminalConditionsRegardlessOfOldFlags()
        {
            var level = Corridor(1, true);
            var empty = Array.Empty<int>();
            var full = new PuzzleState(new[] { 10 }, new[] { 30 }, GameStatus.Win, LoseReason.None);
            var blocked = new PuzzleState(new[] { 30 }, empty, GameStatus.Playing, LoseReason.None);
            var cleared = new PuzzleState(empty, empty, GameStatus.Lose, LoseReason.HolderFull);
            var residual = new PuzzleState(empty, new[] { 10 }, GameStatus.Win, LoseReason.None);

            Assert.That(PuzzleRules.EvaluateStatus(level, full), Is.EqualTo(GameStatus.Lose));
            Assert.That(PuzzleRules.EvaluateStatus(level, blocked), Is.EqualTo(GameStatus.Lose));
            Assert.That(PuzzleRules.EvaluateStatus(level, cleared), Is.EqualTo(GameStatus.Win));
            Assert.That(PuzzleRules.EvaluateStatus(Corridor(7, true), residual), Is.EqualTo(GameStatus.Lose));
        }
    }
}
