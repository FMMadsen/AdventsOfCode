using AdventOfCode2026Solutions.Day07.Instructions;

namespace AdventOfCode2026Solutions.Day07
{
    [Puzzle(2026, 7)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 7: Lava Flows";

        public string SolvePart1(string[] datasetLines)
        {
            var fgColorInitial = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Blue;

            Dictionary<string, Location> locations = [];

            for (int i = 0; i < datasetLines.Length; i++)
            {
                var instruction = Instruction.Create(datasetLines[i]);
                InitializeLocation(locations, instruction);
            }

            var numberOfResolvedLocations = locations.Values.Count(l => l.HasCoordinate);
            var numberOfUnresolvedLocations = locations.Values.Count(l => !l.HasCoordinate);
            Console.WriteLine($"Found {datasetLines.Length} instructions. Resulted in {locations.Count} locations. {numberOfResolvedLocations} with coordinates and {numberOfUnresolvedLocations} non-resolved");

            var shovel = GetShovel(locations);
            if (shovel == null) return "Shovel not found";
            if (shovel != null) Console.WriteLine($"Found shovel - resolving dependencies from Shovel...");

            shovel!.ResolveDependencies();

            numberOfResolvedLocations = locations.Values.Count(l => l.HasCoordinate);
            numberOfUnresolvedLocations = locations.Values.Count(l => !l.HasCoordinate);
            Console.WriteLine($"Now {numberOfResolvedLocations} with coordinates and {numberOfUnresolvedLocations} non-resolved");

            Console.ForegroundColor = fgColorInitial;
            return shovel.HasCoordinate ? shovel.CoordinateAsString : "Shovel has no coordinate";
        }

        public string SolvePart2(string[] datasetLines)
        {
            var fgColorInitial = Console.ForegroundColor;
            Console.ForegroundColor = ConsoleColor.Blue;

            Dictionary<string, Location> locations = [];

            for (int i = 0; i < datasetLines.Length; i++)
            {
                var instruction = Instruction.Create(datasetLines[i]);
                InitializeLocation(locations, instruction);
            }

            var X = locations.Values.FirstOrDefault(l => l.Name.Contains('x', StringComparison.OrdinalIgnoreCase));

            // Keep resolving all dependencies in iterations of first dependency, then the reverse dependency
            // until there are no more progress.
            //var doContinue = true;
            var numberOfResolvedLocations = locations.Values.Count(l => l.HasCoordinate);
            for (int i = 0; i < 10; i++)
            {
                PrintStatus(locations);

                var unresolvedLocations = locations.Values.Where(l => !l.HasCoordinate).ToList();
                foreach (var location in unresolvedLocations)
                    location.ResolveDependencies();

                PrintStatus(locations);

                unresolvedLocations = locations.Values.Where(l => !l.HasCoordinate).ToList();
                foreach (var location in unresolvedLocations)
                    location.ResolveReverseDependencies();

                var newNumberOfResolvedLocations = locations.Values.Count(l => l.HasCoordinate);


                //if (newNumberOfResolvedLocations == numberOfResolvedLocations)
                //    doContinue = false;
                //else
                //{
                //    numberOfResolvedLocations = newNumberOfResolvedLocations;
                //}
            }

            PrintStatus(locations);

            if (X == null) return "X is not found";

            Console.ForegroundColor = fgColorInitial;
            return X.HasCoordinate ? X.CoordinateAsString : "X has no coordinate :-(";
        }

        private static void PrintStatus(Dictionary<string, Location> locations)
        {
            var numberOfResolvedLocations = locations.Values.Count(l => l.HasCoordinate);
            var numberOfUnresolvedLocations = locations.Values.Count(l => !l.HasCoordinate);
            Console.WriteLine($"Status counters: Locations with coordinate:{numberOfResolvedLocations} locations withhout coordinates: {numberOfUnresolvedLocations}.");
        }

        private static void InitializeLocation(Dictionary<string, Location> locations, Instruction instruction)
        {
            if (!locations.TryGetValue(instruction.LocationName, out Location? location))
            {
                location = new() { Name = instruction.LocationName };
                locations.Add(location.Name, location);
            }
            location.IsShovel = instruction.IsShovel;

            switch (instruction.InstructionType)
            {
                case InstructionTypes.FixedPosition:
                    InitializeLocation(locations, (FixedPositionInstruction)instruction, location);
                    break;
                case InstructionTypes.IsBetween:
                    InitializeLocation(locations, (InBetweenInstruction)instruction, location);
                    break;
                case InstructionTypes.RelativePosition:
                    InitializeLocation(locations, (RelativePositionInstruction)instruction, location);
                    break;
            }
        }

        private static void InitializeLocation(Dictionary<string, Location> locations, FixedPositionInstruction instruction, Location location)
        {
            location.SetFixedLocation(instruction.Coordinate);
        }

        private static void InitializeLocation(Dictionary<string, Location> locations, InBetweenInstruction instruction, Location location)
        {
            if (!locations.TryGetValue((string)instruction.LocationBetweenNameA, out Location? locA))
            {
                locA = new() { Name = instruction.LocationBetweenNameA };
                locations.Add(locA.Name, locA);
            }
            if (!locations.TryGetValue((string)instruction.LocationBetweenNameB, out Location? locB))
            {
                locB = new() { Name = instruction.LocationBetweenNameB };
                locations.Add(locB.Name, locB);
            }
            location.SetBetweenInformation(locA, locB);
        }

        private static void InitializeLocation(Dictionary<string, Location> locations, RelativePositionInstruction instruction, Location location)
        {
            if (!locations.TryGetValue(instruction.RelativePositionedLocationName, out Location? loc))
            {
                loc = new() { Name = instruction.RelativePositionedLocationName };
                locations.Add(loc.Name, loc);
            }
            location.SetRelativeLocation(loc, instruction.RelativePosition);
        }

        private static Location? GetShovel(Dictionary<string, Location> locations) => locations.Values.FirstOrDefault(kvp => kvp.IsShovel);
    }
}