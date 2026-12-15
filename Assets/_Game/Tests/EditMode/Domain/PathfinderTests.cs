using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Domain
{
    public class PathfinderTests
    {
        private static CarDefinition Car(int id, int x, int y) =>
            new CarDefinition(id, CarColor.Red, new Cell(x, y));

        private static LevelDefinition Level(int width, int height, Cell[] exits,
            CarDefinition[] cars, params Cell[] walls) =>
            new LevelDefinition("fixture", 1, "Test", width, height, 7, walls, exits, cars);

        private static PuzzleState Playing(params int[] ids) =>
            new PuzzleState(ids, Array.Empty<int>(), GameStatus.Playing, LoseReason.None);

        private static void AssertPath(PathResult result, params Cell[] expected)
        {
            Assert.That(result.Found, Is.True);
            Assert.That(result.Failure, Is.EqualTo(MoveFailure.None));
            Assert.That(result.Path, Is.EqualTo(expected));
        }

        private static void AssertFailure(PathResult result, MoveFailure failure)
        {
            Assert.That(result.Found, Is.False);
            Assert.That(result.Failure, Is.EqualTo(failure));
            Assert.That(result.Path, Is.Empty);
        }

        [Test]
        public void U01_StraightPathIncludesStartAndExit()
        {
            var level = Level(1, 4, new[] { new Cell(0, 0) }, new[] { Car(0, 0, 3) });
            var state = Playing(0);
            var result = Pathfinder.FindExitPath(level, state, 0);

            AssertPath(result, new Cell(0, 3), new Cell(0, 2), new Cell(0, 1), new Cell(0, 0));
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.EqualTo(new[] { 0 }));
            Assert.Throws<NotSupportedException>(() => ((IList<Cell>)result.Path)[0] = default);
        }

        [Test]
        public void U02_ShortestDetourAvoidsWallAndOtherCar()
        {
            var level = Level(4, 3, new[] { new Cell(3, 0) },
                new[] { Car(2, 0, 0), Car(5, 2, 1) }, new Cell(1, 0));

            AssertPath(Pathfinder.FindExitPath(level, Playing(2, 5), 2),
                new Cell(0, 0), new Cell(0, 1), new Cell(0, 2), new Cell(1, 2),
                new Cell(2, 2), new Cell(3, 2), new Cell(3, 1), new Cell(3, 0));
        }

        [Test]
        public void U03_CannotEscapeDiagonallyOrAroundTheBoard()
        {
            var level = Level(2, 2, new[] { new Cell(1, 1) }, new[] { Car(7, 0, 0) },
                new Cell(0, 1), new Cell(1, 0));
            var state = Playing(7);

            AssertFailure(Pathfinder.FindExitPath(level, state, 7), MoveFailure.Blocked);
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.Empty);
            Assert.That(state.RemainingCarIds, Is.EqualTo(new[] { 7 }));
            Assert.That(state.Status, Is.EqualTo(GameStatus.Playing));
        }

        [Test]
        public void U03_OtherCarBlocksOnlyCorridor()
        {
            var level = Level(3, 1, new[] { new Cell(2, 0) }, new[] { Car(2, 0, 0), Car(9, 1, 0) });
            var state = Playing(9, 2);

            AssertFailure(Pathfinder.FindExitPath(level, state, 2), MoveFailure.Blocked);
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.EqualTo(new[] { 9 }));
            Assert.That(state.RemainingCarIds, Is.EqualTo(new[] { 2, 9 }));
            Assert.That(state.HolderCarIds, Is.Empty);
        }

        [Test]
        public void U04_SeparateStateWithoutBlockerOpensCorridor()
        {
            var level = Level(3, 1, new[] { new Cell(2, 0) }, new[] { Car(2, 0, 0), Car(9, 1, 0) });
            var before = Playing(2, 9);
            var after = new PuzzleState(new[] { 2 }, new[] { 9 }, GameStatus.Playing, LoseReason.None);

            AssertFailure(Pathfinder.FindExitPath(level, before, 2), MoveFailure.Blocked);
            AssertPath(Pathfinder.FindExitPath(level, before, 9), new Cell(1, 0), new Cell(2, 0));
            AssertPath(Pathfinder.FindExitPath(level, after, 2),
                new Cell(0, 0), new Cell(1, 0), new Cell(2, 0));
            Assert.That(Pathfinder.GetLegalMoves(level, after), Is.EqualTo(new[] { 2 }));
            Assert.That(after.HolderCarIds, Is.EqualTo(new[] { 9 }));
            Assert.That(level.GetCar(9).Position, Is.EqualTo(new Cell(1, 0)));
            AssertFailure(Pathfinder.FindExitPath(level, before, 2), MoveFailure.Blocked);
        }

        [Test]
        public void U05_NearerExitBeatsFirstListedExitAndDirectionPriority()
        {
            var level = Level(4, 5, new[] { new Cell(1, 4), new Cell(3, 1) }, new[] { Car(7, 1, 1) });
            AssertPath(Pathfinder.FindExitPath(level, Playing(7), 7),
                new Cell(1, 1), new Cell(2, 1), new Cell(3, 1));
        }

        [Test]
        public void U05_OnlyDeclaredReachableExitCountsOnOpenBoundary()
        {
            var level = Level(5, 1, new[] { new Cell(0, 0), new Cell(4, 0) },
                new[] { Car(2, 2, 0) }, new Cell(1, 0));
            AssertPath(Pathfinder.FindExitPath(level, Playing(2), 2),
                new Cell(2, 0), new Cell(3, 0), new Cell(4, 0));
        }

        [TestCase(-1, MoveFailure.UnknownCar)]
        [TestCase(1, MoveFailure.UnknownCar)]
        [TestCase(9, MoveFailure.AlreadyRemoved)]
        [TestCase(15, MoveFailure.AlreadyRemoved)]
        public void U06_DistinguishesUnknownFromHeldAndMatchedIds(int id, MoveFailure failure)
        {
            var level = Level(4, 1, new[] { new Cell(3, 0) },
                new[] { Car(2, 0, 0), Car(9, 1, 0), Car(15, 2, 0) });
            var state = new PuzzleState(new[] { 2 }, new[] { 9 }, GameStatus.Playing, LoseReason.None);

            AssertFailure(Pathfinder.FindExitPath(level, state, id), failure);
            Assert.That(state.RemainingCarIds, Is.EqualTo(new[] { 2 }));
            Assert.That(state.HolderCarIds, Is.EqualTo(new[] { 9 }));
            Assert.That(state.Status, Is.EqualTo(GameStatus.Playing));
        }

        [TestCase(GameStatus.Win, LoseReason.None)]
        [TestCase(GameStatus.Lose, LoseReason.Deadlock)]
        public void U06_GameOverPrecedesAllIdChecks(GameStatus status, LoseReason reason)
        {
            var level = Level(2, 1, new[] { new Cell(1, 0) }, new[] { Car(7, 0, 0) });
            var state = new PuzzleState(Array.Empty<int>(), Array.Empty<int>(), status, reason);

            AssertFailure(Pathfinder.FindExitPath(level, state, -1), MoveFailure.GameOver);
            AssertFailure(Pathfinder.FindExitPath(level, state, 7), MoveFailure.GameOver);
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.Empty);
        }

        [Test]
        public void U23_FullHolderEndsSelectionEvenWithOpenPath()
        {
            var level = new LevelDefinition("fixture", 1, "Test", 3, 1, 1,
                Array.Empty<Cell>(), new[] { new Cell(2, 0) }, new[] { Car(5, 0, 0), Car(7, 1, 0) });
            var state = new PuzzleState(new[] { 5 }, new[] { 7 }, GameStatus.Lose, LoseReason.HolderFull);

            AssertFailure(Pathfinder.FindExitPath(level, state, 5), MoveFailure.GameOver);
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.Empty);
        }

        [TestCase(2, 4, 4, 2)]
        [TestCase(4, 2, 2, 0)]
        [TestCase(2, 0, 0, 2)]
        public void U23_TiedExitsUseUpRightDownLeftRegardlessOfListOrder(int x, int y, int otherX, int otherY)
        {
            var level = Level(5, 5, new[] { new Cell(otherX, otherY), new Cell(x, y) },
                new[] { Car(0, 2, 2) });
            var state = Playing(0);

            for (int i = 0; i < 2; i++)
                AssertPath(Pathfinder.FindExitPath(level, state, 0),
                    new Cell(2, 2), new Cell((x + 2) / 2, (y + 2) / 2), new Cell(x, y));
        }

        [Test]
        public void U23_LegalMovesAreSortedReadOnlyAndMatchIndividualPaths()
        {
            var level = Level(5, 3, new[] { new Cell(0, 1), new Cell(4, 1) },
                new[] { Car(int.MaxValue, 1, 1), Car(0, 3, 1), Car(8, 2, 1), Car(42, 0, 2) },
                new Cell(2, 0), new Cell(2, 2));
            var state = Playing(int.MaxValue, 8, 42, 0);
            var legal = Pathfinder.GetLegalMoves(level, state);

            Assert.That(legal, Is.EqualTo(new[] { 0, 42, int.MaxValue }));
            Assert.Throws<NotSupportedException>(() => ((IList<int>)legal).Clear());
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.EqualTo(legal));
            Assert.That(state.RemainingCarIds, Is.EqualTo(new[] { 0, 8, 42, int.MaxValue }));

            // Đối chiếu hai chiều BFS trên cả 16 tập con xe còn đỗ.
            for (int mask = 0; mask < 1 << level.Cars.Count; mask++)
            {
                var ids = level.Cars.Where((_, i) => (mask & (1 << i)) != 0).Select(car => car.Id);
                var subset = Playing(ids.ToArray());
                var expected = subset.RemainingCarIds.Where(id => Pathfinder.FindExitPath(level, subset, id).Found);
                Assert.That(Pathfinder.GetLegalMoves(level, subset), Is.EqualTo(expected), $"mask={mask}");
            }
        }
    }
}
