using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;
using static CarMatch.Tests.EditMode.Data.LevelFixture;

namespace CarMatch.Tests.EditMode.Data
{
    public class LevelRepositoryTests
    {
        [Test]
        public void U17_SortsByOrderWithGapsAndAcceptsSixthSource()
        {
            var sources = new Dictionary<string, string>
            {
                ["first"] = Level("a", int.MaxValue),
                ["second"] = Level("A", 1),
                ["third"] = Level("c", 40),
                ["fourth"] = Level("d", 20),
                ["fifth"] = Level("e", 80)
            };
            var five = LevelRepository.LoadFromJson(sources);
            sources.Add("sixth", Level("f", 30));
            var six = LevelRepository.LoadFromJson(sources);
            sources.Clear();

            Assert.That(five.Success, Is.True, string.Join(", ", five.Errors));
            Assert.That(six.Success, Is.True, string.Join(", ", six.Errors));
            Assert.That(six.Errors, Is.Empty);
            Assert.That(five.Levels.Select(l => l.Id), Is.EqualTo(new[] { "A", "d", "c", "e", "a" }));
            Assert.That(six.Levels.Select(l => l.Id), Is.EqualTo(new[] { "A", "d", "f", "c", "e", "a" }));
            Assert.Throws<NotSupportedException>(() => ((IList<LevelDefinition>)six.Levels).Clear());
        }

        [TestCase("sample", 5, "id")]
        [TestCase("next", 4, "order")]
        public void U17_RejectsDuplicateIdOrOrder(string id, int order, string path)
        {
            var result = LevelRepository.LoadFromJson(new Dictionary<string, string>
            {
                ["one"] = Json,
                ["two"] = Level(id, order)
            });

            Assert.That(result.Success, Is.False);
            Assert.That(result.Levels, Is.Empty);
            Assert.That(result.Errors[0], Does.Contain("one").And.Contain("two")
                .And.Contain(id).And.Contain(path));
        }

        [Test]
        public void U17_RejectsAllLevelsAndReportsEachBadSource()
        {
            var result = LevelRepository.LoadFromJson(new Dictionary<string, string>
            {
                ["good"] = Json,
                ["broken"] = "{",
                ["invalid"] = Level("x", 0)
            });

            Assert.That(result.Success, Is.False);
            Assert.That(result.Levels, Is.Empty);
            Assert.That(result.Errors.Count, Is.EqualTo(2));
            Assert.That(result.Errors.Any(error => error.Contains("broken")), Is.True);
            Assert.That(result.Errors.Any(error => error.Contains("invalid") && error.Contains("order")), Is.True);
            Assert.Throws<NotSupportedException>(() => ((IList<string>)result.Errors).Clear());
        }

        [Test]
        public void U17_RejectsEmptySet()
        {
            var result = LevelRepository.LoadFromJson(new Dictionary<string, string>());
            Assert.That(result.Success, Is.False);
            Assert.That(result.Levels, Is.Empty);
            Assert.That(result.Errors, Is.Not.Empty);
        }
    }
}
