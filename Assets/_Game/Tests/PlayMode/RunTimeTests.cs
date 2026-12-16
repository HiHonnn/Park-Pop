#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        readonly List<string> runTrace = new List<string>();
        long lastAcceptedUs, manualUs;
        bool manualTime;

        long TestTimeUs() => manualTime ? manualUs : (long)Math.Round(Time.timeAsDouble * 1000000d);

        void Advance(long us)
        {
            Assert.That(manualTime, Is.True);
            Assert.That(us, Is.GreaterThanOrEqualTo(0L));
            manualUs += us;
            InvokeController("LateUpdate");
        }

        string[][] Events() => runTrace.Select(row => row.Split(','))
            .Where(fields => int.Parse(fields[0]) == Session).ToArray();

        static string LegacyWins(int count)
        {
            var rows = Enumerable.Range(1, count).Reverse().Select(i =>
                $"{{\"levelId\":\"level_{i:00}\",\"bestStars\":3,\"bestSteps\":{Wins[i - 1].Length},\"won\":true}}");
            return $"{{\"version\":1,\"lastWonId\":\"level_{count:00}\",\"records\":[{string.Join(",", rows)}]}}";
        }

        [UnityTest]
        public IEnumerator T01_SixthStartsOnFirstAcceptedInputOnly()
        {
            storage.Values[V1] = LegacyWins(5);
            yield return ReloadProgress();
            CheckLobby(5, 6, 15);
            yield return ContinueFromLobby(6);
            Advance(10000000);
            yield return Click(new Vector2(8, 8));
            Assert.That(MoveResolver.TryApplyMove(Level, State, 3).Failure, Is.EqualTo(MoveFailure.Blocked));
            yield return Click(Center(3));
            Advance(1000000);
            CheckSteps(0);
            Assert.That(RunStage, Is.EqualTo("Ready"));
            Assert.That(Events().Any(x => x[6] == "Accepted"), Is.False);
            yield return Click(Center(0));
            Assert.That(RunStage, Is.EqualTo("Running"));
            Assert.That(ActiveUs, Is.Zero);
            Advance(119999);
            yield return Click(Center(1));
            CheckSteps(1);
            Advance(1);
            yield return Click(Center(1));
            CheckSteps(2);
            Assert.That(Events().Where(x => x[6] == "Accepted").Select(x => x[4]),
                Is.EqualTo(new[] { "0", "120000" }));
            Advance(1000000);
            yield return Click(new Vector2(8, 8));
            Assert.That(ActiveUs, Is.EqualTo(1120000L));
            CheckSteps(2);
        }

        // Đo phần chuyển động của cùng một chuỗi. Chèn thời gian nghỉ sau khi
        // xe đầu đã đỗ để điểm đích chính xác mà không sửa tốc độ hoặc state.
        const long FirstGap = 1500000;

        IEnumerator FinishFirst(long idleUs)
        {
            int writes = storage.Writes;
            yield return Click(Center(0));
            Advance(FirstGap);
            Assert.That(Arrivals, Is.EqualTo(1));
            Advance(idleUs);
            for (int id = 1; id < 6; id++)
            {
                if (id > 1) Advance(150000);
                yield return Click(Center(id));
                CheckSteps(id + 1);
            }
            Assert.That(State.Status, Is.EqualTo(GameStatus.Win));
            Assert.That(RunStage, Is.EqualTo("Finishing"));
            Assert.That(Arrivals, Is.LessThan(6));
            Assert.That(ScoreCs, Is.EqualTo(-1));
            Assert.That(storage.Writes, Is.EqualTo(writes));
            // Một khung dài vượt cả thời điểm đỗ, ghép và kết quả.
            Advance(30000000);
            Assert.That(Settled, Is.True);
            CheckScore();
            Assert.That(storage.Writes, Is.EqualTo(writes + 1));
            var events = Events();
            var names = events.Select(x => x[6]).ToArray();
            var parked = events.Where(x => x[6] == "Parked").ToArray();
            Assert.That(parked.Select(x => int.Parse(x[2])), Is.EquivalentTo(Enumerable.Range(1, 6)));
            int finish = Array.IndexOf(names, "Finish");
            Assert.That(names.Count(x => x == "Finish"), Is.EqualTo(1));
            Assert.That(Array.IndexOf(names, "LogicWin"), Is.LessThan(Array.LastIndexOf(names, "Parked")));
            Assert.That(finish, Is.GreaterThan(Array.LastIndexOf(names, "Parked")));
            Assert.That(finish, Is.LessThan(Array.LastIndexOf(names, "Matching")));
            Assert.That(long.Parse(parked.Last()[4]), Is.EqualTo(ActiveUs));
            Assert.That(long.Parse(events[finish][4]), Is.EqualTo(ActiveUs));
            long frozen = ActiveUs;
            InvokeController("RecordWin", Session);
            Advance(5000000);
            Assert.That(ActiveUs, Is.EqualTo(frozen));
            Assert.That(storage.Writes, Is.EqualTo(writes + 1));
            Capture($"score-{ScoreCs}");
            yield return null;
        }

        [UnityTest]
        public IEnumerator T02_T03_T04_FirstWinScoresAtArrivalBeforeMatching()
        {
            yield return FinishFirst(0);
            long travel = ActiveUs;
            Assert.That(travel, Is.LessThan(8000000L));
            long[] times = { 8000000, 8004000, 8005000, 8010000, 14000000, 14010000 };
            int[] scores = { 800, 800, 801, 801, 1400, 1401 };
            int[] stars = { 3, 3, 2, 2, 2, 1 };
            for (int n = 0; n < times.Length; n++)
            {
                InstallStorage(new MemoryProgress());
                yield return ReloadProgress();
                yield return Choose(1);
                yield return FinishFirst(times[n] - travel);
                Assert.That(ActiveUs, Is.EqualTo(times[n]));
                Assert.That(ScoreCs, Is.EqualTo(scores[n]));
                Assert.That(CheckScore(), Is.EqualTo(stars[n]));
                CheckWinDetails("Kỷ lục " + Timer(scores[n]));
                CheckRecord("level_01", scores[n], stars[n]);
            }
        }

        [UnityTest]
        public IEnumerator T05_CancelFinishingBeforeLastArrival()
        {
            foreach (bool leave in new[] { false, true })
            {
                foreach (int id in Wins[0])
                {
                    Advance(150000);
                    yield return Click(Center(id));
                }
                int session = Session;
                Assert.That(RunStage, Is.EqualTo("Finishing"));
                Assert.That(storage.Writes, Is.Zero);
                if (leave)
                {
                    yield return Click(ButtonCenter("back"));
                    Assert.That(Phase, Is.EqualTo("ConfirmExit"));
                    yield return Press("leave");
                    CheckLobby(0, 6);
                    yield return Choose(1);
                }
                else yield return Press("restart");
                InvokeController("RecordWin", session);
                Advance(30000000);
                CheckFresh(1, 6);
                Assert.That(Arrivals, Is.Zero);
                Assert.That(storage.WriteKeys, Is.Empty);
                Assert.That(results.Count, Is.Zero);
            }
        }

        [UnityTest]
        public IEnumerator T06_ModalFocusAndHiddenShareOnePause()
        {
            yield return Click(Center(0));
            Advance(60000);
            var before = Car(0).position;
            yield return Click(ButtonCenter("back"));
            Assert.That(Phase, Is.EqualTo("ConfirmExit"));
            InvokeController("OnApplicationFocus", false);
            Advance(2000000);
            InvokeController("OnApplicationPause", true);
            InvokeController("OnApplicationFocus", true);
            Advance(3000000);
            InvokeController("OnApplicationPause", false);
            Advance(4000000);
            Assert.That(ActiveUs, Is.EqualTo(60000L));
            Assert.That(Car(0).position, Is.EqualTo(before));
            Assert.That(Phase, Is.EqualTo("ConfirmExit"));
            yield return Click(ButtonCenter("resume"));
            Assert.That(Phase, Is.EqualTo("Playing"));
            Advance(59999);
            yield return Click(Center(3));
            CheckSteps(1);
            Advance(1);
            yield return Click(Center(3));
            CheckSteps(2);
            Assert.That(ActiveUs, Is.EqualTo(120000L));
            Assert.That(Car(0).position, Is.Not.EqualTo(before));
        }

        [UnityTest]
        public IEnumerator T07_ImportOncePreserveStarsAndImproveTimeSeparately()
        {
            yield return FinishFirst(0);
            long travel = ActiveUs;
            InstallStorage(new MemoryProgress());
            string old = LegacyWins(5);
            storage.Values[V1] = old;
            yield return ReloadProgress();
            CheckLobby(5, 6, 15);
            Assert.That(storage.ReadKeys, Is.EqualTo(new[] { V2, V1, V2 }));
            Assert.That(storage.Snapshot().importedV1, Is.True);
            Assert.That(storage.Records().Length, Is.EqualTo(5));
            Assert.That(storage.Records().All(r => r.won && !r.hasTime && r.preservedStars == 3
                && r.bestTimeStars == 0), Is.True);
            yield return ReloadProgress();
            Assert.That(storage.ReadKeys.Count(k => k == V1), Is.EqualTo(1));
            Assert.That(storage.Writes, Is.EqualTo(1));
            foreach (int cs in new[] { 1401, 1400, 1401 })
            {
                yield return Choose(1);
                yield return FinishFirst(cs * 10000L - travel);
                Assert.That(ScoreCs, Is.EqualTo(cs));
                CheckWinDetails("Đã giữ thành tích trước đây");
                Assert.That(storage.Record("level_01").preservedStars, Is.EqualTo(3));
                Assert.That(storage.Values[V1], Is.EqualTo(old));
                yield return Press("resultLobby");
                CheckLobby(5, 6, 15);
                if (storage.Writes == 2) CheckRecord("level_01", 1401, 1);
                else CheckRecord("level_01", 1400, 2);
            }
            yield return ReloadProgress();
            CheckRecord("level_01", 1400, 2);
            Assert.That(storage.Writes, Is.EqualTo(4));
            Assert.That(storage.ReadKeys.Count(k => k == V1), Is.EqualTo(1));
            yield return ContinueFromLobby(6);
        }

        [UnityTest]
        public IEnumerator T08_BackupBeforeRecoveryOrKeepSessionOnly()
        {
            const string bad = "{broken";
            var warnings = new List<string>();
            string partial = LegacyWins(1).Replace("]}", ",{\"levelId\":\"level_02\"}," +
                "{\"levelId\":\"level_03\",\"won\":true,\"bestSteps\":5,\"bestStars\":3}," +
                "{\"levelId\":\"0\",\"won\":true,\"bestSteps\":3,\"bestStars\":2}]}");
            foreach (int failure in new[] { 0, 1, 2 })
            {
                InstallStorage(new MemoryProgress { DenyWrite = failure == 1, IgnoreWrite = failure == 2 });
                storage.Values[V1] = partial;
                storage.Values[V2] = bad;
                LogAssert.Expect(LogType.Warning, new Regex("^Không thể đọc tiến độ"));
                if (failure != 0) LogAssert.Expect(LogType.Warning, new Regex("^Chỉ lưu trong phiên"));
                yield return ReloadProgress();
                CheckLobby(1, 6, 3);
                string backup = storage.WriteKeys.First();
                Assert.That(backup, Does.StartWith(V2 + ".backup."));
                Assert.That(storage.Values[V1], Is.EqualTo(partial));
                if (failure == 0)
                {
                    Assert.That(storage.Values[backup], Is.EqualTo(bad));
                    Assert.That(storage.WriteKeys, Is.EqualTo(new[] { backup, V2 }));
                    Assert.That(storage.Record("0").preservedStars, Is.EqualTo(2));
                    Assert.That(storage.Record("level_02"), Is.Null);
                    Assert.That(storage.Record("level_03"), Is.Null, "Legacy bestSteps below N");
                    Assert.That(storage.Record("level_01").hasTime, Is.False);
                }
                else
                {
                    warnings.Add(Field<Text>(Lobby, "warning").text);
                    Assert.That(storage.Json, Is.EqualTo(bad));
                    Assert.That(storage.Writes, Is.Zero);
                }
            }
            // Dữ liệu v1 thiếu không được che cảnh báo không thể bảo vệ bản v2.
            foreach (string warning in warnings) Assert.That(warning, Does.Contain("Chỉ lưu trong phiên"));
        }

        [UnityTest]
        public IEnumerator T08_CompletedCatalogueResumesLastWonRatherThanLastCard()
        {
            storage.Values[V1] = LegacyWins(6).Replace("\"lastWonId\":\"level_06\"", "\"lastWonId\":\"level_03\"");
            yield return ReloadProgress();
            CheckLobby(6, 6, 18);
            yield return ContinueFromLobby(3);
            Assert.That(storage.Writes, Is.EqualTo(1));
            Assert.That(storage.Snapshot().lastWonId, Is.EqualTo("level_03"));
        }

        [UnityTest]
        public IEnumerator T23_LobbyRejectsIncompleteCatalogueButDirectFixtureCanLoad()
        {
            var file = Resources.Load<TextAsset>("Levels/level_01");
            var one = LevelValidator.Parse(file.name, file.text);
            Assert.That(one.Success, Is.True);
            LogAssert.Expect(LogType.Warning, new Regex("Stars.*level_02"));
            InvokeController("LoadLobby", one);
            yield return null;
            Assert.That(Phase, Is.EqualTo("LoadError"));
            Assert.That(Label("message"), Does.Contain("Stars").And.Contain("level_02"));
            Assert.That(Button("resultLobby").gameObject.activeInHierarchy, Is.True);
            yield return Press("retry");
            CheckLobby(0, 6);
            int reads = storage.ReadKeys.Count;
            LoadFixture(one);
            yield return null;
            CheckFresh(1, 1);
            Assert.That(storage.ReadKeys.Count, Is.EqualTo(reads));
            Assert.That(storage.WriteKeys, Is.Empty);
        }
    }
}
#endif
