using System;
using System.Collections.Generic;
using CarMatch.Domain;
using UnityEngine;

namespace CarMatch.Application
{
    // Chỉ lưu dữ liệu lượt thắng. Danh mục đang chơi quyết định số màn và thứ tự.
    internal sealed class LevelProgress
    {
        private const string Key = "CarMatch.Progress.v1";

        [Serializable]
        private sealed class SaveData
        {
            public int version;
            public string lastWonId;
            public List<Record> records;
        }

        [Serializable]
        private sealed class Record
        {
            public string levelId;
            public bool won;
            public int bestStars;
            public int bestSteps;
        }

        private readonly Dictionary<string, Record> wins = new Dictionary<string, Record>();
        private readonly Action<string> write;
        private string lastWonId;
        internal string Warning { get; private set; }
        internal int Completed => wins.Count;
        internal int TotalStars { get; private set; }

        internal LevelProgress(IReadOnlyList<LevelDefinition> levels, Func<string> read, Action<string> write)
        {
            this.write = write ?? Save;
            try
            {
                string json = read != null ? read() : PlayerPrefs.GetString(Key, "");
                if (string.IsNullOrEmpty(json))
                    return;

                SaveData data = JsonUtility.FromJson<SaveData>(json);
                if (data == null || data.version != 1 || data.records == null)
                    throw new FormatException();

                var known = new Dictionary<string, int>();
                foreach (LevelDefinition level in levels)
                    known.Add(level.Id, level.Cars.Count);

                foreach (Record record in data.records)
                {
                    if (record == null || string.IsNullOrWhiteSpace(record.levelId) ||
                        record.bestStars < 1 || record.bestStars > 3 || !record.won ||
                        record.bestSteps <= 0 || wins.ContainsKey(record.levelId))
                        throw new FormatException();
                    if (!known.TryGetValue(record.levelId, out int minimum))
                        continue;
                    if (record.bestSteps < minimum)
                        throw new FormatException();
                    wins.Add(record.levelId, record);
                    TotalStars += record.bestStars;
                }
                lastWonId = data.lastWonId;
            }
            catch (Exception error)
            {
                wins.Clear();
                TotalStars = 0;
                Warning = "Không thể đọc tiến độ";
                Debug.LogWarning(Warning + " (" + error.GetType().Name + ")");
            }
        }

        private static void Save(string json)
        {
            PlayerPrefs.SetString(Key, json);
            PlayerPrefs.Save();
        }

        internal int Stars(string id) => wins.TryGetValue(id, out Record record) ? record.bestStars : 0;
        internal int Steps(string id) => wins.TryGetValue(id, out Record record) ? record.bestSteps : 0;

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

        internal void RecordWin(string id, int stars, int steps)
        {
            if (!wins.TryGetValue(id, out Record record))
            {
                record = new Record { levelId = id, won = true, bestSteps = steps };
                wins.Add(id, record);
            }
            TotalStars += Math.Max(0, stars - record.bestStars);
            record.bestStars = Math.Max(stars, record.bestStars);
            record.bestSteps = Math.Min(steps, record.bestSteps);
            lastWonId = id;

            try
            {
                write(JsonUtility.ToJson(new SaveData
                {
                    version = 1,
                    lastWonId = lastWonId,
                    records = new List<Record>(wins.Values)
                }));
                Warning = null;
            }
            catch (Exception error)
            {
                Warning = "Chỉ lưu trong phiên";
                Debug.LogWarning(Warning + " (" + error.GetType().Name + ")");
            }
        }
    }
}
