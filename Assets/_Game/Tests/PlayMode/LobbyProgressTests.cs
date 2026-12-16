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
        [Serializable]
        sealed class SavedRecord
        {
            public string levelId;
            public bool won;
            public bool hasTime;
            public int preservedStars, bestTimeStars;
            public long bestTimeCs;
        }

        [Serializable]
        sealed class SavedProgress
        {
            public int version;
            public string lastWonId;
            public bool importedV1;
            public SavedRecord[] records;
        }

        const string V1 = "CarMatch.Progress.v1";
        const string V2 = "CarMatch.Progress.v2";

        sealed class MemoryProgress
        {
            public readonly Dictionary<string, string> Values = new Dictionary<string, string> { ["other"] = "keep" };
            public readonly List<string> ReadKeys = new List<string>();
            public readonly List<string> WriteKeys = new List<string>();
            public bool DenyWrite, IgnoreWrite;
            public int Writes => WriteKeys.Count(k => k == V2);
            public string Json => Values.TryGetValue(V2, out var json) ? json : null;
            public string Read(string key)
            {
                ReadKeys.Add(key);
                return Values.TryGetValue(key, out var value) ? value : null;
            }

            public void Write(string key, string json)
            {
                WriteKeys.Add(key);
                if (DenyWrite) throw new InvalidOperationException("QA read-only");
                if (!IgnoreWrite) Values[key] = json;
            }

            public void CheckIsolation()
            {
                Assert.That(Values["other"], Is.EqualTo("keep"));
                Assert.That(WriteKeys.All(k => k == V2 || k.StartsWith(V2 + ".backup.", StringComparison.Ordinal)), Is.True);
            }

            public SavedProgress Snapshot() => JsonUtility.FromJson<SavedProgress>(Json);
            public SavedRecord[] Records() => Snapshot().records;
            public SavedRecord Record(string id) => Records().SingleOrDefault(r => r.levelId == id);
        }

        MemoryProgress storage;
        object Lobby => Field<object>(hud, "lobby");
        List<Button> Cards => Field<List<Button>>(Lobby, "cards");
        Button ContinueButton => Field<Button>(Lobby, "resume");
        string Hint(int number) => Cards[number - 1].transform.Find("Hint").GetComponent<Text>().text;

        void InvokeController(string name, params object[] args)
        {
            var method = controller.GetType().GetMethod(name, Private);
            if (method == null) throw new MissingMethodException(controller.GetType().FullName, name);
            method.Invoke(controller, args);
        }

        void InstallStorage(MemoryProgress memory)
        {
            storage?.CheckIsolation();
            storage = memory;
            InvokeController("SetKeyedProgressStorage", (Func<string, string>)memory.Read,
                (Action<string, string>)memory.Write);
        }

        IEnumerator ReloadProgress(LevelLoadResult catalogue = null)
        {
            int reads = storage.ReadKeys.Count;
            InvokeController("LoadLobby", catalogue ?? LevelRepository.LoadAll());
            yield return null;
            Assert.That(storage.ReadKeys.Skip(reads).First(), Is.EqualTo(V2));
            Assert.That(Phase, Is.EqualTo("Lobby"));
        }

        // LoadLobby kiểm cả hai bảng phát hành. Thay riêng sân đầu trong bản sao RAM,
        // giữ đủ ID 01–06. LoadLevels vẫn dành cho fixture con không lưu.
        static LevelLoadResult WithFirstBoard(string json)
        {
            var sources = Resources.LoadAll<TextAsset>("Levels").ToDictionary(x => x.name, x => x.text);
            sources["level_01"] = Regex.Replace(Regex.Replace(json,
                @"""id""\s*:\s*""[^""]+""", @"""id"":""level_01"""), @"""order""\s*:\s*\d+", @"""order"":1");
            var data = LevelRepository.LoadFromJson(sources);
            Assert.That(data.Success, Is.True, string.Join(", ", data.Errors));
            Assert.That(data.Levels.Count, Is.EqualTo(6));
            return data;
        }

        long ActiveUs => Property<long>(controller, "ActiveUs");
        long ScoreCs => Property<long>(controller, "ScoreCs");
        int Arrivals => Property<int>(controller, "ArrivalCount");
        string RunStage => Property<string>(controller, "RunStage");
        static string Timer(long cs) => $"{cs / 6000:00}:{cs / 100 % 60:00},{cs % 100:00}";

        int CheckScore()
        {
            Assert.That(RunStage, Is.EqualTo("Result"));
            Assert.That(Arrivals, Is.EqualTo(Seq));
            long cs = ActiveUs / 10000 + (ActiveUs % 10000 >= 5000 ? 1 : 0);
            Assert.That(ScoreCs, Is.EqualTo(cs));
            var rule = LevelRulesCatalog.Load(Field<IReadOnlyList<LevelDefinition>>(controller, "levels")
                .Select(l => l.Id)).For(Level.Id);
            int stars = cs <= rule.ThreeStarCs ? 3 : cs <= rule.TwoStarCs ? 2 : 1;
            Assert.That(Field<int>(controller, "stars"), Is.EqualTo(stars));
            return stars;
        }

        void CheckRecord(string id, long best, int stars)
        {
            var save = storage.Snapshot();
            Assert.That(save.version, Is.EqualTo(2));
            Assert.That(save.lastWonId, Is.EqualTo(id));
            Assert.That(save.records.Select(r => r.levelId), Is.Unique);
            var record = save.records.Single(r => r.levelId == id);
            Assert.That(record.won && record.hasTime, Is.True);
            Assert.That(record.bestTimeCs, Is.EqualTo(best));
            Assert.That(record.bestTimeStars, Is.EqualTo(stars));
        }

        // Nội dung và trường HUD của U3-T. Rà lại bố cục, thông điệp và đèn sau H/V.
        void CheckWinDetails(string expectedRecord)
        {
            Assert.That(Phase, Is.EqualTo("Win"));
            Assert.That(Seq, Is.EqualTo(Level.Cars.Count));
            int stars = CheckScore();
            Assert.That(Label("message"), Is.EqualTo(Timer(ScoreCs)));
            Assert.That(Field<Text>(hud, "record").gameObject.activeInHierarchy, Is.True);
            Assert.That(Label("record"), Is.EqualTo(expectedRecord));
            var row = Field<GameObject>(hud, "starRow");
            Assert.That(row.activeInHierarchy, Is.True);
            var rating = Field<Graphic[]>(hud, "rating");
            Assert.That(rating.Length, Is.EqualTo(3));
            Assert.That(rating, Is.Unique);
            int index = 0;
            foreach (var star in rating)
            {
                Assert.That(star.transform.parent, Is.EqualTo(row.transform));
                Assert.That(star.isActiveAndEnabled, Is.True);
                Assert.That(Field<object>(star, "Symbol").ToString(), Is.EqualTo("Star"));
                Assert.That((Color32)star.color, Is.EqualTo(index++ < stars
                    ? new Color32(255, 211, 78, 255) : (Color32)Color.gray));
            }
        }

        void CheckSteps(int count)
        {
            Assert.That(Seq, Is.EqualTo(count));
            long seconds = ActiveUs / 1000000;
            Assert.That(Label("steps"), Is.EqualTo($"{seconds / 60:00}:{seconds % 60:00}"));
            if (count == 0)
            {
                Assert.That(ActiveUs, Is.Zero);
                Assert.That(ScoreCs, Is.EqualTo(-1));
            }
        }

        void CheckLobby(int completed, int total, int? expectedStars = null)
        {
            Assert.That(Phase, Is.EqualTo("Lobby"));
            Assert.That(State, Is.Null);
            Assert.That(Seq, Is.Zero);
            Assert.That(Pending, Is.Zero);
            Assert.That(Cars.Count, Is.Zero);
            Assert.That(panel.activeInHierarchy || Field<GameObject>(hud, "header").activeInHierarchy, Is.False);
            Assert.That(ContinueButton.gameObject.activeInHierarchy, Is.True);
            Assert.That(ContinueButton.GetComponentInChildren<Text>().text,
                Is.EqualTo(completed == total ? "Chơi lại" : "Tiếp tục"));
            Assert.That(Field<Text>(Lobby, "summary").text, Is.EqualTo($"Đã vượt {completed}/{total} màn"));
            int sum = expectedStars ?? (completed == 0 ? 0 : storage.Records()
                .Where(r => Field<IReadOnlyList<LevelDefinition>>(controller, "levels").Any(l => l.Id == r.levelId))
                .Sum(r => Math.Max(r.preservedStars, r.bestTimeStars)));
            Assert.That(Field<Text>(Lobby, "stars").text, Is.EqualTo($"{sum}/{3 * total}"));
            Assert.That(Cards.Count, Is.EqualTo(Math.Max(10, total)));
            for (int i = 0; i < Cards.Count; i++)
            {
                bool open = i < total && i <= completed;
                Assert.That(Cards[i].interactable, Is.EqualTo(open), $"card {i + 1}");
                Assert.That(Cards[i].transform.Find("Lock") != null, Is.EqualTo(!open));
                if (i >= total) Assert.That(Hint(i + 1), Is.EqualTo("Sắp ra mắt"));
                if (i < completed) Assert.That(Cards[i].transform.Find("Best").childCount, Is.EqualTo(3));
            }
        }

        Vector2 UiCenter(Button button)
        {
            var rect = (RectTransform)button.transform;
            Assert.That(button.gameObject.activeInHierarchy, Is.True);
            return camera.WorldToScreenPoint(rect.TransformPoint(rect.rect.center));
        }

        IEnumerator TapCard(int number)
        {
            var scroll = Field<ScrollRect>(Lobby, "scroll");
            var card = (RectTransform)Cards[number - 1].transform;
            var view = scroll.viewport;
            Canvas.ForceUpdateCanvases();
            float range = scroll.content.rect.height - view.rect.height;
            if (range > 0)
            {
                scroll.StopMovement();
                float desired = -card.anchoredPosition.y - view.rect.height * .5f;
                scroll.verticalNormalizedPosition = 1 - Mathf.Clamp01(desired / range);
                yield return null;
            }
            var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(view, card);
            Assert.That(bounds.min.y, Is.GreaterThanOrEqualTo(view.rect.yMin - .1f));
            Assert.That(bounds.max.y, Is.LessThanOrEqualTo(view.rect.yMax + .1f));
            yield return Click(UiCenter(Cards[number - 1]));
        }

        IEnumerator Choose(int number)
        {
            int session = Session;
            Assert.That(Phase, Is.EqualTo("Lobby"));
            Assert.That(Cards[number - 1].interactable, Is.True);
            yield return TapCard(number);
            yield return null;
            Assert.That(Phase, Is.EqualTo("Playing"));
            Assert.That(Session, Is.EqualTo(session + 1));
            Assert.That(Index, Is.EqualTo(number - 1));
            CheckSteps(0);
        }

        IEnumerator ContinueFromLobby(int number)
        {
            int session = Session;
            yield return Click(UiCenter(ContinueButton));
            Assert.That(Session, Is.EqualTo(session + 1));
            CheckFresh(number, 6);
        }

        [UnityTest]
        public IEnumerator G01_LockedAndFutureCardsNeverStartOrDuplicateInput()
        {
            // Tắt, bật nhiều lần để phát hiện đăng ký trùng cả trên board và nút.
            var behaviour = (Behaviour)controller;
            for (int i = 0; i < 2; i++)
            {
                behaviour.enabled = false;
                Assert.That(Field<Action<int>>(Board, "CarPressed"), Is.Null);
                behaviour.enabled = true;
                Assert.That(Field<Action<int>>(Board, "CarPressed").GetInvocationList().Length, Is.EqualTo(1));
                yield return Click(ButtonCenter("play"));
                yield return Until(() => Phase == "Lobby", "G01 lobby");
                CheckLobby(0, 6);
                int session = Session;
                Assert.That(Hint(2), Is.EqualTo("Vượt màn 1"));
                yield return TapCard(2);
                yield return TapCard(6);
                yield return TapCard(7);
                CheckLobby(0, 6);
                Assert.That(Session, Is.EqualTo(session));
                Capture("G01-locked");
                yield return null;
                yield return ContinueFromLobby(1);
                yield return Press("restart");
                CheckFresh(1, 6);
            }
            Assert.That(storage.ReadKeys, Is.EqualTo(new[] { V2, V1, V2, V1, V2, V1 }));
            Assert.That(storage.Writes, Is.Zero);
        }

        [UnityTest]
        public IEnumerator G03_ThreeRapidCommandsRetargetWithoutExtraSteps()
        {
            Assert.That(Field<float>(controller, "pressInterval"), Is.EqualTo(.12f));
            yield return Pick(0);
            yield return Pick(3, true);
            Assert.That(Moving(0), Is.True);
            Assert.That(Field<GameObject>(Cars[0], "readyLights").activeSelf, Is.False);
            var exhaust = Field<ParticleSystem>(Cars[0], "exhaust");
            Assert.That(exhaust.transform.name, Is.EqualTo("Exhaust"));
            Assert.That(exhaust.transform.IsChildOf(Car(0)), Is.True);
            Assert.That(Field<bool>(Cars[0], "emitting"), Is.True);
            Capture("G03-driving");
            CheckTargets(0, 3);
            yield return Pick(1, true);
            CheckTargets(0, 1, 3);
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 0, 1, 3 }));
            Assert.That(Moving(3), Is.True);
            yield return Click(Center(3));
            CheckSteps(3);
            yield return Drain();
            CheckSteps(3);
            CheckTargets(0, 1, 3);
            foreach (int id in new[] { 0, 1, 3 })
            {
                Assert.That(Field<bool>(Cars[id], "emitting"), Is.False);
                Assert.That(Field<GameObject>(Cars[id], "readyLights").activeSelf, Is.False);
            }
            Assert.That(storage.Writes, Is.Zero);
        }

        [UnityTest]
        public IEnumerator G05_RepeatedWinAndStaleCallbackDoNotInflateProgress()
        {
            int firstSession = Session;
            yield return Replay(Wins[0], true, 2, 6);
            InvokeController("RecordWin", firstSession);
            Assert.That(storage.Writes, Is.EqualTo(1));
            yield return Press("resultLobby");
            CheckLobby(1, 6);
            yield return Choose(1);
            // Màn 1 thật không có xe bị chặn. Thử nhấn trượt trước chuỗi thắng.
            yield return Click(new Vector2(8, 8));
            CheckSteps(0);
            yield return Replay(Wins[0], true, 2, 6);
            InvokeController("RecordWin", Session);
            InvokeController("RecordWin", firstSession);
            Assert.That(storage.Writes, Is.EqualTo(2));
            Assert.That(storage.Records().Length, Is.EqualTo(1));
            yield return Press("resultLobby");
            CheckLobby(1, 6);
            yield return ContinueFromLobby(2);
            InvokeController("RecordWin", firstSession);
            Assert.That(storage.Writes, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator G02_G05_BlockedSixCarFixtureStillWinsInSixSteps()
        {
            var file = Resources.Load<TextAsset>("Levels/level_01");
            var json = Regex.Replace(file.text, @"""walls""\s*:\s*\[\s*\]",
                @"""walls"":[{""x"":0,""y"":3},{""x"":1,""y"":4},{""x"":2,""y"":3}]");
            yield return ReloadProgress(WithFirstBoard(json));
            yield return Choose(1);
            Assert.That(Level.Id, Is.EqualTo("level_01"));
            Assert.That(MoveResolver.TryApplyMove(Level, State, 2).Failure, Is.EqualTo(MoveFailure.Blocked));
            var original = State;
            for (int i = 0; i < 2; i++)
            {
                yield return Click(Center(2));
                Assert.That(Field<int>(controller, "shakes"), Is.Positive);
                yield return Until(() => Field<int>(controller, "shakes") == 0, "G02 blocked");
                CheckSteps(0);
                CheckView(original);
            }
            yield return Replay(Wins[0], true, 2, 6);
            Assert.That(storage.Writes, Is.EqualTo(1));
            Assert.That(LevelRepository.LoadAll().Levels.First().Id, Is.EqualTo("level_01"));
        }

        [UnityTest]
        public IEnumerator G07_CorruptSaveAndDeniedWritesStayInMemory()
        {
            foreach (string invalid in new[] { "{", "{\"version\":2,\"records\":[]}",
                "{\"version\":1,\"records\":[{\"levelId\":\"level_01\",\"bestStars\":3,\"bestSteps\":5,\"won\":true}]}" })
            {
                InstallStorage(new MemoryProgress());
                storage.Values[V2] = invalid;
                LogAssert.Expect(LogType.Warning, new Regex("^Không thể đọc tiến độ"));
                yield return ReloadProgress();
                CheckLobby(0, 6);
                Assert.That(Field<Text>(Lobby, "warning").text, Does.Contain("Không thể đọc"));
                Assert.That(storage.Json, Is.EqualTo(invalid));
                Assert.That(storage.Values[storage.WriteKeys.Single()], Is.EqualTo(invalid));
                Assert.That(storage.Writes, Is.Zero);
            }
            InstallStorage(new MemoryProgress { DenyWrite = true });
            yield return ReloadProgress();
            yield return Choose(1);
            LogAssert.Expect(LogType.Warning, new Regex("^Chỉ lưu trong phiên"));
            foreach (int id in Wins[0]) yield return Move(id);
            CheckSteps(6);
            Assert.That(storage.Writes, Is.EqualTo(1));
            Assert.That(storage.Json, Is.Null);
            CheckWinDetails("Chỉ lưu trong phiên");
            int earned = CheckScore();
            yield return Press("resultLobby");
            CheckLobby(1, 6, earned);
            Assert.That(Field<Text>(Lobby, "warning").text, Does.Contain("Chỉ lưu trong phiên"));
            yield return ContinueFromLobby(2);
            yield return ReloadProgress();
            CheckLobby(0, 6);
        }

        [UnityTest]
        public IEnumerator G07_G18_LossRetryAndExitPreserveBestWithoutCarryingSteps()
        {
            storage.Values[V1] = LegacyWins(5);
            yield return ReloadProgress();
            CheckLobby(5, 6, 15);
            string best = storage.Json;
            yield return Choose(3);
            yield return Replay(Losses[0], false, 7, 6);
            CheckSteps(7);
            yield return Press("retry");
            CheckFresh(3, 6);
            yield return Move(0);
            yield return Click(ButtonCenter("back"));
            yield return Press("leave");
            CheckLobby(5, 6, 15);
            Assert.That(storage.Json, Is.EqualTo(best));
            Assert.That(storage.Writes, Is.EqualTo(1), "Only migration");
            yield return Choose(3);
            yield return Replay(Wins[2], true, 6, 6);
            CheckSteps(12);
            Assert.That(storage.Writes, Is.EqualTo(2));
            yield return Press("resultLobby");
            CheckLobby(5, 6, 15);
        }
    }
}
#endif
