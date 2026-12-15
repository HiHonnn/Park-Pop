using System;
using System.IO;
using System.Linq;
using CarMatch.Domain;
using CarMatch.Editor.Solver;
using CarMatch.Solver;
using NUnit.Framework;
using Brush = CarMatch.Editor.Solver.LevelDraft.Brush;

namespace CarMatch.Tests.EditMode.Solver
{
    public class LevelDraftTests
    {
        private const string Source = @"{
            ""schemaVersion"":1, ""id"":""draft"", ""order"":6, ""displayName"":""Bãi xe"",
            ""width"":4, ""height"":3, ""holderCapacity"":7,
            ""walls"":[{""x"":3,""y"":2}], ""exits"":[{""x"":0,""y"":0},{""x"":3,""y"":0}],
            ""cars"":[{""id"":2147483647,""color"":""Purple"",""x"":1,""y"":1},
                      {""id"":0,""color"":""Purple"",""x"":0,""y"":1},
                      {""id"":64,""color"":""Purple"",""x"":2,""y"":1}]}";

        private string path;

        [SetUp]
        public void SetUp()
        {
            path = Path.Combine(Path.GetTempPath(), $"CarMatch-{Guid.NewGuid():N}.json");
        }

        [TearDown]
        public void TearDown()
        {
            File.Delete(path);
        }

        [Test]
        public void RoundTrip_PreservesMetadataSparseIdsAndGeometry()
        {
            var draft = LevelDraft.Parse("fixture", Source);
            draft.DisplayName = "Bãi xe \"Mới\"";
            LevelDraftFile.SaveNew(path, draft);
            var restored = LevelDraftFile.Load(path);
            var level = restored.Validate();

            Assert.That(level.Id, Is.EqualTo("draft"));
            Assert.That(level.DisplayName, Is.EqualTo(draft.DisplayName));
            Assert.That(level.Order, Is.EqualTo(6));
            Assert.That(level.Width, Is.EqualTo(4));
            Assert.That(level.Height, Is.EqualTo(3));
            Assert.That(level.HolderCapacity, Is.EqualTo(7));
            Assert.That(level.Walls, Is.EqualTo(new[] { new Cell(3, 2) }));
            Assert.That(level.Exits, Is.EqualTo(new[] { new Cell(0, 0), new Cell(3, 0) }));
            Assert.That(level.Cars.Select(c => c.Id), Is.EqualTo(new[] { int.MaxValue, 0, 64 }));
            Assert.That(level.GetCar(int.MaxValue).Position, Is.EqualTo(new Cell(1, 1)));
            Assert.That(level.Cars.All(c => c.Color == CarColor.Purple), Is.True);
            Assert.That(restored.Export(), Is.EqualTo(draft.Export()));
        }

        [Test]
        public void Load_InvalidFileLeavesCurrentDraftUntouched()
        {
            var current = LevelDraft.Parse("fixture", Source);
            current.Order = 8;
            var snapshot = current.Export();
            File.WriteAllText(path, Source.Replace(@"""schemaVersion"":1", @"""schemaVersion"":2"));
            var error = Assert.Throws<InvalidDataException>(() => current = LevelDraftFile.Load(path));
            Assert.That(error.Message, Does.Contain("schemaVersion"));
            Assert.That(current.Export(), Is.EqualTo(snapshot));

            File.WriteAllText(path, "{");
            Assert.Throws<InvalidDataException>(() => current = LevelDraftFile.Load(path));
            Assert.That(current.Export(), Is.EqualTo(snapshot));
        }

        [Test]
        public void Load_SupportsUtf8BomAndRejectsInvalidBytes()
        {
            File.WriteAllText(path, Source, new System.Text.UTF8Encoding(true));
            Assert.That(LevelDraftFile.Load(path).DisplayName, Is.EqualTo("Bãi xe"));
            File.WriteAllBytes(path, new byte[] { 0xff, 0xff });
            Assert.Throws<System.Text.DecoderFallbackException>(() => LevelDraftFile.Load(path));
        }

        [Test]
        public void SaveNew_RefusesToOverwriteExistingFile()
        {
            File.WriteAllText(path, "original");
            var draft = LevelDraft.Parse("fixture", Source);
            Assert.Throws<IOException>(() => LevelDraftFile.SaveNew(path, draft));
            Assert.That(File.ReadAllText(path), Is.EqualTo("original"));
        }

        [TestCase("Assets/_Game/Resources/Levels/example.json")]
        [TestCase("other/../assets/New.json")]
        [TestCase("Resources/Levels/level_06.json")]
        [TestCase("draft.txt")]
        public void File_RejectsProtectedPathsBeforeAccess(string relative)
        {
            string target = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), relative);
            var draft = LevelDraft.Parse("fixture", Source);
            Assert.Throws<ArgumentException>(() => LevelDraftFile.SaveNew(target, draft));
            Assert.Throws<ArgumentException>(() => LevelDraftFile.Load(target));
        }

        [Test]
        public void Paint_RecolorKeepsIdAndEraseDoesNotRecycleIt()
        {
            var draft = LevelDraft.Parse("fixture", Source);
            draft.Paint(1, 1, Brush.Car, CarColor.Blue);
            Assert.That(draft.Tiles.Single(t => t.X == 1 && t.Y == 1).Id, Is.EqualTo(int.MaxValue));
            draft.Paint(1, 1, Brush.Car, CarColor.Purple);
            draft.Paint(0, 1, Brush.Empty);
            draft.Paint(0, 1, Brush.Car, CarColor.Purple);
            draft.Paint(0, 1, Brush.Wall);
            draft.Paint(0, 1, Brush.Car, CarColor.Purple);
            Assert.That(draft.Validate().Cars.Select(c => c.Id), Is.EquivalentTo(new[] { 2, int.MaxValue, 64 }));
        }

        [Test]
        public void Resize_RefusesToDropOccupiedCellsOrLeaveGridBounds()
        {
            var draft = LevelDraft.Parse("fixture", Source);
            string snapshot = draft.Export();
            Assert.Throws<ArgumentException>(() => draft.Resize(4, 2));
            Assert.Throws<ArgumentException>(() => draft.Resize(65, 3));
            Assert.Throws<ArgumentException>(() => draft.Paint(-1, 0, Brush.Car));
            Assert.That(draft.Export(), Is.EqualTo(snapshot));
            draft.Paint(3, 2, Brush.Empty);
            draft.Resize(4, 2);
            Assert.That(draft.Validate().Height, Is.EqualTo(2));
        }

        [Test]
        public void Validate_RejectsIncompleteColorGroupBeforeWritingOrSolving()
        {
            var draft = LevelDraft.Parse("fixture", Source);
            draft.Paint(1, 1, Brush.Car, CarColor.Red);
            Assert.That(Assert.Throws<InvalidDataException>(() => draft.Validate()).Message, Does.Contain("cars"));
            Assert.Throws<InvalidDataException>(() => LevelDraftFile.SaveNew(path, draft));
            Assert.That(File.Exists(path), Is.False);
            Assert.Throws<InvalidDataException>(() => draft.Solve(new SearchOptions(100, 5000)));
        }

        [Test]
        public void Solve_PaintedDraftReplaysFromFreshStateAndDistinguishesLimits()
        {
            var draft = new LevelDraft();
            draft.Resize(5, 1);
            draft.Paint(0, 0, Brush.Exit);
            for (int x = 2; x < 5; x++)
                draft.Paint(x, 0, Brush.Car, CarColor.Yellow);

            var budget = new SearchOptions(100, 5000);
            Assert.That(draft.Solve(new SearchOptions(1, 5000)).Status, Is.EqualTo(SolverStatus.LimitReached));
            var result = draft.Solve(budget);
            Assert.That(result.Status, Is.EqualTo(SolverStatus.Solvable));
            Assert.That(result.SolutionCarIds, Is.EqualTo(new[] { 0, 1, 2 }));
            Assert.That(result.PeakHolderUsage, Is.EqualTo(2));
            draft.Paint(1, 0, Brush.Wall);
            Assert.That(draft.Solve(budget).Status, Is.EqualTo(SolverStatus.Unsolvable));
        }
    }
}
