using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Domain;
using CarMatch.Editor.Solver;
using CarMatch.Solver;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Solver
{
    public class ReplaySessionTests
    {
        // Mô phỏng đúng điểm nối v1.2. Test tự tách thời điểm nhận lệnh, dừng hình và hết cooldown.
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
            private LevelDefinition level;

            public void BeginDemo(LevelDefinition value)
            {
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

        private void Prepare(int order = 3)
        {
            var catalog = new DashboardCatalog("Assets/_Game/Resources/Levels");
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
        public void G15_EveryMoveWaitsForSettlementAndCooldown(int order, int count, float speed)
        {
            Prepare(order);
            replay.Restart();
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
        public void G16_InvalidRequestNeverStartsGame(string change)
        {
            Prepare();
            if (change == "id") data.ids[1] = 999;
            if (change == "rules") data.rules = "unknown";
            if (change == "hash") data.sha256 = "stale";
            if (change == "level") data.levelId = "other";
            if (change == "peak") data.peak++;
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
        public void G16_MissingRuntimeApiFailsBeforePlay()
        {
            Assert.Throws<MissingMethodException>(() => new DemoController(typeof(object), null));
            Assert.DoesNotThrow(() => new DemoController(typeof(Game), null));
        }
    }
}
