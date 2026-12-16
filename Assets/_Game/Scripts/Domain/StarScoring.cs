using System;

namespace CarMatch.Domain
{
    public static class StarScoring
    {
        /// <summary>Chấm riêng một lượt chơi. Hai ngưỡng a và b là số bước dư so với minimum.</summary>
        public static int Calculate(GameStatus status, int steps, int minimum, int a, int b)
        {
            if (status != GameStatus.Playing && status != GameStatus.Win && status != GameStatus.Lose)
                throw new ArgumentOutOfRangeException(nameof(status));
            if (steps < 0)
                throw new ArgumentOutOfRangeException(nameof(steps));
            if (minimum <= 0)
                throw new ArgumentOutOfRangeException(nameof(minimum));
            if (a < 0)
                throw new ArgumentOutOfRangeException(nameof(a));
            if (b <= a)
                throw new ArgumentOutOfRangeException(nameof(b), "Ngưỡng hai sao phải lớn hơn ngưỡng ba sao.");

            if (status != GameStatus.Win)
                return 0;
            if (steps < minimum)
                throw new ArgumentException("Số bước thắng thấp hơn mức tối thiểu.", nameof(steps));

            int extra = steps - minimum;
            if (extra <= a)
                return 3;
            return extra <= b ? 2 : 1;
        }
    }
}
