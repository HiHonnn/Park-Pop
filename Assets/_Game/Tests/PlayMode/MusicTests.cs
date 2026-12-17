#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarMatch.Tests.PlayMode
{
    public partial class GameplayTests
    {
        AudioSource Music => Field<AudioSource>(AudioService, "music");
        int Starts => Property<int>(AudioService, "MusicStarts");

        IEnumerator ListenAt(float expected)
        {
            yield return new WaitForSecondsRealtime(.55f);
            Assert.That(Field<float>(AudioService, "target"), Is.EqualTo(expected).Within(.0001f));
            Assert.That(Music.volume, Is.EqualTo(expected).Within(.0001f));
            Assert.That(Starts, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Music_OneLoopFocusToggleTrafficAndResults()
        {
            var source = Music;
            Assert.That(source.loop && !source.playOnAwake && source.spatialBlend == 0, Is.True);
            Assert.That(source.clip.name, Is.EqualTo("bgm_main"));
            Assert.That(controller.GetComponents<AudioSource>(), Has.Length.EqualTo(3));
            yield return ListenAt(.12f);
            float peak = 0;
            var samples = new float[2048];
            for (int frame = 0; frame < 30; frame++)
            {
                yield return null;
                AudioListener.GetOutputData(samples, 0);
                foreach (float sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
            }
            Debug.Log($"Music probe Editor peak={peak} cursor={source.timeSamples} playing={source.isPlaying}");
            // Đo cửa sổ PCM đầu ra khi kích hoạt dày. Dùng cùng đường phát của game.
            // Không dùng kết quả này để suy ra chất lượng âm thanh trên trình duyệt.
            var play = AudioService.GetType().GetMethod("Play", Private);
            void Cue(string name) => play.Invoke(AudioService, new[] { System.Enum.Parse(play.GetParameters()[0].ParameterType, name) });
            peak = 0;
            double start = Time.realtimeSinceStartupAsDouble;
            int n = 0, observations = 0;
            while (Time.realtimeSinceStartupAsDouble - start < 3.5)
            {
                if (n < 18 && Time.realtimeSinceStartupAsDouble - start >= n * .12)
                {
                    Cue("CarSelect");
                    if (n % 3 == 2) Cue("MatchThree");
                    else Cue("CarPark");
                    if (n == 2) Cue("TrafficWarning");
                    if (n == 6) Cue("TrafficPass");
                    if (n == 17) Cue("LevelWin");
                    n++;
                }
                yield return null;
                for (int ch = 0; ch < 2; ch++)
                {
                    AudioListener.GetOutputData(samples, ch);
                    foreach (float sample in samples) peak = Mathf.Max(peak, Mathf.Abs(sample));
                    observations++;
                }
            }
            Debug.Log($"Mix probe Editor peak={peak} windows={observations} selections={n}");
            Assert.That(n, Is.EqualTo(18));
            Assert.That(peak, Is.LessThan(1f));
            cues.Clear();
            yield return Press("restart");
            yield return Replay(Wins[0], true, 2, 6);
            yield return ListenAt(.06f);
            yield return Press("next");
            yield return ListenAt(.12f);
            yield return Click(ButtonCenter("back"));
            yield return Press("leave");
            yield return ListenAt(.20f);
            InvokeController("OnApplicationFocus", false);
            InvokeController("OnApplicationPause", true);
            InvokeController("OnApplicationFocus", true);
            Assert.That(Field<bool>(AudioService, "paused"), Is.True);
            Assert.That(source.isPlaying, Is.False);
            int cursor = source.timeSamples;
            yield return new WaitForSecondsRealtime(.12f);
            Assert.That(source.timeSamples, Is.EqualTo(cursor));
            InvokeController("OnApplicationPause", false);
            yield return new WaitForSecondsRealtime(.12f);
            Debug.Log($"Music resume cursor={cursor} -> {source.timeSamples}");
            if (cursor > 0) Assert.That(source.timeSamples, Is.GreaterThan(cursor));
            Assert.That(Field<bool>(AudioService, "paused"), Is.False);
            yield return Click(ButtonCenter("sound"));
            Assert.That(Field<bool>(AudioService, "paused"), Is.True);
            yield return Click(ButtonCenter("sound"));
            Assert.That(Field<bool>(AudioService, "paused"), Is.False);
            yield return StartSix();
            yield return AcceptAt(0, 0);
            ToUs(5000000);
            yield return ListenAt(.07f);
            ToUs(7000000);
            yield return ListenAt(.07f);
            ToUs(9000000);
            yield return ListenAt(.12f);
            Assert.That(Music, Is.SameAs(source));
            yield return Press("restart");
            foreach (int id in Losses[3])
            {
                yield return AcceptAt(id, ActiveUs);
                Advance(2000000);
            }
            Assert.That(Phase, Is.EqualTo("Lose"));
            yield return ListenAt(.06f);
            yield return Press("resultLobby");
            yield return Choose(1);
            yield return ListenAt(.12f);
            using var config = new UnityEditor.SerializedObject(controller);
            config.FindProperty("sfx.mix.gameplay").floatValue = .16f;
            config.ApplyModifiedPropertiesWithoutUndo();
            yield return ListenAt(.16f);
            config.Update();
            config.FindProperty("sfx.mix.gameplay").floatValue = .12f;
            config.ApplyModifiedPropertiesWithoutUndo();
            yield return ListenAt(.12f);
        }
    }
}
#endif
