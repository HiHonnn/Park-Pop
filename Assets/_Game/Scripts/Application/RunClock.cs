using System;
using CarMatch.Data;
using CarMatch.Domain;

namespace CarMatch.Application
{
    [Flags]
    internal enum PauseReason { None = 0, Modal = 1, Focus = 2, Hidden = 4, Replay = 8 }
    internal enum RunPhase { Ready, Running, Finishing, Result }

    internal sealed class RunClock
    {
        private Func<long> now;
        private long sampledUs;
        private int halfUs;
        internal long PresentationUs { get; private set; }
        internal long ActiveUs { get; private set; }
        internal PauseReason Reasons { get; private set; }
        internal RunPhase Phase { get; private set; }
        internal bool Paused => Reasons != PauseReason.None;

        internal void Reset(Func<long> source)
        {
            now = source;
            sampledUs = now();
            halfUs = 0;
            Reasons = PauseReason.None;
            Phase = RunPhase.Ready;
            PresentationUs = ActiveUs = 0;
        }

        // Đọc mốc tuyệt đối. Tiêu thụ khoảng này theo biên sự kiện trước khi đổi tốc độ.
        internal long Sample(float speed)
        {
            if (now == null)
                return 0;
            long current = now();
            if (current <= sampledUs)
                return 0;
            long delta = current - sampledUs;
            sampledUs = current;
            if (Paused)
                return 0;
            if (speed == .5f)
            {
                delta += halfUs;
                halfUs = (int)(delta & 1);
                return delta / 2;
            }
            return speed == 2f ? delta * 2 : delta;
        }

        internal void Pause(PauseReason reason, bool value)
        {
            if (value)
                Reasons |= reason;
            else
                Reasons &= ~reason;
        }

        internal void Accept(GameStatus status)
        {
            Phase = status == GameStatus.Win ? RunPhase.Finishing : RunPhase.Running;
        }

        internal void Advance(long us)
        {
            PresentationUs += us;
            if (Phase == RunPhase.Running || Phase == RunPhase.Finishing)
                ActiveUs += us;
        }

        internal void Finish() => Phase = RunPhase.Result;
    }

    internal sealed class RunOutcome
    {
        internal long ScoreCs { get; }
        internal int Stars { get; }

        internal RunOutcome(long activeUs, LevelRules rules)
        {
            ScoreCs = TimeStarPolicy.ToCentiseconds(activeUs);
            Stars = TimeStarPolicy.Calculate(GameStatus.Win, ScoreCs, rules.ThreeStarCs, rules.TwoStarCs);
        }
    }
}
