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
        private TrafficCycle traffic = new TrafficCycle(null);
        private IReadOnlyList<int> deferredOrder;
        internal string TrafficStage => traffic.Phase.ToString();
        internal int LaneOwnerSeq => traffic.Owner;
        internal long TrafficRound => traffic.Round;
        internal long NextTrafficUs => traffic.NextUs;
        internal float TrafficProgress => traffic.Progress(ActiveUs);
        internal bool AtStopLine(int id) => pending.Exists(m => m.Id == id && m.AtLine);
        internal bool HasPassedLine(int id) => pending.Exists(m => m.Id == id && m.PassedLine);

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
        private int cellsPerSecond;
        private long parkUs, matchUs, pressUs;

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
            int id = plan?.Move.SelectedCarId ?? -1;
            int assigned = plan == null ? -1 : slot < 0 ? ReservedIndex(id) : slot;
            trace($"{generation},{Level.Id},{plan?.Seq ?? 0},{id},{ActiveUs},{clock.Phase},{name}," +
                $"{PendingCount},{assigned},{(traffic.Owner == 0 ? 0 : 1)},{traffic.Phase},{traffic.Owner},{traffic.Round}");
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
            // Chơi thật và Visual Replay chốt cùng bộ tham số cho toàn lượt.
            // Không thay vận tốc giữa hai cạnh hoặc khi đã đặt trước một chỗ.
            cellsPerSecond = Mathf.Clamp(moveSpeed, 4, 10);
            parkUs = Mathf.Clamp(matchDelayMs, 50, 300) * 1000L;
            matchUs = Mathf.Clamp(matchDurationMs, 200, 800) * 1000L;
            pressUs = (long)Math.Round(Mathf.Clamp(pressInterval, .08f, .3f) * 1000000d);
            arrivals.Clear();
            traffic = new TrafficCycle(null);
            deferredOrder = null;
            clock.Reset(Now);
            outcome = null;
            rules = null;
            nextPressUs = stageUs = 0;
            shownSecond = -1;
        }

        private void SyncTime()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (timeSource == null)
            {
                // Ba bit thấp là mất focus, ẩn và còn mốc cần lấy.
                long stamp;
                do
                {
                    stamp = (long)CarMatch_ReadClock();
                    browserUs = stamp >> 3;
                    if (state != null) Consume();
                    lostFocus = (stamp & 1) != 0;
                    hidden = (stamp & 2) != 0;
                    SetPause(PauseReason.Focus, lostFocus);
                    SetPause(PauseReason.Hidden, hidden);
                } while ((stamp & 4) != 0);
                return;
            }
#endif
            if (state != null) Consume();
        }

        private void SetPause(PauseReason reason, bool value)
        {
            RefreshSound();
            if (state == null || ((clock.Reasons & reason) != 0) == value)
                return;
            clock.Pause(reason, value);
            hud.CoverBoard((clock.Reasons & (PauseReason.Focus | PauseReason.Hidden)) != 0);
            SetPresentationPlayback(clock.Paused, presentationSpeed);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && state == null)
                sfx.StopAll();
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
            {
                long budget = Math.Min(remaining, traffic.NextUs - ActiveUs);
                remaining -= AdvanceSegment(budget);
                ResolveTraffic();
            }

            AdvanceEmpty(remaining);
            ShowTraffic();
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

        private void ShowTraffic()
        {
            if (clock.Phase == RunPhase.Finishing)
            {
                bool held = false;
                if (traffic.Closed)
                    foreach (var motion in pending)
                        held |= motion.AtLine && motion.WaitReason == "Traffic";
                hud.ShowParking(held);
            }
            if (!traffic.Enabled)
                return;
            board.RenderTraffic(traffic.Phase, TrafficProgress);
            hud.ShowTraffic(traffic.Phase, TrafficProgress, traffic.Round, clock.Phase == RunPhase.Ready);
        }

        private void AdvanceEmpty(long remaining)
        {
            if (!traffic.Enabled || clock.Phase != RunPhase.Running)
            {
                clock.Advance(remaining);
                return;
            }
            // Giữ trace chi tiết khi thử, giới hạn cả với mốc giả rất lớn.
            int events = 0;
            while (remaining > 0)
            {
                if (trace == null || events >= 1024)
                {
                    long skipped = traffic.SkipEmpty(remaining);
                    clock.Advance(skipped);
                    remaining -= skipped;
                    if (skipped > 0)
                        Trace("SkipEmpty", null);
                }
                long delta = Math.Min(remaining, traffic.NextUs - ActiveUs);
                clock.Advance(delta);
                remaining -= delta;
                ResolveTraffic();
                events++;
            }
        }

        private bool NeedsTraffic => state.Status == GameStatus.Playing ||
            (state.Status == GameStatus.Win && PendingCount > 0 &&
                (PendingCount > 1 || !pending[0].PassedLine));

        private void UpdateSignals()
        {
            string signal;
            while ((signal = traffic.Transition(ActiveUs, NeedsTraffic)) != null)
            {
                Trace(signal, null);
                if (signal == "Warning")
                    sfx.Play(SfxId.TrafficWarning);
                else if (signal == "CrossEnter")
                    sfx.Play(SfxId.TrafficPass);
            }
        }

        private void ResolveTraffic()
        {
            if (!traffic.Enabled)
                return;

            // Cùng mốc: đóng hoặc cho đuôi xe ngang ra trước khi xét đầu xe mới.
            UpdateSignals();
            for (int i = 0; i < PendingCount; i++)
            {
                CarMotion motion = pending[i];
                if (!motion.AtLine)
                    continue;
                if (i == 0 && board.Bay.SlideTimeUs() == 0 && traffic.Grant(motion.Plan.Seq))
                {
                    motion.EnterLane();
                    Trace("LaneEnter", motion.Plan);
                    UpdateSignals();
                    continue;
                }
                string reason = traffic.Closed ? "Traffic" : i > 0 ? "Lane" : "Shifting";
                if (motion.WaitReason != reason)
                {
                    motion.HoldLine(reason);
                    Trace("Waiting", motion.Plan);
                }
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
                delta = Math.Min(delta, (stage == Stage.Parked ? parkUs : matchUs) - stageUs);
            for (int i = 0; i < PendingCount; i++)
            {
                var motion = pending[i];
                string wait = motion.WaitReason;
                delta = Math.Min(delta, motion.Prepare(pending, i, bay, slide == 0, traffic, ActiveUs));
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
                if (motion.TailClear && traffic.Owner == motion.Plan.Seq)
                {
                    traffic.Release(motion.Plan.Seq);
                    Trace("LaneExit", motion.Plan);
                }
                if (motion.Arrived)
                {
                    if (deferredOrder != null)
                    {
                        bay.Reserve(deferredOrder);
                        deferredOrder = null;
                    }
                    Arrive(motion.Plan, motion.LandingSlot);
                }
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
            if (plan.Move.MatchedCarIds.Count == 0)
                sfx.Play(SfxId.CarPark);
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
            hud.ShowParking(false);
            hud.LockExit();
            if (trackProgress)
                progress.RecordWin(Level.Id, stars, outcome.ScoreCs);
        }
    }
}
