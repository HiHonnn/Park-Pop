using System;
using CarMatch.Data;
using CarMatch.Domain;
using NUnit.Framework;

namespace CarMatch.Tests.EditMode.Data
{
    public class LevelRulesCatalogTests
    {
        private const string StarRow = @"{""levelId"":""level_06"",""threeStarCs"":2800,""twoStarCs"":4200}";
        private const string Schedule = @"{""levelId"":""level_06"",""firstWarningMs"":5000,""warningMs"":2000,
            ""crossingMs"":1400,""openAfterCrossingMs"":6000,""vehicle"":""Compact"",""direction"":""LeftToRight""}";
        private const string Stars = @"{""version"":2,""defaultThreeStarCs"":3000,""defaultTwoStarCs"":5000,
            ""levels"":[" + StarRow + "]}";
        private const string Traffic = @"{""version"":1,""levels"":[" + Schedule + "]}";

        private static LevelRulesCatalog Parse(string stars, string traffic) =>
            LevelRulesCatalog.Parse(stars, traffic, new[] { "level_06", "level_07", "0" });

        [Test]
        public void T23_SixProvisionalThresholdsFollowIdsNotPositions()
        {
            string[] ids = { "level_01", "level_02", "level_03", "level_04", "level_05", "level_06" };
            int[] first = { 800, 1200, 1600, 2300, 3200, 2800 };
            int[] second = { 1400, 2000, 2600, 3600, 4800, 4200 };
            var rows = new string[ids.Length];
            for (int i = 0; i < ids.Length; i++)
                rows[i] = StarRow.Replace("level_06", ids[i]).Replace("2800", first[i].ToString())
                    .Replace("4200", second[i].ToString());

            Array.Reverse(rows);
            var catalog = LevelRulesCatalog.Parse(Stars.Replace(StarRow, string.Join(",", rows)), Traffic, ids);
            for (int i = 0; i < ids.Length; i++)
            {
                var rules = catalog.For(ids[i]);
                Assert.That(rules.UsesDefault, Is.False);
                Assert.That(rules.ThreeStarCs, Is.EqualTo(first[i]));
                Assert.That(rules.TwoStarCs, Is.EqualTo(second[i]));
                Assert.That(rules.Traffic != null, Is.EqualTo(ids[i] == "level_06"));
            }
        }

        [Test]
        public void T23_LoadsByOrdinalIdIncludingZeroAndCopiesCatalog()
        {
            var ids = new[] { "level_06", "0", "LEVEL_06" };
            var catalog = LevelRulesCatalog.Parse(Stars, Traffic.Replace("level_06", "0"), ids);
            ids[1] = "unrelated";
            LevelRules six = catalog.For("level_06");
            Assert.That(six.UsesDefault, Is.False);
            Assert.That(six.ThreeStarCs, Is.EqualTo(2800));
            Assert.That(six.TwoStarCs, Is.EqualTo(4200));
            Assert.That(six.Traffic, Is.Null);
            Assert.That(catalog.For("LEVEL_06").UsesDefault, Is.True);
            var zero = catalog.For("0");
            Assert.That(zero.UsesDefault, Is.True);
            Assert.That(zero.Traffic.FirstWarningMs, Is.EqualTo(5000));
            Assert.That(zero.Traffic.WarningMs, Is.EqualTo(2000));
            Assert.That(zero.Traffic.CrossingMs, Is.EqualTo(1400));
            Assert.That(zero.Traffic.OpenAfterCrossingMs, Is.EqualTo(6000));
            Assert.That(zero.Traffic.Vehicle, Is.EqualTo("Compact"));
            Assert.That(zero.Traffic.Direction, Is.EqualTo("LeftToRight"));
            Assert.Throws<FormatException>(() => catalog.For("unrelated"));
            Assert.Throws<FormatException>(() => catalog.For(null));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void T21_T23_SeventhLevelMayUseDefaultsWithOrWithoutTraffic(bool enabled)
        {
            var ids = new[] { "level_07", "level_05", "level_03", "level_01", "level_02", "level_06", "level_04" };
            string traffic = enabled
                ? Traffic.Replace(Schedule, Schedule + "," + Schedule.Replace("level_06", "level_07"))
                : Traffic;
            var catalog = LevelRulesCatalog.Parse(Stars.Replace("3000", "2710"), traffic, ids);
            var seven = catalog.For("level_07");
            Assert.That(seven.UsesDefault, Is.True);
            Assert.That(seven.ThreeStarCs, Is.EqualTo(2710));
            Assert.That(seven.TwoStarCs, Is.EqualTo(5000));
            Assert.That(seven.Traffic != null, Is.EqualTo(enabled));
            Assert.That(catalog.For("level_06").Traffic, Is.Not.Null);
            Assert.That(catalog.For("level_05").Traffic, Is.Null);
            Assert.That(TimeStarPolicy.Calculate(GameStatus.Win, 2711, seven.ThreeStarCs, seven.TwoStarCs),
                Is.EqualTo(2));
        }

        [Test]
        public void T23_EmptyTablesAreDistinctFromMissingFiles()
        {
            var catalog = Parse(Stars.Replace(StarRow, ""), Traffic.Replace(Schedule, ""));
            Assert.That(catalog.For("0").UsesDefault, Is.True);
            Assert.That(catalog.For("level_06").Traffic, Is.Null);
        }

        [Test]
        public void T23_ExplicitValuesEqualToDefaultsRemainExplicit()
        {
            var input = Stars.Replace("level_06", "0").Replace("2800", "3000").Replace("4200", "5000");
            Assert.That(Parse(input, Traffic).For("0").UsesDefault, Is.False);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("  ")]
        [TestCase("null")]
        [TestCase("[]")]
        [TestCase("{")]
        public void T23_BothFilesAreRequired(string bad)
        {
            Reject(bad, Traffic, "Stars", "$");
            Reject(Stars, bad, "Traffic", "$");
        }

        [Test]
        public void T23_RejectsOldStepSchema()
        {
            Reject(@"{""version"":1,""levels"":[{""id"":""level_01"",""a"":0,""b"":1}]}",
                Traffic, "Stars", "version");
        }

        [Test]
        public void T23_RejectsBadCatalogIds()
        {
            Assert.Throws<FormatException>(() => LevelRulesCatalog.Parse(Stars, Traffic, null));
            foreach (string id in new[] { null, "", " ", "level_06" })
                Assert.Throws<FormatException>(() => LevelRulesCatalog.Parse(Stars, Traffic, new[] { "level_06", id }));
        }

        [TestCase("\"version\":2,", "", "version")]
        [TestCase("\"version\":2", "\"version\":\"2\"", "version")]
        [TestCase("\"version\":2", "\"version\":2,\"version\":2", "version")]
        [TestCase("\"version\":2", "\"version\":2,\"extra\":1", "extra")]
        [TestCase("\"defaultThreeStarCs\":3000,", "", "defaultThreeStarCs")]
        [TestCase("3000", "0", "defaultThreeStarCs")]
        [TestCase("5000", "3000", "defaultTwoStarCs")]
        [TestCase("5000", "2000", "defaultTwoStarCs")]
        [TestCase("5000", "2147483648", "defaultTwoStarCs")]
        [TestCase("\"levels\"", "\"Levels\"", "Levels")]
        [TestCase("[" + StarRow + "]", "null", "levels")]
        [TestCase(StarRow, "[]", "levels[0]")]
        [TestCase("\"levelId\":\"level_06\",", "", "levels[0].levelId")]
        [TestCase("\"level_06\"", "0", "levels[0].levelId")]
        public void T23_RejectsInvalidStarTable(string from, string to, string field)
        {
            Reject(Stars.Replace(from, to), Traffic, "Stars", field);
        }

        [TestCase(StarRow, StarRow + "," + StarRow, "levels[1].levelId")]
        [TestCase("2800", "0", "threeStarCs")]
        [TestCase("2800", "-1", "threeStarCs")]
        [TestCase("2800", "2800.0", "threeStarCs")]
        [TestCase("2800", "28e2", "threeStarCs")]
        [TestCase("2800", "true", "threeStarCs")]
        [TestCase("2800", "null", "threeStarCs")]
        [TestCase("2800", "\"2800\"", "threeStarCs")]
        [TestCase("2800", "2800,\"\\u0074hreeStarCs\":1", "threeStarCs")]
        [TestCase("4200", "2800", "twoStarCs")]
        [TestCase("4200", "1", "twoStarCs")]
        [TestCase("4200", "9223372036854775808", "twoStarCs")]
        [TestCase("twoStarCs", "twoStarMs", "twoStarMs")]
        [TestCase(",\"twoStarCs\":4200", "", "twoStarCs")]
        public void T23_RejectsInvalidThresholdsWithLevelId(string from, string to, string field)
        {
            Reject(Stars.Replace(from, to), Traffic, "Stars", field, "level_06");
        }

        [TestCase(Schedule, Schedule + "," + Schedule, "levels[1].levelId")]
        [TestCase("5000", "-1", "firstWarningMs")]
        [TestCase("5000", "0", "firstWarningMs")]
        [TestCase("2000", "0", "warningMs")]
        [TestCase("2000", "2000,\"warningMs\":2000", "warningMs")]
        [TestCase("2000", "\"2000\"", "warningMs")]
        [TestCase("2000", "02000", "warningMs")]
        [TestCase("1400", "0", "crossingMs")]
        [TestCase("1400", "1.4", "crossingMs")]
        [TestCase("6000", "0", "openAfterCrossingMs")]
        [TestCase("6000", "2147483648", "openAfterCrossingMs")]
        [TestCase("crossingMs", "crossingCs", "crossingCs")]
        [TestCase("\"warningMs\":2000,", "", "warningMs")]
        [TestCase("Compact", "Truck", "vehicle")]
        [TestCase("LeftToRight", "RightToLeft", "direction")]
        [TestCase("\"Compact\"", "null", "vehicle")]
        [TestCase("\"LeftToRight\"", "0", "direction")]
        public void T23_RejectsInvalidTrafficWithLevelId(string from, string to, string field)
        {
            Reject(Stars, Traffic.Replace(from, to), "Traffic", field, "level_06");
        }

        [Test]
        public void T23_RejectsUnknownIdsAndTrafficVersion()
        {
            Reject(Stars.Replace("level_06", "LEVEL_06"), Traffic, "Stars", "levelId", "LEVEL_06");
            Reject(Stars, Traffic.Replace("level_06", "missing"), "Traffic", "levelId", "missing");
            Reject(Stars, Traffic.Replace("\"version\":1", "\"version\":2"), "Traffic", "version");
        }

        [TestCase("\"version\"", "'version'")]
        [TestCase("\"version\"", "version")]
        [TestCase("3000", "03000")]
        [TestCase("3000", "3000/*comment*/")]
        [TestCase("4200}", "4200,}")]
        [TestCase("}]", "},]")]
        [TestCase("]}", "]}{}")]
        public void T23_RejectsNonStandardJson(string from, string to)
        {
            Reject(Stars.Replace(from, to), Traffic, "Stars", "$");
        }

        private static void Reject(string stars, string traffic, string file, string field, string id = null)
        {
            var error = Assert.Throws<FormatException>(() => Parse(stars, traffic));
            Assert.That(error.Message, Does.Contain(file + ".json").And.Contain(field));
            if (id != null)
                Assert.That(error.Message, Does.Contain("[id=" + id + "]"));
        }
    }
}
