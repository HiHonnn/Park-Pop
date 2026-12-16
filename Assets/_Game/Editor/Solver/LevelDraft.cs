using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CarMatch.Data;
using CarMatch.Domain;
using CarMatch.Solver;
using Newtonsoft.Json;

namespace CarMatch.Editor.Solver
{
    [Serializable]
    internal sealed class LevelDraft
    {
        internal enum Brush { Empty, Wall, Exit, Car }

        [Serializable]
        internal sealed class Tile
        {
            public int X, Y, Id;
            public Brush Kind;
            public CarColor Color;
        }

        public string Id = "draft_01";
        public string DisplayName = "Màn mới";
        public int Order = 1;
        public int Width = 7, Height = 7;
        public List<Tile> Tiles = new List<Tile>();

        // ID mới tăng dần và bỏ qua mọi ID từ tệp gốc, kể cả xe đã xóa trong phiên.
        public List<int> ImportedIds = new List<int>();
        public int NextId;

        internal void Resize(int width, int height)
        {
            if (width < 1 || width > 64 || height < 1 || height > 64)
                throw new ArgumentException("Mỗi chiều phải từ 1 đến 64 ô.");
            if (Tiles.Any(tile => tile.X >= width || tile.Y >= height))
                throw new ArgumentException("Hãy xóa các ô nằm ngoài kích thước mới trước khi thu nhỏ.");
            Width = width;
            Height = height;
        }

        internal void Paint(int x, int y, Brush brush, CarColor color = CarColor.Red)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                throw new ArgumentException("Tọa độ nằm ngoài bàn.");
            Tile tile = Tiles.Find(item => item.X == x && item.Y == y);
            if (brush == Brush.Empty)
            {
                if (tile != null)
                    Tiles.Remove(tile);
                return;
            }
            if (tile == null)
            {
                tile = new Tile { X = x, Y = y };
                Tiles.Add(tile);
            }
            if (brush == Brush.Car && tile.Kind != Brush.Car)
            {
                while (ImportedIds.Contains(NextId))
                    NextId++;
                tile.Id = NextId++;
            }
            tile.Kind = brush;
            tile.Color = color;
        }

        internal static LevelDraft Parse(string source, string json)
        {
            LevelDefinition level = Validate(source, json);
            var draft = new LevelDraft
            {
                Id = level.Id, Order = level.Order, DisplayName = level.DisplayName,
                Width = level.Width, Height = level.Height
            };
            foreach (Cell wall in level.Walls)
                draft.Tiles.Add(new Tile { X = wall.X, Y = wall.Y, Kind = Brush.Wall });
            foreach (Cell exit in level.Exits)
                draft.Tiles.Add(new Tile { X = exit.X, Y = exit.Y, Kind = Brush.Exit });
            foreach (CarDefinition car in level.Cars)
            {
                draft.Tiles.Add(new Tile
                {
                    X = car.Position.X, Y = car.Position.Y, Kind = Brush.Car, Id = car.Id, Color = car.Color
                });
                draft.ImportedIds.Add(car.Id);
            }
            return draft;
        }

        private string ToJson()
        {
            var cells = Tiles.ToLookup(tile => tile.Kind);
            return JsonConvert.SerializeObject(new
            {
                schemaVersion = 1, id = Id, order = Order, displayName = DisplayName,
                width = Width, height = Height, holderCapacity = 7,
                walls = cells[Brush.Wall].Select(t => new { x = t.X, y = t.Y }),
                exits = cells[Brush.Exit].Select(t => new { x = t.X, y = t.Y }),
                cars = cells[Brush.Car].Select(t => new { id = t.Id, color = t.Color.ToString(), x = t.X, y = t.Y })
            }, Formatting.Indented);
        }

        private static LevelDefinition Validate(string source, string json)
        {
            var result = LevelValidator.Parse(source, json);
            if (!result.Success)
                throw new InvalidDataException(string.Join("\n", result.Errors));
            return result.Levels[0];
        }

        internal LevelDefinition Validate() => Validate("Bản nháp", ToJson());

        internal string Export()
        {
            string json = ToJson();
            Validate("Bản nháp", json);
            return json;
        }

        internal SolverResult Solve(SearchOptions options, Action<string> reportParkingIssue = null)
        {
            LevelDefinition level = Validate();
            var result = PuzzleSolver.Solve(level, PuzzleRules.CreateInitialState(level), options);
            if (result.Status == SolverStatus.Solvable)
            {
                string error = SolverMenu.CheckReplay(level, result.SolutionCarIds, result.PeakHolderUsage,
                    reportParkingIssue);
                if (error != null)
                    throw new InvalidDataException($"Replay thất bại · {error}");
            }
            return result;
        }
    }
}
