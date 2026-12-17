#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
        // Tách cài đặt âm thanh khỏi PlayerPrefs và khỏi kho tiến độ v2.
        readonly List<string> cues = new List<string>();
        bool enabledInMemory;
        int optionWrites;
        object AudioService => Field<object>(controller, "sfx");

        void InstallSound(bool simulate = true)
        {
            Action<string> record = name =>
            {
                cues.Add(name);
                Debug.Log($"U5-AUDIO {Session} {Seq} {ActiveUs} {Phase} {name}");
            };
            InvokeController("SetSoundTest", record, (Func<bool>)(() => enabledInMemory),
                (Action<bool>)(value => { enabledInMemory = value; optionWrites++; }), simulate);
        }

        int CueCount(string name) => cues.Count(x => x == name);

        void Only(params string[] expected)
        {
            Assert.That(cues, Is.EqualTo(expected), string.Join(",", cues));
            cues.Clear();
        }

        [UnityTest]
        public IEnumerator U5_S01_S02_S10_ClipsAndSourcesSurviveRestart()
        {
            var service = AudioService;
            var clips = new HashSet<AudioClip>();
            foreach (string name in new[] { "uiClick", "carSelect", "carBlocked", "carPark", "matchThree",
                "trafficWarning", "trafficPass", "levelWin", "levelLose" })
            {
                var clip = Field<AudioClip>(service, name);
                Assert.That(clip, Is.Not.Null, name);
                Assert.That(clips.Add(clip), Is.True);
                string expected = string.Concat(name.Select(c => char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : c.ToString()));
                Assert.That(clip.name, Is.EqualTo(expected));
                Assert.That(UnityEditor.AssetDatabase.GetAssetPath(clip), Is.EqualTo("Assets/SFX/" + expected + ".wav"));
                Assert.That(clip.channels, Is.EqualTo(1));
                Assert.That(clip.frequency, Is.EqualTo(44100));
                Assert.That(clip.loadType, Is.Not.EqualTo(AudioClipLoadType.Streaming));
                Assert.That(clip.loadState, Is.EqualTo(AudioDataLoadState.Loaded));
            }
            var ui = Field<AudioSource>(service, "ui");
            var game = Field<AudioSource>(service, "gameplay");
            Assert.That(ui, Is.Not.SameAs(game));
            foreach (var source in new[] { ui, game })
            {
                Assert.That(source.enabled, Is.True);
                Assert.That(source.playOnAwake || source.loop, Is.False);
                Assert.That(source.spatialBlend, Is.Zero);
            }
            int sourceCount = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Length;
            for (int i = 0; i < 10; i++)
            {
                yield return Press("restart");
                Only("ui_click");
                Assert.That(Field<AudioSource>(AudioService, "ui"), Is.SameAs(ui));
                Assert.That(Field<AudioSource>(AudioService, "gameplay"), Is.SameAs(game));
            }
            Assert.That(UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Length, Is.EqualTo(sourceCount));
            Assert.That(UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Count(x => x.isActiveAndEnabled), Is.EqualTo(1));
            yield return Move(0);
            Only("car_select", "car_park");
        }

        [UnityTest]
        public IEnumerator U5_S03_S04_S05_OneCuePerAcceptedMove()
        {
            manualUs = TestTimeUs();
            manualTime = true;
            storage.Values[V1] = LegacyWins(4);
            yield return ReloadProgress();
            yield return Choose(5);
            Only("ui_click");
            yield return Click(Center(4));
            Only("car_blocked");
            Assert.That(Seq, Is.Zero);
            yield return Click(Center(4));
            Only();
            yield return Click(Center(1));
            Only("car_select");
            Advance(119999);
            yield return Click(Center(4));
            Only();
            Advance(1);
            yield return Click(Center(4));
            Only("car_select");
            Advance(3000000);
            Only("car_park", "car_park");
        }

        [UnityTest]
        public IEnumerator U5_S06_S07_R01_R04_RealScheduleMutedAndEnabled()
        {
            string[] reference = null;
            long referenceCs = -1;
            int referenceStars = 0;
            foreach (bool on in new[] { true, false })
            foreach (int fps in new[] { 30, 60 })
            {
                enabledInMemory = on;
                InstallSound();
                yield return StartSix();
                cues.Clear();
                Advance(8000000);
                Only();
                for (int i = 0; i < SixthTimes.Length; i++)
                    yield return AcceptAt(Wins[5][i], LastWaitTime(i), fps);
                ToUs(20400000, fps);
                Assert.That(Waiting(17), Is.True);
                Assert.That(CueCount("level_win"), Is.Zero);
                Assert.That(CueCount("level_lose"), Is.Zero);
                Assert.That(CueCount("traffic_warning"), Is.EqualTo(on ? 2 : 0));
                Assert.That(CueCount("traffic_pass"), Is.EqualTo(on ? 2 : 0));
                Assert.That(CueCount("car_select"), Is.EqualTo(on ? Seq : 0));
                Advance(15000000);
                Assert.That(CueCount("level_win"), Is.EqualTo(on ? 1 : 0));
                Assert.That(CueCount("match_three"), Is.EqualTo(on ? 6 : 0));
                Assert.That(CueCount("level_lose"), Is.Zero);
                if (!on) Only();
                CheckWinDetails();
                string[] trace = Events().Where(e => e[6] != "Waiting")
                    .Select(e => $"{e[2]}/{e[3]}/{e[4]}/{e[6]}").ToArray();
                if (reference == null)
                {
                    reference = trace;
                    referenceCs = ScoreCs;
                    referenceStars = CheckScore();
                }
                Assert.That(trace, Is.EqualTo(reference));
                Assert.That(ScoreCs, Is.EqualTo(referenceCs));
                Assert.That(CheckScore(), Is.EqualTo(referenceStars));
            }
        }
        void VerifySoundButton(bool on)
        {
            var button = Button("sound");
            Assert.That(button.GetComponentInChildren<Text>().text, Is.EqualTo(on ? "Tắt âm" : "Bật âm"));
            var icon = button.GetComponentsInChildren<Graphic>().Single(x => x.GetType().Name == "HudIcon");
            Assert.That(Field<object>(icon, "Symbol").ToString(), Is.EqualTo(on ? "Speaker" : "Muted"));
            Assert.That(BoundsOf(button).Overlaps(BoundsOf(ContinueButton)), Is.False);
        }

        [UnityTest]
        public IEnumerator U5_S02_S08_S09_LobbyAndReload()
        {
            // Ca này đi qua PlayOneShot thật, chỉ ghi nhận lệnh phát và vòng đời nguồn.
            // Cần đo tín hiệu trên Web riêng vì batch có thể không có đầu ra.
            InstallSound(false);
            yield return Click(ButtonCenter("back"));
            Only("ui_click");
            yield return Press("leave");
            Only("ui_click");
            CheckLobby(0, 6);
            yield return TapCard(2);
            yield return TapCard(7);
            Only();
            foreach (var size in DialogSizes)
            {
                yield return SetTarget(size.x, size.y);
                VerifySoundButton(true);
                Capture($"U5-sound-on-{size.x}x{size.y}");
                yield return null;
            }
            yield return Click(ButtonCenter("sound"));
            Assert.That(enabledInMemory, Is.False);
            Assert.That(optionWrites, Is.EqualTo(1));
            Assert.That(Field<AudioSource>(AudioService, "ui").isPlaying, Is.False);
            Assert.That(Field<AudioSource>(AudioService, "gameplay").isPlaying, Is.False);
            VerifySoundButton(false);
            Capture("U5-sound-off");
            yield return null;
            InstallSound(false);
            yield return ReloadProgress();
            yield return Choose(1);
            foreach (int id in Wins[0]) yield return Move(id);
            CheckWinDetails();
            string won = storage.Json;
            yield return Press("resultLobby");
            Only();
            yield return Click(ButtonCenter("sound"));
            Assert.That(enabledInMemory, Is.True);
            Assert.That(optionWrites, Is.EqualTo(2));
            VerifySoundButton(true);
            Assert.That(cues.Count, Is.LessThanOrEqualTo(1));
            Assert.That(cues.All(x => x == "ui_click"), Is.True);
            cues.Clear();
            yield return Choose(1);
            Assert.That(storage.Json, Is.EqualTo(won));
            yield return Move(0);
            Only("ui_click", "car_select", "car_park");
            Assert.That(storage.Writes, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator U5_S11_NullClipDoesNotInterruptGameplay()
        {
            var service = AudioService;
            var field = service.GetType().GetField("carSelect", Private);
            Assert.That(field, Is.Not.Null);
            var saved = field.GetValue(service);
            field.SetValue(service, null);
            try
            {
                LogAssert.Expect(LogType.Warning, "Thiếu AudioClip: car_select");
                yield return Move(0);
                yield return Move(1);
                Only("car_park", "car_park");
            }
            finally
            {
                field.SetValue(service, saved);
            }
            yield return Move(2);
            Assert.That(CueCount("car_select"), Is.EqualTo(1));
        }

        static readonly Vector2Int[] DialogSizes =
        {
            new Vector2Int(1280,720), new Vector2Int(640,308), new Vector2Int(390,648)
        };

        Rect BoundsOf(Button button)
        {
            Assert.That(button.isActiveAndEnabled && button.IsInteractable(), Is.True, button.name);
            var points = new Vector3[4];
            ((RectTransform)button.transform).GetWorldCorners(points);
            Vector2 a = camera.WorldToScreenPoint(points[0]);
            Vector2 b = camera.WorldToScreenPoint(points[2]);
            Inside(a);
            Inside(b);
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        void VerifyPair(string left, string right, string action)
        {
            var a = BoundsOf(Button(left));
            var b = BoundsOf(Button(right));
            Assert.That(Mathf.Abs(a.width - b.width), Is.LessThanOrEqualTo(1));
            Assert.That(Mathf.Abs(a.height - b.height), Is.LessThanOrEqualTo(1));
            Assert.That(Mathf.Abs(a.center.y - b.center.y), Is.LessThanOrEqualTo(1));
            Assert.That(a.xMax, Is.LessThan(b.xMin));
            foreach (var key in new[] { left, right })
            {
                var button = Button(key);
                var label = button.GetComponentInChildren<Text>();
                Assert.That(label.text, Is.EqualTo(key == left ? action : "Về sảnh"));
                Assert.That((Color32)button.image.color, Is.EqualTo(key == left
                    ? new Color32(255, 211, 78, 255) : new Color32(201, 239, 221, 255)));
                Assert.That(label.alignment, Is.EqualTo(TextAnchor.MiddleCenter));
                var rect = BoundsOf(button);
                foreach (float x in new[] { rect.xMin - 1, rect.xMin + 1, rect.xMax - 1, rect.xMax + 1 })
                {
                    var hits = new List<RaycastResult>();
                    var events = EventSystem.current;
                    events.RaycastAll(new PointerEventData(events) { position = new Vector2(x, rect.center.y) }, hits);
                    var hit = hits.Count == 0 ? null : hits[0].gameObject.GetComponentInParent<Button>();
                    if (x < rect.xMin || x > rect.xMax) Assert.That(hit, Is.Null);
                    else Assert.That(hit, Is.SameAs(button));
                }
            }
            Debug.Log($"U5-PAIR {target.width}x{target.height}: {left} {a:F2} {right} {b:F2}");
        }

        [UnityTest]
        public IEnumerator U5_P01_P02_P04_ResponsiveRows()
        {
            yield return Click(ButtonCenter("back"));
            foreach (var size in DialogSizes)
            {
                yield return SetTarget(size.x, size.y);
                VerifyPair("resume", "leave", "Tiếp tục");
                Capture($"U5-confirm-{size.x}x{size.y}");
                yield return null;
            }
            yield return Click(ButtonCenter("resume"));
            CheckFresh(1, 6);
            yield return StartSix();
            yield return AcceptAt(0, 0);
            for (int i = 1; i < 7; i++) yield return AcceptAt(i, i * 150000);
            Assert.That(CueCount("level_lose"), Is.Zero);
            Advance(20000000);
            Assert.That(State.RemainingCarIds.Count, Is.EqualTo(11));
            Assert.That(Label("message"), Is.EqualTo("Bãi đỗ đã đầy."));
            foreach (var size in DialogSizes)
            {
                yield return SetTarget(size.x, size.y);
                VerifyPair("retry", "resultLobby", "Chơi lại");
                Capture($"U5-lose-{size.x}x{size.y}");
                yield return null;
            }
            Assert.That(CueCount("level_lose"), Is.EqualTo(1));
            Assert.That(CueCount("level_win"), Is.Zero);
            Assert.That(CueCount("car_select"), Is.EqualTo(7));
            Assert.That(CueCount("car_park"), Is.EqualTo(7));
            yield return Press("resultLobby");
            Assert.That(Phase, Is.EqualTo("Lobby"));
        }

        [UnityTest]
        public IEnumerator U5_R02_DashboardAndReplayRemainSilent()
        {
            // Dùng đúng catalog và phiên của công cụ Editor, không mở cửa sổ trong batch.
            var assembly = System.Reflection.Assembly.Load("CarMatch.Editor.Solver");
            Type Tool(string name) => assembly.GetType("CarMatch.Editor.Solver." + name, true);
            object New(string name, params object[] args) =>
                Activator.CreateInstance(Tool(name), Private, null, args, null);
            object Call(object obj, string method, params object[] args) =>
                obj.GetType().GetMethod(method, Private).Invoke(obj, args);
            var options = Activator.CreateInstance(Type.GetType("CarMatch.Solver.SearchOptions, CarMatch.Solver", true),
                new object[] { 100000, 5000 });
            var catalog = New("DashboardCatalog", System.IO.Path.Combine(UnityEngine.Application.dataPath, "_Game/Resources/Levels"));
            Call(catalog, "Start", options, null);
            for (int i = 0; i < 6; i++) Call(catalog, "Advance");
            Assert.That(Property<int>(catalog, "Completed"), Is.EqualTo(6));
            Assert.That(Property<bool>(catalog, "Running"), Is.False);
            var rows = Property<IEnumerable>(catalog, "Rows").Cast<object>().ToArray();
            Assert.That(rows.Length, Is.EqualTo(6));
            var solutions = rows.Select(row => Call(catalog, "PrepareReplay", row)).ToArray();
            Assert.That(solutions.Sum(s => Property<IReadOnlyList<int>>(s, "Ids").Count), Is.EqualTo(87));
            foreach (var item in solutions)
                Debug.Log($"U5-SOLVE {Property<LevelDefinition>(item, "Level").Id} {string.Join(",", Property<IReadOnlyList<int>>(item, "Ids"))}");
            var behaviour = (Behaviour)controller;
            behaviour.enabled = false;
            behaviour.enabled = true;
            int reads = storage.ReadKeys.Count;
            int writes = storage.Writes;
            foreach (var solution in solutions)
            {
                int order = Property<LevelDefinition>(solution, "Level").Order;
                var request = Tool("ReplayRequest").GetMethod("From", System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Static).Invoke(null, new[] { solution });
                var player = New("DemoController", controller.GetType(), controller);
                var replay = New("ReplaySession", request, player);
                string Mode() => Property<object>(replay, "Mode").ToString();
                Call(replay, "Restart");
                try
                {
                    Assert.That(Mode(), Is.EqualTo("Paused"));
                    Call(replay, "Next");
                    for (int i = 0; i < 180 && Mode() == "SingleStep"; i++)
                    {
                        Call(replay, "Tick", false);
                        yield return null;
                    }
                    Assert.That(Mode(), Is.EqualTo("Paused"));
                    Assert.That(Seq, Is.EqualTo(1));
                    Capture($"U5-replay-{order}-next");
                    yield return null;
                    Call(replay, "Play");
                    bool paused = false;
                    for (int i = 0; i < 2000 && Mode() == "Playing"; i++)
                    {
                        Call(replay, "Tick", false);
                        if (!paused && Signal == "Crossing")
                        {
                            Call(replay, "Pause");
                            long time = ActiveUs;
                            Vector3 stopped = Crossing.position;
                            Capture("U5-replay-pause");
                            yield return null;
                            yield return null;
                            Assert.That(ActiveUs, Is.EqualTo(time));
                            Assert.That(Crossing.position, Is.EqualTo(stopped));
                            Call(replay, "Play");
                            paused = true;
                        }
                        yield return null;
                    }
                    Assert.That(Property<string>(replay, "Error"), Is.Null);
                    Assert.That(Mode(), Is.EqualTo("Win"));
                    Assert.That(Seq, Is.EqualTo(Property<IReadOnlyList<int>>(solution, "Ids").Count));
                    Assert.That(paused, Is.EqualTo(order == 6));
                    Capture($"U5-replay-{order}-win");
                    yield return null;
                    Debug.Log($"U5 R02 Replay {order} Win, seq={Seq}, pause={paused}");
                }
                finally
                {
                    Call(replay, "Stop");
                }
            }
            Assert.That(storage.ReadKeys.Count, Is.EqualTo(reads));
            Assert.That(storage.Writes, Is.EqualTo(writes));
            Only();
        }
    }
}
#endif
