using System;
using System.Collections.Generic;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Domain
{
    public class CoreFoundationTests
    {
        [Test]
        public void Cell_UsesBothCoordinatesForEquality()
        {
            var cell = new Cell(2, 3);
            Assert.That(cell == new Cell(2, 3), Is.True);
            Assert.That(cell != new Cell(3, 2), Is.True);
            var cells = new HashSet<Cell> { cell, new Cell(2, 3), new Cell(2, 4), new Cell(1, 3) };
            Assert.That(cells.Count, Is.EqualTo(3));
        }

        [TestCase(1)]
        [TestCase(64)]
        public void Definition_CopiesCollectionsAndLooksUpSparseIds(int capacity)
        {
            var walls = new List<Cell> { new Cell(1, 0) };
            var exits = new[] { new Cell(0, 0) };
            var car = new CarDefinition(int.MaxValue, CarColor.Purple, new Cell(1, 1));
            var cars = new[] { car };
            var level = new LevelDefinition("fixture", 1, "Test", 2, 2, capacity, walls, exits, cars);

            walls.Clear();
            exits[0] = new Cell(1, 0);
            cars[0] = null;

            Assert.That(level.HolderCapacity, Is.EqualTo(capacity));
            Assert.That(level.Walls, Is.EqualTo(new[] { new Cell(1, 0) }));
            Assert.That(level.Exits, Is.EqualTo(new[] { new Cell(0, 0) }));
            Assert.That(level.Cars[0], Is.SameAs(car));
            Assert.That(level.GetCar(int.MaxValue), Is.SameAs(car));
            Assert.Throws<KeyNotFoundException>(() => level.GetCar(0));
            AssertReadOnly(level.Walls);
            AssertReadOnly(level.Exits);
            AssertReadOnly(level.Cars);
        }

        [Test]
        public void State_CopiesInputsAndSortsOnlyRemainingIds()
        {
            int[] remaining = { 42, 0, 13 };
            var holder = new List<int> { 91, 4 };
            var state = new PuzzleState(remaining, holder, GameStatus.Lose, LoseReason.Deadlock);

            Assert.That(remaining, Is.EqualTo(new[] { 42, 0, 13 }));
            remaining[0] = 1;
            holder.Clear();

            Assert.That(state.RemainingCarIds, Is.EqualTo(new[] { 0, 13, 42 }));
            Assert.That(state.HolderCarIds, Is.EqualTo(new[] { 91, 4 }));
            Assert.That(state.Status, Is.EqualTo(GameStatus.Lose));
            Assert.That(state.LoseReason, Is.EqualTo(LoseReason.Deadlock));
            AssertReadOnly(state.RemainingCarIds);
            AssertReadOnly(state.HolderCarIds);
        }

        private static void AssertReadOnly<T>(IReadOnlyList<T> values)
        {
            if (values is IList<T> list)
                Assert.Throws<NotSupportedException>(() => list[0] = default);
            if (values is System.Collections.IList untyped)
                Assert.Throws<NotSupportedException>(() => untyped.Clear());
        }
    }
}
