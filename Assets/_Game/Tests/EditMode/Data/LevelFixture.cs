namespace CarMatch.Tests.EditMode.Data
{
    internal static class LevelFixture
    {
        internal const string Json = @"{
            ""schemaVersion"":1, ""id"":""sample"", ""order"":4, ""displayName"":""Test"",
            ""width"":4, ""height"":3, ""holderCapacity"":7,
            ""walls"":[{""x"":3,""y"":0}],
            ""exits"":[{""x"":0,""y"":2}],
            ""cars"":[
                {""id"":0,""color"":""Red"",""x"":0,""y"":0},
                {""id"":9,""color"":""Red"",""x"":1,""y"":0},
                {""id"":2147483647,""color"":""Red"",""x"":2,""y"":0}
            ]
        }";

        internal static string Level(string id, int order) =>
            Json.Replace("sample", id).Replace("\"order\":4", $"\"order\":{order}");
    }
}
