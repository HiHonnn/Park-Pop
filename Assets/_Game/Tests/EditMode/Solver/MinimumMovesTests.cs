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
    public class MinimumMovesTests
    {
        private static LevelDefinition Load(string id)
        {
            string json = File.ReadAllText($"Assets/_Game/Resources/Levels/{id}.json");
            var loaded = LevelRepository.LoadFromJson(new Dictionary<string, string> { [id] = json });
            Assert.That(loaded.Success, Is.True, string.Join("\n", loaded.Errors));
            return loaded.Levels.Single();
        }

        [TestCase("0 1 2 3 4 5 7 6 8", 6)]
        [TestCase("0 3 5 7 1 8 2 4 6", 3)]
        public void DifferentPeaksProveSameMinimum(string sequence, int peak)
        {
            var level = Load("level_02");
            var ids = sequence.Split(' ').Select(int.Parse).ToArray();
            var proof = SolverMenu.VerifySolution(level, SolverStatus.Solvable, ids, peak);
            Assert.That(proof.Error, Is.Null);
            Assert.That(proof.AcceptedMoves, Is.EqualTo(9));
            Assert.That(proof.MinimumMoves, Is.EqualTo(level.Cars.Count));
        }

        [TestCase(SolverStatus.Unsolvable)]
        [TestCase(SolverStatus.LimitReached)]
        public void NoProofForUnsolvedStatusEvenWithOldWinningIds(SolverStatus status)
        {
            var result = SolverMenu.VerifySolution(Load("level_01"), status, new[] { 0, 1, 2, 3, 4, 5 }, 2);
            Assert.That(result.AcceptedMoves, Is.Zero);
            Assert.That(result.MinimumMoves, Is.Null);
            Assert.That(result.Error, Does.Contain(status.ToString()));
        }

        [Test]
        public void BlockedSparseIdDoesNotCountAndNextReplayStartsFresh()
        {
            var level = new LevelDefinition("column", 1, "Column", 1, 4, 7,
                Array.Empty<Cell>(), new[] { new Cell(0, 0) }, new[]
                {
                    new CarDefinition(0, CarColor.Red, new Cell(0, 1)),
                    new CarDefinition(64, CarColor.Red, new Cell(0, 2)),
                    new CarDefinition(int.MaxValue, CarColor.Red, new Cell(0, 3))
                });
            var blocked = SolverMenu.VerifySolution(level, SolverStatus.Solvable, new[] { 0, int.MaxValue }, 1);
            Assert.That(blocked.AcceptedMoves, Is.EqualTo(1));
            Assert.That(blocked.MinimumMoves, Is.Null);
            Assert.That(blocked.Error, Does.Contain("Blocked"));

            var win = SolverMenu.VerifySolution(level, SolverStatus.Solvable, new[] { 0, 64, int.MaxValue }, 2);
            Assert.That(win.Error, Is.Null);
            Assert.That(win.AcceptedMoves, Is.EqualTo(3));
            Assert.That(win.MinimumMoves, Is.EqualTo(3));
        }

        [TestCase("0 1 2 3 4 5 7", 7, "HolderFull")]
        [TestCase("0 1 2 3 4 5 8", 6, "Playing")]
        public void SeventhMoveAloneCannotProveMinimum(string sequence, int peak, string reason)
        {
            var ids = sequence.Split(' ').Select(int.Parse).ToArray();
            var result = SolverMenu.VerifySolution(Load("level_03"), SolverStatus.Solvable, ids, peak);
            Assert.That(result.AcceptedMoves, Is.EqualTo(7));
            Assert.That(result.MinimumMoves, Is.Null);
            Assert.That(result.Error, Does.Contain(reason));
        }

        [TestCase("", 0, 0, "Playing")]
        [TestCase("0 0", 1, 1, "AlreadyRemoved")]
        [TestCase("99", 0, 0, "UnknownCar")]
        [TestCase("0 1 2 3 4 5 0", 2, 6, "GameOver")]
        [TestCase("0 1 2 3 4 5", 3, 6, "Replay=2 Solver=3")]
        public void RejectedOrInconsistentReplayHasNoMinimum(string sequence, int peak, int accepted, string reason)
        {
            var ids = sequence.Length == 0 ? Array.Empty<int>() : sequence.Split(' ').Select(int.Parse).ToArray();
            var result = SolverMenu.VerifySolution(Load("level_01"), SolverStatus.Solvable, ids, peak);
            Assert.That(result.AcceptedMoves, Is.EqualTo(accepted));
            Assert.That(result.MinimumMoves, Is.Null);
            Assert.That(result.Error, Does.Contain(reason));
        }
    }
}
