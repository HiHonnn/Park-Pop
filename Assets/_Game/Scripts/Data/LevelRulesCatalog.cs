using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using static CarMatch.Data.LevelJsonReader;

namespace CarMatch.Data
{
    public sealed class LevelRulesCatalog
    {
        private const string Stars = "Scoring/Stars";
        private const string Traffic = "Scoring/Traffic";

        private readonly Dictionary<string, LevelRules> rules = new Dictionary<string, LevelRules>(StringComparer.Ordinal);

        private LevelRulesCatalog() { }

        public LevelRules For(string levelId)
        {
            if (levelId == null || !rules.TryGetValue(levelId, out var result))
                throw new FormatException($"Scoring · levelId '{levelId}' không thuộc danh mục.");
            return result;
        }

        public static LevelRulesCatalog Load(IEnumerable<string> levelIds) =>
            Parse(ReadAsset(Stars), ReadAsset(Traffic), levelIds);

        private static string ReadAsset(string path)
        {
            var asset = Resources.Load<TextAsset>(path);
            if (asset == null)
                throw new FormatException($"{path}.json · $ · Thiếu tệp.");
            return asset.text;
        }

        public static LevelRulesCatalog Parse(string starsJson, string trafficJson, IEnumerable<string> levelIds)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            if (levelIds == null)
                throw new FormatException("Levels · levelIds · Thiếu danh mục.");
            foreach (string id in levelIds)
            {
                if (string.IsNullOrWhiteSpace(id) || !ids.Add(id))
                    throw new FormatException($"Levels · levelId '{id}' rỗng hoặc trùng.");
            }

            (int three, int two) defaults = default;
            var scores = ReadTable(Stars, starsJson, ids, 2, root =>
            {
                CheckFields(root, "version", "defaultThreeStarCs", "defaultTwoStarCs", "levels");
                defaults = Thresholds(root, "defaultThreeStarCs", "defaultTwoStarCs");
            }, row =>
            {
                CheckFields(row, "levelId", "threeStarCs", "twoStarCs");
                return Thresholds(row, "threeStarCs", "twoStarCs");
            });

            var schedules = ReadTable(Traffic, trafficJson, ids, 1,
                root => CheckFields(root, "version", "levels"), ReadTraffic);

            var catalog = new LevelRulesCatalog();
            foreach (string id in ids)
            {
                bool usesDefault = !scores.TryGetValue(id, out var thresholds);
                if (usesDefault)
                    thresholds = defaults;
                schedules.TryGetValue(id, out var traffic);
                catalog.rules.Add(id, new LevelRules(thresholds.three, thresholds.two, usesDefault, traffic));
            }
            return catalog;
        }

        private static Dictionary<string, T> ReadTable<T>(string path, string json, HashSet<string> ids,
            int version, Action<JObject> readHeader, Func<JObject, T> readRow)
        {
            string file = path + ".json";
            if (string.IsNullOrWhiteSpace(json))
                throw new FormatException($"{file} · $ · Thiếu dữ liệu.");

            using var reader = new LevelJsonReader(json);
            string id = null;
            try
            {
                JObject root = reader.ReadObject();
                if (root["version"] == null)
                    throw new FormatException("version · Thiếu trường bắt buộc.");
                if (Integer(root, "version") != version)
                    throw new FormatException($"version · Cần phiên bản {version}.");
                readHeader(root);
                if (root["levels"] is not JArray rows)
                    throw new FormatException("levels · Cần mảng.");

                var entries = new Dictionary<string, T>(StringComparer.Ordinal);
                for (int i = 0; i < rows.Count; i++)
                {
                    id = null;
                    if (rows[i] is not JObject row)
                        throw new FormatException($"levels[{i}] · Cần đối tượng.");
                    if (row["levelId"] == null)
                        throw new FormatException($"{row.Path}.levelId · Thiếu trường bắt buộc.");

                    id = Text(row, "levelId");
                    if (!ids.Contains(id))
                        throw new FormatException($"{row.Path}.levelId · Không thuộc danh mục.");
                    if (entries.ContainsKey(id))
                        throw new FormatException($"{row.Path}.levelId · ID trùng.");
                    entries.Add(id, readRow(row));
                }
                id = null;
                reader.CheckSyntax();
                return entries;
            }
            catch (JsonReaderException error)
            {
                string field = string.IsNullOrEmpty(error.Path) ? "$" : error.Path;
                string entry = field.StartsWith("levels[", StringComparison.Ordinal) ? reader.EntryId : null;
                throw new FormatException(LevelLoadResult.Error(file, entry, field, error.Message), error);
            }
            catch (FormatException error)
            {
                throw new FormatException(LevelLoadResult.Error(file, id, error.Message), error);
            }
        }

        private static (int three, int two) Thresholds(JObject obj, string first, string second)
        {
            int three = Positive(obj, first);
            int two = Positive(obj, second);
            if (two <= three)
                throw new FormatException($"{obj[second].Path} · Phải lớn hơn {first}.");
            return (three, two);
        }

        private static int Positive(JObject obj, string field)
        {
            int value = Integer(obj, field);
            if (value <= 0)
                throw new FormatException($"{obj[field].Path} · Cần số nguyên dương.");
            return value;
        }

        private static TrafficConfig ReadTraffic(JObject row)
        {
            CheckFields(row, "levelId", "firstWarningMs", "warningMs", "crossingMs", "openAfterCrossingMs",
                "vehicle", "direction");
            string vehicle = Text(row, "vehicle");
            string direction = Text(row, "direction");
            if (vehicle != "Compact")
                throw new FormatException($"{row.Path}.vehicle · Chỉ hỗ trợ Compact.");
            if (direction != "LeftToRight")
                throw new FormatException($"{row.Path}.direction · Chỉ hỗ trợ LeftToRight.");

            return new TrafficConfig(Positive(row, "firstWarningMs"), Positive(row, "warningMs"),
                Positive(row, "crossingMs"), Positive(row, "openAfterCrossingMs"), vehicle, direction);
        }
    }
}
