using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Editor.Solver;
using CarMatch.Solver;
using NUnit.Framework;
using Brush = CarMatch.Editor.Solver.LevelDraft.Brush;

namespace CarMatch.Tests.EditMode.Solver
{
    public class LevelPreviewTests
    {
        private const string Levels = "Assets/_Game/Resources/Levels";
        private static readonly SearchOptions Budget = new SearchOptions(100000, 5000);

        [TestCase(5, 5, 7, 7, "7 × 5")]
        [TestCase(6, 6, 7, 9, "7 × 7")]
        [TestCase(7, 7, 7, 9, null)]
        [TestCase(8, 8, 9, 11, "9 × 9")]
        [TestCase(9, 9, 9, 11, null)]
        [TestCase(11, 9, 11, 11, null)]
        [TestCase(64, 64, 65, 67, "63 × 63")]
        public void K01_OnlyLogicalCellsAcceptPaint(int width, int height, int displayWidth,
            int displayHeight, string advice)
        {
            var draft = new LevelDraft();
            draft.Resize(width, height);
            var preview = new LevelPreview(draft);
            Assert.That(preview.Layout.Width, Is.EqualTo(displayWidth));
            Assert.That(preview.Layout.Height, Is.EqualTo(displayHeight));
            if (advice == null)
                Assert.That(preview.SizeAdvice, Is.Null);
            else
                Assert.That(preview.SizeAdvice, Does.Contain(advice));

            int editable = 0;
            var slots = new List<Cell>();
            for (int y = 0; y < displayHeight; y++)
            for (int x = 0; x < displayWidth; x++)
            {
                var display = new Cell(x, y);
                Assert.That(preview.IsLane(display), Is.EqualTo(y == 1));
                int number = preview.SlotNumber(display);
                if (number != 0)
                {
                    Assert.That(number, Is.EqualTo(slots.Count + 1));
                    slots.Add(display);
                }
                if (preview.TryLogical(display, out Cell logical))
                {
                    Assert.That(preview.Layout.ToDisplay(logical), Is.EqualTo(display));
                    Assert.That(y, Is.GreaterThanOrEqualTo(2));
                    editable++;
                }
                else
                {
                    foreach (Brush brush in Enum.GetValues(typeof(Brush)))
                        Assert.That(preview.TryPaint(display, brush, CarColor.Red), Is.False);
                }
            }
            Assert.That(editable, Is.EqualTo(width * height));
            Assert.That(slots, Is.EqualTo(Enumerable.Range(0, 7).Select(preview.Layout.Slot)));
            Assert.That(draft.Tiles, Is.Empty);
            Assert.That(draft.NextId, Is.Zero);
            Assert.That(preview.TryPaint(preview.Layout.ToDisplay(new Cell(0, 0)), Brush.Exit, CarColor.Red), Is.True);
            Assert.That(draft.Tiles.Single().Y, Is.Zero);
            Assert.That(draft.Tiles.Single().X, Is.Zero);
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(0)] // Bản nháp rộng, độc lập với các màn thật.
        public void K01_K03_TwoSaveCyclesPreserveLogicalBoardAndWinningReplay(int order)
        {
            var draft = order == 0 ? WideDraft() : LevelDraft.Parse($"level_{order:00}",
                File.ReadAllText($"{Levels}/level_{order:00}.json"));
            string original = draft.Export();
            var level = draft.Validate();
            var expected = PuzzleSolver.Solve(level, PuzzleRules.CreateInitialState(level), Budget);
            Assert.That(expected.Status, Is.EqualTo(SolverStatus.Solvable));

            for (int pass = 0; pass < 2; pass++)
            {
                var preview = new LevelPreview(draft);
                foreach (var car in level.Cars)
                {
                    var display = preview.Layout.ToDisplay(car.Position);
                    Assert.That(preview.TryPaint(display, Brush.Car, car.Color), Is.True);
                }

                string path = Path.Combine(Path.GetTempPath(), $"Preview-{Guid.NewGuid():N}.json");
                try
                {
                    LevelDraftFile.SaveNew(path, draft);
                    draft = LevelDraftFile.Load(path);
                }
                finally
                {
                    File.Delete(path);
                }
                Assert.That(draft.Export(), Is.EqualTo(original));
            }

            var result = draft.Solve(Budget, issue => Assert.Fail(issue));
            Assert.That(result.Status, Is.EqualTo(SolverStatus.Solvable));
            Assert.That(result.SolutionCarIds, Is.EqualTo(expected.SolutionCarIds));
            Assert.That(result.PeakHolderUsage, Is.EqualTo(expected.PeakHolderUsage));
        }

        private static LevelDraft WideDraft()
        {
            var draft = new LevelDraft { Id = "wide", Order = 6 };
            draft.Resize(11, 9);
            draft.Paint(5, 0, Brush.Exit);
            for (int x = 0; x < 3; x++)
                draft.Paint(x, 8, Brush.Car, CarColor.Purple);
            return draft;
        }

        [Test]
        public void K02_SideExitReportsMissingConnectionButStillWinsLogically()
        {
            var draft = WideDraft();
            draft.Paint(5, 0, Brush.Empty);
            draft.Paint(0, 4, Brush.Exit);
            var issues = new List<string>();
            var result = draft.Solve(Budget, issues.Add);
            Assert.That(result.Status, Is.EqualTo(SolverStatus.Solvable));
            Assert.That(issues.Count, Is.EqualTo(1));
            Assert.That(issues[0], Does.Contain($"ID {result.SolutionCarIds[0]}").And.Contain("(0,4)").And.Contain("làn"));
        }

        [Test]
        public void K03_ExternalLevelInMemoryKeepsSparseIdsAfterPreviewEdits()
        {
            var sources = Enumerable.Range(1, 6).Select(order => $"level_{order:00}")
                .ToDictionary(id => id, id => File.ReadAllText($"{Levels}/{id}.json"));
            const string json = @"{""schemaVersion"":1,""id"":""qa_six"",""order"":7,
                ""displayName"":""Six"",""width"":3,""height"":3,""holderCapacity"":7,
                ""walls"":[],""exits"":[{""x"":1,""y"":0}],""cars"":[
                {""id"":42,""color"":""Green"",""x"":0,""y"":2},
                {""id"":7,""color"":""Green"",""x"":1,""y"":2},
                {""id"":81,""color"":""Green"",""x"":2,""y"":2}]}";
            var draft = LevelDraft.Parse("qa_six", json);
            var preview = new LevelPreview(draft);
            Assert.That(preview.TryPaint(new Cell(2, 4), Brush.Car, CarColor.Blue), Is.True);
            Assert.That(draft.Tiles.Single(t => t.Color == CarColor.Blue && t.Kind == Brush.Car).Id, Is.EqualTo(42));
            preview.TryPaint(new Cell(2, 4), Brush.Car, CarColor.Green);
            sources.Add("qa_six", draft.Export());
            var loaded = LevelRepository.LoadFromJson(sources);
            Assert.That(loaded.Success, Is.True, string.Join("\n", loaded.Errors));
            Assert.That(loaded.Levels.Select(l => l.Id), Is.EqualTo(new[]
                { "level_01", "level_02", "level_03", "level_04", "level_05", "level_06", "qa_six" }));
            var sixth = loaded.Levels.Last();
            Assert.That(SolverMenu.CheckReplay(sixth, new[] { 42, 7, 81 }, 2, issue => Assert.Fail(issue)), Is.Null);
            var result = draft.Solve(Budget, issue => Assert.Fail(issue));
            Assert.That(result.Status, Is.EqualTo(SolverStatus.Solvable));
            Assert.That(result.SolutionCarIds, Is.EquivalentTo(new[] { 42, 7, 81 }));
            Assert.That(result.PeakHolderUsage, Is.EqualTo(2));
        }
    }
}
