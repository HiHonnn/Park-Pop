using System;
using System.Collections.Generic;

namespace CarMatch.Domain
{
    public sealed class LevelDefinition
    {
        private readonly Dictionary<int, CarDefinition> carsById;

        public string Id { get; }
        public int Order { get; }
        public string DisplayName { get; }
        public int Width { get; }
        public int Height { get; }
        public int HolderCapacity { get; }
        public IReadOnlyList<Cell> Walls { get; }
        public IReadOnlyList<Cell> Exits { get; }
        public IReadOnlyList<CarDefinition> Cars { get; }

        public LevelDefinition(string id, int order, string displayName, int width, int height,
            int holderCapacity, IReadOnlyList<Cell> walls, IReadOnlyList<Cell> exits,
            IReadOnlyList<CarDefinition> cars)
        {
            if (holderCapacity < 1 || holderCapacity > 64)
                throw new ArgumentOutOfRangeException(nameof(holderCapacity));

            Id = id;
            Order = order;
            DisplayName = displayName;
            Width = width;
            Height = height;
            HolderCapacity = holderCapacity;
            Walls = new List<Cell>(walls).AsReadOnly();
            Exits = new List<Cell>(exits).AsReadOnly();
            Cars = new List<CarDefinition>(cars).AsReadOnly();

            carsById = new Dictionary<int, CarDefinition>(Cars.Count);
            foreach (CarDefinition car in Cars)
                carsById.Add(car.Id, car);
        }

        public CarDefinition GetCar(int carId) => carsById[carId];
    }
}
