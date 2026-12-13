using AdventOfCode2026Solutions.Day07.Instructions;
using System.Numerics;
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
            return HasCoordinate ? "#."+ Name : Name;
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
            if (!locations.TryGetValue((string)instruction.LocationBetweenNameB, out Location? locB))
            {
                locB = new() { Name = instruction.LocationBetweenNameB };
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