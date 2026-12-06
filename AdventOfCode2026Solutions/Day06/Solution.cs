namespace AdventOfCode2026Solutions.Day06
{
    [Puzzle(2026, 6)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 6: Obscured Airfield";

        public string SolvePart1(string[] datasetLines)
        {
            var airfield = new Airfield(datasetLines);

            //moving diagonally down untill finding the center.
            var maxMoves = airfield.AirfieldSize / 2; //centerColumn 
            
            Light lightInFocus = airfield.CornerLights[0];
            Light naboLight1 = lightInFocus.Connections[0];
            Light naboLight2 = lightInFocus.Connections[1];

            for (int i = 0; i < maxMoves; i++)
            {
                //Find next connection
                var intersectionLights = naboLight1.Connections.Intersect(naboLight2.Connections);
                var nextLight = intersectionLights.First(l => l.LightID != lightInFocus.LightID);

                var nextNaboLights = nextLight.Connections.Where(l=> l != naboLight1 && l != naboLight2).ToList();
                
                naboLight1 = nextNaboLights[0];
                naboLight2 = nextNaboLights[1];
                lightInFocus = nextLight;
            }

            return lightInFocus.LightID.ToString();
        }

        public string SolvePart2(string[] datasetLines)
        {
            return "To be implemented";
        }
    }
}
