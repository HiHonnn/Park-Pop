using System;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CarMatch.Data
{
    internal sealed class LevelJsonReader : JsonTextReader
    {
        // Json.NET chấp nhận cả comment, nháy đơn, dấu phẩy cuối và số bát phân.
        // Sau khi kiểm tra cấu trúc, v1 chỉ còn chuỗi, số nguyên và dấu phân cách.
        private static readonly Regex StrictTokens = new Regex(
            @"\A(?>[ \t\r\n{}\[\]:]+|,(?![ \t\r\n]*[}\]])|-?(?:0|[1-9][0-9]*)(?![0-9])|" +
            @"""(?>[^""\\\x00-\x1f]+|\\[""\\/bfnrtu])*"")*\z");

        private static readonly JsonLoadSettings Settings = new JsonLoadSettings
        {
            DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
        };

        private readonly string json;
        internal string LevelId { get; private set; }

        internal LevelJsonReader(string json) : base(new StringReader(json ?? ""))
        {
            this.json = json;
            DateParseHandling = DateParseHandling.None;
        }

        public override bool Read()
        {
            if (!base.Read())
                return false;

            // Giữ ID đã đọc để báo nguồn ngay cả khi phần sau sai cú pháp.
            if (Depth == 1 && TokenType == JsonToken.String && Path == "id")
                LevelId = (string)Value;
            return true;
        }

        internal LevelDto ReadLevel()
        {
            JObject root = JObject.Load(this, Settings);
            if (Read())
                throw new FormatException("$ · Có dữ liệu thừa sau đối tượng màn.");

            CheckFields(root, "schemaVersion", "id", "order", "displayName", "width", "height",
                "holderCapacity", "walls", "exits", "cars");
            var level = new LevelDto
            {
                schemaVersion = Integer(root, "schemaVersion"),
                id = Text(root, "id"),
                order = Integer(root, "order"),
                displayName = Text(root, "displayName"),
                width = Integer(root, "width"),
                height = Integer(root, "height"),
                holderCapacity = Integer(root, "holderCapacity"),
                walls = ReadArray(root, "walls", ReadCell),
                exits = ReadArray(root, "exits", ReadCell),
                cars = ReadArray(root, "cars", ReadCar)
            };

            if (!StrictTokens.IsMatch(json))
                throw new FormatException("$ · Cú pháp JSON không chuẩn.");
            return level;
        }

        private static CellDto ReadCell(JObject obj)
        {
            CheckFields(obj, "x", "y");
            return new CellDto { x = Integer(obj, "x"), y = Integer(obj, "y") };
        }

        private static CarDto ReadCar(JObject obj)
        {
            CheckFields(obj, "id", "color", "x", "y");
            return new CarDto
            {
                id = Integer(obj, "id"),
                color = Text(obj, "color"),
                x = Integer(obj, "x"),
                y = Integer(obj, "y")
            };
        }

        private static void CheckFields(JObject obj, params string[] fields)
        {
            foreach (JProperty property in obj.Properties())
            {
                if (Array.IndexOf(fields, property.Name) < 0)
                    throw new FormatException($"{property.Path} · Trường không thuộc schema v1.");
            }
            foreach (string field in fields)
            {
                if (obj[field] == null)
                {
                    string prefix = obj.Parent == null ? "" : obj.Path + ".";
                    throw new FormatException($"{prefix}{field} · Thiếu trường bắt buộc.");
                }
            }
        }

        private static int Integer(JObject obj, string field)
        {
            JToken token = obj[field];
            if (token.Type != JTokenType.Integer || ((JValue)token).Value is not long value ||
                value < int.MinValue || value > int.MaxValue)
                throw new FormatException($"{token.Path} · Cần số nguyên Int32.");
            return (int)value;
        }

        private static string Text(JObject obj, string field)
        {
            JToken token = obj[field];
            if (token.Type != JTokenType.String)
                throw new FormatException($"{token.Path} · Cần chuỗi.");
            return (string)token;
        }

        private static T[] ReadArray<T>(JObject obj, string field, Func<JObject, T> readItem)
        {
            if (obj[field] is not JArray array)
                throw new FormatException($"{field} · Cần mảng.");

            var items = new T[array.Count];
            for (int i = 0; i < items.Length; i++)
            {
                if (array[i] is not JObject item)
                    throw new FormatException($"{field}[{i}] · Cần đối tượng.");
                items[i] = readItem(item);
            }
            return items;
        }
    }
}
