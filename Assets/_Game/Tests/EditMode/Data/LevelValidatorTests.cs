using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;
using static CarMatch.Tests.EditMode.Data.LevelFixture;

namespace CarMatch.Tests.EditMode.Data
{
    public class LevelValidatorTests
    {
        [TestCase(null)]
        [TestCase("")]
        [TestCase("[]")]
        [TestCase("{")]
        [TestCase("null")]
        public void U15_RejectsMissingOrInvalidObject(string json)
        {
            AssertFailure(json, "$", false);
        }

        [TestCase("\"schemaVersion\":1,", "", "schemaVersion")]
        [TestCase("\"id\":\"sample\",", "", "id")]
        [TestCase("\"order\":4,", "", "order")]
        [TestCase("\"displayName\":\"Test\",", "", "displayName")]
        [TestCase("\"width\":4,", "", "width")]
        [TestCase("\"height\":3,", "", "height")]
        [TestCase("\"holderCapacity\":7,", "", "holderCapacity")]
        [TestCase("\"walls\":[{\"x\":3,\"y\":0}],", "", "walls")]
        [TestCase("\"exits\":[{\"x\":0,\"y\":2}],", "", "exits")]
        [TestCase("\"cars\"", "\"Cars\"", "Cars")]
        [TestCase("\"color\":\"Red\",", "", "cars[0].color")]
        [TestCase("\"order\":4", "\"order\":\"4\"", "order")]
        [TestCase("\"x\":1", "\"x\":1.0", "cars[1].x")]
        [TestCase("\"height\":3", "\"height\":3e0", "height")]
        [TestCase("\"width\":4", "\"width\":true", "width")]
        [TestCase("\"Test\"", "null", "displayName")]
        [TestCase("\"Test\"", "123", "displayName")]
        [TestCase("\"order\":4", "\"order\":2147483648", "order")]
        [TestCase("2147483647", "9223372036854775808", "cars[2].id")]
        [TestCase("\"Red\"", "0", "cars[0].color")]
        [TestCase("\"id\":9", "\"id\":null", "cars[1].id")]
        [TestCase("[{\"x\":3,\"y\":0}]", "null", "walls")]
        [TestCase("[{\"x\":0,\"y\":2}]", "{}", "exits")]
        [TestCase("{\"x\":3,\"y\":0}", "null", "walls[0]")]
        [TestCase("{\"x\":0,\"y\":2}", "null", "exits[0]")]
        [TestCase("\"cars\":[", "\"cars\":[null,", "cars[0]")]
        [TestCase("\"order\":4", "\"order\":4,\"garage\":[]", "garage")]
        [TestCase("\"x\":3", "\"x\":3,\"z\":0", "walls[0].z")]
        [TestCase("\"id\":9", "\"id\":9,\"Color\":\"Red\"", "cars[1].Color")]
        [TestCase("\"width\":4", "\"width\":4,\"width\":5", "width")]
        [TestCase("\"x\":1", "\"x\":1,\"x\":1", "cars[1].x")]
        [TestCase("\"x\":1", "\"x\":1,\"\\u0078\":1", "cars[1].x")]
        public void U15_RejectsMissingUnknownDuplicateOrMistypedFields(string from, string to, string path)
        {
            AssertFailure(Json.Replace(from, to), path, path != "id");
        }

        [TestCase("4,", "04,")]
        [TestCase("\"order\"", "'order'")]
        [TestCase("\"order\"", "order")]
        [TestCase("\"order\":4", "\"order\":4/*comment*/")]
        [TestCase("\"Test\"", "\"A\nB\"")]
        [TestCase("\"y\":2}", "\"y\":2,}")]
        [TestCase("\"y\":2}]", "\"y\":2},]")]
        public void U15_RejectsNonStandardJson(string from, string to)
        {
            AssertFailure(Json.Replace(from, to), "$");
        }

        [Test]
        public void U15_RejectsExtraDocument()
        {
            AssertFailure(Json + "{}", "$");
        }

        [TestCase("\"schemaVersion\":1", "\"schemaVersion\":2", "schemaVersion")]
        [TestCase("sample", "", "id")]
        [TestCase("sample", "a b", "id")]
        [TestCase("sample", " a", "id")]
        [TestCase("sample", "a/b", "id")]
        [TestCase("sample", "a\\\\b", "id")]
        [TestCase("Test", "  ", "displayName")]
        [TestCase("\"order\":4", "\"order\":0", "order")]
        [TestCase("\"width\":4", "\"width\":0", "width")]
        [TestCase("\"height\":3", "\"height\":65", "height")]
        [TestCase("\"width\":4", "\"width\":2147483647", "width")]
        [TestCase("\"holderCapacity\":7", "\"holderCapacity\":6", "holderCapacity")]
        [TestCase("\"id\":9", "\"id\":0", "cars[1].id")]
        [TestCase("\"id\":9", "\"id\":-1", "cars[1].id")]
        [TestCase("\"x\":3", "\"x\":4", "walls[0].x")]
        [TestCase("\"y\":2", "\"y\":-1", "exits[0].y")]
        [TestCase("\"x\":1", "\"x\":-1", "cars[1].x")]
        [TestCase("\"x\":2,\"y\":0", "\"x\":2,\"y\":3", "cars[2].y")]
        [TestCase("\"x\":1", "\"x\":0", "cars[1]")]
        [TestCase("\"x\":1", "\"x\":3", "cars[1]")]
        [TestCase("\"x\":1,\"y\":0", "\"x\":0,\"y\":2", "cars[1]")]
        [TestCase("\"x\":0,\"y\":2", "\"x\":3,\"y\":0", "exits[0]")]
        [TestCase("{\"x\":3,\"y\":0}", "{\"x\":3,\"y\":0},{\"x\":3,\"y\":0}", "walls[1]")]
        [TestCase("{\"x\":0,\"y\":2}", "{\"x\":0,\"y\":2},{\"x\":0,\"y\":2}", "exits[1]")]
        [TestCase("{\"x\":0,\"y\":2}", "", "exits")]
        [TestCase("\"x\":0,\"y\":2", "\"x\":1,\"y\":1", "exits[0]")]
        [TestCase("Red", "red", "cars[0].color")]
        [TestCase("Red", "0", "cars[0].color")]
        [TestCase("Red", "Orange", "cars[0].color")]
        [TestCase("\"id\":9,\"color\":\"Red\"", "\"id\":9,\"color\":\"Blue\"", "cars")]
        public void U16_RejectsInvalidValues(string from, string to, string path)
        {
            AssertFailure(Json.Replace(from, to), path, false);
        }

        [Test]
        public void U16_RejectsNoCarsOrMoreCarsThanFreeCells()
        {
            AssertFailure(Json.Substring(0, Json.IndexOf("\"cars\"", System.StringComparison.Ordinal)) +
                          "\"cars\":[]}", "cars");
            AssertFailure(Json.Replace("\"width\":4", "\"width\":1")
                .Replace("{\"x\":3,\"y\":0}", ""), "cars");
        }

        [Test]
        public void U16_AcceptsIsolatedExitAndAllColors()
        {
            foreach (CarColor color in System.Enum.GetValues(typeof(CarColor)))
            {
                string json = Json.Replace("Red", color.ToString())
                    .Replace("{\"x\":3,\"y\":0}", "{\"x\":0,\"y\":1},{\"x\":1,\"y\":2}");
                var result = LevelValidator.Parse("isolated", json);
                Assert.That(result.Success, Is.True, string.Join(", ", result.Errors));
                Assert.That(result.Levels[0].GetCar(9).Color, Is.EqualTo(color));
            }
        }

        [Test]
        public void U24_AcceptsExplicitZeroAndSparseIds()
        {
            var result = LevelValidator.Parse("valid", Json);
            Assert.That(result.Success, Is.True, string.Join(", ", result.Errors));
            Assert.That(result.Errors, Is.Empty);
            Assert.That(result.Levels.Count, Is.EqualTo(1));
            LevelDefinition level = result.Levels[0];
            Assert.That(level.GetCar(0).Position, Is.EqualTo(new Cell(0, 0)));
            Assert.That(level.GetCar(int.MaxValue).Position, Is.EqualTo(new Cell(2, 0)));
            Assert.That(level.Walls[0], Is.EqualTo(new Cell(3, 0)));
            Assert.That(level.Exits[0], Is.EqualTo(new Cell(0, 2)));
        }

        [TestCase("\"id\":0,", "", "cars[0].id")]
        [TestCase("\"x\":0,\"y\":0", "\"y\":0", "cars[0].x")]
        [TestCase("\"x\":0,\"y\":0", "\"x\":0", "cars[0].y")]
        [TestCase("\"x\":0,\"y\":2", "\"y\":2", "exits[0].x")]
        [TestCase("\"x\":3,\"y\":0", "\"x\":3", "walls[0].y")]
        public void U24_RejectsMissingZero(string from, string to, string path)
        {
            AssertFailure(Json.Replace(from, to), path);
        }

        private static void AssertFailure(string json, string path, bool expectId = true)
        {
            LevelLoadResult result = LevelValidator.Parse("fixture.json", json);
            Assert.That(result.Success, Is.False);
            Assert.That(result.Levels, Is.Empty);
            Assert.That(result.Errors, Is.Not.Empty);
            Assert.That(result.Errors[0], Does.Contain("fixture.json").And.Contain(path));
            if (expectId)
                Assert.That(result.Errors[0], Does.Contain("sample"));
        }
    }
}
