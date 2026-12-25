using AdventOfCode2026Solutions.Day07.Instructions;
using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07
{
    public class Location
    {
        public required string Name { get; init; }

        private Coordinate? _coordinate;

        public List<Location[]> InlinePositions { get; set; } = [];
        public List<PointVector> VectorPositions { get; init; } = [];

        public override string ToString()
        {
            return HasCoordinate ? $"{Name}({_coordinate})" : Name;
        }

        public void PrintLocation()
        {
            var countInline = InlinePositions.Count == 0 ? " " : InlinePositions.Count.ToString();

            var countVectors = VectorPositions.Count == 0 ? " " : VectorPositions.Count.ToString();
            var vectorDependencies = VectorPositions.Count == 0 ? "" : $" {string.Join(" | ", VectorPositions.Select(vp => $"{vp.Location.Name}<{vp.Vector.X},{vp.Vector.Y}>"))}";
            var inlineDependencies = InlinePositions.Count == 0 ? "" : $" {string.Join(" | ", InlinePositions.Select(FormatInlinePositionNames))}";

            //Console.WriteLine($"{Name,-28} {_coordinate,15} o Vectors:{countVectors,-1}{vectorDependencies,-35} o Inlines:{countInline}{inlineDependencies}");
            //After reduced name sizes:
            Console.WriteLine($" {Name,-4} {_coordinate,13}  Vectors:{countVectors,-1}{vectorDependencies,-65}  Inlines:{countInline}{inlineDependencies}");
        }

        private string FormatInlinePositionNames(Location[] inlineLocations)
        {
            return $"{inlineLocations[0].Name}-{inlineLocations[1].Name}-{inlineLocations[2].Name}";
        }

        public static void InitializeLocation(Dictionary<string, Location> locations, FixedPositionInstruction instruction)
        {
            ArgumentNullException.ThrowIfNull(instruction.Coordinate, nameof(instruction.Coordinate));
            var location = GetOrCreateLocation(locations, instruction.LocationName);
            location._coordinate = instruction.Coordinate;
        }

        public static void InitializeLocation(Dictionary<string, Location> locations, InBetweenInstruction instruction)
        {
            var location = GetOrCreateLocation(locations, instruction.LocationName);

            if (!locations.TryGetValue((string)instruction.LocationBetweenNameA, out Location? locA))
            {
                locA = new() { Name = instruction.LocationBetweenNameA };
                locations.Add(locA.Name, locA);
            }
            if (!locations.TryGetValue((string)instruction.LocationBetweenNameC, out Location? locB))
            {
                locB = new() { Name = instruction.LocationBetweenNameC };
                locations.Add(locB.Name, locB);
            }

            Location[] locationLine = [locA, location, locB];
            locA.InlinePositions.Add(locationLine);
            location.InlinePositions.Add(locationLine);
            locB.InlinePositions.Add(locationLine);
        }

        public static void InitializeLocation(Dictionary<string, Location> locations, RelativePositionInstruction instruction)
        {
            var location = GetOrCreateLocation(locations, instruction.LocationName);

            if (!locations.TryGetValue(instruction.RelativePositionedLocationName, out Location? relatedLocation))
            {
                relatedLocation = new() { Name = instruction.RelativePositionedLocationName };
                locations.Add(relatedLocation.Name, relatedLocation);
            }

            location.VectorPositions.Add(new PointVector { Location = relatedLocation, Vector = instruction.RelativePosition });
            relatedLocation.VectorPositions.Add(new PointVector { Location = location, Vector = -instruction.RelativePosition });
        }

        private static Location GetOrCreateLocation(Dictionary<string, Location> locations, string name)
        {
            if (!locations.TryGetValue(name, out Location? location))
            {
                location = new() { Name = name };
                locations.Add(location.Name, location);
            }
            return location;
        }

        private static int _newIdCounter = 0;
        
        public void TryResolveInlinePositions()
        {
            foreach (var ilp in InlinePositions)
            {
                var locA = ilp[0];
                var locB = ilp[1];
                var locC = ilp[2];

                var countCoordinates = ilp.Count(l => l.HasCoordinate);

                if (countCoordinates == 0 || countCoordinates == 1 || countCoordinates == 3)
                    continue;

                if (locA.HasCoordinate && locB.HasCoordinate && !locC.HasCoordinate)
                {
                    locC._coordinate = Line.ExtendLineToDoubleLength(locA.GetCoordinate(), locB.GetCoordinate());
                    locC.TryResolveInlinePositions();
                    locC.TryResolveVectorPositions();
                }

                else if (locA.HasCoordinate && !locB.HasCoordinate && locC.HasCoordinate)
                {
                    locB._coordinate = Line.DetermineMiddlePosition(locA._coordinate!, locC._coordinate!);
                    locB.TryResolveInlinePositions();
                    locB.TryResolveVectorPositions();
                }

                else if (!locA.HasCoordinate && locB.HasCoordinate && locC.HasCoordinate)
                {
                    locA._coordinate = Line.ExtendLineToDoubleLength(locC.GetCoordinate(), locB.GetCoordinate());
                    locA.TryResolveInlinePositions();
                    locA.TryResolveVectorPositions();
                }

                countCoordinates = ilp.Count(l => l.HasCoordinate);
                if (countCoordinates != 3)
                    throw new Exception("Error: full inline resolved, but there are still points without coordinate");
            }
        }

        public void TryResolveVectorPositions()
        {
            if (HasCoordinate)
            {
                //Console.WriteLine(Name + "#");
                foreach (var vp in VectorPositions)
                {
                    if (vp.Location.HasCoordinate)
                        continue;

                    vp.Location._coordinate = Coordinate.Create(
                        x: (long)(_coordinate!.X - vp.Vector.X),
                        y: (long)(_coordinate!.Y - vp.Vector.Y));

                    vp.Location.TryResolveVectorPositions();
                    vp.Location.TryResolveInlinePositions();
                }
            }
        }

        public string CoordinateAsString => _coordinate?.ToString() ?? string.Empty;

        public bool HasCoordinate => _coordinate != null;

        public Coordinate GetCoordinate()
        {
            if (_coordinate == null)
                throw new Exception("Illigial request for coordinate before the Location is resolved!");

            return _coordinate;
        }
    }
}