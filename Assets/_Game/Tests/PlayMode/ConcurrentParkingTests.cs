#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Text;
using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        const int A = 10, B = 21, C = 32, D = 43, E = 54, F = 65, G = 76, H = 87;
        const string LongBoard = @"{
            ""schemaVersion"":1,""id"":""qa_long"",""order"":1,""displayName"":""Long"",
            ""width"":11,""height"":31,""holderCapacity"":7,""walls"":[],""exits"":[{""x"":5,""y"":0}],
            ""cars"":[
                {""id"":10,""color"":""Red"",""x"":2,""y"":28},
                {""id"":21,""color"":""Blue"",""x"":4,""y"":28},
                {""id"":32,""color"":""Red"",""x"":6,""y"":28},
                {""id"":43,""color"":""Yellow"",""x"":8,""y"":28},
                {""id"":54,""color"":""Red"",""x"":10,""y"":28},
                {""id"":65,""color"":""Purple"",""x"":0,""y"":28},
                {""id"":76,""color"":""Blue"",""x"":1,""y"":28},
                {""id"":87,""color"":""Blue"",""x"":0,""y"":30},
                {""id"":98,""color"":""Yellow"",""x"":2,""y"":30},
                {""id"":109,""color"":""Yellow"",""x"":4,""y"":30},
                {""id"":120,""color"":""Purple"",""x"":6,""y"":30},
                {""id"":131,""color"":""Purple"",""x"":8,""y"":30}
            ]}";

        // B phải qua cổ chai trước A nếu chỉ xét quãng đường. Thứ tự vào bãi vẫn là A, B.
        static string NarrowBoard()
        {
            var walls = new StringBuilder();
            for (int y = 1; y <= 5; y++)
            for (int x = 0; x < 11; x++)
            {
                if (x == 5) continue;
                if (walls.Length > 0) walls.Append(',');
                walls.Append($"{{\"x\":{x},\"y\":{y}}}");
            }
            return LongBoard.Replace("\"walls\":[]", $"\"walls\":[{walls}]")
                .Replace("\"x\":4,\"y\":28", "\"x\":9,\"y\":6");
        }

        IEnumerator Fixture(string json = LongBoard)
        {
            LoadFixture(LevelValidator.Parse("qa", json));
            yield return null;
            yield return null;
            CheckFresh(1, 1);
            accepted = double.NegativeInfinity;
            Watch();
        }

        // Batch có thể mô phỏng hàng chục frame trong 150 ms thật.
        // Chờ trong cùng frame để không chạy hết đường trước khi phát lệnh kế.
        IEnumerator PaceBurst()
        {
            // Đảm bảo thêm cooldown theo đồng hồ mô phỏng. Vẫn đo khoảng nhấn thật bên dưới.
            while (Seq > 0 && TestTimeUs() - lastAcceptedUs < 120000 - Time.captureDeltaTime * 1000000)
                yield return null;
            double remaining = .155 - (Time.unscaledTimeAsDouble - accepted);
            if (remaining > 0)
            {
                System.Threading.Thread.Sleep((int)System.Math.Ceiling(remaining * 1000));
                yield return null;
            }
        }

        // Không gọi SelectCar. Đo theo frame nhấn thật mà EventSystem đã nhận.
        IEnumerator Pick(int id, bool rapid = false)
        {
            int before = Seq;
            var expected = MoveResolver.TryApplyMove(Level, State, id);
            Assert.That(expected.Valid, Is.True, $"fixture car {id}");
            var point = Center(id);
            var press = new MouseState { position = point };
            InputSystem.QueueStateEvent(mouse, press);
            yield return null;
            yield return PaceBurst();
            InputSystem.QueueStateEvent(mouse, press.WithButton(MouseButton.Left));
            yield return null;
            double now = Time.unscaledTimeAsDouble;
            double delta = (now - accepted) * 1000;
            accepted = now;
            lastAcceptedUs = TestTimeUs();
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            Debug.Log($"Q1 click f={Time.frameCount} t={now:F5} dtMs={delta:F2} id={id} session={Session} seq={Seq}/{Presented} target={Reserved(id)}");
            if (rapid) Assert.That(delta, Is.InRange(150d, 200d));
            CheckSteps(before + 1);
            Assert.That(Seq, Is.EqualTo(before + 1), $"ID {id}");
            Assert.That(Pending, Is.EqualTo(Seq - Presented));
            Assert.That(Pending, Is.InRange(1, 7));
            SameState(State, expected.ResultingState);
            Assert.That(Car(id).GetComponent<BoxCollider>().enabled, Is.False);
            Assert.That(Label("remaining"), Is.EqualTo($"Còn {State.RemainingCarIds.Count} xe"));
            Assert.That(Reserved(id), Is.InRange(0, 6));
            Assert.That(panel.activeSelf, Is.False);
            Capture($"accepted-{id}");
            yield return null;
        }

        IEnumerator Drain()
        {
            var expected = State;
            int expectedSeq = Seq;
            yield return Until(() => Settled, "drain");
            yield return null;
            Assert.That(Seq, Is.EqualTo(expectedSeq));
            Assert.That(violation, Is.Null);
            CheckView(expected);
        }

        [UnityTest]
        public IEnumerator K05_LoadErrorBlocksBoardThenRetryRecovers()
        {
            var broken = LevelValidator.Parse("qa_broken", "{}");
            Assert.That(broken.Success, Is.False);
            LogAssert.Expect(LogType.Warning, string.Join("\n", broken.Errors));
            InvokeController("LoadLobby", broken);
            yield return null;
            Assert.That(Phase, Is.EqualTo("LoadError"));
            Assert.That(Label("message"), Does.Contain("qa_broken"));
            Assert.That(Label("retryLabel"), Is.EqualTo("Thử lại"));
            Assert.That(Cars.Count, Is.Zero);
            yield return Click(new Vector2(10, 10));
            Assert.That(Seq, Is.Zero);
            yield return Press("retry");
            CheckLobby(0, 6);
            yield return Choose(1);
            CheckFresh(1, 6);
        }

        [UnityTest]
        public IEnumerator K06_TwoTouchesOneFrameHoldAndNoGhost()
        {
            yield return Fixture();
            var first = new TouchState { touchId = 1, position = Center(A), phase = TouchPhase.Began };
            var second = new TouchState { touchId = 2, position = Center(B), phase = TouchPhase.Began };
            InputSystem.QueueStateEvent(touch, first);
            InputSystem.QueueStateEvent(touch, second);
            yield return null;
            Assert.That(Seq, Is.EqualTo(1));
            int id = State.HolderCarIds.Single();
            Assert.That(id == A || id == B, Is.True);
            yield return new WaitForSeconds(.3f);
            Assert.That(Seq, Is.EqualTo(1));
            first.phase = second.phase = TouchPhase.Ended;
            InputSystem.QueueStateEvent(touch, first);
            InputSystem.QueueStateEvent(touch, second);
            yield return null;
            yield return Drain();
            Assert.That(Seq, Is.EqualTo(1));
            yield return Click(Center(id));
            yield return null;
            Assert.That(Seq, Is.EqualTo(1));
            EndWatch();
        }

        [UnityTest]
        public IEnumerator K06_CooldownRejectsNewIdAndDoesNotReplayHeldPress()
        {
            yield return Fixture();
            yield return Pick(A);
            var point = Center(B);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point }.WithButton(MouseButton.Left));
            yield return null;
            Assert.That(Time.unscaledTimeAsDouble - accepted, Is.LessThan(.12));
            Assert.That(mouse.leftButton.isPressed, Is.True);
            yield return new WaitForSeconds(.35f);
            yield return WaitForInputWindow();
            Assert.That(Seq, Is.EqualTo(1));
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return null;
            yield return Drain();
            Assert.That(Seq, Is.EqualTo(1));
            CheckTargets(A);
            yield return Pick(B);
            yield return Drain();
            EndWatch();
        }

        [UnityTest]
        public IEnumerator K06_K07_BMoving_ConcurrentThenFQueuedDuringE()
        {
            yield return Fixture();
            yield return Pick(A);
            CheckTargets(A);
            yield return Pick(B, true);
            CheckTargets(A, B);
            Assert.That(Anchors[1].Find("Mark").GetComponent<MeshFilter>().sharedMesh.name, Is.EqualTo("Reserved"));
            // Lệnh được nhận ở cuối lát mô phỏng. Kiểm ngay lát kế.
            var originB = Car(B).position;
            yield return null;
            Assert.That(Car(B).position, Is.Not.EqualTo(originB));
            Assert.That(Moving(B), Is.True);
            yield return Pick(C);
            Assert.That(concurrentFrames, Is.GreaterThanOrEqualTo(2));
            Assert.That(Moving(B), Is.True);
            Assert.That(Parked(B), Is.False);
            CheckTargets(A, C, B);
            CheckSteps(3);
            yield return Pick(D);
            CheckTargets(A, C, B, D);
            yield return Pick(E);
            CheckTargets(A, C, E, B, D);
            // Lệnh được nhận ở cuối lát mô phỏng. Kiểm ngay lát kế.
            var originE = Car(E).position;
            yield return null;
            Assert.That(Car(E).position, Is.Not.EqualTo(originE));
            Assert.That(Moving(E), Is.True);
            Assert.That(Matches, Is.Zero);
            yield return Pick(F);
            Assert.That(Parked(E), Is.False);
            Assert.That(Reserved(F), Is.EqualTo(2));
            Assert.That(Field<IDictionary>(Bay, "reservations").Contains(F), Is.False);
            CheckTargets(A, C, E, B, D);
            yield return Until(() => Stage == "Matching", "A C E parked");
            foreach (int id in new[] { A, C, E })
                Assert.That(Vector3.Distance(Car(id).position, Anchors[Reserved(id)].position), Is.LessThan(.01f));
            Assert.That(Matches, Is.EqualTo(1));
            Assert.That(Parked(F), Is.False);
            yield return Until(() => Stage == "Compacting", "B D compact");
            Assert.That(Cars.Contains(A) || Cars.Contains(C) || Cars.Contains(E), Is.False);
            Assert.That(Parked(F), Is.False);
            yield return Drain();
            CheckTargets(B, D, F);
            yield return Pick(G);
            yield return Drain();
            CheckFinish();
        }

        void CheckFinish()
        {
            CheckTargets(B, G, D, F);
            Assert.That(Seq, Is.EqualTo(7));
            Assert.That(Matches, Is.EqualTo(1));
            Assert.That(State.RemainingCarIds.Count, Is.EqualTo(5));
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { B, G, D, F }));
            Capture("after-G");
            EndWatch();
        }

        [UnityTest]
        public IEnumerator K07_SlowBParked_FAfterCompact_GInsertedBesideB()
        {
            yield return Fixture();
            yield return Move(A);
            yield return Move(B);
            CheckTargets(A, B);
            var blue = Car(B);
            Assert.That(Parked(B), Is.True);
            Capture("B-parked");
            Only("car_select", "car_park", "car_select", "car_park");
            yield return Move(C);
            CheckTargets(A, C, B);
            Assert.That(Car(B), Is.SameAs(blue));
            yield return Move(D);
            yield return Move(E);
            CheckTargets(B, D);
            Capture("after-compact");
            Only("car_select", "car_park", "car_select", "car_park", "car_select", "match_three");
            yield return Move(F);
            CheckTargets(B, D, F);
            yield return Move(G);
            CheckFinish();
        }

        [UnityTest]
        public IEnumerator K08_SevenOutstandingRejectEighthWithoutLosingNextGroup()
        {
            yield return Fixture();
            foreach (int id in new[] { A, B, C, D, E, F, G }) yield return Pick(id);
            Assert.That(Pending, Is.EqualTo(7));
            Assert.That(Reserved(F), Is.EqualTo(3));
            Assert.That(Reserved(G), Is.EqualTo(1));
            Assert.That(MoveResolver.TryApplyMove(Level, State, H).Valid, Is.True);
            yield return new WaitForSeconds(.2f);
            // Loại trừ cooldown khi kiểm tra trần bảy lệnh.
            yield return PaceBurst();
            Assert.That(Time.unscaledTimeAsDouble - accepted, Is.GreaterThan(.12));
            Assert.That(Pending, Is.EqualTo(7));
            yield return Click(Center(H));
            Assert.That(Seq, Is.EqualTo(7));
            Assert.That(Reserved(H), Is.EqualTo(-1));
            yield return Drain();
            CheckFinish();
            yield return Move(H);
            Assert.That(Seq, Is.EqualTo(8));
        }

        [UnityTest]
        public IEnumerator K08_CorridorShorterFollowerWaitsAndEntersInOrder()
        {
            yield return Fixture(NarrowBoard());
            float readyRatio = CheckLitEnds(B);
            yield return Pick(A);
            yield return Pick(B, true);
            yield return Until(() => Waiting(B), "shorter follower waits");
            Assert.That(Field<bool>(Cars[B], "emitting"), Is.False);
            Assert.That(CheckLitEnds(B), Is.GreaterThan(readyRatio), "Rear brake lights while waiting");
            Assert.That(Car(B).GetComponent<BoxCollider>().enabled, Is.False);
            Capture("K08-braking");
            Assert.That(Parked(B), Is.False);
            while (Presented == 0 && !Parked(B))
            {
                if (Time.unscaledTimeAsDouble - accepted > 30) Assert.Fail("corridor stalled");
                yield return null;
            }
            Assert.That(Presented, Is.GreaterThanOrEqualTo(1));
            yield return Drain();
            CheckTargets(A, B);
            EndWatch();
        }

        [UnityTest]
        public IEnumerator K04_K08_SeventhMatchAcceptsNextBeforePresentation()
        {
            var file = Resources.Load<TextAsset>("Levels/level_03");
            LoadFixture(LevelValidator.Parse(file.name, file.text));
            yield return null;
            Watch();
            foreach (int id in Wins[2].Take(6)) yield return Move(id);
            yield return Pick(8);
            CheckTargets(0, 5, 8, 1, 4, 2, 3);
            CheckSteps(7);
            Assert.That(storage.Writes, Is.Zero);
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
            yield return Pick(7, true);
            Assert.That(Presented, Is.EqualTo(6));
            Assert.That(Reserved(7), Is.EqualTo(3));
            yield return Drain();
            CheckTargets(1, 4, 2, 7, 3);
            Assert.That(Matches, Is.EqualTo(1));
            EndWatch();
        }

        [UnityTest]
        public IEnumerator K08_NewlyUnblockedCarCanFollowBeforeFirstParks()
        {
            var file = Resources.Load<TextAsset>("Levels/level_02");
            LoadFixture(LevelValidator.Parse(file.name, file.text));
            yield return null;
            Watch();
            accepted = double.NegativeInfinity;
            yield return Click(Center(7));
            Assert.That(Seq, Is.Zero);
            Assert.That(Reserved(7), Is.EqualTo(-1));
            yield return Pick(5);
            yield return Pick(7, true);
            Assert.That(Presented, Is.Zero);
            yield return Drain();
            CheckTargets(5, 7);
            EndWatch();
        }

        [UnityTest]
        public IEnumerator K08_CommandWhileCompactingUsesNextGroup()
        {
            yield return Fixture();
            foreach (int id in new[] { A, B, C, D, E }) yield return Pick(id);
            var point = Center(F);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            yield return Until(() => Stage == "Compacting", "command during compact");
            // Gửi ở frame đầu thấy dồn, kiểm thời điểm nhận lệnh ngay sau lần cập nhật input.
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point }.WithButton(MouseButton.Left));
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = point });
            Assert.That(Stage, Is.EqualTo("Compacting"));
            Assert.That(Seq, Is.EqualTo(6));
            Assert.That(Reserved(F), Is.EqualTo(2));
            Assert.That(State.HolderCarIds, Is.EqualTo(new[] { B, D, F }));
            Capture("F-during-compact");
            yield return Drain();
            CheckTargets(B, D, F);
            Assert.That(Matches, Is.EqualTo(1));
            EndWatch();
        }

        IEnumerator CancelAndVerify(string moment)
        {
            Capture($"cancel-{moment}");
            Debug.Log($"Q1 restart {moment} stage={Stage} outstanding={Pending}");
            Assert.That(Pending, Is.Positive);
            EndWatch();
            int count = results.Count;
            yield return Press("restart");
            CheckFresh(1, 1);
            yield return new WaitForSeconds(12f);
            Assert.That(results.Count, Is.EqualTo(count));
            CheckFresh(1, 1);
            yield return Move(A);
        }

        [UnityTest]
        public IEnumerator K09_RestartWhileWaiting()
        {
            yield return Fixture(NarrowBoard());
            yield return Pick(A);
            yield return Pick(B, true);
            yield return Until(() => Waiting(B), "waiting before cancel");
            yield return CancelAndVerify("wait");
        }

        [UnityTest]
        public IEnumerator K09_RestartAfterRetargetWithBothCarsInFlight()
        {
            yield return Fixture();
            yield return Pick(A);
            yield return Pick(B, true);
            yield return Pick(C);
            CheckTargets(A, C, B);
            Assert.That(Moving(B), Is.True);
            yield return CancelAndVerify("retarget");
        }

        [UnityTest]
        public IEnumerator K09_RestartDuringCompactWithQueuedGroup()
        {
            yield return Fixture();
            foreach (int id in new[] { A, B, C, D, E, F }) yield return Pick(id);
            yield return Until(() => Stage == "Compacting", "cancel during compact");
            yield return CancelAndVerify("compact");
        }

        [UnityTest]
        public IEnumerator K09_RestartBetweenTerminalLossAndPanel()
        {
            var file = Resources.Load<TextAsset>("Levels/level_03");
            LoadFixture(LevelValidator.Parse(file.name, file.text));
            yield return null;
            foreach (int id in Losses[0].Take(6)) yield return Move(id);
            yield return Click(Center(7), paced: true);
            Assert.That(State.LoseReason, Is.EqualTo(LoseReason.HolderFull));
            Assert.That(Pending, Is.EqualTo(1));
            Assert.That(panel.activeSelf, Is.False);
            Capture("before-result");
            yield return Press("restart");
            yield return new WaitForSeconds(3f);
            Assert.That(results.Count, Is.Zero);
            CheckFresh(1, 1);
        }

        [UnityTest]
        public IEnumerator K09_UnloadCancelsAndReturnsToStart()
        {
            yield return Fixture();
            yield return Pick(A);
            yield return Pick(B, true);
            EndWatch();
            int generation = Session;
            // OnDisable là điểm hủy khi scene bị tháo. Dùng cùng instance để kiểm tra phiên.
            var behaviour = (Behaviour)controller;
            behaviour.enabled = false;
            Assert.That(Session, Is.GreaterThan(generation));
            Assert.That(Pending, Is.Zero);
            Assert.That(Cars.Count, Is.Zero);
            yield return null;
            behaviour.enabled = true;
            yield return new WaitForSeconds(8);
            Assert.That(Phase, Is.EqualTo("Start"));
            Assert.That(results.Count, Is.Zero);
            yield return Click(ButtonCenter("play"));
            yield return Until(() => Phase == "Lobby", "return from Start");
            CheckLobby(0, 6);
            yield return Choose(1);
            CheckFresh(1, 6);
            yield return Click(Center(2));
            Assert.That(Pending, Is.Positive);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            Assert.That(controller == null, Is.True);
            controller = GameObject.Find("Board").GetComponent("GameController");
            InstallStorage(storage);
            hud = Field<Component>(controller, "hud");
            yield return new WaitForSeconds(2f);
            Assert.That(Phase, Is.EqualTo("Start"));
            Assert.That(Field<GameObject>(hud, "resultPanel").activeSelf, Is.False);
            Assert.That(Pending, Is.Zero);
        }
    }
}
#endif
