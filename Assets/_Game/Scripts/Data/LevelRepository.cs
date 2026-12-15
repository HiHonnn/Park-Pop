using System;
using System.Collections.Generic;
using CarMatch.Domain;
using UnityEngine;

namespace CarMatch.Data
{
    public static class LevelRepository
    {
        public static LevelLoadResult LoadAll()
        {
            return Load(ReadAssets(Resources.LoadAll<TextAsset>("Levels")));
        }

        private static IEnumerable<KeyValuePair<string, string>> ReadAssets(TextAsset[] assets)
        {
            foreach (TextAsset asset in assets)
                yield return new KeyValuePair<string, string>(asset.name, asset.text);
        }

        public static LevelLoadResult LoadFromJson(IReadOnlyDictionary<string, string> sources)
        {
            return Load(sources);
        }

        private static LevelLoadResult Load(IEnumerable<KeyValuePair<string, string>> sources)
        {
            var levels = new List<LevelDefinition>();
            var errors = new List<string>();
            var names = new HashSet<string>(StringComparer.Ordinal);
            var ids = new Dictionary<string, string>(StringComparer.Ordinal);
            var orders = new Dictionary<int, string>();

            if (sources != null)
            {
                foreach (var source in sources)
                {
                    LevelLoadResult result = LevelValidator.Parse(source.Key, source.Value);
                    LevelDefinition level = result.Success ? result.Levels[0] : null;
                    if (!names.Add(source.Key))
                        errors.Add(LevelLoadResult.Error(source.Key, level?.Id, "$", "Trùng tên nguồn."));

                    if (!result.Success)
                    {
                        errors.AddRange(result.Errors);
                        continue;
                    }

                    if (!ids.TryAdd(level.Id, source.Key))
                        errors.Add(LevelLoadResult.Error(source.Key, level.Id, "id",
                            $"Trùng ID với nguồn {ids[level.Id]}."));
                    if (!orders.TryAdd(level.Order, source.Key))
                        errors.Add(LevelLoadResult.Error(source.Key, level.Id, "order",
                            $"Thứ tự {level.Order} trùng với nguồn {orders[level.Order]}."));

                    levels.Add(level);
                }
            }

            if (names.Count == 0)
                errors.Add(LevelLoadResult.Error("Levels", null, "$", "Bộ màn rỗng."));
            if (errors.Count != 0)
                return LevelLoadResult.Failed(errors);

            levels.Sort((left, right) => left.Order.CompareTo(right.Order));
            return LevelLoadResult.Loaded(levels);
        }
    }
}
