#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        [UnityTest]
        public IEnumerator Inspector_MotionAndBoardAreAppliedAtRestart()
        {
            manualUs = TestTimeUs();
            manualTime = true;
            using var settings = new SerializedObject(controller);
            using var view = new SerializedObject(Board);
            using var fit = new SerializedObject(camera.GetComponent("BoardCameraFit"));
            float size = camera.orthographicSize;
            float DashWidth() => Bay.transform.Find("LaneMark").GetComponent<MeshFilter>().sharedMesh.bounds.size.x;
            float width = DashWidth();
            Assert.That(settings.FindProperty("moveSpeed").intValue, Is.EqualTo(7));
            Assert.That(settings.FindProperty("matchDelayMs").intValue, Is.EqualTo(100));
            Assert.That(settings.FindProperty("matchDurationMs").intValue, Is.EqualTo(380));
            Assert.That(view.FindProperty("slideSpeed").intValue, Is.EqualTo(6));
            Assert.That(view.FindProperty("carEffects.idleAmplitude").floatValue, Is.EqualTo(.004f));
            Assert.That(view.FindProperty("bayStyle.tileGap").floatValue, Is.EqualTo(.024f));

            void Configure(bool custom)
            {
                settings.Update();
                settings.FindProperty("moveSpeed").intValue = custom ? 5 : 7;
                settings.FindProperty("matchDelayMs").intValue = custom ? 150 : 100;
                settings.FindProperty("matchDurationMs").intValue = custom ? 500 : 380;
                settings.FindProperty("pressInterval").floatValue = custom ? .18f : .12f;
                settings.ApplyModifiedPropertiesWithoutUndo();
                view.Update();
                view.FindProperty("slideSpeed").intValue = custom ? 4 : 6;
                view.FindProperty("bayStyle.dashLength").floatValue = custom ? .6f : .42f;
                view.FindProperty("carEffects.runningTail").floatValue = custom ? .5f : .2f;
                view.ApplyModifiedPropertiesWithoutUndo();
                fit.Update();
                fit.FindProperty("extraPadding").floatValue = custom ? .5f : 0f;
                fit.ApplyModifiedPropertiesWithoutUndo();
            }

            long normal;
            try
            {
                yield return AcceptAt(0, 0);
                Configure(true);
                yield return null;
                Advance(3000000);
                normal = Times("Parked").Single();
                Assert.That(Field<int>(Bay, "slideSpeed"), Is.EqualTo(6));
                Assert.That(camera.orthographicSize, Is.GreaterThan(size));
                yield return Press("restart");
                Assert.That(Field<int>(Bay, "slideSpeed"), Is.EqualTo(4));
                Assert.That(DashWidth() - width, Is.EqualTo(.18f).Within(.0001f));
                Advance(300000);
                var lamp = Field<MeshRenderer>(Cars[0], "tailLeft");
                var tint = new MaterialPropertyBlock();
                lamp.GetPropertyBlock(tint);
                Assert.That(tint.GetVector("_EmissionColor").x,
                    Is.EqualTo(.5f * lamp.sharedMaterial.GetColor("_EmissionColor").r).Within(.0001f));
                yield return AcceptAt(0, 0);
                Advance(179999);
                yield return Click(Center(1));
                Assert.That(Seq, Is.EqualTo(1));
                yield return AcceptAt(1, 180000);
                yield return AcceptAt(2, 360000);
                ToUs(6000000);
                Assert.That(Times("Parked").First(), Is.EqualTo(System.Math.Round(normal * 7d / 1000000) * 200000));
                Assert.That(Times("Matching").Single() - Times("Parked").Last(), Is.EqualTo(150000));
                Assert.That(Matches, Is.EqualTo(1));
                Assert.That(Settled, Is.True);
                Debug.Log($"Inspector motion us normal={normal} custom={Times("Parked").First()}");
            }
            finally { Configure(false); }
            yield return Press("restart");
            Assert.That(DashWidth(), Is.EqualTo(width));
            yield return AcceptAt(0, 0);
            Advance(3000000);
            Assert.That(Times("Parked").Single(), Is.EqualTo(normal));
        }
    }
}
#endif
