using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Domain
{
    public class ParkingTests
    {
        [TestCase(1, 1, 7, 3, 3)]
        [TestCase(5, 5, 7, 7, 1)]
        [TestCase(6, 6, 7, 9, 0)]
        [TestCase(7, 7, 7, 9, 0)]
        [TestCase(8, 8, 9, 11, 0)]
        [TestCase(9, 9, 9, 11, 0)]
        [TestCase(11, 9, 11, 11, 0)]
        [TestCase(64, 64, 65, 67, 0)]
        public void K01_LayoutPadsOutsidePuzzleAndCentersSevenSlots(
            int width, int height, int expectedWidth, int expectedHeight, int left)
        {
            var layout = new ParkingLayout(width, height);
            Assert.That(layout.Width, Is.EqualTo(expectedWidth));
            Assert.That(layout.Height, Is.EqualTo(expectedHeight));
            Assert.That(layout.OffsetX, Is.EqualTo(left));
            Assert.That(layout.ToDisplay(new Cell(0, 0)), Is.EqualTo(new Cell(left, 2)));
            Assert.That(layout.ToDisplay(new Cell(width - 1, height - 1)),
                Is.EqualTo(new Cell(left + width - 1, height + 1)));

            for (int i = 0; i < 7; i++)
                Assert.That(layout.Slot(i), Is.EqualTo(new Cell(expectedWidth / 2 - 3 + i, 0)));
            Assert.Throws<ArgumentOutOfRangeException>(() => layout.Slot(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => layout.Slot(7));
        }

        private static LevelDefinition Fixture(int width, int height, Cell[] exits,
            CarDefinition[] cars, params Cell[] walls) =>
            new LevelDefinition("parking", 1, "Test", width, height, 7, walls, exits, cars);

        private static CarDefinition Car(int id, int x, int y) =>
            new CarDefinition(id, CarColor.Red, new Cell(x, y));

        private static PuzzleState Playing(params int[] ids) =>
            new PuzzleState(ids, Array.Empty<int>(), GameStatus.Playing, LoseReason.None);

        [Test]
        public void K02_PathAvoidsCenterAndReachesSlotBeyondNarrowPuzzle()
        {
            var level = Fixture(5, 2, new[] { new Cell(2, 0) }, new[] { Car(int.MaxValue, 0, 1) });
            var state = PuzzleRules.CreateInitialState(level);
            var result = Pathfinder.FindParkingPath(level, state, int.MaxValue, 0);

            Assert.That(result.Path, Is.EqualTo(new[]
            {
                new Cell(1, 3), new Cell(1, 2), new Cell(1, 1), new Cell(0, 1), new Cell(0, 0)
            }));
            Assert.That(result.Failure, Is.EqualTo(MoveFailure.None));
            Assert.That(state.RemainingCarIds, Is.EqualTo(new[] { int.MaxValue }));
            Assert.Throws<NotSupportedException>(() => ((IList<Cell>)result.Path).Clear());
        }

        [Test]
        public void K02_ShortestPathIncludesLaneDistanceAndBreaksTiesRightBeforeDown()
        {
            var level = Fixture(7, 2, new[] { new Cell(0, 0) }, new[] { Car(8, 1, 1) });
            var state = Playing(8);
            var expected = new[]
            {
                new Cell(1, 3), new Cell(2, 3), new Cell(3, 3), new Cell(3, 2),
                new Cell(3, 1), new Cell(3, 0)
            };
            Assert.That(Pathfinder.FindParkingPath(level, state, 8, 3).Path, Is.EqualTo(expected));
            Assert.That(Pathfinder.FindParkingPath(level, state, 8, 3).Path, Is.EqualTo(expected));
        }

        [Test]
        public void K02_BottomWallAndPaddingCannotOpenAnIsolatedPocket()
        {
            var level = Fixture(5, 2, new[] { new Cell(0, 0) }, new[] { Car(4, 4, 1) },
                new Cell(2, 0), new Cell(2, 1));
            Assert.That(Pathfinder.FindExitPath(level, Playing(4), 4).Found, Is.False);
            for (int i = 0; i < 7; i++)
                Assert.That(Pathfinder.FindParkingPath(level, Playing(4), 4, i).Failure, Is.EqualTo(MoveFailure.Blocked));
        }

        [Test]
        public void K02_FormerCarCellDoesNotBecomeANewLaneEntry()
        {
            var level = Fixture(7, 1, new[] { new Cell(0, 0) },
                new[] { Car(10, 1, 0), Car(42, 3, 0) });
            var start = Playing(10, 42);
            Assert.That(Pathfinder.FindParkingPath(level, start, 42, 3).Failure, Is.EqualTo(MoveFailure.Blocked));
            var next = MoveResolver.TryApplyMove(level, start, 10).ResultingState;
            Assert.That(Pathfinder.FindParkingPath(level, next, 42, 3).Path, Is.EqualTo(new[]
            {
                new Cell(3, 2), new Cell(2, 2), new Cell(1, 2), new Cell(0, 2),
                new Cell(0, 1), new Cell(1, 1), new Cell(2, 1), new Cell(3, 1), new Cell(3, 0)
            }));
        }

        [Test]
        public void K02_UsesOtherBottomExitWhenItsSegmentIsCloserToSlot()
        {
            var level = Fixture(7, 2, new[] { new Cell(0, 0), new Cell(6, 0) },
                new[] { Car(9, 2, 1) }, new Cell(2, 0), new Cell(3, 0));
            var result = Pathfinder.FindParkingPath(level, Playing(9), 9, 6);
            Assert.That(result.Path.Count, Is.EqualTo(8));
            Assert.That(result.Path, Does.Contain(new Cell(6, 2)));
        }

        [Test]
        public void K02_SideOnlyExitReportsUnsupportedConnectionWithoutChangingLogic()
        {
            var level = Fixture(5, 3, new[] { new Cell(0, 1) }, new[] { Car(9, 3, 1) });
            var state = Playing(9);
            Assert.That(Pathfinder.FindExitPath(level, state, 9).Found, Is.True);
            var error = Assert.Throws<InvalidOperationException>(() => Pathfinder.FindParkingPath(level, state, 9, 0));
            Assert.That(error.Message, Does.Contain(level.Id).And.Contain("(0,1)"));
            Assert.That(Pathfinder.GetLegalMoves(level, state), Is.EqualTo(new[] { 9 }));
        }

        [Test]
        public void K02_OnlyReachableBottomGateCanConnectToLane()
        {
            var level = Fixture(5, 3, new[] { new Cell(4, 1), new Cell(1, 0) },
                new[] { Car(8, 3, 1), Car(9, 2, 1) }, new Cell(0, 0), new Cell(2, 0), new Cell(2, 2));
            var blockedGate = Playing(8, 9);
            Assert.That(Pathfinder.FindExitPath(level, blockedGate, 8).Found, Is.True);
            Assert.Throws<InvalidOperationException>(() => Pathfinder.FindParkingPath(level, blockedGate, 8, 6));

            var openGate = MoveResolver.TryApplyMove(level, blockedGate, 9).ResultingState;
            var path = Pathfinder.FindParkingPath(level, openGate, 8, 6).Path;
            Assert.That(path.First(c => c.Y == 1), Is.EqualTo(new Cell(2, 1)));
            Assert.That(path, Does.Contain(new Cell(2, 2)));
            Assert.That(path.Last(), Is.EqualTo(new Cell(6, 0)));
        }

        [Test]
        public void K02_ReusesSelectionFailurePriority()
        {
            var level = Fixture(3, 2, new[] { new Cell(0, 0) }, new[] { Car(2, 1, 1) });
            var ended = new PuzzleState(new[] { 2 }, Array.Empty<int>(), GameStatus.Lose, LoseReason.Deadlock);
            Assert.That(Pathfinder.FindParkingPath(level, ended, 9, 0).Failure, Is.EqualTo(MoveFailure.GameOver));
            Assert.That(Pathfinder.FindParkingPath(level, Playing(2), 9, 0).Failure, Is.EqualTo(MoveFailure.UnknownCar));
            Assert.That(Pathfinder.FindParkingPath(level, Playing(), 2, 0).Failure, Is.EqualTo(MoveFailure.AlreadyRemoved));
        }

        [Test]
        public void GroupedDestinations_AThroughFThenAnotherBlueUsePreMatchIndices()
        {
            const int a = 30, b = 2, c = 90, d = 0, e = 5, f = 77, blue = 100;
            int[] ids = { a, b, c, d, e, f, blue };
            CarColor[] colors = { CarColor.Red, CarColor.Blue, CarColor.Red, CarColor.Yellow,
                CarColor.Red, CarColor.Purple, CarColor.Blue };
            var cars = ids.Select((id, i) => new CarDefinition(id, colors[i], new Cell(i, 6))).ToArray();
            // Xe dự phòng giữ màn ở Playing sau lệnh xanh cuối cùng.
            var level = Fixture(7, 7, new[] { new Cell(3, 0) }, cars.Append(Car(101, 3, 2)).ToArray());
            var state = PuzzleRules.CreateInitialState(level);
            var expected = new[]
            {
                new[] { a }, new[] { a, b }, new[] { a, c, b }, new[] { a, c, b, d },
                new[] { a, c, e, b, d }, new[] { b, d, f }, new[] { b, blue, d, f }
            };
            for (int i = 0; i < ids.Length; i++)
            {
                var move = MoveResolver.TryApplyMove(level, state, ids[i]);
                Assert.That(move.Valid, Is.True, $"Xe {ids[i]}, {move.Failure}");
                Assert.That(move.HolderAfterInsert, Is.EqualTo(expected[i]));
                int slot = Array.IndexOf(expected[i], ids[i]);
                var path = Pathfinder.FindParkingPath(level, state, ids[i], slot);
                Assert.That(path.Path.Last(), Is.EqualTo(new Cell(slot, 0)));
                Assert.That(move.MatchedCarIds, Is.EqualTo(ids[i] == e ? new[] { a, c, e } : Array.Empty<int>()));
                Assert.That(move.ResultingState.HolderCarIds, Is.EqualTo(ids[i] == e ? new[] { b, d } : expected[i]));
                Assert.That(move.Status, Is.EqualTo(GameStatus.Playing));
                state = move.ResultingState;
                if (ids[i] == e)
                {
                    var alternate = MoveResolver.TryApplyMove(level, state, blue);
                    Assert.That(alternate.ResultingState.HolderCarIds, Is.EqualTo(new[] { b, blue, d }));
                    Assert.That(state.HolderCarIds, Is.EqualTo(new[] { b, d }));
                }
            }
        }
    }
}
