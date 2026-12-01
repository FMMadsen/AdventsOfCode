using Common;

namespace AdventOfCode2024Solutions.Day12
{
    [Puzzle(2024, 12)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 12: Garden Groups";

        public string SolvePart1(string[] datasetLines)
        {
            var map = new GardenPlotMap(datasetLines);
            return map.CalculateTotalPriceOfFences().ToString();
        }

        public string SolvePart2(string[] datasetLines)
        {
            var map = new GardenPlotMap(datasetLines);
            return map.CalculateTotalPriceOfFencesWithDiscount().ToString();
        }
    }
}
