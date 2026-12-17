#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using CarMatch.Domain;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        string Signal => Property<string>(controller, "TrafficStage");
        int Owner => Property<int>(controller, "LaneOwnerSeq");
        Transform Crossing => Field<Transform>(Board, "crossing");
        bool AtLine(int id) => Observe<bool>("AtStopLine", id);

        IEnumerator StartSix()
        {
            manualUs = TestTimeUs();
            manualTime = true;
            InstallStorage(new MemoryProgress());
            storage.Values[V1] = LegacyWins(5);
            yield return ReloadProgress();
            CheckLobby(5, 6, 15);
            yield return ContinueFromLobby(6);
            Assert.That(Signal, Is.EqualTo("Open"));
            Assert.That(Crossing.gameObject.activeSelf, Is.False);
        }

        // Chia tại mốc lệnh chính xác. Mỗi lát là một lần LateUpdate với
        // đồng hồ giả. Không dùng thời lượng frame Editor làm sai số.
        void ToUs(long targetUs, int fps = 0)
        {
            long start = ActiveUs;
            if (fps != 0)
                for (long frame = 1; start + frame * 1000000 / fps < targetUs; frame++)
                    Advance(start + frame * 1000000 / fps - ActiveUs);
            Advance(targetUs - ActiveUs);
            Assert.That(ActiveUs, Is.EqualTo(targetUs));
        }

        IEnumerator AcceptAt(int id, long time, int fps = 0)
        {
            ToUs(time, fps);
            var expected = MoveResolver.TryApplyMove(Level, State, id);
            Assert.That(expected.Valid, Is.True, $"car {id} at {time}");
            int count = Seq;
            yield return Click(Center(id));
            Assert.That(Seq, Is.EqualTo(count + 1), $"car {id} at {time}");
            SameState(State, expected.ResultingState);
            Assert.That(Events().Last(x => x[6] == "Accepted")[4], Is.EqualTo(time.ToString()));
        }

        long[] Times(string name) => Events().Where(x => x[6] == name)
            .Select(x => long.Parse(x[4])).ToArray();

        void CheckLaneOrder()
        {
            int owner = 0;
            bool crossing = false;
            foreach (var e in Events())
            {
                switch (e[6])
                {
                    case "CrossEnter":
                        Assert.That(crossing || owner != 0, Is.False);
                        crossing = true;
                        break;
                    case "CrossExit":
                        Assert.That(crossing, Is.True);
                        crossing = false;
                        break;
                    case "LaneEnter":
                        Assert.That(crossing || owner != 0, Is.False);
                        owner = int.Parse(e[2]);
                        break;
                    case "LaneExit":
                        Assert.That(owner, Is.EqualTo(int.Parse(e[2])));
                        owner = 0;
                        break;
                }
                Assert.That(int.Parse(e[11]), Is.EqualTo(owner), string.Join(",", e));
            }
            Assert.That(owner, Is.Zero);
            Assert.That(crossing, Is.False);
            foreach (string name in new[] { "LaneEnter", "LaneExit", "Parked" })
                Assert.That(Events().Where(x => x[6] == name).Select(x => int.Parse(x[2])),
                    Is.EqualTo(Enumerable.Range(1, Seq)), name);
        }

        [UnityTest]
        public IEnumerator T09_StopLineTiesUseArrivalAndNotPress()
        {
            yield return StartSix();
            // 0 và 1 cùng cách vạch. Đo thời gian tới vạch từ xe đi tự do.
            foreach (long arrival in new long[] { 4999000, 5000000, 6999000, 7000000, 7100000, 8400000, 8999999, 9000000 })
            {
                if (Seq > 0) yield return Press("restart");
                yield return AcceptAt(0, 0);
                ToUs(1000000);
                long travel = Times("LaneEnter").Single();
                yield return AcceptAt(1, arrival - travel);
                ToUs(arrival - 1);
                Assert.That(Owner, Is.Zero);
                Assert.That(AtLine(1), Is.False);
                Advance(1);
                bool blocked = arrival >= 7000000 && arrival < 9000000;
                Assert.That(AtLine(1), Is.EqualTo(blocked), $"arrival {arrival}");
                Assert.That(Owner, Is.EqualTo(blocked ? 0 : 2));
                Assert.That(Signal, Is.EqualTo(blocked ? "Crossing" :
                    arrival >= 5000000 && arrival < 7000000 ? "Warning" : "Open"));
                if (blocked)
                {
                    Assert.That(Times("Waiting"), Does.Contain(arrival));
                    ToUs(9000000);
                }
                Assert.That(Times("LaneEnter").Last(), Is.EqualTo(blocked ? 9000000L : arrival));
                ToUs(10000000);
                CheckLaneOrder();
            }
        }

        [UnityTest]
        public IEnumerator T10_DrainBeforeCrossingAndDeferRetarget()
        {
            yield return StartSix();
            yield return AcceptAt(0, 0);
            // Căn theo đoạn từ khi nhận xe 1 tới lúc đuôi ra, đo lại
            // trên chính màn 06 trước khi đặt đuôi xe đúng 7,3 giây.
            yield return AcceptAt(1, 1000000);
            ToUs(2500000);
            long travel = Times("LaneExit").Last() - 1000000;
            yield return Press("restart");
            yield return AcceptAt(0, 0);
            yield return AcceptAt(1, 7300000 - travel);
            yield return AcceptAt(2, 6700000);
            ToUs(6820000);
            Assert.That(Owner, Is.EqualTo(2));
            yield return AcceptAt(4, 6850000);
            Assert.That(Reserved(1), Is.EqualTo(2));
            Assert.That(Field<IDictionary>(Bay, "reservations")[1], Is.EqualTo(1));
            ToUs(7000000);
            Assert.That(Signal, Is.EqualTo("Draining"));
            Assert.That(CueCount("traffic_pass"), Is.Zero);
            Assert.That(Owner, Is.EqualTo(2));
            Assert.That(AtLine(2), Is.True);
            Capture("draining");
            yield return null;
            ToUs(7299999);
            Assert.That(Crossing.gameObject.activeSelf, Is.False);
            Advance(1);
            Assert.That(Times("CrossEnter"), Is.EqualTo(new long[] { 7300000 }));
            Assert.That(CueCount("traffic_pass"), Is.EqualTo(1));
            Assert.That(Owner, Is.Zero);
            ToUs(8000000);
            Assert.That(Field<IDictionary>(Bay, "reservations")[1], Is.EqualTo(2));
            Assert.That(Waiting(2), Is.True);
            Capture("queue");
            yield return null;
            ToUs(9300000);
            Assert.That(Times("CrossExit").Single(), Is.EqualTo(9300000));
            Assert.That(Owner, Is.EqualTo(3));
            ToUs(17300000);
            Assert.That(Times("Warning"), Is.EqualTo(new long[] { 5000000, 17300000 }));
            CheckLaneOrder();
            CheckView(State);
        }

        [UnityTest]
        public IEnumerator T11_ThreeEmptyCrossingsAndLongClock()
        {
            yield return StartSix();
            yield return AcceptAt(0, 0);
            ToUs(33000000);
            Assert.That(Times("Warning"), Is.EqualTo(new long[] { 5000000, 17000000, 29000000 }));
            Assert.That(Times("Close"), Is.EqualTo(new long[] { 7000000, 19000000, 31000000 }));
            Assert.That(Times("CrossEnter"), Is.EqualTo(Times("Close")));
            Assert.That(Times("CrossExit"), Is.EqualTo(new long[] { 9000000, 21000000, 33000000 }));
            Assert.That(Times("Waiting"), Is.Empty);
            CheckLaneOrder();
            foreach (long t in new[] { 5999000000L, 6000000000L })
            {
                ToUs(t);
                CheckSteps(1);
                Capture("clock-" + t);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator T12_T13_T14_ClosedQueueRetargetMatchAndEighthPress()
        {
            yield return StartSix();
            yield return AcceptAt(0, 0);
            float ready = CheckLitEnds(1);
            yield return AcceptAt(1, 7000000);
            ToUs(7119000);
            yield return Click(Center(2));
            Assert.That(Seq, Is.EqualTo(2));
            yield return AcceptAt(2, 7120000);
            yield return AcceptAt(3, 7241000);
            ToUs(7350000);
            Assert.That(AtLine(1), Is.True);
            Assert.That(Reserved(1), Is.EqualTo(1));
            yield return AcceptAt(4, 7361000);
            Assert.That(Reserved(1), Is.EqualTo(2));
            yield return AcceptAt(5, 7481000);
            yield return AcceptAt(8, 7601000);
            Assert.That(Reserved(1), Is.EqualTo(3));
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 1, 5, 2, 3 }));
            yield return AcceptAt(6, 7721000);
            Assert.That(Pending, Is.EqualTo(7));
            Assert.That(State.Status, Is.EqualTo(GameStatus.Playing));
            // Xe 3 còn trên đường khi vừa nhận xe 6. Giữ đủ bảy lệnh
            // tới khi các ngõ đều có xe chờ, trước mốc mở 9 s.
            Assert.That(AtLine(1) && AtLine(2) && !AtLine(3), Is.True);
            ToUs(8200000);
            Assert.That(Pending, Is.EqualTo(7));
            // Cùng yêu cầu đi qua (4,2). Xe 1 còn giữ hai đầu cạnh,
            // xe 3 đi năm cạnh, dừng ở (4,3) trước ô (4,2).
            Assert.That(AtLine(1) && AtLine(2) && !AtLine(3), Is.True);
            Assert.That(Waiting(3), Is.True);
            Assert.That(Property<string>(Field<IList>(controller, "pending")[2], "WaitReason"),
                Is.EqualTo("Shared cell"));
            Assert.That(Car(3).position.x, Is.EqualTo(4f).Within(.001f));
            Assert.That(Car(3).position.z, Is.EqualTo(3f).Within(.001f));
            Assert.That(Waiting(4) && Waiting(5), Is.True);
            Assert.That(Field<bool>(Cars[1], "emitting"), Is.False);
            Assert.That(CheckLitEnds(1), Is.GreaterThan(ready));
            Assert.That(Matches, Is.Zero);
            Vector3 stopped = Car(1).position;
            Assert.That(stopped.z, Is.GreaterThan(1.5f));
            Capture("seven-waiting");
            yield return null;
            ToUs(8320000);
            var before = State;
            Assert.That(MoveResolver.TryApplyMove(Level, before, 7).Valid, Is.True);
            yield return Click(Center(7));
            Assert.That(Seq, Is.EqualTo(8));
            Assert.That(Pending, Is.EqualTo(7));
            Assert.That(Reserved(7), Is.EqualTo(-1));
            Assert.That(CueCount("car_select"), Is.EqualTo(Seq));
            Assert.That(CueCount("car_blocked"), Is.Zero);
            SameState(State, before);
            ToUs(8999999);
            Assert.That(Car(1).position, Is.EqualTo(stopped));
            Assert.That(Owner, Is.Zero);
            Advance(1);
            Assert.That(Owner, Is.EqualTo(2));
            ToUs(15000000);
            Assert.That(Seq, Is.EqualTo(8));
            Assert.That(Matches, Is.EqualTo(1));
            Assert.That(CueCount("match_three"), Is.EqualTo(1));
            Assert.That(CueCount("level_lose"), Is.Zero);
            Assert.That(Reserved(1), Is.Zero);
            Assert.That(Times("Matching").Single(), Is.GreaterThanOrEqualTo(Times("Parked")[6]));
            Assert.That(Times("LaneEnter")[7], Is.GreaterThan(Times("Matching").Single()));
            CheckLaneOrder();
            CheckView(before);

            // Đổi thứ tự 2 và 3 để xe 3 nhắm ô số 2. BFS đi qua (3,2)
            // thay vì (4,2), nên cả ba xe đều tới được vạch khi đang đóng.
            yield return Press("restart");
            yield return AcceptAt(0, 0);
            yield return AcceptAt(1, 7000000);
            yield return AcceptAt(3, 7120000);
            yield return AcceptAt(2, 7241000);
            ToUs(8200000);
            Assert.That(AtLine(1) && AtLine(2) && AtLine(3), Is.True);
            Assert.That(Owner, Is.Zero);
            Assert.That(Car(3).position.x, Is.EqualTo(3f).Within(.001f));
            Capture("three-fronts");
            yield return null;
            ToUs(12000000);
            CheckLaneOrder();
            CheckView(State);
        }

        [UnityTest]
        public IEnumerator T06_FocusHiddenAndModalFreezeMidCrossing()
        {
            yield return StartSix();
            yield return AcceptAt(0, 0);
            yield return AcceptAt(1, 7000000);
            ToUs(8000000);
            Assert.That(Crossing.gameObject.activeInHierarchy, Is.True);
            Assert.That(Crossing.GetComponentsInChildren<Collider>(true), Is.Empty);
            Assert.That(Property<float>(controller, "TrafficProgress"), Is.EqualTo(.5f).Within(.00001f));
            var position = Crossing.position;
            var stopped = Car(1).position;
            yield return Click(camera.WorldToScreenPoint(position));
            Assert.That(Seq, Is.EqualTo(2));
            yield return Click(ButtonCenter("back"));
            Assert.That(Phase, Is.EqualTo("ConfirmExit"));
            Capture("pause");
            yield return null;
            InvokeController("OnApplicationFocus", false);
            InvokeController("OnApplicationPause", true);
            InvokeController("OnApplicationFocus", true);
            Advance(5000000);
            Assert.That(ActiveUs, Is.EqualTo(8000000L));
            InvokeController("OnApplicationPause", false);
            Advance(5000000);
            Assert.That(ActiveUs, Is.EqualTo(8000000L));
            Assert.That(Crossing.position, Is.EqualTo(position));
            Assert.That(Car(1).position, Is.EqualTo(stopped));
            Assert.That(AtLine(1) && Waiting(1), Is.True);
            yield return Click(ButtonCenter("resume"));
            Advance(1);
            Assert.That(ActiveUs, Is.EqualTo(8000001L));
            Assert.That(CueCount("traffic_pass"), Is.EqualTo(1));
            Assert.That(CueCount("traffic_warning"), Is.EqualTo(1));
            Assert.That(Signal, Is.EqualTo("Crossing"));
            Assert.That(Seq, Is.EqualTo(2));
            ToUs(9000000);
            Assert.That(Owner, Is.EqualTo(2));
            ToUs(10000000);
            CheckLaneOrder();
            CheckView(State);
        }

        [UnityTest]
        public IEnumerator T05_T16_CancelWarningLeaveQueueAndLoseDuringCrossing()
        {
            yield return StartSix();
            int writes = storage.Writes;
            int session = Session;
            yield return AcceptAt(0, 0);
            ToUs(5000000);
            Assert.That(Signal, Is.EqualTo("Warning"));
            yield return Press("restart");
            InvokeController("RecordWin", session);
            CheckFresh(6, 6);
            Assert.That(Signal, Is.EqualTo("Open"));
            yield return AcceptAt(0, 0);
            yield return AcceptAt(1, 6900000);
            ToUs(7500000);
            Assert.That(AtLine(1) && Waiting(1), Is.True);
            session = Session;
            yield return Click(ButtonCenter("back"));
            yield return Press("leave");
            InvokeController("RecordWin", session);
            CheckLobby(5, 6, 15);
            Assert.That(storage.Writes, Is.EqualTo(writes));
            yield return ContinueFromLobby(6);

            foreach (long start in new long[] { 0, 7000000 })
            {
                if (Seq > 0) yield return Press("retry");
                yield return AcceptAt(0, 0);
                for (int i = 1; i <= 6; i++)
                    yield return AcceptAt(i, start + i * 150000);
                Assert.That(State.LoseReason, Is.EqualTo(LoseReason.HolderFull));
                Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 0, 4, 1, 5, 2, 6, 3 }));
                if (start > 0) Assert.That(Signal, Is.EqualTo("Crossing"));
                Advance(30000000);
                Assert.That(Times("Warning").Length, Is.EqualTo(start == 0 ? 0 : 1));
                Assert.That(Times("CrossExit").Length, Is.EqualTo(start == 0 ? 0 : 1));
                Assert.That(Crossing.gameObject.activeSelf, Is.False);
                CheckLaneOrder();
                CheckView(State);
                Assert.That(ScoreCs, Is.EqualTo(-1));
                Assert.That(storage.Writes, Is.EqualTo(writes));
            }
        }

        // B-06-last theo đường thắng P04. Dời xe 16 thêm 600 ms do đợt 1 dài hơn.
        // Nhịp input tách khỏi bước mô phỏng. Không đợi theo số frame render.
        static readonly long[] SixthTimes =
        {
            0, 450000, 900000, 1350000, 1800000, 2250000, 2700000,
            3150000, 3600000, 4050000, 4500000, 4950000, 5400000,
            6170000, 6920000, 7370000, 10540000, 16530000
        };

        IEnumerator SixthFullQueueAtOldPress()
        {
            for (int i = 0; i < 16; i++)
                yield return AcceptAt(Wins[5][i], SixthTimes[i]);
            // Ở mốc cũ, xe 9 còn ghép sau khi mở làn. Hàng đợi vẫn đủ 7.
            ToUs(9940000);
            Assert.That(Pending, Is.EqualTo(7));
            var before = State;
            Assert.That(MoveResolver.TryApplyMove(Level, before, 16).Valid, Is.True);
            yield return Click(Center(16));
            Assert.That(Seq, Is.EqualTo(16));
            SameState(State, before);
        }

        [UnityTest]
        public IEnumerator OriginalSixthScheduleRejectsFullQueueThenAllowsRetry()
        {
            yield return StartSix();
            yield return SixthFullQueueAtOldPress();
            // Bấm nốt đúng lịch cũ, không bấm bù. Xe 16 vẫn còn trên sân.
            yield return AcceptAt(17, SixthTimes[17]);
            ToUs(20000000);
            Assert.That(State.RemainingCarIds, Is.EqualTo(new[] { 16 }));
            Assert.That(State.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(ScoreCs, Is.EqualTo(-1));
            yield return Press("restart");
            yield return SixthFullQueueAtOldPress();
            yield return AcceptAt(16, SixthTimes[16]);
            yield return AcceptAt(17, SixthTimes[17]);
            Advance(15000000);
            Assert.That(State.Status, Is.EqualTo(GameStatus.Win));
            Assert.That(Arrivals, Is.EqualTo(18));
            Assert.That(Times("CrossExit").Length, Is.EqualTo(1));
            Assert.That(Times("Finish").Single(), Is.EqualTo(ActiveUs));
            Assert.That(ActiveUs, Is.LessThan(Times("CrossExit").Single() + 10000000));
            Assert.That(CheckScore(), Is.EqualTo(2));
            Debug.Log($"B06-retry activeUs={ActiveUs} scoreCs={ScoreCs}");
            CheckLaneOrder();
        }

        [UnityTest]
        public IEnumerator SixthThreeStarsAreReachableAfterOneCrossing()
        {
            yield return StartSix();
            for (int i = 0; i < SixthTimes.Length - 1; i++)
                yield return AcceptAt(Wins[5][i], SixthTimes[i], 60);
            yield return AcceptAt(Wins[5].Last(), 14530000, 60);
            Advance(15000000);
            Assert.That(Times("CrossExit").Length, Is.EqualTo(1));
            Assert.That(State.Status, Is.EqualTo(GameStatus.Win));
            Assert.That(Arrivals, Is.EqualTo(18));
            Assert.That(CheckScore(), Is.EqualTo(3));
            CheckRecord("level_06", ScoreCs, 3);
            Debug.Log($"B06-fast activeUs={ActiveUs} scoreCs={ScoreCs}");
            CheckLaneOrder();
        }

        // So với lịch cũ, đợt 2 lùi 0,6 s chạy và 2 s mở đường.
        // Dời riêng lệnh cuối để vẫn thử xe 17 chờ giữa đợt 2.
        static long LastWaitTime(int i) => SixthTimes[i] + (i == SixthTimes.Length - 1 ? 2600000 : 0);

        [UnityTest]
        public IEnumerator T04_T16_T17_LastCarWaitsAndScoresOnceAcrossFrameRates()
        {
            yield return StartSix();
            string[] reference = null;
            long finish = 0;
            foreach (int fps in new[] { 30, 60, 0 })
            {
                if (Seq > 0) yield return Press("retry");
                int writes = storage.Writes;
                for (int i = 0; i < SixthTimes.Length; i++)
                {
                    if (fps == 0 && i == 15)
                    {
                        ToUs(6950000);
                        Advance(200000);
                        Assert.That(Signal, Is.EqualTo("Draining"));
                    }
                    yield return AcceptAt(Wins[5][i], LastWaitTime(i), fps);
                    if (i == 6)
                        Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 1, 5, 2, 3 }));
                }
                Assert.That(State.Status, Is.EqualTo(GameStatus.Win));
                Assert.That(Signal, Is.EqualTo("Warning"));
                Assert.That(RunStage, Is.EqualTo("Finishing"));
                Assert.That(Label("parkingStatus"), Is.EqualTo("Đang đỗ…"));
                ToUs(20400000, fps);
                Assert.That(AtLine(17) && Waiting(17), Is.True);
                Assert.That(Signal, Is.EqualTo("Crossing"));
                Assert.That(Label("parkingStatus"), Is.EqualTo("Đợi xe qua"));
                Assert.That(Arrivals, Is.EqualTo(17));
                InvokeController("RecordWin", Session);
                Assert.That(ScoreCs, Is.EqualTo(-1));
                Assert.That(storage.Writes, Is.EqualTo(writes));
                Capture("waiting-" + fps);
                yield return null;
                // Kiểm chốt ở khung đầu sau khi đỗ, trước lần ghép cuối.
                if (fps > 0)
                {
                    for (int frame = 0; frame < fps * 3 && RunStage == "Finishing"; frame++)
                        Advance(1000000 / fps);
                    Assert.That(RunStage, Is.EqualTo("Result"));
                    Assert.That(Matches, Is.EqualTo(5));
                }
                Advance(15000000);
                Assert.That(Settled, Is.True);
                Assert.That(CheckScore(), Is.EqualTo(2));
                CheckRecord("level_06", ScoreCs, 2);
                Debug.Log($"B06-wait fps={fps} activeUs={ActiveUs} scoreCs={ScoreCs}");
                InvokeController("RecordWin", Session);
                Advance(5000000);
                Assert.That(storage.Writes, Is.EqualTo(writes + 1));
                Assert.That(Times("Parked").Last(), Is.EqualTo(ActiveUs));
                Assert.That(Times("Finish").Single(), Is.EqualTo(ActiveUs));
                Assert.That(Times("Matching").Length, Is.EqualTo(6));
                Assert.That(Times("CrossExit").Last(), Is.EqualTo(Times("LaneEnter").Last()));
                Assert.That(Times("Warning").Length, Is.EqualTo(2));
                Assert.That(Times("CrossExit").Length, Is.EqualTo(2));
                CheckLaneOrder();
                var order = Events().Where(x => x[6] != "Waiting")
                    .Select(x => $"{x[2]}/{x[3]}/{x[4]}/{x[6]}").ToArray();
                if (reference == null)
                {
                    reference = order;
                    finish = ActiveUs;
                }
                Assert.That(ActiveUs, Is.EqualTo(finish));
                Assert.That(order, Is.EqualTo(reference));
                Capture("win-" + fps);
                yield return null;
            }
        }
    }
}
#endif
