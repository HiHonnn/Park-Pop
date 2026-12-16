using System;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Domain
{
    public class TimeStarPolicyTests
    {
        [TestCase(0L, 0L)]
        [TestCase(4_999L, 0L)]
        [TestCase(5_000L, 1L)]
        [TestCase(9_999L, 1L)]
        [TestCase(10_000L, 1L)]
        [TestCase(28_004_000L, 2800L)]
        [TestCase(28_004_999L, 2800L)]
        [TestCase(28_005_000L, 2801L)]
        [TestCase(9_223_372_036_854_774_999L, 922_337_203_685_477L)]
        [TestCase(9_223_372_036_854_775_000L, 922_337_203_685_478L)]
        [TestCase(long.MaxValue, 922_337_203_685_478L)]
        public void T03_RoundsHalfUpWithoutOverflow(long activeUs, long expected)
        {
            Assert.That(TimeStarPolicy.ToCentiseconds(activeUs), Is.EqualTo(expected));
        }

        [TestCase(-1L)]
        [TestCase(long.MinValue)]
        public void T03_RejectsNegativeTime(long activeUs)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => TimeStarPolicy.ToCentiseconds(activeUs));
        }

        [TestCase(0L, 3)]
        [TestCase(25_800_000L, 3)]
        [TestCase(28_000_000L, 3)]
        [TestCase(28_004_000L, 3)]
        [TestCase(28_005_000L, 2)]
        [TestCase(28_010_000L, 2)]
        [TestCase(34_200_000L, 2)]
        [TestCase(42_000_000L, 2)]
        [TestCase(42_004_999L, 2)]
        [TestCase(42_005_000L, 1)]
        [TestCase(42_010_000L, 1)]
        [TestCase(long.MaxValue, 1)]
        public void T02_T03_ScoresRoundedTimeAtBothBoundaries(long activeUs, int expected)
        {
            long score = TimeStarPolicy.ToCentiseconds(activeUs);
            Assert.That(TimeStarPolicy.Calculate(GameStatus.Win, score, 2800, 4200), Is.EqualTo(expected));
        }

        [TestCase(GameStatus.Playing)]
        [TestCase(GameStatus.Lose)]
        public void T05_NonWinningStatesEarnNothing(GameStatus status)
        {
            Assert.That(TimeStarPolicy.Calculate(status, 0, 1, 2), Is.Zero);
            Assert.That(TimeStarPolicy.Calculate(status, long.MaxValue, 1, 2), Is.Zero);
        }

        [Test]
        public void ScoreIsComparedAsLongWithConfigurableIntLimits()
        {
            const int first = int.MaxValue - 1;
            Assert.That(TimeStarPolicy.Calculate(GameStatus.Win, first, first, int.MaxValue), Is.EqualTo(3));
            Assert.That(TimeStarPolicy.Calculate(GameStatus.Win, int.MaxValue, first, int.MaxValue), Is.EqualTo(2));
            Assert.That(TimeStarPolicy.Calculate(GameStatus.Win, long.MaxValue, first, int.MaxValue), Is.EqualTo(1));
        }

        [TestCase((GameStatus)99, 0L, 1, 2, "status")]
        [TestCase(GameStatus.Win, -1L, 1, 2, "scoreCs")]
        [TestCase(GameStatus.Lose, long.MinValue, 1, 2, "scoreCs")]
        [TestCase(GameStatus.Playing, 0L, 0, 2, "threeStarCs")]
        [TestCase(GameStatus.Win, 0L, -1, 2, "threeStarCs")]
        [TestCase(GameStatus.Win, 0L, 2, 2, "twoStarCs")]
        [TestCase(GameStatus.Lose, 0L, 2, 1, "twoStarCs")]
        [TestCase(GameStatus.Win, 0L, 1, 0, "twoStarCs")]
        public void RejectsInvalidInputEvenBeforeWin(GameStatus status, long score, int first, int second, string field)
        {
            var error = Assert.Catch<ArgumentException>(() => TimeStarPolicy.Calculate(status, score, first, second));
            Assert.That(error.ParamName, Is.EqualTo(field));
        }
    }
}
