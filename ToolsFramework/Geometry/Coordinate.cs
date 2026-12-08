using System;

namespace ToolsFramework.Geometry
{
    public class Coordinate
    {
        public long X { get; private set; }
        public long Y { get; private set; }

        public static Coordinate Create(long x, long y)
        {
            return new Coordinate
            {
                X = x,
                Y = y,
            };
        }

        public static T FromCoordinateStringXY<T>(string input)
            where T : Coordinate, new()
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Input cannot be null or empty.", nameof(input));

            var parts = input.Split(',');
            if (parts.Length != 2)
                throw new FormatException("Input must be in the format 'number,number'.");

            if (!long.TryParse(parts[0].Trim(), out long x))
                throw new FormatException("X coordinate is not a valid long.");

            if (!long.TryParse(parts[1].Trim(), out long y))
                throw new FormatException("Y coordinate is not a valid long.");

            return new T()
            {
                X = x,
                Y = y,
            };
        }

        public override string ToString()
        {
            return $"{X},{Y}";
        }

        public void ChangeCoordinates(long x, long y)
        {
            X = x;
            Y = y;
        }

        public static Coordinate FindPositionBetweenCoordinates(Coordinate coordinate1, Coordinate coordinate2)
        {
            ArgumentNullException.ThrowIfNull(coordinate1, nameof(coordinate1));
            ArgumentNullException.ThrowIfNull(coordinate2, nameof(coordinate2));

            var xMin = Math.Min(coordinate1.X, coordinate2.X);
            var xMax = Math.Max(coordinate1.X, coordinate2.X);
            var yMin = Math.Min(coordinate1.Y, coordinate2.Y);
            var yMax = Math.Max(coordinate1.Y, coordinate2.Y);

            var deltaX = xMax - xMin;
            var deltaY = yMax - yMin;

            return new Coordinate()
            {
                X = xMin + (deltaX / 2),
                Y = yMin + (deltaY / 2),
            };
        }
    }
}