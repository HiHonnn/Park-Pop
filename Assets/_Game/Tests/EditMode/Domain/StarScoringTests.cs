using System;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Domain
{
    public class StarScoringTests
    {
        // Dữ liệu giả lập D2. Luật hiện tại chỉ cho phép thắng với steps == minimum.
        [TestCase(6, 0, 1)]
        [TestCase(9, 0, 1)]
        [TestCase(12, 0, 2)]
        [TestCase(18, 1, 3)]
        [TestCase(24, 2, 4)]
        public void G17_WinIncludesBothUpperBounds(int minimum, int a, int b)
        {
            int Stars(int extra) => StarScoring.Calculate(GameStatus.Win, minimum + extra, minimum, a, b);

            Assert.That(Stars(0), Is.EqualTo(3));
            Assert.That(Stars(a), Is.EqualTo(3));
            Assert.That(Stars(a + 1), Is.EqualTo(2));
            Assert.That(Stars(b), Is.EqualTo(2));
            Assert.That(Stars(b + 1), Is.EqualTo(1));
        }

        [TestCase(GameStatus.Playing, 0)]
        [TestCase(GameStatus.Playing, 12)]
        [TestCase(GameStatus.Lose, 7)]
        [TestCase(GameStatus.Lose, 12)]
        [TestCase(GameStatus.Lose, 15)]
        public void G17_NoWinEarnsNoStars(GameStatus status, int steps)
        {
            Assert.That(StarScoring.Calculate(status, steps, 12, 0, 2), Is.Zero);
        }

        [TestCase(GameStatus.Win, 11, 12, 0, 2, "steps")]
        [TestCase(GameStatus.Lose, -1, 12, 0, 2, "steps")]
        [TestCase(GameStatus.Win, 12, -1, 0, 2, "minimum")]
        [TestCase(GameStatus.Win, 0, 0, 0, 2, "minimum")]
        [TestCase(GameStatus.Win, 12, 12, -1, 2, "a")]
        [TestCase(GameStatus.Win, 12, 12, 0, -1, "b")]
        [TestCase(GameStatus.Win, 12, 12, 1, 1, "b")]
        [TestCase(GameStatus.Win, 12, 12, 3, 1, "b")]
        [TestCase(GameStatus.Playing, 0, 12, 2, 1, "b")]
        [TestCase(GameStatus.Lose, 7, 12, -1, 2, "a")]
        [TestCase((GameStatus)99, 12, 12, 0, 2, "status")]
        public void G17_InvalidInputReportsParameter(GameStatus status, int steps, int minimum,
            int a, int b, string parameter)
        {
            var error = Assert.Catch<ArgumentException>(() => StarScoring.Calculate(status, steps, minimum, a, b));
            Assert.That(error.ParamName, Is.EqualTo(parameter));
        }

        [Test]
        public void G17_ThresholdsDoNotOverflowNearIntMax()
        {
            Assert.That(StarScoring.Calculate(GameStatus.Win, int.MaxValue, int.MaxValue - 2, 1, 3),
                Is.EqualTo(2));
        }

        [TestCase(3)]
        [TestCase(5)]
        public void G18_TwelveStepWinIgnoresSimulatedPeak(int peak)
        {
            const int steps = 12;
            Assert.That(StarScoring.Calculate(GameStatus.Win, steps, 12, 0, 2), Is.EqualTo(3),
                $"Đỉnh bãi giả lập {peak}/7");
        }
    }
}
