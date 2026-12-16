#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator G06_ShakeIsPausedAndCancelledOnLeave()
        {
            var text = Resources.Load<TextAsset>("Levels/level_02").text;
            var data = WithFirstBoard(text);
            Assert.That(data.Success, Is.True);
            yield return ReloadProgress(data);
            yield return Choose(1);
            yield return Move(0);
            yield return Move(3);
            int session = Session;
            var visual = Field<Transform>(Cars[7], "visualRoot");
            for (int i = 0; i < 2; i++)
            {
                yield return Click(Center(7), paced: true);
                yield return Click(ButtonCenter("back"));
                Assert.That(Phase, Is.EqualTo("ConfirmExit"));
                Assert.That(Field<int>(controller, "shakes"), Is.Positive);
                var position = visual.localPosition;
                yield return new WaitForSeconds(.5f);
                Assert.That(visual.localPosition, Is.EqualTo(position));
                Assert.That(Field<int>(controller, "shakes"), Is.Positive);
                CheckSteps(2);
                if (i == 0)
                {
                    yield return Click(ButtonCenter("resume"));
                    yield return Until(() => Field<int>(controller, "shakes") == 0, "G06 resume shake");
                    Assert.That(Session, Is.EqualTo(session));
                    CheckSteps(2);
                }
            }
            yield return Press("leave");
            CheckLobby(0, 6);
            yield return Choose(1);
            yield return new WaitForSeconds(.5f);
            Assert.That(Field<int>(controller, "shakes"), Is.Zero);
            Assert.That(visual == null, Is.True);
            Assert.That(storage.Writes, Is.Zero);
            CheckFresh(1, 6);
        }

        [UnityTest] public IEnumerator G06_Driving() => ExitDuring("Driving");
        [UnityTest] public IEnumerator G06_Waiting() => ExitDuring("Waiting");
        [UnityTest] public IEnumerator G06_Retarget() => ExitDuring("Retarget");
        [UnityTest] public IEnumerator G06_Shifting() => ExitDuring("Shifting");
        [UnityTest] public IEnumerator G06_Matching() => ExitDuring("Matching");
        [UnityTest] public IEnumerator G06_Compacting() => ExitDuring("Compacting");

        bool AtMoment(string moment)
        {
            switch (moment)
            {
                case "Waiting": return Waiting(B);
                case "Retarget": return Moving(B) && Reserved(B) == 2 && Reserved(C) == 1;
                default: return Stage == moment;
            }
        }

        IEnumerator ReachMoment(string moment)
        {
            accepted = double.NegativeInfinity;
            if (moment == "Shifting")
            {
                yield return Move(A);
                yield return Move(B);
                // B đã đỗ ở ô 2. Ngay khi nhận C, B phải dịch sang ô 3.
                yield return Click(Center(C), paced: true);
                CheckSteps(3);
                CheckTargets(A, C, B);
            }
            else
            {
                yield return Pick(A);
                if (moment != "Driving") yield return Pick(B);
                if (moment == "Retarget" || moment == "Matching" || moment == "Compacting")
                    yield return Pick(C);
                if (moment == "Matching" || moment == "Compacting")
                {
                    yield return Pick(D);
                    yield return Pick(E);
                }
            }
            yield return Until(() => AtMoment(moment), "G06 " + moment);
        }

        IEnumerator FreezeAndCheck(string moment)
        {
            int session = Session;
            var state = State;
            int steps = Seq;
            yield return Click(ButtonCenter("back"));
            Assert.That(Phase, Is.EqualTo("ConfirmExit"));
            Assert.That(AtMoment(moment), Is.True, "missed " + moment + " at confirmation");
            var ids = Cars.Keys.Cast<int>().ToArray();
            var positions = ids.Select(id => Car(id).position).ToArray();
            var slots = ids.Select(Reserved).ToArray();
            int presented = Presented, pending = Pending, matches = Matches;
            long active = ActiveUs;
            long time = Field<long>(controller, "stageUs");
            Capture("G06-paused-" + moment);
            // F vẫn ở đầu sân, ngoài hai nút trong hộp xác nhận.
            yield return Click(Center(F));
            yield return new WaitForSeconds(.55f);
            Assert.That(Phase, Is.EqualTo("ConfirmExit"));
            Assert.That(Session, Is.EqualTo(session));
            Assert.That(State, Is.SameAs(state));
            CheckSteps(steps);
            Assert.That(Presented, Is.EqualTo(presented));
            Assert.That(Pending, Is.EqualTo(pending));
            Assert.That(Matches, Is.EqualTo(matches));
            Assert.That(ActiveUs, Is.EqualTo(active));
            Assert.That(Field<long>(controller, "stageUs"), Is.EqualTo(time));
            Assert.That(Cars.Keys, Is.EquivalentTo(ids));
            Assert.That(ids.Select(id => Car(id).position), Is.EqualTo(positions));
            Assert.That(ids.Select(Reserved), Is.EqualTo(slots));
        }

        IEnumerator ExitDuring(string moment)
        {
            // Lấy mẫu dày hơn cho pha dịch một ô. Vẫn đo nhấn theo thời gian unscaled.
            if (moment == "Shifting") Time.captureDeltaTime = 1f / 60;
            var data = WithFirstBoard(moment == "Waiting" ? NarrowBoard() : LongBoard);
            Assert.That(data.Success, Is.True, string.Join(", ", data.Errors));
            yield return ReloadProgress(data);
            yield return Choose(1);
            yield return ReachMoment(moment);
            int session = Session;
            var state = State;
            int steps = Seq;
            yield return FreezeAndCheck(moment);
            yield return Click(ButtonCenter("resume"));
            Assert.That(Session, Is.EqualTo(session));
            Assert.That(Phase, Is.EqualTo("Playing"));
            CheckSteps(steps);
            yield return Drain();
            CheckView(state);

            // Dựng lại cùng tình huống, lần này xác nhận bỏ lượt.
            yield return Press("restart");
            yield return ReachMoment(moment);
            yield return FreezeAndCheck(moment);
            var oldCars = Cars.Keys.Cast<int>().Select(Car).ToArray();
            yield return Press("leave");
            CheckLobby(0, 6);
            Assert.That(oldCars.All(t => !t), Is.True);
            Assert.That(Bay == null, Is.True);
            yield return Choose(1);
            CheckFresh(1, 6);
            yield return new WaitForSeconds(12f);
            CheckFresh(1, 6);
            Assert.That(storage.Writes, Is.Zero);
            Assert.That(results.Count, Is.Zero);
            yield return Move(A);
        }
    }
}
#endif
