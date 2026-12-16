using System;

namespace CarMatch.Domain
{
    public static class TimeStarPolicy
    {
        public static long ToCentiseconds(long activeUs)
        {
            if (activeUs < 0)
                throw new ArgumentOutOfRangeException(nameof(activeUs));

            // Tách phần dư trước khi làm tròn để không cộng 5.000 vào long.MaxValue.
            const long usPerCs = 10_000;
            return activeUs / usPerCs + (activeUs % usPerCs >= usPerCs / 2 ? 1 : 0);
        }

        public static int Calculate(GameStatus status, long scoreCs, int threeStarCs, int twoStarCs)
        {
            if (status != GameStatus.Playing && status != GameStatus.Win && status != GameStatus.Lose)
                throw new ArgumentOutOfRangeException(nameof(status));
            if (scoreCs < 0)
                throw new ArgumentOutOfRangeException(nameof(scoreCs));
            if (threeStarCs <= 0)
                throw new ArgumentOutOfRangeException(nameof(threeStarCs));
            if (twoStarCs <= threeStarCs)
                throw new ArgumentOutOfRangeException(nameof(twoStarCs));

            if (status != GameStatus.Win)
                return 0;
            if (scoreCs <= threeStarCs)
                return 3;
            return scoreCs <= twoStarCs ? 2 : 1;
        }
    }
}
