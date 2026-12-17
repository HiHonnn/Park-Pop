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
using UnityEngine.EventSystems;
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

        // V02/V04 dùng cùng bộ màu, nhưng số sao sảnh và lượt vừa chơi có thể khác nhau.
        static void CheckRating(Transform row, int earned)
        {
            Assert.That(row.gameObject.activeInHierarchy, Is.True);
            Assert.That(row.GetComponent<Graphic>(), Is.Null, row.name);
            Assert.That(row.childCount, Is.EqualTo(3));
            for (int i = 0; i < 3; i++)
            {
                var star = row.GetChild(i).GetComponent<Graphic>();
                Assert.That(star.isActiveAndEnabled, Is.True);
                Assert.That(Field<object>(star, "Symbol").ToString(), Is.EqualTo("Star"));
                Assert.That((Color32)star.color, Is.EqualTo(i < earned
                    ? new Color32(255, 211, 78, 255) : new Color32(255, 252, 240, 255)));
                Assert.That(Field<Color32>(star, "starOutline"), Is.EqualTo(i < earned
                    ? new Color32(146, 86, 12, 255) : new Color32(70, 88, 108, 255)));
            }
        }

        void CheckWinDetails(string warning = null)
        {
            Assert.That(Phase, Is.EqualTo("Win"));
            Assert.That(Seq, Is.EqualTo(Level.Cars.Count));
            int stars = CheckScore();
            Assert.That(Label("message"), Is.EqualTo(Timer(ScoreCs)));
            var saveWarning = Field<Text>(hud, "saveWarning");
            Assert.That(saveWarning.gameObject.activeInHierarchy, Is.EqualTo(warning != null));
            if (warning != null) Assert.That(saveWarning.text, Is.EqualTo(warning));
            foreach (var label in panel.GetComponentsInChildren<Text>(true))
            {
                Assert.That(label.name, Is.Not.EqualTo("Record"));
                Assert.That(label.name, Is.Not.EqualTo("Improvement"));
                Assert.That(label.text, Does.Not.Contain("Kỷ lục").And.Not.Contain("Nhanh hơn")
                    .And.Not.Contain("Đã giữ thành tích trước đây"));
            }
            var row = Field<GameObject>(hud, "starRow");
            CheckRating(row.transform, stars);
            var rating = Field<Graphic[]>(hud, "rating");
            Assert.That(rating.Length, Is.EqualTo(3));
            Assert.That(rating, Is.Unique);
            for (int i = 0; i < rating.Length; i++)
                Assert.That(rating[i].transform, Is.EqualTo(row.transform.GetChild(i)));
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
                Assert.That(Label("notice"), Does.Not.Contain("3 sao trong"));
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
            Assert.That((Color32)ContinueButton.image.color, Is.EqualTo(new Color32(255, 211, 78, 255)));
            var levels = Field<IReadOnlyList<LevelDefinition>>(controller, "levels");
            // Khi kho bị từ chối ghi, chỉ dùng kết quả đã biết của phiên trong RAM.
            var scores = new int[total];
            if (expectedStars.HasValue)
            {
                Assert.That(completed == 1 || expectedStars == 3 * completed, Is.True);
                for (int i = 0; i < completed; i++)
                    scores[i] = completed == 1 ? expectedStars.Value : 3;
            }
            else if (completed > 0)
            {
                var records = storage.Records().ToDictionary(r => r.levelId);
                for (int i = 0; i < total; i++)
                    if (records.TryGetValue(levels[i].Id, out var record))
                        scores[i] = Math.Max(record.preservedStars, record.bestTimeStars);
            }
            var badge = Field<Text>(Lobby, "stars");
            Assert.That(badge.text, Is.EqualTo($"{scores.Sum()}/{3 * total}"));
            Assert.That(badge.transform.parent.GetComponent<Image>().isActiveAndEnabled, Is.True);
            Assert.That(Cards.Count, Is.EqualTo(Math.Max(10, total)));
            for (int i = 0; i < Cards.Count; i++)
            {
                bool open = i < total && i <= completed;
                Assert.That(Cards[i].interactable, Is.EqualTo(open), $"card {i + 1}");
                var card = Cards[i].transform;
                Color32 expected = open ? new Color32(255, 252, 240, 255) :
                    i < total ? new Color32(232, 241, 234, 255) : new Color32(208, 229, 220, 255);
                Assert.That((Color32)Cards[i].image.color, Is.EqualTo(expected), card.name);
                if (open)
                {
                    var colors = Cards[i].colors;
                    Assert.That(Cards[i].transition, Is.EqualTo(Selectable.Transition.ColorTint));
                    Assert.That(colors.normalColor, Is.EqualTo(Color.white));
                    Assert.That(colors.selectedColor, Is.EqualTo(colors.normalColor));
                    Assert.That(colors.pressedColor, Is.EqualTo(ColorBlock.defaultColorBlock.pressedColor));
                    Assert.That(colors.highlightedColor, Is.EqualTo(ColorBlock.defaultColorBlock.highlightedColor));
                    Assert.That(colors.fadeDuration, Is.EqualTo(ColorBlock.defaultColorBlock.fadeDuration));
                }
                Assert.That(card.Find("Number").GetComponent<Text>().text, Is.EqualTo($"Màn {i + 1}"));
                Assert.That(card.Find("Lock") != null, Is.EqualTo(!open));
                Assert.That(card.Find("BestTime"), Is.Null);
                Assert.That(card.Find("Legacy"), Is.Null);
                if (open)
                {
                    Assert.That(card.Find("Hint"), Is.Null);
                    CheckRating(card.Find("Best"), scores[i]);
                }
                else
                {
                    Assert.That(card.Find("Best"), Is.Null);
                    Assert.That(Hint(i + 1), Is.EqualTo(i >= total ? "Sắp ra mắt" : $"Vượt màn {i}"));
                }
            }
        }

        [UnityTest]
        public IEnumerator Lobby_CreamCardsAfterExitLossFocusAndReload()
        {
            yield return Click(ButtonCenter("back"));
            yield return Press("leave");
            CheckLobby(0, 6);

            // Dữ liệu đã nhập từ phiên cũ, mỗi màn một số sao, màn 4 chưa thắng.
            storage.Values[V2] = JsonUtility.ToJson(new SavedProgress
            {
                version = 2, importedV1 = true, lastWonId = "level_03",
                records = Enumerable.Range(1, 3).Select(i => new SavedRecord
                {
                    levelId = $"level_{i:00}", won = true, preservedStars = i
                }).ToArray()
            });
            yield return ReloadProgress();
            yield return Choose(3);
            yield return Replay(Losses[0], false, 7, 6);
            yield return Press("resultLobby");
            CheckLobby(3, 6);

            EventSystem.current.SetSelectedGameObject(Cards[2].gameObject);
            InvokeController("OnApplicationFocus", false);
            yield return null;
            InvokeController("OnApplicationFocus", true);
            yield return new WaitForSecondsRealtime(.2f);
            CheckLobby(3, 6);
            Assert.That(Cards[2].image.canvasRenderer.GetColor(), Is.EqualTo(Color.white));
            EventSystem.current.SetSelectedGameObject(null);
            yield return ReloadProgress();
            foreach (var size in new[] { new Vector2Int(1280, 720), new Vector2Int(640, 308), new Vector2Int(390, 648) })
            {
                yield return SetTarget(size.x, size.y);
                CheckLobby(3, 6);
                Inside(UiCenter(ContinueButton));
                Inside(UiCenter(Cards[3]));
                Capture($"lobby-mixed-{size.x}x{size.y}");
                yield return null;
            }

            InstallStorage(new MemoryProgress());
            storage.Values[V1] = LegacyWins(6);
            yield return ReloadProgress();
            CheckLobby(6, 6, 18);
            yield return ReloadProgress();
            CheckLobby(6, 6, 18);
            yield return ContinueFromLobby(6);
        }

        [UnityTest]
        public IEnumerator Lobby_InspectorChangesCardAndTrafficSignWithoutChangingCountdown()
        {
            // Chỉ sửa bản sao trong Play Mode, không ghi scene.
            using var settings = new UnityEditor.SerializedObject(hud);
            Assert.That(settings.FindProperty("theme.cardGap").intValue, Is.EqualTo(18));
            Assert.That(settings.FindProperty("trafficSign.diameter").floatValue, Is.EqualTo(.82f));
            Assert.That(settings.FindProperty("trafficSign.pulses").intValue, Is.EqualTo(2));
            Assert.That(settings.FindProperty("trafficSign.amplitude").floatValue, Is.Zero);
            Color cream = settings.FindProperty("theme.openCard").colorValue;
            try
            {
                settings.FindProperty("theme.openCard").colorValue = Color.cyan;
                settings.FindProperty("trafficSign.amplitude").floatValue = .2f;
                settings.ApplyModifiedPropertiesWithoutUndo();
                storage.Values[V1] = LegacyWins(5);
                yield return ReloadProgress();
                for (int i = 0; i < 6; i++)
                    Assert.That(Cards[i].image.color, Is.EqualTo(Color.cyan));

                yield return Choose(6);
                var sign = Field<Image>(hud, "sign");
                var ring = Field<Image>(hud, "ring");
                var show = hud.GetType().GetMethod("ShowTraffic", Private);
                var phase = Enum.Parse(show.GetParameters()[0].ParameterType, "Warning");
                void Draw(float progress)
                {
                    show.Invoke(hud, new object[] { phase, progress, 1L, false });
                    Canvas.ForceUpdateCanvases();
                    Assert.That(ring.fillAmount, Is.EqualTo(1f - progress));
                }
                Draw(0f);
                float scale = sign.rectTransform.localScale.x;
                Draw(.25f);
                Assert.That(sign.color.a, Is.EqualTo(.8f).Within(.0001f));
                Assert.That(sign.rectTransform.localScale.x, Is.EqualTo(scale * .9f).Within(.0001f));
                Draw(.5f);
                Assert.That(sign.color.a, Is.EqualTo(1f).Within(.0001f));
                CheckSteps(0);
            }
            finally
            {
                settings.Update();
                settings.FindProperty("theme.openCard").colorValue = cream;
                settings.FindProperty("trafficSign.amplitude").floatValue = 0;
                settings.ApplyModifiedPropertiesWithoutUndo();
            }
            yield return ReloadProgress();
            CheckLobby(5, 6, 15);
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
            CheckLitEnds(0);
            yield return Pick(0);
            CheckLitEnds(0);
            yield return Pick(3, true);
            Assert.That(Moving(0), Is.True);
            CheckLitEnds(0);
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
                CheckLenses(id, false);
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
