namespace ToolsFramework.Geometry
{
    public class CoordinateDouble
    {
        public double X { get; set; }
        public double Y { get; set; }

        public static CoordinateDouble Create(double x, double y)
        {
            return new CoordinateDouble
            {
                X = x,
                Y = y,
            };
        }

        public override string ToString()
        {
            return $"{X},{Y}";
        }
    }
}