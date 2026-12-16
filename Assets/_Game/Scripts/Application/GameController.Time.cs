using System;
using System.Collections.Generic;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Presentation;
using UnityEngine;

namespace CarMatch.Application
{
    public sealed partial class GameController
    {
        private readonly RunClock clock = new RunClock();
        private readonly HashSet<int> arrivals = new HashSet<int>();
        private RunOutcome outcome;
        private Func<long> timeSource;
        private Action<string> trace;
        private LevelRulesCatalog catalog;
        private LevelRules rules;
        private int shownSecond = -1;
        private long nextPressUs;
        private long stageUs;
        private Phase beforeModal;
        private bool hidden;
        private const long ParkUs = 100000;
        private const long MatchUs = 380000;

        internal long ActiveUs => clock.ActiveUs;
        internal string RunStage => clock.Phase.ToString();
        internal int ArrivalCount => arrivals.Count;
        internal long ScoreCs => outcome?.ScoreCs ?? -1;
        internal void SetTimeSource(Func<long> source) =>
            timeSource = source ?? throw new ArgumentNullException(nameof(source));
        internal void SetRunTrace(Action<string> sink) => trace = sink;

        private void Trace(string name, MovePlan plan, int slot = -1)
        {
            if (trace == null)
                return;
            int occupied = 0;
            foreach (var motion in pending)
                if (motion.Current.Y == 1 || motion.Next.Y == 1)
                    occupied++;
            int id = plan.Move.SelectedCarId;
            trace($"{generation},{Level.Id},{plan.Seq},{id},{ActiveUs},{clock.Phase},{name}," +
                $"{PendingCount},{(slot < 0 ? ReservedIndex(id) : slot)},{occupied}");
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern double CarMatch_ReadClock();
        private long browserUs;
#endif
        private long Now()
        {
            if (timeSource != null)
                return timeSource();
#if UNITY_WEBGL && !UNITY_EDITOR
            return browserUs;
#else
            return (long)(Time.realtimeSinceStartupAsDouble * 1000000);
#endif
        }

        private void ResetRun()
        {
            arrivals.Clear();
            clock.Reset(Now);
            outcome = null;
            rules = null;
            nextPressUs = stageUs = 0;
            shownSecond = -1;
        }

        private void SyncTime()
        {
            if (state == null)
                return;
#if UNITY_WEBGL && !UNITY_EDITOR
            if (timeSource == null)
            {
                // Ba bit thấp là mất focus, ẩn và còn mốc cần lấy.
                long stamp;
                do
                {
                    stamp = (long)CarMatch_ReadClock();
                    browserUs = stamp >> 3;
                    Consume();
                    lostFocus = (stamp & 1) != 0;
                    hidden = (stamp & 2) != 0;
                    SetPause(PauseReason.Focus, lostFocus);
                    SetPause(PauseReason.Hidden, hidden);
                } while ((stamp & 4) != 0);
                return;
            }
#endif
            Consume();
        }

        private void SetPause(PauseReason reason, bool value)
        {
            if (state == null || ((clock.Reasons & reason) != 0) == value)
                return;
            clock.Pause(reason, value);
            hud.CoverBoard((clock.Reasons & (PauseReason.Focus | PauseReason.Hidden)) != 0);
            SetPresentationPlayback(clock.Paused, presentationSpeed);
        }

        private void OnApplicationPause(bool paused)
        {
#if UNITY_EDITOR
            if (demoActive)
                return;
#endif
            SyncTime();
#if !UNITY_WEBGL || UNITY_EDITOR
            hidden = paused;
            SetPause(PauseReason.Hidden, paused);
#endif
        }

        private void Consume()
        {
            long remaining = clock.Sample(presentationSpeed);
            if (remaining <= 0)
                return;
            moving.Clear();
            while (remaining > 0 && PendingCount > 0 && activePlan.Session == generation)
                remaining -= AdvanceSegment(remaining);

            clock.Advance(remaining);
            if (remaining > 0 && phase == Phase.Playing)
                board.AnimateReady(remaining / 1000000f);
#if UNITY_EDITOR
            if (demoActive)
                return;
#endif
            int second = (int)(ActiveUs / 1000000);
            if (shownSecond != second)
            {
                shownSecond = second;
                hud.ShowTime(second);
            }
        }

        // Mọi xe dùng chung đoạn thời gian tới biên gần nhất. Cạnh nối tiếp
        // chỉ được cấp sau khi tất cả xe đã tới cùng mốc mô phỏng.
        private long AdvanceSegment(long budget)
        {
            ParkingBayView bay = board.Bay;
            CarMotion head = pending[0];
            long slide = head.Entering ? 0 : bay.SlideTimeUs();
            if (stage == Stage.Compacting && slide == 0)
            {
                CompleteHead();
                return 0; // Đã bỏ đầu hàng, chuyển cả phần dư cho lệnh kế.
            }
            long delta = slide > 0 ? Math.Min(budget, slide) : budget;
            if (stage == Stage.Parked || stage == Stage.Matching)
                delta = Math.Min(delta, (stage == Stage.Parked ? ParkUs : MatchUs) - stageUs);
            for (int i = 0; i < PendingCount; i++)
            {
                var motion = pending[i];
                string wait = motion.WaitReason;
                delta = Math.Min(delta, motion.Prepare(pending, i, bay, slide == 0));
                if (motion.WaitReason != null && motion.WaitReason != wait)
                    Trace("Waiting", motion.Plan);
            }

            clock.Advance(delta);
            if (phase == Phase.Playing)
                board.AnimateReady(delta / 1000000f);
            if (slide > 0)
                bay.AlignParked(board, delta, moving);
            foreach (var motion in pending)
            {
                bool wasAboveLane = motion.Current.Y > 1;
                if (!motion.Step(bay, delta))
                    continue;
                moving.Add(motion.Id);
                if (wasAboveLane && motion.Current.Y == 1)
                    Trace("LaneCenter", motion.Plan);
                if (motion.Arrived)
                    Arrive(motion.Plan, motion.LandingSlot);
            }

            if (stage == Stage.Parked || stage == Stage.Matching)
                AdvanceMatch(delta);
            else if (stage == Stage.Compacting)
            {
                if (slide <= delta)
                    CompleteHead();
            }
            else if (head.Arrived && bay.SlideTimeUs() == 0)
            {
                if (activePlan.Move.MatchedCarIds.Count == 0)
                    CompleteHead();
                else
                {
                    stage = Stage.Parked;
                    stageUs = 0;
                }
            }
            else
            {
                stage = slide > 0 ? Stage.Shifting : moving.Count > 0 ? Stage.Driving : Stage.Waiting;
                CheckProgress(delta / 1000000f);
            }
            return delta;
        }

        private void Arrive(MovePlan plan, int slot)
        {
            if (plan.Session != generation || !arrivals.Add(plan.Seq))
                return;
            Trace("Parked", plan, slot);
            RecordWin(plan.Session);
        }

        private void RecordWin(int session)
        {
            if (session != generation || state == null || state.Status != GameStatus.Win ||
                clock.Phase != RunPhase.Finishing || seq == 0 || arrivals.Count != seq)
                return;

            clock.Finish();
            Trace("Finish", activePlan);
#if UNITY_EDITOR
            if (demoActive)
                return;
#endif
            outcome = new RunOutcome(ActiveUs, rules);
            stars = outcome.Stars;
            hud.LockExit();
            if (trackProgress)
                progress.RecordWin(Level.Id, stars, outcome.ScoreCs);
        }
    }
}
