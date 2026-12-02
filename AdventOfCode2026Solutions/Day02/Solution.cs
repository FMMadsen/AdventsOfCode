namespace AdventOfCode2026Solutions.Day02
{
    [Puzzle(2026, 2)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 2: Fulminating Farmland";

        public string SolvePart1(string[] datasetLines)
        {
            var wayPointPattern = "roygbv";
            Dictionary<char, int> wayPointPositions = new(wayPointPattern.Select((chr, indx) => new KeyValuePair<char, int>(chr, indx)));
            var robotProgram = datasetLines[0];
            int distanceTravelled = 0;
            int wpPosFrom = 0;

            foreach (char to in robotProgram)
            {
                int wpPosTo = wayPointPositions[to];
                distanceTravelled += (wpPosFrom < wpPosTo) ? (wpPosTo - wpPosFrom) : wayPointPattern.Length - wpPosFrom + wpPosTo;
                wpPosFrom = wpPosTo;
            }

            return distanceTravelled.ToString();
        }

        public string SolvePart2(string[] datasetLines)
        {
            return "To be implemented";
        }
    }
}
