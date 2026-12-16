using System;
using System.IO;
using System.Linq;
using System.Text;
using CarMatch.Editor.Solver;
using CarMatch.Solver;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Solver
{
    public class DashboardTests
    {
        private const string Release = "Assets/_Game/Resources/Levels";
        private const string Sixth = @"{
            ""schemaVersion"":1, ""id"":""qa_six"", ""order"":10, ""displayName"":""Sáu, \""mới\"""",
            ""width"":3, ""height"":3, ""holderCapacity"":7, ""walls"":[], ""exits"":[{""x"":1,""y"":0}],
            ""cars"":[{""id"":42,""color"":""Green"",""x"":0,""y"":2},
                    {""id"":7,""color"":""Green"",""x"":1,""y"":2},
                    {""id"":81,""color"":""Green"",""x"":2,""y"":2}]}";
        private static readonly SearchOptions Budget = new SearchOptions(100000, 5000);
        private string directory;

        [SetUp]
        public void SetUp()
        {
            directory = Path.Combine(Path.GetTempPath(), "Dashboard-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (string file in Directory.GetFiles(directory))
                File.Delete(file);
            Directory.Delete(directory);
        }

        private string Write(string name, string json)
        {
            string path = Path.Combine(directory, name + ".json");
            File.WriteAllText(path, json, new UTF8Encoding(false));
            return path;
        }

        private static void Finish(DashboardCatalog catalog)
        {
            int iterations = 0;
            while (catalog.Running)
            {
                catalog.Advance();
                Assert.That(++iterations, Is.LessThanOrEqualTo(catalog.Rows.Count));
            }
            Assert.That(catalog.Stale, Is.False);
        }

        [Test]
        public void G13_ReleaseAndExternalDraftSolveCopyAndExportWithoutModifyingSources()
        {
            foreach (string path in Directory.GetFiles(Release, "*.json"))
                File.Copy(path, Path.Combine(directory, Path.GetFileName(path)));
            Write("00_qa", Sixth);
            var catalog = new DashboardCatalog(directory);
            Assert.That(catalog.Rows.Select(r => r.Level.Order), Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 10 }));
            Assert.That(catalog.Rows.All(r => r.Status == DashboardStatus.Valid && r.Result == null), Is.True);
            var sixth = catalog.Rows.Last();
            catalog.Start(Budget, sixth);
            Finish(catalog);
            Assert.That(catalog.Rows.Count(r => r.Solution != null), Is.EqualTo(1));
            Assert.That(sixth.Result.SolutionCarIds, Is.EquivalentTo(new[] { 42, 7, 81 }));
            string sequence = string.Join(", ", sixth.Result.SolutionCarIds);
            Assert.That(catalog.CopySolution(sixth), Is.EqualTo(sequence));
            Assert.That(catalog.PrepareReplay(sixth).Matches("qa_six", sixth.Sha256, "carmatch-v1"), Is.True);
            catalog.Start(Budget);
            Assert.That(sixth.Solution, Is.Null);
            Assert.Throws<InvalidOperationException>(() => catalog.CopySolution(sixth));
            Finish(catalog);
            Assert.That(catalog.Rows.Select(r => r.Solution.MinimumMoves), Is.EqualTo(new[] { 6, 9, 12, 18, 24, 18, 3 }));
            Assert.That(catalog.Rows.Select(r => r.Solution.Peak), Is.EqualTo(new[] { 2, 6, 6, 6, 6, 6, 2 }));
            var first = catalog.Rows[0];
            Assert.That(first.Solution.Ids[0], Is.Zero);
            var result = first.Result;
            catalog.Start(Budget, sixth);
            Finish(catalog);
            Assert.That(first.Result, Is.SameAs(result));
            string csv = Path.Combine(directory, "result.csv");
            catalog.Export(csv);
            Assert.That(File.ReadAllBytes(csv).Take(3), Is.EqualTo(Encoding.UTF8.GetPreamble()));
            string[] lines = File.ReadAllLines(csv);
            Assert.That(lines.Length, Is.EqualTo(8));
            Assert.That(lines[0], Does.Contain("ElapsedMs").And.Contain("TimeLimitMs").And.Contain("MinimumMoves"));
            Assert.That(lines.Last(), Does.Contain("\"Sáu, \"\"mới\"\"\"").And.Contain($"\"{sequence}\"").And.Contain(sixth.Sha256));
            Assert.That(lines.Last(), Does.Contain("\"Solvable\",\"3\",\"3\",\"True\",\"2\",\"Win\""));
            Assert.That(catalog.CheckCurrent(), Is.True);
            Assert.That(first.Result, Is.SameAs(result));
        }

        [Test]
        public void G13_CsvGuardsAgainstFormulasOverwritesAndAssetPaths()
        {
            Write("formula", Sixth.Replace("qa_six", "=1+2").Replace("Sáu", "@Sáu"));
            var catalog = new DashboardCatalog(directory);
            string path = Path.Combine(directory, "report.csv");
            catalog.Export(path);
            string csv = File.ReadAllText(path);
            Assert.That(csv, Does.Contain("\"'=1+2\"").And.Contain("\"'@Sáu"));
            Assert.Throws<IOException>(() => catalog.Export(path));
            Assert.That(File.ReadAllText(path), Is.EqualTo(csv));
            Assert.Throws<ArgumentException>(() => catalog.Export(Path.Combine(directory, "Assets", "unsafe.csv")));
            Assert.Throws<ArgumentException>(() => catalog.Export(Path.Combine(directory, "unsafe.json")));
            Assert.Throws<ArgumentException>(() => catalog.Export("relative.csv"));
        }

        [Test]
        public void G14_BadDataDuplicatesAndDeadlockDoNotBlockIndependentLevels()
        {
            Write("qa_broken", "{}");
            Write("isolated", Sixth.Replace("qa_six", "isolated").Replace(":10,", ":2,")
                .Replace(@"""walls"":[]", @"""walls"":[{""x"":0,""y"":1},{""x"":1,""y"":1},{""x"":2,""y"":1}]"));
            Write("a", Sixth);
            Write("b", Sixth.Replace(":10,", ":11,"));
            Write("c", Sixth.Replace("qa_six", "sameOrder"));
            Write("ok", Sixth.Replace("qa_six", "valid").Replace(":10,", ":20,"));
            var catalog = new DashboardCatalog(directory);
            catalog.Start(Budget);
            Finish(catalog);
            Assert.That(catalog.Rows.Count(r => r.Status == DashboardStatus.InvalidData), Is.EqualTo(4));
            Assert.That(catalog.Rows.Where(r => r.IsError).All(r => r.Result == null && r.Detail.Length > 0), Is.True);
            Assert.That(catalog.Rows.First().Status, Is.EqualTo(DashboardStatus.Unsolvable));
            Assert.That(catalog.Rows.Single(r => r.Solution != null).Level.Id, Is.EqualTo("valid"));
            Assert.Throws<InvalidOperationException>(() => catalog.GetSolution(catalog.Rows.First()));
        }

        [Test]
        public void G14_CancelLimitAndRetryClearOldProofs()
        {
            Write("a", Sixth);
            Write("b", Sixth.Replace("qa_six", "last").Replace(":10,", ":12,"));
            var catalog = new DashboardCatalog(directory);
            var first = catalog.Rows[0];
            var last = catalog.Rows[1];
            catalog.Start(Budget);
            catalog.Advance();
            Assert.That(catalog.Completed, Is.EqualTo(1));
            catalog.Cancel();
            Assert.That(catalog.Completed, Is.EqualTo(1));
            Assert.That(first.Status, Is.EqualTo(DashboardStatus.Solvable));
            Assert.That(last.Status, Is.EqualTo(DashboardStatus.Cancelled));
            Assert.That(last.Solution, Is.Null);
            catalog.Start(new SearchOptions(1, 5000));
            Finish(catalog);
            Assert.That(catalog.Rows.All(r => r.Status == DashboardStatus.LimitReached && r.Solution == null), Is.True);
            Assert.Throws<InvalidOperationException>(() => catalog.GetSolution(first));
            catalog.Start(Budget);
            Finish(catalog);
            Assert.That(catalog.Rows.All(r => r.Status == DashboardStatus.Solvable), Is.True);
        }

        [Test]
        public void G14_WrongReplayClearsProofAndCannotBeCopiedOrSentToDemo()
        {
            Write("sixth", Sixth);
            File.Copy(Path.Combine(Release, "level_01.json"), Path.Combine(directory, "first.json"));
            var catalog = new DashboardCatalog(directory);
            catalog.Start(Budget);
            Finish(catalog);
            var sixth = catalog.Rows.Last();
            Assert.That(sixth.Solution, Is.Not.Null);
            sixth.ApplyResult(catalog.Rows.First().Result);
            Assert.That(sixth.Status, Is.EqualTo(DashboardStatus.ReplayError));
            Assert.That(sixth.Detail, Does.Contain("UnknownCar"));
            Assert.That(sixth.Solution, Is.Null);
            Assert.Throws<InvalidOperationException>(() => catalog.CopySolution(sixth));
            Assert.Throws<InvalidOperationException>(() => catalog.GetSolution(sixth));
        }

        [TestCase("hash")]
        [TestCase("id")]
        [TestCase("added")]
        [TestCase("removed")]
        public void G14_RecheckDiskBeforeActionsWithoutImportOrTimestampChange(string change)
        {
            string path = Write("draft", Sixth);
            var catalog = new DashboardCatalog(directory);
            var selected = catalog.Rows.Single();
            catalog.Start(Budget);
            Finish(catalog);
            var solution = catalog.GetSolution(selected);
            Assert.That(solution.Matches("qa_six", selected.Sha256, "carmatch-v2"), Is.False);
            Assert.That(solution.Matches("other", selected.Sha256, "carmatch-v1"), Is.False);
            Assert.That(solution.Matches("qa_six", "changed", "carmatch-v1"), Is.False);
            var timestamp = File.GetLastWriteTimeUtc(path);
            if (change == "removed")
                File.Delete(path);
            else if (change == "added")
                Write("new", "{}");
            else
            {
                Write("draft", change == "id" ? Sixth.Replace("qa_six", "qa_new") : Sixth.Replace("42", "43"));
                File.SetLastWriteTimeUtc(path, timestamp);
            }
            Assert.Throws<InvalidOperationException>(() => catalog.PrepareReplay(selected));
            Assert.That(catalog.Stale, Is.True);
            Assert.That(catalog.Rows, Is.Empty);
            Assert.Throws<InvalidOperationException>(() => catalog.CopySolution(selected));
            Assert.Throws<InvalidOperationException>(() => catalog.Export(Path.Combine(directory, "stale.csv")));
            Assert.That(File.Exists(Path.Combine(directory, "stale.csv")), Is.False);
        }

        [Test]
        public void G14_ChangeDuringBatchInvalidatesEvenCompletedRows()
        {
            Write("a", Sixth);
            Write("b", Sixth.Replace("qa_six", "last").Replace(":10,", ":12,"));
            var catalog = new DashboardCatalog(directory);
            catalog.Start(Budget);
            catalog.Advance();
            Write("a", "{}");
            catalog.Advance();
            Assert.That(catalog.Stale, Is.True);
            Assert.That(catalog.Running, Is.False);
            Assert.That(catalog.Rows, Is.Empty);
        }
    }
}
