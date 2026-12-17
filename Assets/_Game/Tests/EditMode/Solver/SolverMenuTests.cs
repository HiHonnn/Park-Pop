using System.Collections.Generic;
using System.Text.RegularExpressions;
using CarMatch.Data;
using CarMatch.Editor.Solver;
using CarMatch.Solver;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace CarMatch.Tests.EditMode.Solver
{
    public class SolverMenuTests
    {
        private static LevelLoadResult LoadLevels()
        {
            var loaded = LevelRepository.LoadAll();
            Assert.That(loaded.Success, Is.True, string.Join("\n", loaded.Errors));
            return loaded;
        }

        [Test]
        public void ValidateMenu_ReportsEachLoadedLevel()
        {
            foreach (var level in LoadLevels().Levels)
                LogAssert.Expect(LogType.Log, new Regex($@"^\[Validate\] {Regex.Escape(level.Id)} .*Order={level.Order} Cars={level.Cars.Count} Status="));

            Assert.That(EditorApplication.ExecuteMenuItem("Tools/Park & Pop/Solver/Validate All Levels"), Is.True);
        }

        [Test]
        public void U21_SolveMenu_ReportsVerifiedWinsAndSearchMetrics()
        {
            foreach (var level in LoadLevels().Levels)
            {
                LogAssert.Expect(LogType.Log, new Regex(
                    $@"^\[Solve\] {Regex.Escape(level.Id)} .*MaxStates=100000 TimeLimitMs=5000 Status=Solvable " +
                    @"SolutionCarIds=\[[0-9, ]+\] VisitedStates=\d+ CacheHits=\d+ PeakHolderUsage=\d+ " +
                    $@"ElapsedMs=\d+ .*Replay=Win Moves={level.Cars.Count}$"));
            }
            Assert.That(EditorApplication.ExecuteMenuItem("Tools/Park & Pop/Solver/Solve All Levels"), Is.True);
        }

        [Test]
        public void SolveLevels_ReportsEveryDataErrorWithItsSource()
        {
            var loaded = LevelRepository.LoadFromJson(new Dictionary<string, string>
            {
                ["broken-a"] = "{}",
                ["broken-b"] = "[]"
            });
            Assert.That(loaded.Success, Is.False);
            Assert.That(loaded.Errors.Count, Is.GreaterThanOrEqualTo(2));
            foreach (string error in loaded.Errors)
                LogAssert.Expect(LogType.Error, $"[Park & Pop] {error}");

            SolverMenu.SolveLevels(loaded, new SearchOptions(1, 5000));
        }

        [Test]
        public void U20_SolveLevels_ReportsLimitForEveryLevelAndContinues()
        {
            var loaded = LoadLevels();
            foreach (var level in loaded.Levels)
            {
                LogAssert.Expect(LogType.Warning, new Regex(
                    $@"^\[Solve\] {Regex.Escape(level.Id)} .*MaxStates=1 TimeLimitMs=5000 Status=LimitReached " +
                    @"SolutionCarIds=\[\] VisitedStates=1 CacheHits=0 PeakHolderUsage=0 "));
            }
            SolverMenu.SolveLevels(loaded, new SearchOptions(1, 5000));
        }

        [Test]
        public void U19_SolveLevels_ReportsInitialDeadlockAsUnsolvable()
        {
            const string json = @"{
                ""schemaVersion"":1, ""id"":""isolated"", ""order"":1, ""displayName"":""Test"",
                ""width"":5, ""height"":1, ""holderCapacity"":7,
                ""exits"":[{""x"":0,""y"":0}], ""walls"":[{""x"":1,""y"":0}],
                ""cars"":[{""id"":0,""color"":""Red"",""x"":2,""y"":0},
                          {""id"":1,""color"":""Red"",""x"":3,""y"":0},
                          {""id"":2,""color"":""Red"",""x"":4,""y"":0}]}";
            var loaded = LevelRepository.LoadFromJson(new Dictionary<string, string> { ["isolated"] = json });
            Assert.That(loaded.Success, Is.True, string.Join("\n", loaded.Errors));
            LogAssert.Expect(LogType.Warning, new Regex(
                @"^\[Solve\] isolated .*Status=Unsolvable SolutionCarIds=\[\] VisitedStates=0 "));
            SolverMenu.SolveLevels(loaded, new SearchOptions(1, 5000));
        }

        [Test]
        public void U21_ReplayDetectsInvalidMoveIncompleteSequenceAndIncorrectPeak()
        {
            var level = LoadLevels().Levels[0];
            var ids = new[] { 0, 1, 2, 3, 4, 5 };
            Assert.That(SolverMenu.CheckReplay(level, new[] { 0, 0 }, 2), Does.Contain("AlreadyRemoved"));
            Assert.That(SolverMenu.CheckReplay(level, new[] { 0 }, 1), Does.Contain("Playing"));
            Assert.That(SolverMenu.CheckReplay(level, ids, 3), Does.Contain("Replay=2 Solver=3"));
            Assert.That(SolverMenu.CheckReplay(level, ids, 2), Is.Null);
        }
    }
}
