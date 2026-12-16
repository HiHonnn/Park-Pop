namespace CarMatch.Data
{
    public sealed class LevelRules
    {
        public int ThreeStarCs { get; }
        public int TwoStarCs { get; }
        public bool UsesDefault { get; }
        public TrafficConfig Traffic { get; }

        internal LevelRules(int threeStarCs, int twoStarCs, bool usesDefault, TrafficConfig traffic)
        {
            ThreeStarCs = threeStarCs;
            TwoStarCs = twoStarCs;
            UsesDefault = usesDefault;
            Traffic = traffic;
        }
    }

    public sealed class TrafficConfig
    {
        public int FirstWarningMs { get; }
        public int WarningMs { get; }
        public int CrossingMs { get; }
        public int OpenAfterCrossingMs { get; }
        public string Vehicle { get; }
        public string Direction { get; }

        internal TrafficConfig(int firstWarningMs, int warningMs, int crossingMs, int openAfterCrossingMs,
            string vehicle, string direction)
        {
            FirstWarningMs = firstWarningMs;
            WarningMs = warningMs;
            CrossingMs = crossingMs;
            OpenAfterCrossingMs = openAfterCrossingMs;
            Vehicle = vehicle;
            Direction = direction;
        }
    }
}
