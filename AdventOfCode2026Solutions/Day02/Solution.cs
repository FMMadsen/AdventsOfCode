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
            Dictionary<char, string> travelDistancesDictionary = new()
            {
                { 'r', "-oygbvr" },
                { 'o', "-ygbvro" },
                { 'y', "-gbvroy" },
                { 'g', "-bvroyg" },
                { 'b', "-vroygb" },
                { 'v', "-roygbv" }
            };
            Dictionary<char, int> wayPointColorCount = new() { { 'r', 0 }, { 'o', 0 }, { 'y', 0 }, { 'g', 0 }, { 'b', 0 }, { 'v', 0 } };

            foreach (char color in datasetLines[0])
                wayPointColorCount[color] += 1;

            int distanceTravelled = 0;
            var currentPosition = 'r';
            bool hasMoreColors = true;
            
            while (hasMoreColors)
            {
                var currentDistanceSchema = travelDistancesDictionary[currentPosition];
                var distanceToNext = 0;

                for(int d = 6; d > 0; d--)
                {
                    var prefferedNextColor = currentDistanceSchema[d];

                    if (wayPointColorCount[prefferedNextColor]>0)
                    {
                        distanceToNext = d;
                        wayPointColorCount[prefferedNextColor] -= 1;
                        currentPosition = prefferedNextColor;
                        break;
                    }
                }

                if(distanceToNext == 0)
                    hasMoreColors = false;

                distanceTravelled += distanceToNext;
            }

            return distanceTravelled.ToString();
        }
    }
}