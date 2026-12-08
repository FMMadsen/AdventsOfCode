using AdventOfCode2026Solutions.Day07.Instructions;

namespace AdventOfCode2026Solutions.Day07
{
    [Puzzle(2026, 7)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 7: Lava Flows";

        public string SolvePart1(string[] datasetLines)
        {
            Dictionary<string, Location> locations = [];

            for (int i = 0; i < datasetLines.Length; i++)
            {
                var instruction = Instruction.Create(datasetLines[i]);
                InitializeLocation(locations, instruction);
            }

            var shovel = GetShovel(locations);
            if (shovel == null) return "Shovel not found";
            shovel.ResolveDependencies();

            return shovel.HasCoordinate ? shovel.CoordinateAsString : "Shovel has no coordinate";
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
                    var fpInst = instruction as FixedPositionInstruction ?? throw new Exception($"Instruction with type {instruction.InstructionType} does not match the object type");
                    location.SetFixedLocation(fpInst.Coordinate);
                    break;
                case InstructionTypes.IsBetween:
                    var ibInst = instruction as InBetweenInstruction ?? throw new Exception($"Instruction with type {instruction.InstructionType} does not match the object type");
                    if (!locations.TryGetValue(ibInst.LocationBetweenNameA, out Location? locA))
                    {
                        locA = new() { Name = ibInst.LocationBetweenNameA };
                        locations.Add(locA.Name, locA);
                    }
                    if (!locations.TryGetValue(ibInst.LocationBetweenNameB, out Location? locB))
                    {
                        locB = new() { Name = ibInst.LocationBetweenNameB };
                        locations.Add(locB.Name, locB);
                    }
                    location.SetBetweenInformation(locA, locB);
                    break;
                case InstructionTypes.RelativePosition:
                    var relInst = instruction as RelativePositionInstruction ?? throw new Exception($"Instruction with type {instruction.InstructionType} does not match the object type");
                    if (!locations.TryGetValue(relInst.RelativePositionedLocationName, out Location? loc))
                    {
                        loc = new() { Name = relInst.RelativePositionedLocationName };
                        locations.Add(loc.Name, loc);
                    }
                    location.SetRelativeLocation(loc, relInst.RelativePosition);
                    break;
            }
        }

        private static Location? GetShovel(Dictionary<string, Location> locations) => locations.Values.FirstOrDefault(kvp => kvp.IsShovel);

        public string SolvePart2(string[] datasetLines)
        {
            Dictionary<string, Location> locations = [];

            for (int i = 0; i < datasetLines.Length; i++)
            {
                var instruction = Instruction.Create(datasetLines[i]);
                InitializeLocation(locations, instruction);
            }

            var unresolvedLocations = locations.Values.Where(l => !l.HasCoordinate).ToList();
            foreach (var location in unresolvedLocations)
                location.ResolveDependencies();

            var resolvedLocations = locations.Values.Where(l => l.HasCoordinate).ToList();
            Console.WriteLine($"Number of locations resolved: {resolvedLocations.Count}");

            var X = locations.Values.FirstOrDefault(l => l.Name.Contains('x', StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"Found x location: {X.ToString()}");

            return "To be implemented";
        }
    }
}