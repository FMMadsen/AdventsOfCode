using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07
{
    public class Location
    {
        public required string LocationName { get; init; }

        public Coordinate? Coordinate { get; set; }
    }
}
