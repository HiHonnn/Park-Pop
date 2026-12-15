using System;
using System.Collections.Generic;
using CarMatch.Domain;

namespace CarMatch.Data
{
    public sealed class LevelLoadResult
    {
        public bool Success => Errors.Count == 0;
        public IReadOnlyList<LevelDefinition> Levels { get; }
        public IReadOnlyList<string> Errors { get; }

        private LevelLoadResult(IEnumerable<LevelDefinition> levels, IEnumerable<string> errors)
        {
            Levels = new List<LevelDefinition>(levels).AsReadOnly();
            Errors = new List<string>(errors).AsReadOnly();
        }

        internal static LevelLoadResult Loaded(IEnumerable<LevelDefinition> levels) =>
            new LevelLoadResult(levels, Array.Empty<string>());

        internal static LevelLoadResult Failed(IEnumerable<string> errors) =>
            new LevelLoadResult(Array.Empty<LevelDefinition>(), errors);

        internal static string Error(string source, string id, string path, string reason) =>
            Error(source, id, $"{path} · {reason}");

        internal static string Error(string source, string id, string detail)
        {
            string name = string.IsNullOrWhiteSpace(source) ? "(nguồn không tên)" : source;
            string level = id == null ? "" : $" [id={id}]";
            return $"{name}{level} · {detail}";
        }
    }
}
