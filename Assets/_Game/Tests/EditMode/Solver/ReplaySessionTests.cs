using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Editor.Solver;
using CarMatch.Solver;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Solver
{
    public class ReplaySessionTests
    {
        // Mô phỏng điểm nối v1.3. Tách thời điểm nhận lệnh, dừng hình và hết cooldown.
        private sealed class Game
        {
            public bool DemoReady { get; set; }
            public bool DemoSettled { get; set; }
            public int DemoStep { get; set; }
            public int DemoSession { get; set; }
            public PuzzleState DemoState { get; set; }
            internal readonly List<int> Received = new List<int>();
            internal int Highlight, Ends, Starts;
            internal bool Paused, Reject, Corrupt;
            internal float Speed;
            internal LevelRules Rules;
            private LevelDefinition level;

            public void BeginDemo(LevelDefinition value) => Start(value, null);
            public void BeginDemoWithRules(LevelDefinition value, LevelRules rules) => Start(value, rules);

            private void Start(LevelDefinition value, LevelRules rules)
            {
                Rules = rules;
                Starts++;
                DemoSession++;
                DemoStep = 0;
                Received.Clear();
                level = value;
                DemoState = PuzzleRules.CreateInitialState(level);
                DemoReady = DemoSettled = true;
            }

            public void SetDemoPlayback(bool paused, float speed)
            {
                Paused = paused;
                Speed = speed;
            }

            public void HighlightDemo(int id) => Highlight = id;
            public void EndDemo() => Ends++;

            public bool TryDemoMove(int id)
            {
                if (Paused || !DemoReady || !DemoSettled)
                    throw new InvalidOperationException("Chưa sẵn sàng.");
                if (Reject)
                    return false;
                var move = MoveResolver.TryApplyMove(level, DemoState, id);
                if (!move.Valid)
                    return false;
                DemoState = move.ResultingState;
                if (Corrupt)
                    DemoState = new PuzzleState(DemoState.RemainingCarIds, Array.Empty<int>(),
                        DemoState.Status, DemoState.LoseReason);
                DemoStep++;
                Received.Add(id);
                DemoReady = DemoSettled = false;
                return true;
            }
        }

        private Game game;
        private ReplaySession replay;
        private ReplayRequest data;

        private void Prepare(int order = 3, string directory = "Assets/_Game/Resources/Levels")
        {
            var catalog = new DashboardCatalog(directory);
            var row = catalog.Rows.Single(r => r.Level?.Id == $"level_{order:00}");
            catalog.Start(new SearchOptions(100000, 5000), row);
            catalog.Advance();
            data = ReplayRequest.From(catalog.PrepareReplay(row));
            game = new Game();
            replay = new ReplaySession(data, new DemoController(typeof(Game), game));
        }

        [TestCase(1, 6, 0.5f)]
        [TestCase(2, 9, 1f)]
        [TestCase(3, 12, 2f)]
        [TestCase(4, 18, 0.5f)]
        [TestCase(5, 24, 2f)]
        [TestCase(6, 18, 1f)]
        public void G15_EveryMoveWaitsForSettlementAndCooldown(int order, int count, float speed)
        {
            Prepare(order);
            replay.Restart();
            Assert.That(game.Rules, Is.Not.Null, replay.Error);
            Assert.That(game.Rules.Traffic != null, Is.EqualTo(order == 6));
            Assert.That(game.Paused, Is.True);
            Assert.That(replay.Step, Is.Zero);
            replay.SetSpeed(speed);
            Assert.That(game.Speed, Is.EqualTo(speed));
            replay.Play();
            for (int i = 0; i < count; i++)
            {
                Assert.That(game.Highlight, Is.EqualTo(data.ids[i]));
                game.DemoReady = true;
                replay.Tick();
                Assert.That(replay.Step, Is.EqualTo(i + 1));
                Assert.That(game.Highlight, Is.EqualTo(-1));
                replay.Tick();
                Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Playing));
                game.DemoSettled = true;
                replay.Tick();
                replay.Tick();
                Assert.That(replay.Step, Is.EqualTo(i + 1));
            }
            Assert.That(game.Received, Is.EqualTo(data.ids));
            Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Win));
            Assert.That(game.Paused, Is.True);
            Assert.That(game.Highlight, Is.EqualTo(-1));
            replay.Stop();
            replay.Stop();
            replay.Restart();
            replay.Play();
            replay.Tick();
            Assert.That(game.Starts, Is.EqualTo(1));
            Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Stopped));
            Assert.That(game.Ends, Is.EqualTo(1));
        }

        [Test]
        public void G15_PauseMidMoveNextFinishesOnlyThatMoveThenSelectsEight()
        {
            Prepare();
            replay.Restart();
            replay.Play();
            for (int i = 0; i < 5; i++)
            {
                replay.Tick();
                game.DemoSettled = game.DemoReady = true;
                replay.Tick();
            }
            replay.Tick();
            replay.Pause();
            replay.SetSpeed(2f);
            Assert.That(game.Paused, Is.True);
            replay.Tick();
            Assert.That(replay.Step, Is.EqualTo(6));
            replay.Next();
            replay.Tick();
            Assert.That(game.Paused, Is.False);
            game.DemoSettled = true;
            replay.Tick();
            Assert.That(game.Paused, Is.True);
            Assert.That(game.Highlight, Is.EqualTo(8));
            Assert.That(replay.Step, Is.EqualTo(6));
            replay.Next();
            replay.Tick();
            Assert.That(replay.Step, Is.EqualTo(6));
            game.DemoReady = true;
            replay.Tick();
            Assert.That(game.Received.Last(), Is.EqualTo(8));
            Assert.That(game.DemoState.HolderCarIds, Is.EqualTo(new[] { 1, 4, 2, 3 }));
            game.DemoSettled = game.DemoReady = true;
            replay.Tick();
            replay.Tick();
            Assert.That(replay.Step, Is.EqualTo(7));
            Assert.That(game.Paused, Is.True);
            replay.Restart();
            Assert.That(game.Ends, Is.EqualTo(1));
            Assert.That(game.Starts, Is.EqualTo(2));
            Assert.That(replay.Step, Is.Zero);
            Assert.That(game.Highlight, Is.Zero);
            Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Paused));
        }

        [TestCase("id")]
        [TestCase("rules")]
        [TestCase("hash")]
        [TestCase("level")]
        [TestCase("peak")]
        [TestCase("config")]
        [TestCase("missingConfig")]
        public void G16_InvalidRequestNeverStartsGame(string change)
        {
            Prepare();
            if (change == "id") data.ids[1] = 999;
            if (change == "rules") data.rules = "unknown";
            if (change == "hash") data.sha256 = "stale";
            if (change == "level") data.levelId = "other";
            if (change == "peak") data.peak++;
            if (change == "config") data.configSha256 = "changed";
            if (change == "missingConfig") data.configSha256 = "";
            replay.Restart();
            Assert.That(replay.Error, Does.Contain(data.levelId));
            if (change == "id")
                Assert.That(replay.Error, Does.Contain("Lượt 2, ID 999"));
            Assert.That(game.Starts, Is.Zero);
            Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Stopped));
        }

        [Test]
        public void G15_NextAtJustSettledBoundaryAcceptsOneNewCommand()
        {
            Prepare();
            replay.Restart();
            replay.Next();
            replay.Tick();
            game.DemoSettled = game.DemoReady = true;
            replay.Next();
            replay.Tick();
            game.DemoSettled = game.DemoReady = true;
            replay.Tick();
            replay.Tick();
            Assert.That(game.Received, Is.EqualTo(new[] { 0, 1 }));
            Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Paused));
        }

        [TestCase("reject")]
        [TestCase("state")]
        [TestCase("step")]
        [TestCase("session")]
        [TestCase("source")]
        public void G16_StopOnMismatchWithoutTouchingNewSession(string change)
        {
            Prepare();
            replay.Restart();
            game.Reject = change == "reject";
            game.Corrupt = change == "state";
            replay.Play();
            replay.Tick();
            if (change == "step") game.DemoStep++;
            if (change == "session") game.DemoSession++;
            if (change == "source") data.sha256 = "changed";
            replay.Tick(true);
            Assert.That(replay.Error, Does.Contain("level_03").And.Contain("Bước 1").And.Contain("ID 0"));
            Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Stopped));
            replay.Next();
            replay.Tick();
            replay.Stop();
            Assert.That(game.Ends, Is.EqualTo(change == "session" ? 0 : 1));
            Assert.That(game.Received.Count, Is.LessThanOrEqualTo(1));
        }

        [Test]
        public void T22_ReloadRestoresValidatedRules()
        {
            Prepare(6);
            var json = UnityEngine.JsonUtility.ToJson(data);
            var restored = UnityEngine.JsonUtility.FromJson<ReplayRequest>(json);
            Assert.That(restored.configSha256, Is.EqualTo(data.configSha256).And.Not.Empty);
            replay = new ReplaySession(restored, new DemoController(typeof(Game), game));
            replay.Restart();
            Assert.That(game.Rules.Traffic.FirstWarningMs, Is.EqualTo(5000));
            Assert.That(game.Rules.ThreeStarCs, Is.EqualTo(1800));
        }

        [TestCase(0.5f)]
        [TestCase(1f)]
        [TestCase(2f)]
        public void T22_NextKeepsSimulationRunningUntilSettlement(float speed)
        {
            Prepare(6);
            replay.Restart();
            replay.SetSpeed(speed);
            replay.Play();
            replay.Tick();
            replay.Pause();
            replay.Next();
            for (int i = 0; i < 10; i++)
                replay.Tick(true);
            Assert.That(game.Paused, Is.False);
            Assert.That(game.Speed, Is.EqualTo(speed));
            Assert.That(replay.Mode, Is.EqualTo(ReplayMode.SingleStep));
            game.DemoSettled = game.DemoReady = true;
            replay.Tick();
            replay.Tick();
            Assert.That(game.Received, Is.EqualTo(new[] { 0 }));
            Assert.That(game.Paused, Is.True);
        }

        [TestCase("draft")]
        [TestCase("before")]
        [TestCase("waiting")]
        [TestCase("restart")]
        [TestCase("removed")]
        public void T22_ReplayChecksExternalRulesEvenForNestedJson(string when)
        {
            string root = Path.Combine(Path.GetTempPath(), "Replay-" + Guid.NewGuid().ToString("N"));
            string levels = Path.Combine(root, "Levels");
            try
            {
                var nested = Directory.CreateDirectory(Path.Combine(levels, "Drafts"));
                File.Copy("Assets/_Game/Resources/Levels/level_06.json", Path.Combine(nested.FullName, "draft.json"));
                if (when == "draft")
                {
                    Prepare(6, levels);
                    replay.Restart();
                    Assert.That(game.Starts, Is.EqualTo(1), replay.Error);
                    Assert.That(game.Rules, Is.Null);
                    return;
                }
                string scoring = Directory.CreateDirectory(Path.Combine(root, "Scoring")).FullName;
                string stars = Path.Combine(scoring, "Stars.json");
                string traffic = Path.Combine(scoring, "Traffic.json");
                File.WriteAllText(stars, @"{""version"":2,""defaultThreeStarCs"":1100,""defaultTwoStarCs"":1700,""levels"":[]}");
                File.Copy("Assets/_Game/Resources/Scoring/Traffic.json", traffic);
                Prepare(6, levels);
                if (when != "before")
                {
                    replay.Restart();
                    Assert.That(game.Rules.ThreeStarCs, Is.EqualTo(1100));
                    Assert.That(game.Rules.Traffic.CrossingMs, Is.EqualTo(2000));
                    replay.Play();
                    replay.Tick();
                    replay.Pause();
                }
                if (when == "removed")
                    Directory.Delete(scoring, true);
                else if (when == "waiting")
                    File.WriteAllText(stars, File.ReadAllText(stars).Replace("1100", "1101"));
                else
                {
                    var original = File.ReadAllText(traffic);
                    var changed = original.Replace("\"crossingMs\": 2000", "\"crossingMs\": 2001");
                    Assert.That(changed, Is.Not.EqualTo(original));
                    File.WriteAllText(traffic, changed);
                }
                if (when == "waiting")
                    replay.Tick(true);
                else
                    replay.Restart();
                Assert.That(replay.Mode, Is.EqualTo(ReplayMode.Stopped));
                Assert.That(replay.Error, Does.Contain("level_06"));
                Assert.That(game.Starts, Is.EqualTo(when == "before" ? 0 : 1));
                Assert.That(game.Ends, Is.EqualTo(game.Starts));
            }
            finally
            {
                replay?.Stop();
                if (Directory.Exists(root))
                    Directory.Delete(root, true);
            }
        }

        [Test]
        public void G16_MissingRuntimeApiFailsBeforePlay()
        {
            Assert.Throws<MissingMethodException>(() => new DemoController(typeof(object), null));
            Assert.DoesNotThrow(() => new DemoController(typeof(Game), null));
        }
    }
}
