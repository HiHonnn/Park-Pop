using CarMatch.Data;

namespace CarMatch.Application
{
    internal enum TrafficPhase { Disabled, Open, Warning, Draining, Crossing, Done }

    // Không phụ thuộc frame, Collider hoặc View. Mọi hạn đều theo ActiveUs.
    internal sealed class TrafficCycle
    {
        private readonly long warningUs, crossingUs, openUs;
        internal TrafficPhase Phase { get; private set; }
        internal long NextUs { get; private set; } = long.MaxValue;
        internal int Owner { get; private set; }
        internal long Round { get; private set; }
        internal bool Enabled => Phase != TrafficPhase.Disabled;
        internal bool Closed => Phase == TrafficPhase.Draining || Phase == TrafficPhase.Crossing;

        internal TrafficCycle(TrafficConfig config)
        {
            if (config == null)
                return;
            warningUs = config.WarningMs * 1000L;
            crossingUs = config.CrossingMs * 1000L;
            openUs = config.OpenAfterCrossingMs * 1000L;
            Phase = TrafficPhase.Open;
            NextUs = config.FirstWarningMs * 1000L;
        }

        // Dự báo ngắn tới vạch trong cạnh kế. Không cấp quyền trước.
        internal bool ClosedAt(long arrival) =>
            Phase == TrafficPhase.Warning && arrival >= NextUs ||
            Phase == TrafficPhase.Draining ||
            Phase == TrafficPhase.Crossing && arrival < NextUs;

        internal float Progress(long now)
        {
            if (Phase == TrafficPhase.Crossing)
                return (now - (NextUs - crossingUs)) / (float)crossingUs;
            if (Phase == TrafficPhase.Warning)
                return (now - (NextUs - warningUs)) / (float)warningUs;
            return 0;
        }

        // Một lần đổi pha để trace phân biệt đóng, chờ trống và bắt đầu đi ngang.
        internal string Transition(long now, bool demand)
        {
            if (!Enabled || Phase == TrafficPhase.Done)
                return null;
            if (!demand && Phase != TrafficPhase.Crossing)
            {
                Phase = TrafficPhase.Done;
                NextUs = long.MaxValue;
                return "Done";
            }
            if (Phase == TrafficPhase.Draining)
            {
                if (Owner != 0)
                    return null;
                Phase = TrafficPhase.Crossing;
                NextUs = now + crossingUs;
                return "CrossEnter";
            }
            if (now < NextUs)
                return null;
            switch (Phase)
            {
                case TrafficPhase.Open:
                    Round++;
                    Phase = TrafficPhase.Warning;
                    NextUs += warningUs;
                    return "Warning";
                case TrafficPhase.Warning:
                    Phase = TrafficPhase.Draining;
                    NextUs = long.MaxValue;
                    return "Close";
                default:
                    Phase = demand ? TrafficPhase.Open : TrafficPhase.Done;
                    NextUs = demand ? now + openUs : long.MaxValue;
                    return "CrossExit";
            }
        }

        // Chỉ bỏ qua chu kỳ trọn vẹn khi sân không có lệnh chờ.
        internal long SkipEmpty(long budget)
        {
            if (Phase != TrafficPhase.Open || Round == 0 || Owner != 0)
                return 0;
            long period = openUs + warningUs + crossingUs;
            long count = budget / period;
            long span = count * period;
            Round += count;
            NextUs += span;
            return span;
        }

        internal bool Grant(int seq)
        {
            if (Closed || Owner != 0)
                return false;
            Owner = seq;
            return true;
        }

        internal void Release(int seq)
        {
            if (Owner != seq)
                throw new System.InvalidOperationException("Lệnh không giữ làn.");
            Owner = 0;
        }
    }
}
