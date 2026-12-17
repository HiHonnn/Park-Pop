using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CarMatch.Tests.EditMode.Integration
{
    // Không tạo nguồn thật, không thay PlayerPrefs hoặc scene.
    public class SfxPlayerTests
    {
        const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        readonly List<string> events = new List<string>();
        static readonly string[] Names =
        {
            "ui_click", "car_select", "car_blocked", "car_park", "match_three", "traffic_warning",
            "traffic_pass", "level_win", "level_lose"
        };
        object service;
        Type cue;
        bool stored;

        object Call(string method, params object[] args) => service.GetType().GetMethod(method, Members).Invoke(service, args);
        void Play(string value) => Call("Play", Enum.Parse(cue, value));
        bool Enabled => (bool)service.GetType().GetProperty("Enabled", Members).GetValue(service);

        [SetUp]
        public void Prepare()
        {
            events.Clear();
            stored = true;
            Type player = Type.GetType("CarMatch.Presentation.SfxPlayer, Assembly-CSharp", true);
            service = Activator.CreateInstance(player, true);
            cue = player.GetMethod("Play", Members).GetParameters()[0].ParameterType;
            foreach (string name in Names)
            {
                int split = name.IndexOf('_');
                string field = name.Substring(0, split) + char.ToUpperInvariant(name[split + 1]) + name.Substring(split + 2);
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SFX/" + name + ".wav");
                Assert.That(clip, Is.Not.Null);
                player.GetField(field, Members).SetValue(service, clip);
            }
            Call("ConfigureTest", (Action<string>)events.Add, (Func<bool>)(() => stored),
                (Action<bool>)(value => stored = value), true);
        }

        [Test]
        public void U5_AllMappingsAreDistinctAndOrdered()
        {
            foreach (string name in new[] { "UiClick", "CarSelect", "CarBlocked", "CarPark",
                "MatchThree", "TrafficWarning", "TrafficPass", "LevelWin", "LevelLose" })
                Play(name);
            Assert.That(events, Is.EqualTo(Names));
        }

        [Test]
        public void U5_ModalAndFocusNeverCatchUp()
        {
            Call("SetSuspended", false, true);
            Play("UiClick");
            Play("TrafficPass");
            Call("SetSuspended", true, true);
            Play("UiClick");
            Play("LevelLose");
            Call("SetSuspended", true, false);
            Play("UiClick");
            Call("SetSuspended", false, false);
            Play("CarPark");
            Assert.That(events, Is.EqualTo(new[] { "ui_click", "car_park" }));
        }

        [Test]
        public void U5_MutePersistsAndUnmuteDoesNotReplay()
        {
            Call("Toggle");
            Assert.That(Enabled || stored, Is.False);
            Play("UiClick");
            Play("TrafficWarning");
            Play("LevelWin");
            Assert.That(events, Is.Empty);
            Call("Toggle");
            Assert.That(Enabled && stored, Is.True);
            Assert.That(events, Has.Count.LessThanOrEqualTo(1));
            Assert.That(events, Has.All.EqualTo("ui_click"));
            events.Clear();
            Play("CarSelect");
            Assert.That(events, Is.EqualTo(new[] { "car_select" }));
        }
    }
}
