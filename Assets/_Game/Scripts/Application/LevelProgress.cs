using System;
using System.Collections.Generic;
using CarMatch.Domain;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace CarMatch.Application
{
    internal sealed class LevelProgress
    {
        internal const string Key = "CarMatch.Progress.v2";
        internal const string Legacy = "CarMatch.Progress.v1";

        private sealed class Record
        {
            internal int Preserved, TimeStars;
            internal long? Best;
            internal int Stars => Math.Max(Preserved, TimeStars);
        }

        private readonly Dictionary<string, Record> wins = new Dictionary<string, Record>();
        private readonly Func<string, string> read;
        private readonly Action<string, string> write;
        private string lastWonId;
        private bool imported, memoryOnly;
        internal string Warning { get; private set; }
        internal int Completed { get; private set; }
        internal int TotalStars { get; private set; }

        internal LevelProgress(IReadOnlyList<LevelDefinition> levels, Func<string, string> read,
            Action<string, string> write)
        {
            this.read = read ?? Read;
            this.write = write ?? Save;
            try
            {
                string current = this.read(Key);
                if (current == null || !Restore(current))
                {
                    string old = this.read(Legacy);
                    if (old != null)
                    {
                        Import(old, levels);
                        if (wins.Count > 0)
                        {
                            imported = true;
                            Persist();
                        }
                    }
                }
            }
            catch (Exception error)
            {
                Protect(error);
            }

            // Không tính màn ngoài danh mục hiện tại, vẫn giữ hồ sơ nếu màn trở lại.
            foreach (var level in levels)
                if (wins.TryGetValue(level.Id, out var record))
                {
                    Completed++;
                    TotalStars += record.Stars;
                }
        }

        private static string Read(string key) => PlayerPrefs.HasKey(key) ? PlayerPrefs.GetString(key) : null;

        private static void Save(string key, string json)
        {
            PlayerPrefs.SetString(key, json);
            PlayerPrefs.Save();
        }

        private static T Field<T>(JObject obj, string key, JTokenType type)
        {
            var field = obj?[key];
            if (field == null || field.Type != type)
                throw new FormatException(key);
            return field.Value<T>();
        }

        private static JObject Parse(string json, int version)
        {
            var root = JObject.Parse(json, new JsonLoadSettings
            {
                DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
            });
            if (Field<int>(root, "version", JTokenType.Integer) != version || !(root["records"] is JArray))
                throw new FormatException("version/records");
            return root;
        }

        private bool Restore(string json)
        {
            try
            {
                var data = Parse(json, 2);
                imported = Field<bool>(data, "importedV1", JTokenType.Boolean);
                lastWonId = Field<string>(data, "lastWonId", JTokenType.String);
                foreach (var item in data["records"])
                {
                    var row = item as JObject;
                    string id = Field<string>(row, "levelId", JTokenType.String);
                    int preserved = Field<int>(row, "preservedStars", JTokenType.Integer);
                    int timed = Field<int>(row, "bestTimeStars", JTokenType.Integer);
                    bool hasTime = Field<bool>(row, "hasTime", JTokenType.Boolean);
                    long cs = Field<long>(row, "bestTimeCs", JTokenType.Integer);
                    if (string.IsNullOrWhiteSpace(id) || !Field<bool>(row, "won", JTokenType.Boolean) ||
                        preserved < 0 || preserved > 3 || wins.ContainsKey(id) ||
                        (hasTime ? cs < 0 || timed < 1 || timed > 3 : cs != 0 || timed != 0 || preserved == 0))
                        throw new FormatException(id);
                    wins.Add(id, new Record { Preserved = preserved, Best = hasTime ? cs : (long?)null, TimeStars = timed });
                }
                if (wins.Count == 0 ? lastWonId != "" : !wins.ContainsKey(lastWonId))
                    throw new FormatException("lastWonId");
                return true;
            }
            catch (Exception error)
            {
                wins.Clear();
                lastWonId = null;
                imported = false;
                Warning = "Không thể đọc tiến độ";
                Debug.LogWarning(Warning + " (" + error.GetType().Name + ")");
                // Không cho ghi v2 nếu chưa bảo vệ nguyên văn bản lỗi.
                try
                {
                    string key = Key + ".backup." + Guid.NewGuid().ToString("N");
                    if (read(key) != null)
                        throw new InvalidOperationException();
                    VerifyWrite(key, json);
                }
                catch (Exception failure)
                {
                    Protect(failure);
                }
                return false;
            }
        }

        private void Import(string json, IReadOnlyList<LevelDefinition> levels)
        {
            var data = Parse(json, 1);
            var minimum = new Dictionary<string, int>();
            foreach (var level in levels)
                minimum.Add(level.Id, level.Cars.Count);
            foreach (var item in data["records"])
            {
                var row = item as JObject;
                if (row?["levelId"]?.Type != JTokenType.String || row["won"]?.Type != JTokenType.Boolean ||
                    !row.Value<bool>("won") || row["bestStars"]?.Type != JTokenType.Integer ||
                    !int.TryParse(row["bestStars"].ToString(), out int stars) || stars < 1 || stars > 3 ||
                    row["bestSteps"]?.Type != JTokenType.Integer ||
                    !int.TryParse(row["bestSteps"].ToString(), out int steps) || steps <= 0 ||
                    string.IsNullOrWhiteSpace(row.Value<string>("levelId")) ||
                    (minimum.TryGetValue(row.Value<string>("levelId"), out int count) && steps < count))
                {
                    if (!memoryOnly)
                        Warning = "Thiếu dữ liệu tiến độ cũ";
                    continue;
                }
                string id = row.Value<string>("levelId");
                if (!wins.TryGetValue(id, out var record))
                    wins.Add(id, record = new Record());
                record.Preserved = Math.Max(record.Preserved, stars);
                lastWonId = id;
            }
            string last = data["lastWonId"]?.ToString();
            if (last != null && wins.ContainsKey(last))
                lastWonId = last;
        }

        private void Protect(Exception error)
        {
            memoryOnly = true;
            Warning = "Chỉ lưu trong phiên";
            Debug.LogWarning(Warning + " (" + error.GetType().Name + ")");
        }

        private void VerifyWrite(string key, string json)
        {
            write(key, json);
            if (read(key) != json)
                throw new InvalidOperationException("Không xác nhận được dữ liệu vừa lưu.");
        }

        private void Persist()
        {
            if (memoryOnly)
                return;
            var records = new JArray();
            foreach (var pair in wins)
            {
                Record record = pair.Value;
                records.Add(new JObject
                {
                    ["levelId"] = pair.Key, ["won"] = true, ["preservedStars"] = record.Preserved,
                    ["hasTime"] = record.Best.HasValue, ["bestTimeCs"] = record.Best.GetValueOrDefault(),
                    ["bestTimeStars"] = record.TimeStars
                });
            }
            var data = new JObject
            {
                ["version"] = 2, ["lastWonId"] = lastWonId ?? "", ["importedV1"] = imported, ["records"] = records
            };
            try
            {
                VerifyWrite(Key, data.ToString(Formatting.None));
            }
            catch (Exception error)
            {
                Protect(error);
            }
        }

        internal int Stars(string id) => wins.TryGetValue(id, out var record) ? record.Stars : 0;
        internal bool KeepsLegacyStars(string id) =>
            wins.TryGetValue(id, out var record) && record.Preserved > record.TimeStars;
        internal long? BestTimeCs(string id) => wins.TryGetValue(id, out var record) ? record.Best : null;

        internal bool Unlocked(IReadOnlyList<LevelDefinition> levels, int index) =>
            index >= 0 && index < levels.Count &&
            (index == 0 || wins.ContainsKey(levels[index].Id) || wins.ContainsKey(levels[index - 1].Id));

        internal int ContinueIndex(IReadOnlyList<LevelDefinition> levels)
        {
            int last = levels.Count - 1;
            for (int i = 0; i < levels.Count; i++)
            {
                if (!wins.ContainsKey(levels[i].Id))
                    return i;
                if (levels[i].Id == lastWonId)
                    last = i;
            }
            return last;
        }

        internal void RecordWin(string id, int stars, long scoreCs)
        {
            if (!wins.TryGetValue(id, out var record))
            {
                wins.Add(id, record = new Record());
                Completed++;
            }
            TotalStars += Math.Max(0, stars - record.Stars);
            record.TimeStars = Math.Max(stars, record.TimeStars);
            record.Best = Math.Min(scoreCs, record.Best ?? scoreCs);
            lastWonId = id;
            Persist();
        }
    }
}
