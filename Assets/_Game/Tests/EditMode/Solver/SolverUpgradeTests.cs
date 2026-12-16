using System;
using System.IO;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Editor.Solver;
using CarMatch.Solver;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Solver
{
    public class SolverUpgradeTests
    {
        private const string Root = "Assets/_Game/Resources/";
        private static readonly SearchOptions Budget = new SearchOptions(100000, 5000);

        [Test]
        public void T16_SameSixMovesAllowMatchOrHolderFullOnSeventh()
        {
            var level = LevelRepository.LoadAll().Levels.Single(l => l.Id == "level_06");
            var state = PuzzleRules.CreateInitialState(level);
            for (int id = 0; id < 6; id++)
            {
                var move = MoveResolver.TryApplyMove(level, state, id);
                Assert.That(move.Valid, Is.True);
                state = move.ResultingState;
            }
            var match = MoveResolver.TryApplyMove(level, state, 8);
            var full = MoveResolver.TryApplyMove(level, state, 6);
            Assert.That(state.HolderCarIds, Is.EqualTo(new[] { 0, 4, 1, 5, 2, 3 }));
            Assert.That(match.Valid && full.Valid, Is.True);
            Assert.That(match.HolderAfterInsert.Count, Is.EqualTo(7));
            Assert.That(match.MatchedCarIds, Is.EqualTo(new[] { 0, 4, 8 }));
            Assert.That(match.ResultingState.HolderCarIds, Is.EqualTo(new[] { 1, 5, 2, 3 }));
            Assert.That(match.Status, Is.EqualTo(GameStatus.Playing));
            Assert.That(full.Status, Is.EqualTo(GameStatus.Lose));
            Assert.That(full.LoseReason, Is.EqualTo(LoseReason.HolderFull));
            Assert.That(full.ResultingState.HolderCarIds, Is.EqualTo(new[] { 0, 4, 1, 5, 2, 6, 3 }));
            Assert.That(full.ResultingState.RemainingCarIds.Count, Is.EqualTo(11));
            Assert.That(MoveResolver.TryApplyMove(level, full.ResultingState, 8).Failure, Is.EqualTo(MoveFailure.GameOver));
            var win = new[] { 0, 1, 2, 3, 4, 5, 8, 6, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17 };
            Assert.That(SolverMenu.CheckReplay(level, win, 6, issue => Assert.Fail(issue)), Is.Null);
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void T21_SeventhInMemoryUsesItsOwnRules(bool traffic, bool defaults)
        {
            var sources = Directory.GetFiles(Root + "Levels", "*.json")
                .ToDictionary(Path.GetFileNameWithoutExtension, File.ReadAllText);
            sources.Add("00_qa", @"{""schemaVersion"":1,""id"":""qa_seven"",""order"":7,""displayName"":""QA Seven"",
                ""width"":3,""height"":3,""holderCapacity"":7,""walls"":[],""exits"":[{""x"":1,""y"":0}],""cars"":[
                {""id"":42,""color"":""Green"",""x"":0,""y"":2},{""id"":7,""color"":""Green"",""x"":1,""y"":2},
                {""id"":81,""color"":""Green"",""x"":2,""y"":2}]}");
            var loaded = LevelRepository.LoadFromJson(sources);
            Assert.That(loaded.Success, Is.True, string.Join("\n", loaded.Errors));
            Assert.That(loaded.Levels.Count, Is.EqualTo(7));
            var level = loaded.Levels.Last();
            Assert.That(level.Id, Is.EqualTo("qa_seven"));

            string stars = File.ReadAllText(Root + "Scoring/Stars.json");
            string lanes = File.ReadAllText(Root + "Scoring/Traffic.json");
            if (!defaults)
                stars = stars.Insert(stars.IndexOf('[') + 1,
                    @"{""levelId"":""qa_seven"",""threeStarCs"":1100,""twoStarCs"":1700},");
            if (traffic)
                lanes = lanes.Insert(lanes.IndexOf('[') + 1,
                    @"{""levelId"":""qa_seven"",""firstWarningMs"":1000,""warningMs"":500,""crossingMs"":900,
                       ""openAfterCrossingMs"":2000,""vehicle"":""Compact"",""direction"":""LeftToRight""},");
            var catalog = LevelRulesCatalog.Parse(stars, lanes, loaded.Levels.Select(l => l.Id));
            var rules = catalog.For(level.Id);
            Assert.That(rules.UsesDefault, Is.EqualTo(defaults));
            int three = defaults ? 3000 : 1100, two = defaults ? 5000 : 1700;
            Assert.That(new[] { three, three + 1, two, two + 1 }.Select(cs =>
                TimeStarPolicy.Calculate(GameStatus.Win, cs, rules.ThreeStarCs, rules.TwoStarCs)),
                Is.EqualTo(new[] { 3, 2, 2, 1 }));
            Assert.That(rules.Traffic != null, Is.EqualTo(traffic));
            if (traffic)
            {
                var t = rules.Traffic;
                Assert.That(new[] { t.FirstWarningMs, t.WarningMs, t.CrossingMs, t.OpenAfterCrossingMs },
                    Is.EqualTo(new[] { 1000, 500, 900, 2000 }));
            }
            Assert.That(catalog.For("level_06").Traffic.FirstWarningMs, Is.EqualTo(5000));
            var result = PuzzleSolver.Solve(level, PuzzleRules.CreateInitialState(level), Budget);
            Assert.That(result.Status, Is.EqualTo(SolverStatus.Solvable));
            Assert.That(result.SolutionCarIds, Is.EquivalentTo(new[] { 42, 7, 81 }));
            Assert.That(SolverMenu.CheckReplay(level, result.SolutionCarIds, 2, issue => Assert.Fail(issue)), Is.Null);
            Assert.That(SolverMenu.CheckReplay(level, new[] { 42, 7, 81 }, 2, issue => Assert.Fail(issue)), Is.Null);
            Assert.That(LevelRepository.LoadAll().Levels.Count, Is.EqualTo(6));
        }

        [TestCase("Stars", "2800", "2801")]
        [TestCase("Traffic", "5000", "5001")]
        [TestCase("Traffic", "level_06", "level_01")]
        [TestCase("Traffic", "Compact", "Unknown")]
        public void T21_DiskChangesBlockStaleReplayAndExport(string table, string before, string after)
        {
            string root = Path.Combine(Path.GetTempPath(), "Solver-" + Guid.NewGuid().ToString("N"));
            string levels = Path.Combine(root, "Levels");
            try
            {
                foreach (string folder in new[] { "Levels", "Scoring" })
                {
                    string target = Directory.CreateDirectory(Path.Combine(root, folder)).FullName;
                    foreach (string path in Directory.GetFiles(Root + folder, "*.json"))
                        File.Copy(path, Path.Combine(target, Path.GetFileName(path)));
                }
                var catalog = new DashboardCatalog(levels);
                var row = catalog.Rows.Single(r => r.Level.Id == "level_06");
                catalog.Start(Budget, row);
                catalog.Advance();
                var solution = catalog.PrepareReplay(row);
                Assert.That(solution.Rules.ThreeStarCs, Is.EqualTo(2800));
                Assert.That(solution.Rules.Traffic.FirstWarningMs, Is.EqualTo(5000));
                Assert.That(solution.ConfigSha256.Length, Is.EqualTo(64));
                var other = catalog.Rows.Single(r => r.Level.Id == "level_05");
                string pathToEdit = Path.Combine(root, "Scoring", table + ".json");
                var stamp = File.GetLastWriteTimeUtc(pathToEdit);
                File.WriteAllText(pathToEdit, File.ReadAllText(pathToEdit).Replace(before, after));
                File.SetLastWriteTimeUtc(pathToEdit, stamp);
                Assert.Throws<InvalidOperationException>(() => catalog.PrepareReplay(row));
                Assert.That(catalog.Stale, Is.True);
                Assert.Throws<InvalidOperationException>(() => catalog.Export(Path.Combine(root, "stale.csv")));

                var refreshed = new DashboardCatalog(levels);
                var updated = refreshed.Rows.Single(r => r.Level.Id == "level_06");
                if (after == "Unknown")
                {
                    Assert.That(refreshed.RulesError, Does.Contain("Traffic").And.Contain("level_06"));
                    refreshed.Start(Budget, updated);
                    refreshed.Advance();
                    Assert.Throws<InvalidDataException>(() => refreshed.PrepareReplay(updated));
                    return;
                }
                Assert.That(refreshed.RulesError, Is.Null);
                Assert.That(updated.ConfigSha256, Is.Not.EqualTo(solution.ConfigSha256));
                Assert.That(refreshed.Rows.Single(r => r.Level.Id == "level_05").ConfigSha256,
                    Is.EqualTo(other.ConfigSha256));
            }
            finally
            {
                if (Directory.Exists(root))
                    Directory.Delete(root, true);
            }
        }
    }
}
