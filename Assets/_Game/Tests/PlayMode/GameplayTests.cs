#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        // Scene và controller nằm trong Assembly-CSharp. Chỉ quan sát các trường
        // nội bộ, cô lập lưu và nạp fixture. Thao tác chơi đi qua Input System.
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        const string Scene = "Assets/_Game/Scenes/Gameplay.unity";
        static readonly int[][] Wins =
        {
            new[] { 0, 1, 2, 3, 4, 5 },
            new[] { 0, 3, 5, 7, 1, 8, 2, 4, 6 },
            new[] { 0, 1, 2, 3, 4, 5, 8, 7, 11, 9, 6, 10 },
            new[] { 0, 1, 2, 3, 4, 5, 8, 6, 7, 10, 9, 12, 11, 14, 13, 15, 16, 17 },
            new[] { 0, 1, 2, 3, 4, 5, 7, 6, 8, 10, 9, 11, 14, 13, 16, 12, 22, 23, 21, 18, 15, 17, 19, 20 },
            new[] { 0, 1, 2, 3, 4, 5, 8, 6, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17 }
        };
        static readonly int[][] Losses =
        {
            new[] { 0, 1, 2, 3, 4, 5, 7 },
            new[] { 0, 1, 2, 3, 4, 5, 8, 6, 7, 11, 10, 14, 15 },
            new[] { 0, 1, 2, 3, 4, 5, 7, 6, 8, 10, 9, 13, 11 },
            new[] { 0, 1, 2, 3, 4, 5, 6 }
        };

        Component controller, hud;
        Camera camera;
        Mouse mouse;
        Touchscreen touch;
        InputSettings originalInput, testInput;
        RenderTexture target;
        GameObject panel;
        ResultCounter results;
        float oldDelta;
        static T Field<T>(object obj, string name)
        {
            var field = obj.GetType().GetField(name, Private);
            if (field == null) throw new MissingFieldException(obj.GetType().FullName, name);
            return (T)field.GetValue(obj);
        }

        PuzzleState State => Field<PuzzleState>(controller, "state");
        string Phase => Field<object>(controller, "phase").ToString();
        int Index => Field<int>(controller, "levelIndex");
        LevelDefinition Level => Field<IReadOnlyList<LevelDefinition>>(controller, "levels")[Index];
        Component Board => Field<Component>(controller, "board");
        Component Bay => Property<Component>(Board, "Bay");
        Transform[] Anchors => Field<Transform[]>(Bay, "anchors");
        IDictionary Cars => Field<IDictionary>(Board, "cars");
        int Session => Field<int>(controller, "generation");
        int Seq => Field<int>(controller, "seq");
        int Presented => Field<int>(controller, "presentedSeq");
        int Pending => Property<int>(controller, "PendingCount");
        int Matches => Property<int>(controller, "MatchCount");
        string Stage => Property<string>(controller, "MotionStage");
        bool Settled => Pending == 0 && Presented == Seq &&
            Phase == State.Status.ToString();

        static T Property<T>(object owner, string name)
        {
            var prop = owner.GetType().GetProperty(name, Private);
            if (prop == null) throw new MissingMemberException(owner.GetType().FullName, name);
            return (T)prop.GetValue(owner);
        }

        T Observe<T>(string name, int id)
        {
            var method = controller.GetType().GetMethod(name, Private);
            if (method == null) throw new MissingMethodException(controller.GetType().FullName, name);
            return (T)method.Invoke(controller, new object[] { id });
        }

        int Reserved(int id) => Observe<int>("ReservedIndex", id);
        bool Moving(int id) => Observe<bool>("IsMoving", id);
        bool Waiting(int id) => Observe<bool>("IsWaiting", id);
        bool Parked(int id) => Observe<bool>("IsParked", id);
        Button Button(string name) => Field<Button>(hud, name);
        string Label(string name) => Field<Text>(hud, name).text;
        Transform Car(int id) => ((Component)Cars[id]).transform;
        Vector2 Center(int id)
        {
            var box = Car(id).GetComponent<BoxCollider>();
            return camera.WorldToScreenPoint(box.transform.TransformPoint(box.center));
        }

        Vector2 ButtonCenter(string name)
        {
            var rect = (RectTransform)Button(name).transform;
            Assert.That(rect.gameObject.activeInHierarchy, Is.True, name);
            return camera.WorldToScreenPoint(rect.TransformPoint(rect.rect.center));
        }

        [UnitySetUp]
        public IEnumerator OpenGameplay()
        {
            accepted = double.NegativeInfinity;
            lastAcceptedUs = 0;
            oldDelta = Time.captureDeltaTime;
            Time.captureDeltaTime = 1f / 30;
            // Editor batch không có Game View được focus. Dùng bản sao trong RAM.
            originalInput = InputSystem.settings;
            testInput = UnityEngine.Object.Instantiate(originalInput);
            testInput.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            testInput.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings = testInput;
            mouse = InputSystem.AddDevice<Mouse>();
            touch = InputSystem.AddDevice<Touchscreen>();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            camera = Camera.main;
            controller = GameObject.Find("Board").GetComponent("GameController");
            InstallStorage(new MemoryProgress());
            enabledInMemory = true;
            optionWrites = 0;
            cues.Clear();
            InstallSound(TestContext.CurrentContext.Test.MethodName != nameof(Music_OneLoopFocusToggleTrafficAndResults));
            hud = Field<Component>(controller, "hud");
            panel = Field<GameObject>(hud, "resultPanel");
            results = panel.AddComponent<ResultCounter>();
            Assert.That(LevelRepository.LoadAll().Levels.Count, Is.EqualTo(6));
            StartRecording();
            runTrace.Clear();
            InvokeController("SetRunTrace", (Action<string>)runTrace.Add);
            // Nguồn thời gian mô phỏng cùng nhịp capture, độc lập timestamp input.
            manualUs = 0;
            manualTime = TestContext.CurrentContext.Test.MethodName switch
            {
                nameof(T01_SixthStartsOnFirstAcceptedInputOnly) or
                nameof(T02_T03_T04_FirstWinScoresAtArrivalBeforeMatching) or
                nameof(T05_CancelFinishingBeforeLastArrival) or
                nameof(T06_ModalFocusAndHiddenShareOnePause) or
                nameof(T07_ImportOncePreserveStarsAndImproveTimeSeparately) => true,
                _ => false
            };
            InvokeController("SetTimeSource", (Func<long>)TestTimeUs);
            yield return SetTarget(500, 800);
            var start = Field<GameObject>(hud, "startPanel");
            Assert.That(Phase, Is.EqualTo("Start"));
            Assert.That(start.activeInHierarchy, Is.True);
            Assert.That(Starts, Is.Zero);
            Assert.That(Music.isPlaying, Is.False);
            Assert.That(Field<GameObject>(hud, "header").activeInHierarchy || panel.activeSelf, Is.False);
            Assert.That(Button("play").GetComponentInChildren<Text>().text, Is.EqualTo("Chơi"));
            Assert.That(UnityEngine.Application.productName, Is.EqualTo("Park & Pop"));
            var gameTitle = start.GetComponentsInChildren<Text>().Single(t => t.text == UnityEngine.Application.productName);
            Assert.That(gameTitle.font.HasCharacter('&'), Is.True);
            Assert.That(gameTitle.preferredWidth, Is.LessThanOrEqualTo(gameTitle.rectTransform.rect.width));
            if (TestContext.CurrentContext.Test.MethodName == nameof(P05_ResizeAndHitTest))
            {
                foreach (var size in Viewports)
                {
                    yield return SetTarget(size.x, size.y);
                    Inside(ButtonCenter("play"));
                    Capture($"start-{size.x}x{size.y}");
                    yield return null;
                }
                yield return SetTarget(500, 800);
            }
            Capture("start");
            int generation = Session;
            yield return Click(new Vector2(10, 10));
            Assert.That(Phase, Is.EqualTo("Start"));
            var play = new MouseState { position = ButtonCenter("play") };
            InputSystem.QueueStateEvent(mouse, play);
            yield return null;
            InputSystem.QueueStateEvent(mouse, play.WithButton(MouseButton.Left));
            yield return null;
            yield return null;
            Assert.That(Phase, Is.EqualTo("Start"));
            Assert.That(Seq, Is.Zero);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = play.position });
            yield return Until(() => Phase == "Lobby", "release Play opens Lobby");
            yield return null;
            Assert.That(Session, Is.EqualTo(generation + 1));
            Assert.That(start.activeSelf, Is.False);
            CheckLobby(0, 6);
            Assert.That(storage.ReadKeys, Is.EqualTo(new[] { V2, V1 }));
            yield return Choose(1);
            Assert.That(Field<GameObject>(hud, "header").activeInHierarchy, Is.True);
            CheckFresh(1, 6);
            Only("ui_click", "ui_click");
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            StopRecording();
            Time.captureDeltaTime = oldDelta;
            if (mouse != null) InputSystem.RemoveDevice(mouse);
            if (touch != null) InputSystem.RemoveDevice(touch);
            if (originalInput) InputSystem.settings = originalInput;
            if (testInput) UnityEngine.Object.Destroy(testInput);
            if (camera) camera.targetTexture = null;
            if (target) UnityEngine.Object.Destroy(target);
            if (results) UnityEngine.Object.Destroy(results);
            yield return null;
            storage?.CheckIsolation();
            Assert.That(violation, Is.Null);
        }

        IEnumerator Until(Func<bool> ready, string step)
        {
            for (int i = 0; i < 1800; i++)
            {
                if (ready()) yield break;
                yield return null;
            }
            Assert.Fail($"Timeout {step} session={Session} seq={Seq}/{Presented} phase={Phase} stage={Stage}");
        }

        // Giữ cả khoảng nhấn unscaled lẫn ngưỡng 120 ms của RunClock.
        double accepted;

        IEnumerator WaitForInputWindow()
        {
            while (Time.unscaledTimeAsDouble - accepted < .125 ||
                (Seq > 0 && TestTimeUs() - lastAcceptedUs < 120000)) yield return null;
        }

        IEnumerator Click(Vector2 point, bool paced = false)
        {
            var state = new MouseState { position = point };
            InputSystem.QueueStateEvent(mouse, state);
            yield return null;
            if (paced) yield return WaitForInputWindow();
            int before = Seq;
            InputSystem.QueueStateEvent(mouse, state.WithButton(MouseButton.Left));
            yield return null;
            if (Seq > before)
            {
                accepted = Time.unscaledTimeAsDouble;
                lastAcceptedUs = TestTimeUs();
            }
            Assert.That(mouse.leftButton.isPressed, Is.True, $"Mouse down {point}, read {mouse.position.ReadValue()}");
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return null;
        }

        IEnumerator Press(string name)
        {
            int generation = Session;
            yield return Click(ButtonCenter(name));
            yield return null;
            Assert.That(Session, Is.EqualTo(generation + 1), name);
        }

        static void SameState(PuzzleState actual, PuzzleState expected)
        {
            Assert.That(actual.RemainingCarIds, Is.EqualTo(expected.RemainingCarIds));
            Assert.That(actual.HolderCarIds, Is.EqualTo(expected.HolderCarIds));
            Assert.That(actual.Status, Is.EqualTo(expected.Status));
            Assert.That(actual.LoseReason, Is.EqualTo(expected.LoseReason));
        }

        void CheckView(PuzzleState expected)
        {
            SameState(State, expected);
            SameState(Field<PuzzleState>(controller, "presentedState"), expected);
            Assert.That(Pending, Is.Zero);
            Assert.That(Presented, Is.EqualTo(Seq));
            Assert.That(Phase, Is.EqualTo(expected.Status.ToString()));
            Assert.That(Label("remaining"), Is.EqualTo($"Còn {expected.RemainingCarIds.Count} xe"));
            var parked = expected.HolderCarIds;
            Assert.That(Cars.Keys, Is.EquivalentTo(expected.RemainingCarIds.Concat(parked)));
            var colors = Field<Material[]>(Board, "bodyColors");
            Assert.That(colors.Distinct().Count(), Is.EqualTo(5));
            Assert.That(Anchors.Length, Is.EqualTo(7));
            Assert.That(Field<IDictionary>(Bay, "parked").Count, Is.EqualTo(parked.Count));
            Assert.That(Field<IDictionary>(Bay, "reservations").Count, Is.EqualTo(parked.Count));
            foreach (int id in Cars.Keys)
            {
                var view = (Component)Cars[id];
                int slot = parked.ToList().IndexOf(id);
                Assert.That(Property<int>(view, "Id"), Is.EqualTo(id));
                Assert.That(Reserved(id), Is.EqualTo(slot));
                Assert.That(view.GetComponent<BoxCollider>().enabled, Is.EqualTo(slot < 0));
                var body = Field<MeshRenderer>(view, "body");
                Assert.That(body.sharedMaterial, Is.SameAs(colors[(int)Level.GetCar(id).Color]));
                Assert.That(body.sharedMaterial.shader.name, Does.Not.Contain("InternalErrorShader"));
                if (slot < 0) continue;
                Assert.That(Parked(id), Is.True);
                Assert.That(Car(id).Find("ParkingShadow"), Is.Not.Null);
                Assert.That(Vector3.Distance(Car(id).position, Anchors[slot].position), Is.LessThan(.01f));
                Assert.That(Car(id).localScale.x, Is.GreaterThan(0f));
            }
            Assert.That(panel.activeInHierarchy, Is.EqualTo(expected.Status != GameStatus.Playing));
        }

        void CheckFresh(int number, int total)
        {
            Assert.That(Seq, Is.Zero);
            Assert.That(Matches, Is.Zero);
            Assert.That(Index, Is.EqualTo(number - 1));
            CheckSteps(0);
            Assert.That(Label("level"), Is.EqualTo($"Màn {number}/{total}"));
            CheckView(PuzzleRules.CreateInitialState(Level));
        }

        IEnumerator Move(int id)
        {
            var move = MoveResolver.TryApplyMove(Level, State, id);
            Assert.That(move.Valid, Is.True, $"{Level.Id} car={id}");
            bool seventh = (Level.Id == "level_03" || Level.Id == "level_06") && Seq == 6;
            int seq = Seq;
            int matches = Matches;
            var instance = Car(id);
            yield return Click(Center(id), paced: true);
            Assert.That(Seq, Is.EqualTo(seq + 1), $"car={id}");
            CheckSteps(seq + 1);
            SameState(State, move.ResultingState);
            Assert.That(panel.activeSelf, Is.False);
            Assert.That(Pending, Is.EqualTo(1));
            Assert.That(instance.GetComponent<BoxCollider>().enabled, Is.False);
            Assert.That(Label("remaining"), Is.EqualTo($"Còn {State.RemainingCarIds.Count} xe"));
            if (seventh)
            {
                CheckTargets(move.HolderAfterInsert.ToArray());
                Capture($"seventh-{id}");
                yield return Click(Center(id));
                if (move.Status == GameStatus.Lose)
                {
                    yield return Click(Center(8));
                    Assert.That(Seq, Is.EqualTo(seq + 1));
                }
            }
            yield return Until(() => Settled, $"{Level.Id} car={id}");
            Assert.That(Matches, Is.EqualTo(matches + (move.MatchedCarIds.Count > 0 ? 1 : 0)));
            if (move.MatchedCarIds.Count == 0) Assert.That(Car(id), Is.SameAs(instance));
            CheckView(move.ResultingState);
            if (seventh && move.Status == GameStatus.Lose)
            {
                yield return Click(Center(8));
                Assert.That(Seq, Is.EqualTo(seq + 1));
                CheckView(move.ResultingState);
            }
        }

        IEnumerator Replay(int[] ids, bool win, int peak, int total)
        {
            int count = results.Count;
            int writes = storage.Writes;
            var old = storage.Json == null ? null : storage.Record(Level.Id);
            int high = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                yield return Move(ids[i]);
                if (!win && Level.Id == "level_04" && i == 9)
                {
                    // Lệnh 11 từng làm đầy bãi. Nay ghép 1, 2, 11 và chơi tiếp.
                    Assert.That(State.Status, Is.EqualTo(GameStatus.Playing));
                    Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 3, 6, 4, 7 }));
                    Debug.Log($"Q1 4A old loss activeUs={ActiveUs} matches={Matches}");
                }
                CheckSteps(i + 1);
                Assert.That(State.RemainingCarIds.Count, Is.EqualTo(Level.Cars.Count - i - 1));
                Assert.That(storage.Writes, Is.EqualTo(writes + (win && i == ids.Length - 1 ? 1 : 0)));
                high = Math.Max(high, State.HolderCarIds.Count);
                if (Level.Id == "level_06" && i == 6)
                {
                    Assert.That(State.HolderCarIds, Is.EqualTo(win
                        ? new[] { 1, 5, 2, 3 } : new[] { 0, 4, 1, 5, 2, 6, 3 }));
                    Assert.That(State.Status, Is.EqualTo(win ? GameStatus.Playing : GameStatus.Lose));
                }
                if (Level.Id == "level_03" && i == 6)
                {
                    Assert.That(State.HolderCarIds, Is.EqualTo(win
                        ? new[] { 1, 4, 2, 3 } : new[] { 0, 5, 1, 4, 2, 7, 3 }));
                    Assert.That(State.Status, Is.EqualTo(win ? GameStatus.Playing : GameStatus.Lose));
                }
            }
            Assert.That(high, Is.EqualTo(peak));
            Assert.That(State.Status, Is.EqualTo(win ? GameStatus.Win : GameStatus.Lose));
            Assert.That(State.LoseReason, Is.EqualTo(win ? LoseReason.None : LoseReason.HolderFull));
            Assert.That(State.RemainingCarIds.Count, Is.EqualTo(Level.Cars.Count - ids.Length));
            bool last = Index + 1 == total;
            Assert.That(Label("title"), Is.EqualTo(!win ? "Thua rồi!" : last ? "Hoàn thành!" : $"Qua màn {Index + 1}!"));
            if (!win)
            {
                Assert.That(Label("message"), Is.EqualTo("Bãi đỗ đã đầy."));
                Assert.That(Field<GameObject>(hud, "starRow").activeInHierarchy, Is.False);
                Assert.That(Field<Text>(hud, "saveWarning").gameObject.activeInHierarchy, Is.False);
            }
            if (!win)
            {
                Assert.That(Field<int>(controller, "stars"), Is.Zero);
                Assert.That(ScoreCs, Is.EqualTo(-1));
            }
            Assert.That(Button("resultLobby").gameObject.activeInHierarchy, Is.True);
            if (win)
            {
                Assert.That(Seq, Is.EqualTo(Level.Cars.Count));
                int earned = CheckScore();
                long best = old != null && old.hasTime ? Math.Min(old.bestTimeCs, ScoreCs) : ScoreCs;
                int timed = Math.Max(old?.bestTimeStars ?? 0, earned);
                CheckWinDetails();
                CheckRecord(Level.Id, best, timed);
            }
            if (last && win)
            {
                Assert.That(Index + 1, Is.EqualTo(total));
                Assert.That(storage.Records().Length, Is.EqualTo(total));
            }
            Assert.That(Button("next").gameObject.activeInHierarchy, Is.EqualTo(win && !last));
            yield return new WaitForSeconds(0.5f);
            Assert.That(results.Count, Is.EqualTo(count + 1));
            Capture($"{Level.Id}-{State.Status}");
            yield return null;
            Debug.Log($"Q1 {Level.Id}/{total} [{string.Join(" ", ids)}] {State.Status}/{State.LoseReason} " +
                      $"peak={high} board={State.RemainingCarIds.Count} holder={State.HolderCarIds.Count} panel={results.Count} " +
                      $"activeUs={ActiveUs} cs={ScoreCs} stars={Field<int>(controller, "stars")} matches={Matches}");
        }

        [UnityTest]
        public IEnumerator P04_AllEightRoutesRetryNextAndCompleteOnce()
        {
            int[] peaks = { 2, 3, 6, 6, 6, 6 };
            for (int i = 0; i < Wins.Length; i++)
            {
                CheckFresh(i + 1, 6);
                Assert.That(Level.Id, Is.EqualTo($"level_{i + 1:00}"));
                if (i >= 2)
                {
                    yield return Replay(Losses[i - 2], false, 7, 6);
                    yield return Press("retry");
                    CheckFresh(i + 1, 6);
                }
                yield return Replay(Wins[i], true, peaks[i], 6);
                if (i == 4) Assert.That(results.Count, Is.EqualTo(8));
                if (i + 1 < Wins.Length) yield return Press("next");
            }
            Assert.That(results.Count, Is.EqualTo(10));
            Assert.That(storage.Writes, Is.EqualTo(6));
            Assert.That(storage.Records().Length, Is.EqualTo(6));
            Assert.That(storage.Records().All(r => r.won && r.hasTime), Is.True);
            yield return Press("retry");
            CheckFresh(6, 6);
            yield return Click(ButtonCenter("back"));
            yield return Press("leave");
            CheckLobby(6, 6);
            yield return ReloadProgress();
            CheckLobby(6, 6);
            yield return ContinueFromLobby(6);
            Debug.Log("T21 87 win + 40 loss commands, Retry and persisted Continue on level 6");
        }

        [UnityTest]
        public IEnumerator P01_P03_DoubleClickAndRestartDuringTravelAndMatch()
        {
            var start = Car(2).position;
            var point = Center(2);
            yield return Click(point);
            yield return Click(point);
            yield return Click(Center(2));
            Assert.That(Seq, Is.EqualTo(1));
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 2 }));
            Assert.That(Car(2).position, Is.Not.EqualTo(start));
            Assert.That(Pending, Is.Positive);
            yield return Press("restart");
            yield return new WaitForSeconds(2f);
            CheckFresh(1, 6);
            Assert.That(Car(2).position, Is.EqualTo(start));
            yield return Move(0);
            yield return Move(3);
            yield return Click(Center(1), paced: true);
            yield return Until(() => Stage == "Shifting" || Car(3).position.x > Anchors[1].position.x,
                "blue shifts right");
            yield return Press("restart");
            yield return new WaitForSeconds(2f);
            CheckFresh(1, 6);
            foreach (int id in Wins[0].Take(5)) yield return Move(id);
            yield return Click(Center(5), paced: true);
            Assert.That(Phase, Is.EqualTo("Resolving"));
            Assert.That(RunStage, Is.EqualTo("Finishing"));
            Assert.That(Button("back").interactable, Is.True);
            Assert.That(storage.Writes, Is.Zero);
            yield return Until(() => Stage == "Matching", "last triple");
            Assert.That(Button("back").interactable, Is.False);
            int earned = CheckScore();
            long score = ScoreCs;
            CheckRecord("level_01", score, earned);
            Assert.That(storage.Writes, Is.EqualTo(1));
            Assert.That(State.Status, Is.EqualTo(GameStatus.Win));
            Assert.That(panel.activeSelf, Is.False);
            yield return Press("restart");
            yield return new WaitForSeconds(2f);
            CheckFresh(1, 6);
            Assert.That(results.Count, Is.Zero);
            CheckRecord("level_01", score, earned);
            Assert.That(storage.Writes, Is.EqualTo(1));
            yield return Move(0);
        }

        [UnityTest]
        public IEnumerator P02_BlockedTouchShakeAndUnlock()
        {
            yield return Replay(Wins[0], true, 2, 6);
            yield return Press("next");
            yield return Move(0);
            yield return Move(3);
            var state = State;
            var visual = Field<Transform>(Car(7).GetComponent("CarView"), "visualRoot");
            var start = visual.localPosition;
            CheckLenses(7, false);
            var finger = new TouchState { touchId = 1, position = Center(7), phase = TouchPhase.Began };
            yield return WaitForInputWindow();
            InputSystem.QueueStateEvent(touch, finger);
            yield return null;
            finger.phase = TouchPhase.Ended;
            InputSystem.QueueStateEvent(touch, finger);
            yield return Until(() => visual.localPosition != start, "shake");
            Assert.That(Seq, Is.EqualTo(2));
            Assert.That(Reserved(7), Is.EqualTo(-1));
            yield return Until(() => visual.localPosition == start, "end shake");
            yield return new WaitForSeconds(.3f);
            Assert.That(visual.localPosition, Is.EqualTo(start));
            CheckView(state);
            yield return Click(Center(7), paced: true);
            CheckSteps(2);
            CheckView(state);
            yield return Until(() => Field<int>(controller, "shakes") == 0, "blocked shake finished");
            yield return Move(5);
            Assert.That(Pathfinder.GetLegalMoves(Level, State), Does.Contain(7));
            var chassis = Field<Transform>(Cars[7], "chassis");
            CheckLitEnds(7);
            var atRest = Car(7).position;
            var initial = chassis.localPosition;
            yield return Until(() => chassis.localPosition != initial, "ready vibration");
            Assert.That(Car(7).position, Is.EqualTo(atRest));
            Assert.That(Car(7).GetComponent<BoxCollider>().enabled, Is.True);
            Capture("G02-unlocked-7");
            yield return null;
            yield return Move(7);
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 5 }));
            Debug.Log("Q1 P02 touch 7 blocked, shake restored, 5 unlocks 7");
        }

        IEnumerator SetTarget(int width, int height)
        {
            var old = target;
            target = new RenderTexture(width, height, 24);
            camera.targetTexture = target;
            if (old) UnityEngine.Object.Destroy(old);
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
            Assert.That(camera.pixelWidth, Is.EqualTo(width));
            Assert.That(camera.pixelHeight, Is.EqualTo(height));
        }

        IEnumerator Resize(int width, int height)
        {
            yield return SetTarget(width, height);
            var layout = new ParkingLayout(Level.Width, Level.Height);
            var corners = new Vector3[4];
            ((RectTransform)Button("restart").transform).GetWorldCorners(corners);
            foreach (var corner in corners) Inside(camera.WorldToScreenPoint(corner));
            var header = Field<GameObject>(hud, "header").GetComponent<RectTransform>();
            header.GetWorldCorners(corners);
            float headerBottom = camera.WorldToScreenPoint(corners[0]).y;
            foreach (var corner in corners) Inside(camera.WorldToScreenPoint(corner));
            foreach (int x in new[] { 0, layout.Width - 1 })
            {
                float edge = x == 0 ? -.5f : x + .5f;
                Inside(camera.WorldToScreenPoint(new Vector3(edge, 0, -.5f)));
                var top = camera.WorldToScreenPoint(new Vector3(edge, .3f, layout.Height - .5f));
                Inside(top);
                Assert.That(top.y, Is.LessThan(headerBottom), "HUD overlaps top row");
            }
            for (int i = 0; i < 7; i++)
            {
                Assert.That(Anchors[i].position, Is.EqualTo(new Vector3(layout.Slot(i).X, 0, 0)));
                var mark = Anchors[i].Find("Mark").GetComponent<MeshRenderer>();
                Assert.That(mark.enabled, Is.True);
                Inside(camera.WorldToScreenPoint(mark.bounds.min));
                Inside(camera.WorldToScreenPoint(mark.bounds.max));
            }
            foreach (int id in State.RemainingCarIds)
            {
                Inside(Center(id));
                Assert.That(Center(id).y, Is.LessThan(headerBottom));
            }
            Capture($"{Level.Id}-{width}x{height}");
            yield return null;
        }

        void Inside(Vector2 point)
        {
            Assert.That(point.x, Is.InRange(0f, (float)camera.pixelWidth));
            Assert.That(point.y, Is.InRange(0f, (float)camera.pixelHeight));
        }

        static readonly Vector2Int[] Viewports =
        {
            new Vector2Int(640, 308), new Vector2Int(640, 360),
            new Vector2Int(1280, 720), new Vector2Int(360, 640)
        };

        [UnityTest]
        public IEnumerator P05_ResizeAndHitTest()
        {
            foreach (var size in Viewports) yield return Resize(size.x, size.y);
            yield return Move(2);
            yield return Resize(800, 450);
            yield return Move(5);
            yield return Press("restart");
            CheckFresh(1, 6);
            // Một lớp UI tạm ngay trên xe kiểm tra raycast, không lưu scene.
            var cover = new GameObject("TestOverlay", typeof(RectTransform), typeof(Image));
            cover.transform.SetParent(hud.transform, false);
            cover.transform.position = Car(0).GetComponent<BoxCollider>().bounds.center;
            var rect = (RectTransform)cover.transform;
            rect.localPosition = new Vector3(rect.localPosition.x, rect.localPosition.y, 0);
            yield return null;
            yield return Click(Center(0));
            CheckFresh(1, 6);
            UnityEngine.Object.Destroy(cover);
            yield return null;
            yield return Move(0);
            Debug.Log("Q1 P05 resize clicks, UI intercept and release");
            var largest = Resources.Load<TextAsset>("Levels/level_05");
            LoadFixture(LevelValidator.Parse(largest.name, largest.text));
            foreach (var size in Viewports) yield return Resize(size.x, size.y);
            yield return Click(Center(0));
            yield return Until(() => Moving(0) && Pending > 0, "slide");
            int session = Session;
            var beforeResize = State;
            yield return Resize(800, 450);
            Assert.That(Session, Is.EqualTo(session));
            Assert.That(Seq, Is.EqualTo(1));
            SameState(State, beforeResize);
            yield return Until(() => Settled, "resize during slide");
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 0 }));
            CheckView(State);
            yield return Move(1);
            Capture("after-resize");
            yield return null;
            Debug.Log("Q1 P05 level 5 resize during slide, next click");
        }

        void LoadFixture(LevelLoadResult load)
        {
            Assert.That(load.Success, Is.True, string.Join(", ", load.Errors));
            controller.GetType().GetMethod("LoadLevels", Private).Invoke(controller, new object[] { load });
        }

        [UnityTest]
        public IEnumerator P04_DeadlockAtLoadAndRestart()
        {
            const string isolated = @"{""schemaVersion"":1,""id"":""isolated"",""order"":1,
                ""displayName"":""Isolated"",""width"":3,""height"":3,""holderCapacity"":7,
                ""walls"":[{""x"":0,""y"":1},{""x"":1,""y"":1},{""x"":2,""y"":1}],
                ""exits"":[{""x"":1,""y"":0}],""cars"":[
                {""id"":0,""color"":""Red"",""x"":0,""y"":2},
                {""id"":1,""color"":""Red"",""x"":1,""y"":2},
                {""id"":2,""color"":""Red"",""x"":2,""y"":2}]}";
            LoadFixture(LevelValidator.Parse("isolated", isolated));
            Assert.That(State.LoseReason, Is.EqualTo(LoseReason.Deadlock));
            Assert.That(results.Count, Is.EqualTo(1));
            yield return null;
            yield return Press("retry");
            Assert.That(State.LoseReason, Is.EqualTo(LoseReason.Deadlock));
            Assert.That(Label("message"), Is.EqualTo("Không còn xe nào có đường ra."));
            Assert.That(results.Count, Is.EqualTo(2));
            Debug.Log("Q1 P04 isolated Deadlock before input, same after Retry");
        }

        [UnityTest]
        public IEnumerator U17_P04_SeventhLevelInMemoryOnly()
        {
            var sources = Resources.LoadAll<TextAsset>("Levels").ToDictionary(x => x.name, x => x.text);
            sources.Add("00_qa", @"{""schemaVersion"":1,""id"":""qa_seven"",""order"":7,
                ""displayName"":""Seven"",""width"":3,""height"":3,""holderCapacity"":7,
                ""walls"":[],""exits"":[{""x"":1,""y"":0}],""cars"":[
                {""id"":42,""color"":""Green"",""x"":0,""y"":2},
                {""id"":7,""color"":""Green"",""x"":1,""y"":2},
                {""id"":81,""color"":""Green"",""x"":2,""y"":2}]}");
            var seven = LevelRepository.LoadFromJson(sources);
            Assert.That(seven.Success, Is.True);
            Assert.That(seven.Levels.Count, Is.EqualTo(7));
            yield return ReloadProgress(seven);
            CheckLobby(0, 7);
            Assert.That(Hint(7), Is.EqualTo("Vượt màn 6"));
            Assert.That(Hint(8), Is.EqualTo("Sắp ra mắt"));
            yield return Choose(1);
            yield return null;
            for (int i = 0; i < Wins.Length; i++)
            {
                CheckFresh(i + 1, 7);
                yield return Replay(Wins[i], true, i == 0 ? 2 : i == 1 ? 3 : 6, 7);
                yield return Press("next");
            }
            CheckFresh(7, 7);
            Assert.That(Level.Id, Is.EqualTo("qa_seven"));
            yield return Click(ButtonCenter("back"));
            yield return Press("leave");
            CheckLobby(6, 7);
            yield return Choose(7);
            CheckFresh(7, 7);
            Assert.That(Level.Id, Is.EqualTo("qa_seven"));
            // V05 bỏ mục tiêu trên thẻ. Vẫn xác minh ngưỡng thật của màn ngoài danh mục.
            var rules = Field<LevelRules>(controller, "rules");
            Assert.That(rules.UsesDefault, Is.True);
            Assert.That(rules.ThreeStarCs, Is.EqualTo(3000));
            yield return Move(42);
            yield return Press("restart");
            CheckFresh(7, 7);
            yield return Replay(new[] { 42, 7, 81 }, true, 2, 7);
            yield return Press("resultLobby");
            CheckLobby(7, 7);
            Assert.That(storage.Writes, Is.EqualTo(7));
            Assert.That(LevelRepository.LoadAll().Levels.Count, Is.EqualTo(6));
            yield return ReloadProgress();
            CheckLobby(6, 6);
            Assert.That(Hint(7), Is.EqualTo("Sắp ra mắt"));
        }
    }
}
#endif
