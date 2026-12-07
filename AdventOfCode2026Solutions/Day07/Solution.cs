using AdventOfCode2026Solutions.Day07.Instructions;
using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07
{
    [Puzzle(2026, 7)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 7: Lava Flows";

        public string SolvePart1(string[] datasetLines)
        {
            Dictionary<string, Coordinate> locations = [];

            for(int i = 0;i< datasetLines.Length;i++)
            {
                var instruction = Instruction.Create(datasetLines[i]);
            }

            return "To be implemented";
        }

        public string SolvePart2(string[] datasetLines)
        {
            return "To be implemented";
        }
    }
}
