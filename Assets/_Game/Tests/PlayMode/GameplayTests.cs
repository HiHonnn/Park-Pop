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
    public class GameplayTests
    {
        // Scene và controller nằm trong Assembly-CSharp. Chỉ quan sát các trường
        // nội bộ và nạp fixture qua LoadLevels. Mọi thao tác chơi đi qua Input System.
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        const string Scene = "Assets/_Game/Scenes/Gameplay.unity";
        static readonly int[][] Wins =
        {
            new[] { 0, 1, 2, 3, 4, 5 },
            new[] { 0, 3, 5, 7, 1, 8, 2, 4, 6 },
            new[] { 0, 1, 2, 3, 4, 5, 8, 7, 11, 9, 6, 10 },
            new[] { 0, 1, 2, 3, 4, 5, 8, 6, 7, 10, 9, 12, 11, 14, 13, 15, 16, 17 },
            new[] { 0, 1, 2, 3, 4, 5, 7, 6, 8, 10, 9, 11, 14, 13, 16, 12, 22, 23, 21, 18, 15, 17, 19, 20 }
        };
        static readonly int[][] Losses =
        {
            new[] { 0, 1, 2, 3, 4, 5, 7 },
            new[] { 0, 1, 2, 3, 4, 5, 8, 6, 7, 11 },
            new[] { 0, 1, 2, 3, 4, 5, 7, 6, 8, 10, 9, 13, 11 }
        };

        Component controller, hud, holder;
        Camera camera;
        Mouse mouse;
        Touchscreen touch;
        InputSettings originalInput, testInput;
        RenderTexture target;
        GameObject panel;
        ResultCounter results;
        float oldDelta;
        static T Field<T>(object obj, string name) =>
            (T)obj.GetType().GetField(name, Private).GetValue(obj);
        PuzzleState State => Field<PuzzleState>(controller, "state");
        string Phase => Field<object>(controller, "phase").ToString();
        int Index => Field<int>(controller, "levelIndex");
        LevelDefinition Level => Field<IReadOnlyList<LevelDefinition>>(controller, "levels")[Index];
        Image[] Icons => Field<Image[]>(holder, "icons");
        Button Button(string name) => Field<Button>(hud, name);
        string Label(string name) => Field<Text>(hud, name).text;
        Transform Car(int id) => ((Component)Field<IDictionary>(
            Field<Component>(controller, "board"), "cars")[id]).transform;
        Vector2 Center(int id) => camera.WorldToScreenPoint(Car(id).GetComponent<BoxCollider>().bounds.center);

        [UnitySetUp]
        public IEnumerator OpenGameplay()
        {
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
            hud = Field<Component>(controller, "hud");
            holder = Field<Component>(controller, "holder");
            panel = Field<GameObject>(hud, "resultPanel");
            results = panel.AddComponent<ResultCounter>();
            Assert.That(LevelRepository.LoadAll().Levels.Count, Is.EqualTo(5));
            CheckFresh(1, 5);
        }

        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Time.captureDeltaTime = oldDelta;
            if (mouse != null) InputSystem.RemoveDevice(mouse);
            if (touch != null) InputSystem.RemoveDevice(touch);
            if (originalInput) InputSystem.settings = originalInput;
            if (testInput) UnityEngine.Object.Destroy(testInput);
            if (camera) camera.targetTexture = null;
            if (target) UnityEngine.Object.Destroy(target);
            if (results) UnityEngine.Object.Destroy(results);
            yield return null;
        }

        static IEnumerator Until(Func<bool> ready, string step)
        {
            for (int i = 0; i < 300; i++)
            {
                if (ready()) yield break;
                yield return null;
            }
            Assert.Fail("Timeout: " + step);
        }

        IEnumerator Click(Vector2 point)
        {
            var state = new MouseState { position = point };
            InputSystem.QueueStateEvent(mouse, state);
            yield return null;
            InputSystem.QueueStateEvent(mouse, state.WithButton(MouseButton.Left));
            yield return null;
            Assert.That(mouse.leftButton.isPressed, Is.True, $"Mouse down {point}, read {mouse.position.ReadValue()}");
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return null;
        }

        IEnumerator Press(string name)
        {
            var rect = (RectTransform)Button(name).transform;
            Assert.That(rect.gameObject.activeInHierarchy, Is.True, name);
            yield return Click(camera.WorldToScreenPoint(rect.TransformPoint(rect.rect.center)));
            yield return null;
        }

        void CheckView(PuzzleState expected)
        {
            Assert.That(State.RemainingCarIds, Is.EqualTo(expected.RemainingCarIds));
            Assert.That(State.HolderCarIds, Is.EqualTo(expected.HolderCarIds));
            Assert.That(State.Status, Is.EqualTo(expected.Status));
            Assert.That(State.LoseReason, Is.EqualTo(expected.LoseReason));
            Assert.That(Phase, Is.EqualTo(expected.Status.ToString()));
            Assert.That(Label("remaining"), Is.EqualTo($"Còn {expected.RemainingCarIds.Count} xe"));
            Assert.That(Field<IReadOnlyList<int>>(holder, "displayed"), Is.EqualTo(expected.HolderCarIds));
            var board = Field<Component>(controller, "board");
            Assert.That(Field<IDictionary>(board, "cars").Keys, Is.EquivalentTo(expected.RemainingCarIds));
            var colors = Field<Material[]>(board, "bodyColors");
            var slots = Field<RectTransform[]>(holder, "slots");
            var icons = Icons;
            Assert.That(icons.Length, Is.EqualTo(7));
            for (int i = 0; i < icons.Length; i++)
            {
                Assert.That(icons[i].enabled, Is.EqualTo(i < expected.HolderCarIds.Count));
                if (!icons[i].enabled) continue;
                var car = Level.GetCar(expected.HolderCarIds[i]);
                Assert.That(icons[i].color, Is.EqualTo(colors[(int)car.Color].color));
                Assert.That(icons[i].rectTransform.anchoredPosition, Is.EqualTo(slots[i].anchoredPosition));
                Assert.That(icons[i].rectTransform.localScale, Is.EqualTo(Vector3.one));
            }
            Assert.That(panel.activeInHierarchy, Is.EqualTo(expected.Status != GameStatus.Playing));
        }

        void CheckFresh(int number, int total)
        {
            Assert.That(Index, Is.EqualTo(number - 1));
            Assert.That(Label("level"), Is.EqualTo($"Màn {number}/{total}"));
            CheckView(PuzzleRules.CreateInitialState(Level));
        }

        IEnumerator Move(int id)
        {
            var move = MoveResolver.TryApplyMove(Level, State, id);
            Assert.That(move.Valid, Is.True, $"{Level.Id} car={id}");
            bool seventh = Level.Id == "level_03" && State.HolderCarIds.Count == 6;
            yield return Click(Center(id));
            Assert.That(Phase, Is.EqualTo("Resolving"), $"{Level.Id} car={id}");
            if (seventh)
            {
                yield return Click(Center(id));
                yield return Click(Center(id == 7 ? 8 : 7));
                Assert.That(Phase, Is.EqualTo("Resolving"));
            }
            Assert.That(State.RemainingCarIds, Is.EqualTo(move.ResultingState.RemainingCarIds));
            Assert.That(State.HolderCarIds, Is.EqualTo(move.ResultingState.HolderCarIds));
            Assert.That(panel.activeSelf, Is.False);
            yield return Until(() => Phase != "Resolving", $"{Level.Id} car={id}");
            CheckView(move.ResultingState);
        }

        IEnumerator Replay(int[] ids, bool win, int peak, int total)
        {
            int count = results.Count;
            int high = 0;
            for (int i = 0; i < ids.Length; i++)
            {
                yield return Move(ids[i]);
                high = Math.Max(high, State.HolderCarIds.Count);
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
            if (!win) Assert.That(Label("message"), Is.EqualTo("Khay đã đầy."));
            if (last && win) Assert.That(Label("message"), Is.EqualTo($"Bạn đã vượt qua cả {total} màn."));
            Assert.That(Button("next").gameObject.activeInHierarchy, Is.EqualTo(win && !last));
            yield return new WaitForSeconds(0.5f);
            Assert.That(results.Count, Is.EqualTo(count + 1));
            Debug.Log($"Q01 {Level.Id}/{total} [{string.Join(" ", ids)}] {State.Status}/{State.LoseReason} " +
                      $"peak={high} board={State.RemainingCarIds.Count} holder={State.HolderCarIds.Count} panel={results.Count}");
        }

        [UnityTest]
        public IEnumerator P04_AllEightRoutesRetryNextAndCompleteOnce()
        {
            int[] peaks = { 2, 3, 6, 6, 6 };
            for (int i = 0; i < Wins.Length; i++)
            {
                CheckFresh(i + 1, 5);
                Assert.That(Level.Id, Is.EqualTo($"level_{i + 1:00}"));
                if (i >= 2)
                {
                    yield return Replay(Losses[i - 2], false, 7, 5);
                    yield return Press("retry");
                    CheckFresh(i + 1, 5);
                }
                yield return Replay(Wins[i], true, peaks[i], 5);
                if (i < 4) yield return Press("next");
            }
            Assert.That(results.Count, Is.EqualTo(8));
            yield return Press("retry");
            CheckFresh(5, 5);
            Debug.Log("Q01 P04 complete once, Next hidden, Retry on level 5");
        }

        [UnityTest]
        public IEnumerator P01_P03_DoubleClickAndRestartDuringTravelAndMatch()
        {
            var car = Car(2);
            var start = car.position;
            yield return Click(Center(2));
            yield return Click(Center(2));
            yield return Click(Center(3));
            Assert.That(Phase, Is.EqualTo("Resolving"));
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 2 }));
            Assert.That(car.position, Is.Not.EqualTo(start));
            yield return Press("restart");
            yield return new WaitForSeconds(1.5f);
            CheckFresh(1, 5);
            Assert.That(Car(2).position, Is.EqualTo(start));
            Debug.Log("Q01 P01 double + other ID, P03 travel restart");
            yield return Click(Center(0));
            yield return Until(() => Icons[0].enabled && Phase == "Resolving", "insert");
            yield return Press("restart");
            yield return new WaitForSeconds(0.6f);
            CheckFresh(1, 5);
            Debug.Log("Q01 P03 restart during insert");
            foreach (int id in Wins[0].Take(5)) yield return Move(id);
            yield return Click(Center(5));
            yield return Until(() => Icons[0].rectTransform.localScale.x > 1.01f, "highlight");
            Assert.That(State.Status, Is.EqualTo(GameStatus.Win));
            Assert.That(Phase, Is.EqualTo("Resolving"));
            yield return Press("restart");
            yield return new WaitForSeconds(1.5f);
            CheckFresh(1, 5);
            Assert.That(results.Count, Is.Zero);
            yield return Move(0);
            Debug.Log("Q01 P03 restart during final triple, no stale panel, fresh pick");
        }

        [UnityTest]
        public IEnumerator P02_BlockedTouchShakeAndUnlock()
        {
            yield return Replay(Wins[0], true, 2, 5);
            yield return Press("next");
            yield return Move(0);
            yield return Move(3);
            var state = State;
            var visual = Field<Transform>(Car(7).GetComponent("CarView"), "visualRoot");
            var start = visual.localPosition;
            var finger = new TouchState { touchId = 1, position = Center(7), phase = TouchPhase.Began };
            InputSystem.QueueStateEvent(touch, finger);
            yield return null;
            finger.phase = TouchPhase.Ended;
            InputSystem.QueueStateEvent(touch, finger);
            yield return Until(() => visual.localPosition != start, "shake");
            Assert.That(Phase, Is.EqualTo("Resolving"));
            yield return Until(() => Phase == "Playing", "end shake");
            Assert.That(visual.localPosition, Is.EqualTo(start));
            CheckView(state);
            yield return Move(5);
            yield return Move(7);
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 5 }));
            Debug.Log("Q01 P02 touch 7 blocked, shake restored, 5 unlocks 7");
        }

        IEnumerator Resize(int width, int height)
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
            var corners = new Vector3[4];
            foreach (var rect in Field<RectTransform[]>(holder, "slots")
                         .Append((RectTransform)Button("restart").transform))
            {
                rect.GetWorldCorners(corners);
                foreach (var corner in corners) Inside(camera.WorldToScreenPoint(corner));
            }
            foreach (int id in State.RemainingCarIds) Inside(Center(id));
            var evidence = Environment.GetEnvironmentVariable("CARMATCH_QA_EVIDENCE");
            if (!string.IsNullOrEmpty(evidence) && target.IsCreated())
            {
                var previous = RenderTexture.active;
                var frame = new Texture2D(width, height, TextureFormat.RGB24, false);
                try
                {
                    RenderTexture.active = target;
                    frame.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(evidence,
                        $"{Level.Id}-{width}x{height}.png"), frame.EncodeToPNG());
                }
                finally
                {
                    RenderTexture.active = previous;
                    UnityEngine.Object.Destroy(frame);
                }
            }
            Debug.Log($"Q01 P05 {width}x{height} {Level.Id} slots, restart, car centers inside");
        }

        void Inside(Vector2 point)
        {
            Assert.That(point.x, Is.InRange(0f, (float)camera.pixelWidth));
            Assert.That(point.y, Is.InRange(0f, (float)camera.pixelHeight));
        }

        [UnityTest]
        public IEnumerator P05_ResizeAndHitTest()
        {
            yield return Resize(360, 640);
            yield return Move(2);
            yield return Resize(800, 450);
            yield return Move(5);
            yield return Press("restart");
            CheckFresh(1, 5);
            // Một lớp UI tạm ngay trên xe kiểm tra raycast, không lưu scene.
            var cover = new GameObject("TestOverlay", typeof(RectTransform), typeof(Image));
            cover.transform.SetParent(hud.transform, false);
            cover.transform.position = Car(0).GetComponent<BoxCollider>().bounds.center;
            var rect = (RectTransform)cover.transform;
            rect.localPosition = new Vector3(rect.localPosition.x, rect.localPosition.y, 0);
            yield return null;
            yield return Click(Center(0));
            CheckFresh(1, 5);
            UnityEngine.Object.Destroy(cover);
            yield return null;
            yield return Move(0);
            Debug.Log("Q01 P05 resize clicks, UI intercept and release");
            var largest = Resources.Load<TextAsset>("Levels/level_05");
            LoadFixture(LevelValidator.Parse(largest.name, largest.text));
            yield return Resize(360, 640);
            yield return Click(Center(0));
            yield return Until(() => Icons[0].enabled && Phase == "Resolving", "slide");
            yield return Resize(800, 450);
            yield return Until(() => Phase == "Playing", "resize during slide");
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 0 }));
            CheckView(State);
            yield return Move(1);
            Debug.Log("Q01 P05 level 5 resize during slide, next click");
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
            Debug.Log("Q01 P04 isolated Deadlock before input, same after Retry");
        }

        [UnityTest]
        public IEnumerator U17_P04_SixthLevelInMemoryOnly()
        {
            var sources = Resources.LoadAll<TextAsset>("Levels").ToDictionary(x => x.name, x => x.text);
            sources.Add("00_qa", @"{""schemaVersion"":1,""id"":""qa_six"",""order"":6,
                ""displayName"":""Six"",""width"":3,""height"":3,""holderCapacity"":7,
                ""walls"":[],""exits"":[{""x"":1,""y"":0}],""cars"":[
                {""id"":42,""color"":""Green"",""x"":0,""y"":2},
                {""id"":7,""color"":""Green"",""x"":1,""y"":2},
                {""id"":81,""color"":""Green"",""x"":2,""y"":2}]}");
            var six = LevelRepository.LoadFromJson(sources);
            LoadFixture(six);
            Assert.That(six.Levels.Count, Is.EqualTo(6));
            yield return null;
            for (int i = 0; i < 5; i++)
            {
                CheckFresh(i + 1, 6);
                yield return Replay(Wins[i], true, i == 0 ? 2 : i == 1 ? 3 : 6, 6);
                yield return Press("next");
            }
            CheckFresh(6, 6);
            Assert.That(Level.Id, Is.EqualTo("qa_six"));
            yield return Move(42);
            yield return Press("restart");
            CheckFresh(6, 6);
            yield return Replay(new[] { 42, 7, 81 }, true, 2, 6);
            Assert.That(LevelRepository.LoadAll().Levels.Count, Is.EqualTo(5));
        }
    }
}
#endif
