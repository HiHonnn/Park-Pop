namespace CarMatch.Domain
{
    public enum CarColor
    {
        Red, Blue, Green, Yellow, Purple
    }

    public sealed class CarDefinition
    {
        public int Id { get; }
        public CarColor Color { get; }
        public Cell Position { get; }

        public CarDefinition(int id, CarColor color, Cell position)
        {
            Id = id;
            Color = color;
            Position = position;
        }
    }
}
