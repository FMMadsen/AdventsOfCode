using AdventOfCode2026Solutions.Day07.Instructions;
using ToolsFramework.Geometry;
using ToolsFramework.LinearyAlgebra;

namespace AdventOfCode2026Solutions.Day07
{
    [Puzzle(2026, 7)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 7: Lava Flows";


        // #######################  PART 1  #######################


        public string SolvePart1(string[] datasetLines)
        {
            var instructionList = InitializeInstructions(datasetLines);
            var locations = InitializeLocationList(instructionList);

            PrintStatus(instructionList, locations);

            Console.WriteLine("Resolving locations...");

            var locWithCoord = locations.Where(HasCoordinate).ToList();
            foreach (var l in locWithCoord)
            {
                l.TryResolveVectorPositions();
                l.TryResolveInlinePositions();
            }

            PrintStatus(instructionList, locations);

            var shovel = GetShovel(locations);
            if (shovel == null) return "Shovel not found";
            return shovel.HasCoordinate ? shovel.CoordinateAsString : "Shovel has no coordinate";
        }

        // #######################  PART 2  #######################

        public string SolvePart2(string[] datasetLines)
        {
            var instructionList = InitializeInstructions(datasetLines);
            //PrintInstructionList(instructionList);

            PrintStatus(instructionList, []);

            Console.WriteLine("Cleaning input data...");
            CleanInstructionList(instructionList, doLogActions: false);
            PrintStatus(instructionList, []);
            //PrintInstructionList(instructionList);

            //Console.WriteLine("Renaming all locations...");
            //RenameAllLocations(instructionList, doLogActions: false);
            //PrintStatus(instructionList, []);
            //PrintInstructionList(instructionList);

            Console.WriteLine("Initialize locations...");
            var locations = InitializeLocationList(instructionList);
            PrintStatus(instructionList, locations);

            var coordinates = ResolveUsingGaussEliminationProcess(instructionList, locations, doPrintToConsole: false);
            
            PrintStatus(instructionList, locations);

            Console.WriteLine($"Known number of coordinates: {coordinates.Count}");
            foreach (var item in coordinates)
            {
                Console.WriteLine($"    {item.Key,7}: {item.Value.X,10:N0},{item.Value.Y,10:N0}");
            }

            if (coordinates.TryGetValue("X", out CoordinateDouble? X))
                Console.WriteLine($"X found: {X}");
            else
                Console.WriteLine($"X not found");

            if (coordinates.TryGetValue("SHOVEL", out CoordinateDouble? SHOVEL))
                Console.WriteLine($"SHOVEL found: {SHOVEL}");
            else
                Console.WriteLine($"SHOVEL not found");

            if (coordinates.TryGetValue("SHO", out CoordinateDouble? SHO))
                Console.WriteLine($"SHO found: {SHO}");
            else
                Console.WriteLine($"SHO not found");

            if (coordinates.TryGetValue("oXo", out CoordinateDouble? oXo))
                Console.WriteLine($"oXo found: {oXo}");
            else
                Console.WriteLine($"oXo not found");

            return "Not solved";
        }

        // #######################  HELPERS  #######################

        private static Dictionary<string, CoordinateDouble> ResolveUsingGaussEliminationProcess(List<Instruction> instructionList, List<Location> locationList, bool doPrintToConsole = false)
        {
            var variables = locationList.Select(l => l.Name).Order().ToArray();

            var constraints = CreateConstraintsList(instructionList);
            var matrix = new CoefficientMatrix(variables, constraints);
            var solver = new GaussElimination(matrix);
            solver.ProcessMatrix(doPrintToConsole);
            
            return solver.GetCoordinates();
        }

        private static List<Constraint> CreateConstraintsList(List<Instruction> instructionList)
        {
            List<Constraint> constraints = [];

            foreach (var instruction in instructionList)
            {
                switch (instruction.InstructionType)
                {
                    case InstructionTypes.FixedPosition:
                        var fpi = (FixedPositionInstruction)instruction;
                        Constraint c1 = new()
                        {
                            ConstraintName = fpi.InstructionString,
                            ConstantX = fpi.Coordinate!.X,
                            ConstantY = fpi.Coordinate!.Y,
                            Coefficients = [new() { VariableName = fpi.LocationName, CoefficientValue = 1 }]
                        };
                        constraints.Add(c1);
                        break;
                    case InstructionTypes.RelativePosition:
                        var rpi = (RelativePositionInstruction)instruction;
                        Constraint c2 = new()
                        {
                            ConstraintName = rpi.InstructionString,
                            ConstantX = rpi.RelativePosition.X,
                            ConstantY = rpi.RelativePosition.Y,
                            Coefficients = [new() { VariableName = rpi.LocationName, CoefficientValue = 1 }, new() { VariableName = rpi.RelativePositionedLocationName, CoefficientValue = -1 }]
                        };
                        constraints.Add(c2);
                        break;
                    case InstructionTypes.IsBetween:
                        var ibi = (InBetweenInstruction)instruction;
                        Constraint c3 = new()
                        {
                            ConstraintName = ibi.InstructionString,
                            ConstantX = 0,
                            ConstantY = 0,
                            Coefficients = [new() { VariableName = ibi.LocationName, CoefficientValue = 2 }, new() { VariableName = ibi.LocationBetweenNameA, CoefficientValue = -1 }, new() { VariableName = ibi.LocationBetweenNameC, CoefficientValue = -1 }]
                        };
                        constraints.Add(c3);
                        break;
                }
            }
            return constraints;
        }

        private static List<Location> InitializeLocationList(List<Instruction> instructionList)
        {
            Dictionary<string, Location> locationsDictionary = [];
            instructionList.ForEach(i => InitializeLocation(locationsDictionary, i));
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

        private static List<Instruction> InitializeInstructions(string[] instructionStrings)
        {
            return instructionStrings.Where(IsNotEmptyLine).Where(IsNotCommentedLine).Select(Instruction.Create).ToList();
        }

        private static bool IsNotEmptyLine(string s) => s != string.Empty;
        private static bool IsNotCommentedLine(string s) => !s.StartsWith("//");

        private static void CleanInstructionList(List<Instruction> instructionList, bool doLogActions)
        {
            var instructionListFixedPoint = instructionList.Where(i => i.InstructionType == InstructionTypes.FixedPosition).Select(i => (FixedPositionInstruction)i).ToList();
            var instructionListIsBetween = instructionList.Where(i => i.InstructionType == InstructionTypes.IsBetween).Select(i => (InBetweenInstruction)i).ToList();

            //No grouping on FixedPoint - since source data don't have any duplicates on inital fixed coordinates

            //CHECK RELATIVE POINT DUPLICATES - where relative position and vector is the same
            var instructionListRelativePoint = instructionList.Where(i => i.InstructionType == InstructionTypes.RelativePosition).Select(i => (RelativePositionInstruction)i).ToList();
            var relativePointDuplicatesLocationGroup = instructionListRelativePoint.GroupBy(i => i.InstructionStringWithoutLocation).Where(x => x.Count() > 1).ToList();
            foreach (var group in relativePointDuplicatesLocationGroup)
            {
                var locationsInGroup = group.ToList();

                var newName = "" + string.Join('-', group.Select(i => i.LocationName));

                foreach (var location in group)
                {
                    var fromName = location.LocationName;
                    if (doLogActions)
                        Console.WriteLine($"Renamed (RelativePos/SameLoc): to {newName,30} from {fromName}");
                    TryReplaceName(instructionListFixedPoint, fromName, newName);
                    TryReplaceName(instructionListRelativePoint, fromName, newName);
                    TryReplaceName(instructionListIsBetween, fromName, newName);
                }

                for (int i = 1; i < locationsInGroup.Count; i++)
                    instructionList.Remove(locationsInGroup[i]);
            }

            //CHECK RELATIVE POINT DUPLICATES - where location name and vector is the same
            instructionListRelativePoint = instructionList.Where(i => i.InstructionType == InstructionTypes.RelativePosition).Select(i => (RelativePositionInstruction)i).ToList();
            var relativePointDuplicatesRelativeLocationGroup = instructionListRelativePoint.GroupBy(i => i.InstructionStringWithoutRelativeLocation).Where(x => x.Count() > 1).ToList();
            foreach (var group in relativePointDuplicatesRelativeLocationGroup)
            {
                var locationsInGroup = group.ToList();

                var newName = "" + string.Join('-', group.Select(i => i.RelativePositionedLocationName));

                foreach (var location in group)
                {
                    var fromName = location.RelativePositionedLocationName;

                    if (doLogActions)
                        Console.WriteLine($"Renamed (RelativePos/SameRelLoc): to {newName,30} from {fromName}");
                    TryReplaceName(instructionListFixedPoint, fromName, newName);
                    TryReplaceName(instructionListRelativePoint, fromName, newName);
                    TryReplaceName(instructionListIsBetween, fromName, newName);
                }

                for (int i = 1; i < locationsInGroup.Count; i++)
                    instructionList.Remove(locationsInGroup[i]);
            }

            //CHECK IS-BETWEEN POINT DUPLICATES - where BOTH RELATIVE LOCATIONS, A and C are the same => Consolidate B
            instructionListIsBetween = instructionList.Where(i => i.InstructionType == InstructionTypes.IsBetween).Select(i => (InBetweenInstruction)i).ToList();
            var isBetweenPointDuplicatesA_C = instructionListIsBetween.GroupBy(i => ($"{i.LocationBetweenNameA}-{i.LocationBetweenNameC}")).Where(x => x.Count() > 1).ToList();
            foreach (var group in isBetweenPointDuplicatesA_C)
            {
                var locationsInGroup = group.ToList();

                var newName = "" + string.Join('-', group.Select(i => i.LocationName));

                foreach (var location in group)
                {
                    var fromName = location.LocationName;

                    if (doLogActions)
                        Console.WriteLine($"Renamed (IsBetween:B): to {newName,30} from {location.LocationName}");
                    TryReplaceName(instructionListFixedPoint, location.LocationName, newName);
                    TryReplaceName(instructionListRelativePoint, location.LocationName, newName);
                    TryReplaceName(instructionListIsBetween, location.LocationName, newName);
                }

                for (int i = 1; i < locationsInGroup.Count; i++)
                    instructionList.Remove(locationsInGroup[i]);
            }


            //CHECK IS-BETWEEN POINT DUPLICATES - where A and B are the the same => Consolidate C
            instructionListIsBetween = instructionList.Where(i => i.InstructionType == InstructionTypes.IsBetween).Select(i => (InBetweenInstruction)i).ToList();
            var isBetweenPointDuplicatesA_B = instructionListIsBetween.GroupBy(i => ($"{i.LocationBetweenNameA}-{i.LocationName}")).Where(x => x.Count() > 1).ToList();
            foreach (var group in isBetweenPointDuplicatesA_B)
            {
                var locationsInGroup = group.ToList();

                var newName = "" + string.Join('-', group.Select(i => i.LocationBetweenNameC));

                foreach (var location in group)
                {
                    var fromName = location.LocationBetweenNameC;

                    if (doLogActions)
                        Console.WriteLine($"Renamed (IsBetween:C): to {newName,30} from {fromName}");
                    TryReplaceName(instructionListFixedPoint, fromName, newName);
                    TryReplaceName(instructionListRelativePoint, fromName, newName);
                    TryReplaceName(instructionListIsBetween, fromName, newName);
                }

                for (int i = 1; i < locationsInGroup.Count; i++)
                    instructionList.Remove(locationsInGroup[i]);
            }

            //CHECK IS-BETWEEN POINT DUPLICATES - where B and C are the the same => Consolidate A
            instructionListIsBetween = instructionList.Where(i => i.InstructionType == InstructionTypes.IsBetween).Select(i => (InBetweenInstruction)i).ToList();
            var isBetweenPointDuplicatesB_C = instructionListIsBetween.GroupBy(i => ($"{i.LocationName}-{i.LocationBetweenNameC}")).Where(x => x.Count() > 1).ToList();
            foreach (var group in isBetweenPointDuplicatesB_C)
            {
                var locationsInGroup = group.ToList();

                var newName = "" + string.Join('-', group.Select(i => i.LocationBetweenNameA));

                foreach (var location in group)
                {
                    var fromName = location.LocationBetweenNameA;

                    if (doLogActions)
                        Console.WriteLine($"Renamed (IsBetween:C): to {newName,30} from {fromName}");
                    TryReplaceName(instructionListFixedPoint, fromName, newName);
                    TryReplaceName(instructionListRelativePoint, fromName, newName);
                    TryReplaceName(instructionListIsBetween, fromName, newName);
                }

                for (int i = 1; i < locationsInGroup.Count; i++)
                    instructionList.Remove(locationsInGroup[i]);
            }

            //CHECK IS-BETWEEN POINT DUPLICATES - where B and C are the the same as B and A => Consolidate A and C
            instructionListIsBetween = instructionList.Where(i => i.InstructionType == InstructionTypes.IsBetween).Select(i => (InBetweenInstruction)i).ToList();
            var isBetweenPointDuplicatesOnB = instructionListIsBetween.GroupBy(i => i.LocationName).Where(x => x.Count() > 1).ToList();
            foreach (var group in isBetweenPointDuplicatesOnB)
            {
                foreach (var instruction in group)
                {
                    var A = instruction.LocationBetweenNameA;
                    var duplicate = group.FirstOrDefault(i => i.LocationBetweenNameC == A);
                    if (duplicate != null)
                    {
                        var newName = $"{duplicate.LocationBetweenNameA}-{instruction.LocationBetweenNameC}";
                        var fromName1 = duplicate.LocationBetweenNameA;
                        var fromName2 = instruction.LocationBetweenNameC;

                        if (doLogActions)
                            Console.WriteLine($"Renamed (IsBetween:A/C): to {newName,30} from {fromName1}");
                        TryReplaceName(instructionListFixedPoint, fromName1, newName);
                        TryReplaceName(instructionListRelativePoint, fromName1, newName);
                        TryReplaceName(instructionListIsBetween, fromName1, newName);

                        if (doLogActions)
                            Console.WriteLine($"Renamed (IsBetween:A/C): to {newName,30} from {fromName2}");
                        TryReplaceName(instructionListFixedPoint, fromName2, newName);
                        TryReplaceName(instructionListRelativePoint, fromName2, newName);
                        TryReplaceName(instructionListIsBetween, fromName2, newName);

                        instructionList.Remove(duplicate);
                    }
                }
            }
        }

        private static void RenameAllLocations(List<Instruction> instructionList, bool doLogActions)
        {
            var instructionListRelativePoint = instructionList.Where(i => i.InstructionType == InstructionTypes.RelativePosition).Select(i => (RelativePositionInstruction)i).ToList();
            var instructionListInlinePoint = instructionList.Where(i => i.InstructionType == InstructionTypes.IsBetween).Select(i => (InBetweenInstruction)i).ToList();
            var instructionListFixedPoint = instructionList.Where(i => i.InstructionType == InstructionTypes.FixedPosition).Select(i => (FixedPositionInstruction)i).ToList();

            var unionAllNames = instructionList.Select(i => i.LocationName);
            unionAllNames = unionAllNames.Union(instructionListRelativePoint.Select(i => i.RelativePositionedLocationName));
            unionAllNames = unionAllNames.Union(instructionListInlinePoint.Select(i => i.LocationBetweenNameA));
            unionAllNames = unionAllNames.Union(instructionListInlinePoint.Select(i => i.LocationBetweenNameC));

            var uniqueLocationNames = unionAllNames.Distinct().ToList();

            if (doLogActions)
                Console.WriteLine($"Renaming all locations ({uniqueLocationNames.Count})...");

            foreach (var fromName in uniqueLocationNames)
            {
                var newName = NameGenerator.GetName();

                if (fromName.Contains("SHOVEL", StringComparison.OrdinalIgnoreCase))
                    newName = "SHO";

                if (fromName.Contains('X', StringComparison.OrdinalIgnoreCase))
                    newName = "oXo";

                if (doLogActions)
                    Console.WriteLine($"Renaming {fromName} to {newName}");

                TryReplaceName(instructionListFixedPoint, fromName, newName);
                TryReplaceName(instructionListRelativePoint, fromName, newName);
                TryReplaceName(instructionListInlinePoint, fromName, newName);
            }

        }

        private static void TryReplaceName(List<FixedPositionInstruction> instructionList, string oldName, string newName)
        {
            instructionList.ForEach(i => i.TryReplaceName(oldName, newName));
        }

        private static void TryReplaceName(List<RelativePositionInstruction> instructionList, string oldName, string newName)
        {
            instructionList.ForEach(i => i.TryReplaceName(oldName, newName));
        }

        private static void TryReplaceName(List<InBetweenInstruction> instructionList, string oldName, string newName)
        {
            instructionList.ForEach(i => i.TryReplaceName(oldName, newName));
        }

        private static void PrintInstructionList(List<Instruction> instructionList)
        {
            Console.WriteLine($"INSTRUCTION LIST: ({instructionList.Count})");
            instructionList.ForEach(i => Console.WriteLine(i));
        }

        private static void PrintInstructionListByType(List<Instruction> instructionList)
        {
            Console.WriteLine($"INSTRUCTION LIST: ({instructionList.Count})");
            var orderedList = instructionList.OrderBy(i => i.InstructionType).ThenBy(i => i.InstructionString).ToList();
            orderedList.ForEach(i => Console.WriteLine(i));
        }

        private static void PrintInstructionListOrderByTypeAndInst(List<Instruction> instructionList)
        {
            Console.WriteLine($"INSTRUCTION LIST: ({instructionList.Count})");
            var orderedList = instructionList.OrderBy(i => i.InstructionType).ThenBy(i => i.InstructionStringWithoutLocation).ToList();
            orderedList.ForEach(i => Console.WriteLine(i));
        }

        private static void PrintInstructionListOrderByLocationName(List<Instruction> instructionList)
        {
            Console.WriteLine();
            Console.WriteLine($"INSTRUCTION LIST: ({instructionList.Count})");
            var orderedList = instructionList.OrderBy(i => i.LocationName).ToList();
            orderedList.ForEach(i => Console.WriteLine(i));
            Console.WriteLine();
        }

        private static void PrintLocationList(List<Location> locationList)
        {
            Console.WriteLine();
            Console.WriteLine($"LOCATION LIST: ({locationList.Count})");
            var orderedList = locationList.OrderBy(i => i.Name).ToList();
            orderedList.ForEach(i => i.PrintLocation());
            Console.WriteLine();
        }

        private static void PrintStatus(List<Instruction> instructions, List<Location> locations)
        {
            var numberOfResolvedLocations = locations.Count(l => l.HasCoordinate);
            var numberOfUnresolvedLocations = locations.Count(l => !l.HasCoordinate);
            Console.WriteLine($"Counters: Instructions:{instructions.Count} Locations:{locations.Count} - With coordinate:{numberOfResolvedLocations} Without coordinate:{numberOfUnresolvedLocations}");
        }

        private static Location? GetShovel(List<Location> locations) => locations.FirstOrDefault(l => l.Name.Contains("sho", StringComparison.OrdinalIgnoreCase));
        private static Location? GetX(List<Location> locations) => locations.FirstOrDefault(l => l.Name.Contains("x", StringComparison.OrdinalIgnoreCase));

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