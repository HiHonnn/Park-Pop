using System;
using System.Collections.Generic;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Domain
{
    public class HolderRulesTests
    {
        // Chỉ mô phỏng ID và màu của màn 3. Vị trí không tham gia quy tắc khay.
        private static readonly LevelDefinition LevelThree = Fixture(
            (0, CarColor.Red), (1, CarColor.Blue), (2, CarColor.Green), (3, CarColor.Yellow),
            (4, CarColor.Blue), (5, CarColor.Red), (6, CarColor.Yellow), (7, CarColor.Green),
            (8, CarColor.Red), (9, CarColor.Green), (10, CarColor.Yellow), (11, CarColor.Blue));

        private static LevelDefinition Fixture(params (int id, CarColor color)[] entries)
        {
            var cars = new CarDefinition[entries.Length];
            for (int i = 0; i < entries.Length; i++)
                cars[i] = new CarDefinition(entries[i].id, entries[i].color, new Cell(i, 1));

            return new LevelDefinition("holder", 1, "Test", cars.Length, 2, 7,
                Array.Empty<Cell>(), new[] { new Cell(0, 0) }, cars);
        }

        [Test]
        public void U07_EmptyHolderAcceptsZeroId()
        {
            var result = HolderRules.Insert(LevelThree, Array.Empty<int>(), 0);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 0 }));
            Assert.That(result.MatchedCarIds, Is.Empty);
            Assert.That(result.HolderAfterMatch, Is.EqualTo(new[] { 0 }));
        }

        [Test]
        public void U07_NewColorAppendsWithoutSortingIds()
        {
            var result = HolderRules.Insert(LevelThree, new[] { 11, 4, 8 }, 2);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 11, 4, 8, 2 }));
            Assert.That(result.MatchedCarIds, Is.Empty);
            Assert.That(result.HolderAfterMatch, Is.EqualTo(result.HolderAfterInsert));
        }

        [Test]
        public void U07_MiddleGroupKeepsSparseIdsInArrivalOrder()
        {
            var level = Fixture((21, CarColor.Green), (int.MaxValue, CarColor.Purple),
                (50, CarColor.Blue), (0, CarColor.Purple));

            var result = HolderRules.Insert(level, new[] { 21, int.MaxValue, 50 }, 0);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 21, int.MaxValue, 0, 50 }));
            Assert.That(result.MatchedCarIds, Is.Empty);
            Assert.That(result.HolderAfterMatch, Is.EqualTo(result.HolderAfterInsert));
        }

        [Test]
        public void U07_LevelThreeFirstSixInsertionsBuildExpectedGroups()
        {
            IReadOnlyList<int> holder = Array.Empty<int>();
            foreach (int id in new[] { 0, 1, 2, 3, 4, 5 })
            {
                var result = HolderRules.Insert(LevelThree, holder, id);
                Assert.That(result.MatchedCarIds, Is.Empty);
                holder = result.HolderAfterMatch;
            }

            Assert.That(holder, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 3 }));
        }

        [Test]
        public void U08_MiddleTriplePreservesNeighboringGroupsAndPreMatchSnapshot()
        {
            var result = HolderRules.Insert(LevelThree, new[] { 5, 0, 11, 4, 7, 2 }, 1);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 5, 0, 11, 4, 1, 7, 2 }));
            Assert.That(result.MatchedCarIds, Is.EqualTo(new[] { 11, 4, 1 }));
            Assert.That(result.HolderAfterMatch, Is.EqualTo(new[] { 5, 0, 7, 2 }));
        }

        [Test]
        public void U08_OnlyGroupDisappearsInHolderOrder()
        {
            var result = HolderRules.Insert(LevelThree, new[] { 10, 3 }, 6);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 10, 3, 6 }));
            Assert.That(result.MatchedCarIds, Is.EqualTo(new[] { 10, 3, 6 }));
            Assert.That(result.HolderAfterMatch, Is.Empty);
        }

        [Test]
        public void U08_LastGroupMatchesWithoutMovingEarlierCars()
        {
            var result = HolderRules.Insert(LevelThree, new[] { 11, 0, 9, 7 }, 2);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 11, 0, 9, 7, 2 }));
            Assert.That(result.MatchedCarIds, Is.EqualTo(new[] { 9, 7, 2 }));
            Assert.That(result.HolderAfterMatch, Is.EqualTo(new[] { 11, 0 }));
        }

        [Test]
        public void U09_LevelThreeCarEightCompletesRedTripleOnSeventhPick()
        {
            var result = HolderRules.Insert(LevelThree, new[] { 0, 5, 1, 4, 2, 3 }, 8);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 8, 1, 4, 2, 3 }));
            Assert.That(result.MatchedCarIds, Is.EqualTo(new[] { 0, 5, 8 }));
            Assert.That(result.HolderAfterMatch, Is.EqualTo(new[] { 1, 4, 2, 3 }));
        }

        [Test]
        public void U09_ContractExampleKeepsMatchedIdsInHolderOrder()
        {
            var level = Fixture((10, CarColor.Red), (12, CarColor.Red), (3, CarColor.Red),
                (8, CarColor.Blue), (5, CarColor.Green), (21, CarColor.Yellow), (9, CarColor.Purple));

            var result = HolderRules.Insert(level, new[] { 10, 12, 8, 5, 21, 9 }, 3);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 10, 12, 3, 8, 5, 21, 9 }));
            Assert.That(result.MatchedCarIds, Is.EqualTo(new[] { 10, 12, 3 }));
            Assert.That(result.HolderAfterMatch, Is.EqualTo(new[] { 8, 5, 21, 9 }));
        }

        [Test]
        public void U10_LevelThreeCarSevenLeavesSevenCarsWithoutMatch()
        {
            var result = HolderRules.Insert(LevelThree, new[] { 0, 5, 1, 4, 2, 3 }, 7);

            Assert.That(result.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 7, 3 }));
            Assert.That(result.MatchedCarIds, Is.Empty);
            Assert.That(result.HolderAfterMatch, Is.EqualTo(result.HolderAfterInsert));
        }

        [Test]
        public void Insert_SameInputSupportsIndependentBranchesAndReadOnlySnapshots()
        {
            var input = new List<int> { 0, 5, 1, 4, 2, 3 };
            var matched = HolderRules.Insert(LevelThree, input, 8);
            var full = HolderRules.Insert(LevelThree, input, 7);

            Assert.That(input, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 3 }));
            input.Clear();
            Assert.That(matched.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 8, 1, 4, 2, 3 }));
            Assert.That(matched.MatchedCarIds, Is.EqualTo(new[] { 0, 5, 8 }));
            Assert.That(matched.HolderAfterMatch, Is.EqualTo(new[] { 1, 4, 2, 3 }));
            Assert.That(full.HolderAfterInsert, Is.EqualTo(new[] { 0, 5, 1, 4, 2, 7, 3 }));
            Assert.That(full.MatchedCarIds, Is.Empty);
            Assert.That(full.HolderAfterMatch, Is.EqualTo(full.HolderAfterInsert));

            foreach (var result in new[] { matched, full })
            {
                AssertReadOnly(result.HolderAfterInsert);
                AssertReadOnly(result.MatchedCarIds);
                AssertReadOnly(result.HolderAfterMatch);
            }
        }

        private static void AssertReadOnly(IReadOnlyList<int> ids)
        {
            if (ids is IList<int> list)
            {
                Assert.Throws<NotSupportedException>(() => list.Add(42));
                if (list.Count > 0)
                    Assert.Throws<NotSupportedException>(() => list[0] = 42);
            }
            if (ids is System.Collections.IList untyped)
                Assert.Throws<NotSupportedException>(() => untyped.Clear());
        }
    }
}
