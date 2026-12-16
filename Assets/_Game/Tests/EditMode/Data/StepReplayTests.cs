using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Data
{
    public class StepReplayTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void G18_RetryAfterLossAndAbandonedAttemptCountsOnlyWinningIds(bool sparseIds)
        {
            const string name = "level_03";
            var json = File.ReadAllText($"Assets/_Game/Resources/Levels/{name}.json");
            var load = LevelRepository.LoadFromJson(new Dictionary<string, string> { [name] = json });
            Assert.That(load.Success, Is.True, string.Join("\n", load.Errors));
            var level = load.Levels.Single();

            // Giữ ID 0, đảo thứ tự các ID còn lại và đưa ID 1 lên int.MaxValue.
            int Id(int id) => sparseIds && id > 0 ? int.MaxValue - (id - 1) * 101 : id;
            if (sparseIds)
            {
                var cars = level.Cars.Select(c => new CarDefinition(Id(c.Id), c.Color, c.Position)).ToArray();
                level = new LevelDefinition(level.Id, level.Order, level.DisplayName, level.Width, level.Height,
                    level.HolderCapacity, level.Walls, level.Exits, cars);
            }

            int minimum = level.Cars.Count;
            Assert.That(minimum, Is.EqualTo(12));
            var loss = Replay(GameStatus.Lose, 0, 1, 2, 3, 4, 5, 7);
            AssertRejected(loss, Id(8), MoveFailure.GameOver);
            var abandoned = Replay(GameStatus.Playing, 0, 1);
            var win = Replay(GameStatus.Win, 0, 1, 2, 3, 4, 5, 8, 6, 7, 9, 10, 11);
            AssertRejected(win, Id(0), MoveFailure.GameOver);
            Assert.That(loss.RemainingCarIds.Count, Is.EqualTo(5));
            Assert.That(abandoned.RemainingCarIds.Count, Is.EqualTo(10));

            PuzzleState Replay(GameStatus expected, params int[] ids)
            {
                var state = PuzzleRules.CreateInitialState(level);
                int steps = 0;
                Assert.That(state.RemainingCarIds.Count, Is.EqualTo(minimum));
                AssertRejected(state, Id(8), MoveFailure.Blocked);
                AssertRejected(state, -1, MoveFailure.UnknownCar);
                foreach (int original in ids)
                {
                    int id = Id(original);
                    var legal = Pathfinder.GetLegalMoves(level, state);
                    Assert.That(legal, Does.Contain(id));
                    var move = MoveResolver.TryApplyMove(level, state, id);
                    Assert.That(move.Valid, Is.True);
                    int slot = move.HolderAfterInsert.ToList().IndexOf(id);
                    Assert.That(Pathfinder.FindParkingPath(level, state, id, slot).Found, Is.True);
                    steps++;
                    state = move.ResultingState;
                    Assert.That(state.RemainingCarIds.Count, Is.EqualTo(minimum - steps));
                    Assert.That(Pathfinder.GetLegalMoves(level, state).Contains(id), Is.False);
                    if (state.Status == GameStatus.Playing)
                        AssertRejected(state, id, MoveFailure.AlreadyRemoved);
                }

                Assert.That(state.Status, Is.EqualTo(expected));
                Assert.That(StarScoring.Calculate(state.Status, steps, minimum, 0, 2),
                    Is.EqualTo(expected == GameStatus.Win ? 3 : 0));
                return state;
            }

            void AssertRejected(PuzzleState state, int id, MoveFailure failure)
            {
                var legal = Pathfinder.GetLegalMoves(level, state);
                Assert.That(legal.Contains(id), Is.False);
                var rejected = MoveResolver.TryApplyMove(level, state, id);
                Assert.That(rejected.Failure, Is.EqualTo(failure));
                Assert.That(rejected.ResultingState, Is.SameAs(state));
                Assert.That(Pathfinder.GetLegalMoves(level, state), Is.EqualTo(legal));
            }
        }
    }
}
