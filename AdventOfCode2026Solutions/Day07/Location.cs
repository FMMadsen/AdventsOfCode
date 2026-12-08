using System.Numerics;
using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07
{
    public class Location
    {
        public required string Name { get; init; }

        public bool IsShovel { get; set; }

        private readonly List<Location> isDependentOn = [];
        private readonly List<Location> hasImpactOn = [];

        private Coordinate? coordinate;
        private readonly List<Location[]> betweenLocationsList = [];
        private readonly List<PointVector> relativeLocationsList = [];

        public override string ToString()
        {
            return $"{Name} Dependencies:{isDependentOn.Count} Others dependnent on this:{hasImpactOn.Count} InBetween:{betweenLocationsList.Count} RelativeLocation:{relativeLocationsList.Count}";
        }

        public void SetFixedLocation(Coordinate? coordinate)
        {
            ArgumentNullException.ThrowIfNull(coordinate, nameof(coordinate));
            this.coordinate = coordinate;
        }

        public void SetBetweenInformation(Location location1, Location location2)
        {
            ArgumentNullException.ThrowIfNull(location1, nameof(location1));
            ArgumentNullException.ThrowIfNull(location2, nameof(location2));

            betweenLocationsList.Add([location1, location2]);

            isDependentOn.Add(location1);
            isDependentOn.Add(location2);

            location1.HasImpactOn(this);
            location2.HasImpactOn(this);
        }

        public void SetRelativeLocation(Location location, Vector2 vector)
        {
            ArgumentNullException.ThrowIfNull(location, nameof(location));

            relativeLocationsList.Add(new PointVector { Location = location, Vector = vector });
            isDependentOn.Add(location);

            location.HasImpactOn(this);
        }

        private void HasImpactOn(Location location)
        {
            ArgumentNullException.ThrowIfNull(location, nameof(location));
            hasImpactOn.Add(location);
        }

        public void ResolveDependencies()
        {
            if (HasCoordinate)
                return;

            if (isDependentOn.Count == 0) return;

            foreach (var dependency in isDependentOn)
                dependency.ResolveDependencies();

            //At this point - all dependencies for this location has been resolved as best as possible

            ResolveBetweenLocations();

            if (HasCoordinate)
                return;

            ResolveRelativeLocations();

            //No need to red-flag (Exception) if current location at this point has a Coordinate, since it potentially could be
            //that some dead ends exist that cannot be resolved, where other depenencies can resolve coordinate. But let's yellow flag it (log)
            //if (!HasCoordinate)
            //    Console.WriteLine($"Location {Name} does not have Coordinate after resolving.");
        }

        private void ResolveRelativeLocations()
        {
            if (relativeLocationsList.Count > 0)
            {
                foreach (var relativeLocations in relativeLocationsList)
                {
                    if (!relativeLocations.Location.HasCoordinate)
                        continue;

                    //We can cast to long here, as we know we are working with hole numbers and within the scope of long range
                    var newCoordinate = Coordinate.Create(
                        x: (long)(relativeLocations.Location.coordinate!.X + relativeLocations.Vector.X),
                        y: (long)(relativeLocations.Location.coordinate!.Y + relativeLocations.Vector.Y));
                    this.coordinate = newCoordinate;
                    return; //Once we found a coordinate, we no longer ned to iterate to solve dependencies
                }
            }
        }

        private void ResolveBetweenLocations()
        {
            if (betweenLocationsList.Count > 0)
            {
                foreach (var betweenLocations in betweenLocationsList)
                {
                    if (betweenLocations.Length < 2)
                        continue;

                    var locA = betweenLocations[0];
                    var locB = betweenLocations[1];

                    if (!(locA.HasCoordinate && locB.HasCoordinate))
                        continue;

                    var newCoordinate = Coordinate.FindPositionBetweenCoordinates(locA.coordinate!, locB.coordinate!);
                    this.coordinate = newCoordinate;
                    return; //Once we found a coordinate, we no longer ned to iterate to solve dependencies
                }
            }
        }

        public string CoordinateAsString => coordinate?.ToString() ?? string.Empty;

        public bool HasCoordinate => coordinate != null;

        public Coordinate GetCoordinate()
        {
            if (coordinate == null)
                throw new Exception("Illigial request for coordinate before the Location is resolved!");

            return coordinate;
        }
    }
}