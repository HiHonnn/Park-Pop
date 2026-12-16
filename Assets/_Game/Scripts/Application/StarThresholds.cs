using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace CarMatch.Application
{
    internal sealed class StarThresholds
    {
        [Serializable]
        private sealed class Config
        {
            public int version;
            public Entry[] levels;
        }

        [Serializable]
        private sealed class Entry
        {
            public string id;
            public int a;
            public int b;
        }

        private readonly Dictionary<string, Entry> byId = new Dictionary<string, Entry>();

        internal (int a, int b) For(string id) =>
            byId.TryGetValue(id, out Entry entry) ? (entry.a, entry.b) : (0, 1);

        internal static StarThresholds Load()
        {
            TextAsset asset = Resources.Load<TextAsset>("Scoring/Stars");
            if (!asset)
                throw new FormatException("Thiếu Scoring/Stars.");
            return Parse(asset.text);
        }

        internal static StarThresholds Parse(string json)
        {
            // JsonUtility gán 0 cho trường int bị thiếu. Kiểm tra kiểu trước
            // khi đọc để phân biệt ngưỡng a = 0 hợp lệ với cấu hình thiếu a.
            Config data;
            try
            {
                var root = JObject.Parse(json, new JsonLoadSettings
                {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                });
                if (root["version"]?.Type != JTokenType.Integer || root["levels"] is not JArray rows ||
                    rows.Count == 0)
                    throw new FormatException("Thiếu phiên bản hoặc danh sách ngưỡng sao.");

                foreach (JToken row in rows)
                    if (row.Type != JTokenType.Object || row["id"]?.Type != JTokenType.String ||
                        row["a"]?.Type != JTokenType.Integer || row["b"]?.Type != JTokenType.Integer ||
                        (long)row["a"] < 0 || (long)row["b"] > int.MaxValue || (long)row["a"] >= (long)row["b"])
                        throw new FormatException("Ngưỡng sao phải là số nguyên 0 <= a < b.");

                data = JsonUtility.FromJson<Config>(json);
                if (data == null || data.version != 1 || data.levels?.Length != rows.Count)
                    throw new FormatException("Phiên bản ngưỡng sao không hợp lệ.");
            }
            catch (Exception e) when (e is JsonException || e is ArgumentException || e is OverflowException)
            {
                throw new FormatException("Không đọc được Scoring/Stars.", e);
            }

            var result = new StarThresholds();
            foreach (Entry entry in data.levels)
                if (entry == null || string.IsNullOrWhiteSpace(entry.id) || entry.a < 0 ||
                    entry.b <= entry.a || !result.byId.TryAdd(entry.id, entry))
                    throw new FormatException("ID hoặc ngưỡng sao không hợp lệ.");
            return result;
        }
    }
}
