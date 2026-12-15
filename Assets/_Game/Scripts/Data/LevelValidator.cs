using System;
using System.Collections.Generic;
using CarMatch.Domain;
using Newtonsoft.Json;

namespace CarMatch.Data
{
    public static class LevelValidator
    {
        public static LevelLoadResult Parse(string sourceName, string json)
        {
            using var reader = new LevelJsonReader(json);
            try
            {
                LevelDto dto = reader.ReadLevel();
                return LevelLoadResult.Loaded(new[] { Validate(dto) });
            }
            catch (JsonReaderException ex)
            {
                string path = string.IsNullOrEmpty(ex.Path) ? "$" : ex.Path;
                return LevelLoadResult.Failed(new[]
                {
                    LevelLoadResult.Error(sourceName, reader.LevelId, path, $"JSON không hợp lệ. {ex.Message}")
                });
            }
            catch (FormatException ex)
            {
                return LevelLoadResult.Failed(new[]
                {
                    LevelLoadResult.Error(sourceName, reader.LevelId, ex.Message)
                });
            }
        }

        private static LevelDefinition Validate(LevelDto dto)
        {
            if (dto.schemaVersion != 1)
                throw new FormatException("schemaVersion · Chỉ hỗ trợ phiên bản 1.");
            if (dto.id.Length == 0 || dto.id.IndexOfAny(new[] { '/', '\\' }) >= 0 ||
                Array.Exists(dto.id.ToCharArray(), char.IsWhiteSpace))
                throw new FormatException("id · ID rỗng, có khoảng trắng hoặc dấu phân cách đường dẫn.");
            if (string.IsNullOrWhiteSpace(dto.displayName))
                throw new FormatException("displayName · Tên màn không được rỗng.");
            if (dto.order < 1)
                throw new FormatException("order · Thứ tự phải dương.");
            if (dto.width < 1 || dto.width > 64)
                throw new FormatException("width · Chiều rộng phải từ 1 đến 64.");
            if (dto.height < 1 || dto.height > 64)
                throw new FormatException("height · Chiều cao phải từ 1 đến 64.");
            if (dto.holderCapacity != 7)
                throw new FormatException("holderCapacity · Khay phải có 7 ô.");
            if (dto.exits.Length == 0)
                throw new FormatException("exits · Cần ít nhất một lối thoát.");

            var occupied = new HashSet<Cell>();
            Cell Place(CellDto cell, string path)
            {
                if (cell.x < 0 || cell.x >= dto.width)
                    throw new FormatException($"{path}.x · Tọa độ ngoài chiều rộng màn.");
                if (cell.y < 0 || cell.y >= dto.height)
                    throw new FormatException($"{path}.y · Tọa độ ngoài chiều cao màn.");

                var position = new Cell(cell.x, cell.y);
                if (!occupied.Add(position))
                    throw new FormatException($"{path} · Ô ({cell.x}, {cell.y}) đã bị chiếm.");
                return position;
            }

            var walls = new Cell[dto.walls.Length];
            for (int i = 0; i < walls.Length; i++)
                walls[i] = Place(dto.walls[i], $"walls[{i}]");

            var exits = new Cell[dto.exits.Length];
            for (int i = 0; i < exits.Length; i++)
            {
                Cell exit = Place(dto.exits[i], $"exits[{i}]");
                if (exit.X != 0 && exit.Y != 0 && exit.X != dto.width - 1 && exit.Y != dto.height - 1)
                    throw new FormatException($"exits[{i}] · Lối thoát phải nằm trên biên.");
                exits[i] = exit;
            }

            int available = dto.width * dto.height - occupied.Count;
            if (dto.cars.Length == 0 || dto.cars.Length > available)
                throw new FormatException($"cars · Cần ít nhất một xe và tối đa {available} xe.");

            var cars = new CarDefinition[dto.cars.Length];
            var ids = new HashSet<int>();
            var counts = new Dictionary<CarColor, int>();
            for (int i = 0; i < cars.Length; i++)
            {
                CarDto car = dto.cars[i];
                if (car.id < 0 || !ids.Add(car.id))
                    throw new FormatException($"cars[{i}].id · ID xe {car.id} âm hoặc trùng.");
                if (!Enum.IsDefined(typeof(CarColor), car.color))
                    throw new FormatException($"cars[{i}].color · Màu '{car.color}' không hợp lệ.");

                CarColor color = (CarColor)Enum.Parse(typeof(CarColor), car.color);
                counts.TryGetValue(color, out int count);
                counts[color] = count + 1;
                cars[i] = new CarDefinition(car.id, color, Place(car, $"cars[{i}]"));
            }

            foreach (var pair in counts)
            {
                if (pair.Value % 3 != 0)
                    throw new FormatException($"cars · Số xe màu {pair.Key} ({pair.Value}) không chia hết cho 3.");
            }

            return new LevelDefinition(dto.id, dto.order, dto.displayName, dto.width, dto.height,
                dto.holderCapacity, walls, exits, cars);
        }
    }
}
