using AdventOfCode2026Solutions.Day07.Instructions;

namespace AdventOfCode2026Solutions.Day07
{
    [Puzzle(2026, 7)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 7: Lava Flows";


        // #######################  PART 1  #######################


        public string SolvePart1(string[] datasetLines)
        {
            var locations = InitializeLocationList(datasetLines);
            var locWithCoord = locations.Where(HasCoordinate).ToList();

            foreach (var l in locWithCoord)
            {
                l.TryResolveVectorPositions();
                l.TryResolveInlinePositions();
            }

            var shovel = GetShovel(locations);
            if (shovel == null) return "Shovel not found";
            PrintStatus(locations);
            return shovel.HasCoordinate ? shovel.CoordinateAsString : "Shovel has no coordinate";
        }

        // #######################  PART 2  #######################



        public string SolvePart2(string[] datasetLines)
        {
            var locations = InitializeLocationList(datasetLines);
            var locWithCoord = locations.Where(HasCoordinate).ToList();

            foreach (var l in locWithCoord)
            {
                l.TryResolveVectorPositions();
                l.TryResolveInlinePositions();
            }

            PrintStatus(locations);

            var X = GetX(locations);
            if (X == null) return "X not found";

            var countLocWithoutCoordinate = locations.Count(NotHaveCoordinate);
            var countLocWithoutCoordinateAndVector = locations.Where(NotHaveCoordinate).Where(HaveVectorPositions).Count();
            var countLocWithoutCoordinateAndInline = locations.Where(NotHaveCoordinate).Where(HasInlinePositions).Count();
            Console.WriteLine($"Locations without coordinate: {countLocWithoutCoordinate}. With Vector: {countLocWithoutCoordinateAndVector}. With Inline: {countLocWithoutCoordinateAndInline}");

            return X.HasCoordinate ? X.CoordinateAsString : "X has no coordinate :-(";
        }


        // #######################  HELPERS  #######################


        private static List<Location> InitializeLocationList(string[] instructionLines)
        {
            Dictionary<string, Location> locationsDictionary = [];

            for (int i = 0; i < instructionLines.Length; i++)
            {
                var instruction = Instruction.Create(instructionLines[i]);
                InitializeLocation(locationsDictionary, instruction);
            }
            return locationsDictionary.Values.ToList();
        }

        private static void InitializeLocation(Dictionary<string, Location> locations, Instruction instruction)
        {
            if (!locations.TryGetValue(instruction.LocationName, out Location? location))
            {
                location = new() { Name = instruction.LocationName };
                locations.Add(location.Name, location);
            }

            switch (instruction.InstructionType)
            {
                case InstructionTypes.FixedPosition:
                    Location.InitializeLocation(locations, (FixedPositionInstruction)instruction);
                    break;
                case InstructionTypes.IsBetween:
                    Location.InitializeLocation(locations, (InBetweenInstruction)instruction);
                    break;
                case InstructionTypes.RelativePosition:
                    Location.InitializeLocation(locations, (RelativePositionInstruction)instruction);
                    break;
            }
        }

        private static void PrintStatus(List<Location> locations)
        {
            var numberOfResolvedLocations = locations.Count(l => l.HasCoordinate);
            var numberOfUnresolvedLocations = locations.Count(l => !l.HasCoordinate);
            Console.WriteLine($"Status: {locations.Count} Locations - # {numberOfResolvedLocations} - ? {numberOfUnresolvedLocations}.");
        }

        private static Location? GetShovel(List<Location> locations) => locations.FirstOrDefault(l => l.Name.Contains("shovel", StringComparison.OrdinalIgnoreCase));
        private static Location? GetX(List<Location> locations) => locations.FirstOrDefault(l => l.Name.Contains('x', StringComparison.OrdinalIgnoreCase));


        private static bool HasCoordinate(Location l) => l.HasCoordinate;
        private static bool NotHaveCoordinate(Location l) => !l.HasCoordinate;
        private static bool HaveVectorPositions(Location l) => l.VectorPositions.Count > 0;
        private static bool HasInlinePositions(Location l) => l.InlinePositions.Count > 0;
        private static bool HasOneInlinePosition(Location l) => l.InlinePositions.Count == 1;
        private static bool HasMultipleInlinePositions(Location l) => l.InlinePositions.Count > 1;
        private static bool HasInlinePositionsWith0resolved(Location l) => l.InlinePositions.Any(ip => ip.Length == 3 && ip.Count(ip => ip.HasCoordinate) == 0);
        private static bool HasInlinePositionsWith1resolved(Location l) => l.InlinePositions.Count(ip => ip.Length == 3 && ip.Count(ip => ip.HasCoordinate) == 1) > 0;
        private static bool HasInlinePositionsWith2resolved(Location l) => l.InlinePositions.Count(ip => ip.Length == 3 && ip.Count(ip => ip.HasCoordinate) == 2) > 0;
        private static bool HasInlinePositionsWith3resolved(Location l) => l.InlinePositions.Count(ip => ip.Length == 3 && ip.Count(ip => ip.HasCoordinate) == 3) > 0;
    }
}