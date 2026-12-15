using System;

namespace CarMatch.Data
{
    [Serializable]
    internal sealed class LevelDto
    {
        public int schemaVersion;
        public string id;
        public int order;
        public string displayName;
        public int width;
        public int height;
        public int holderCapacity;
        public CellDto[] walls;
        public CellDto[] exits;
        public CarDto[] cars;
    }

    [Serializable]
    internal class CellDto
    {
        public int x;
        public int y;
    }

    [Serializable]
    internal sealed class CarDto : CellDto
    {
        public int id;
        public string color;
    }
}
