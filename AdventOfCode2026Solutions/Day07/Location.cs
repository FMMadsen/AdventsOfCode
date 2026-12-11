using System.Numerics;
using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07
{
    public class Location
    {
        public required string Name { get; init; }

        public bool IsShovel { get; set; }
        private Coordinate? _coordinate;

        private readonly List<Location> _isDependentOn = [];
        private readonly List<Location[]> _inLineLocationsList = [];
        private readonly List<PointVector> _relativeLocationsList = [];

        private readonly List<Location> _isReverseDependentOn = [];
        private readonly List<Location[]> _reverseInlineLocationsList = [];
        private readonly List<PointVector> _reverseRelativeLocationsList = [];

        public override string ToString()
        {
            //return $"{Name} Dependencies:{isDependentOn.Count} Others dependnent on this:{hasImpactOn.Count} InLine:{inLineLocationsList.Count} RelativeLocation:{relativeLocationsList.Count}";
            return Name;
        }

        public void SetFixedLocation(Coordinate? coordinate)
        {
            ArgumentNullException.ThrowIfNull(coordinate, nameof(coordinate));
            this._coordinate = coordinate;
        }

        public void SetBetweenInformation(Location location1, Location location2)
        {
            ArgumentNullException.ThrowIfNull(location1, nameof(location1));
            ArgumentNullException.ThrowIfNull(location2, nameof(location2));

            _inLineLocationsList.Add([location1, this, location2]);
            _isDependentOn.Add(location1);
            _isDependentOn.Add(location2);

            location1._reverseInlineLocationsList.Add([location1, this, location2]);
            location2._reverseInlineLocationsList.Add([location1, this, location2]);
            location1._isReverseDependentOn.Add(this);
            location2._isReverseDependentOn.Add(this);
        }

        public void SetRelativeLocation(Location location, Vector2 vector)
        {
            ArgumentNullException.ThrowIfNull(location, nameof(location));

            _relativeLocationsList.Add(new PointVector { Location = location, Vector = vector });
            _isDependentOn.Add(location);

            location._isReverseDependentOn.Add(this);
            location._reverseRelativeLocationsList.Add(new PointVector { Location = this, Vector = -vector });
        }

        public void ResolveDependencies()
        {
            if (HasCoordinate)
                return;

            if (_isDependentOn.Count == 0) return;

            foreach (var dependency in _isDependentOn)
                dependency.ResolveDependencies();

            //At this point - all dependencies for this location has been resolved as best as possible

            ResolveInlineLocations(_inLineLocationsList);

            if (HasCoordinate)
                return;

            ResolveRelativeLocations(_relativeLocationsList);

            //No need to red-flag (Exception) if current location at this point has a Coordinate, since it potentially could be
            //that some dead ends exist that cannot be resolved, where other depenencies can resolve coordinate. But let's yellow flag it (log)
            //if (!HasCoordinate)
            //    Console.WriteLine($"Location {Name} does not have Coordinate after resolving.");
        }

        public void ResolveReverseDependencies()
        {
            if (HasCoordinate)
                return;

            if (_isReverseDependentOn.Count == 0) return;

            foreach (var reverseDependency in _isReverseDependentOn)
                reverseDependency.ResolveReverseDependencies();

            ResolveInlineLocations(_reverseInlineLocationsList);

            if (HasCoordinate)
                return;

            ResolveRelativeLocations(_reverseRelativeLocationsList);

        }

        private void ResolveInlineLocations(List<Location[]> inlineLocationsList)
        {
            if (inlineLocationsList.Count > 0)
            {
                foreach (var betweenLocations in inlineLocationsList)
                {
                    if (betweenLocations.Length < 3)
                        continue;

                    var locA = betweenLocations[0];
                    var locB = betweenLocations[1];
                    var locC = betweenLocations[2];

                    if (!locA.HasCoordinate && locB.HasCoordinate && locC.HasCoordinate)// && locA == this)
                        this._coordinate = Line.ExtendLineToDoubleLength(locC.GetCoordinate(), locB.GetCoordinate());

                    else if (locA.HasCoordinate && !locB.HasCoordinate && locC.HasCoordinate)// && locB == this)
                        this._coordinate = Line.DetermineMiddlePosition(locA._coordinate!, locC._coordinate!);

                    else if (locA.HasCoordinate && locB.HasCoordinate && !locC.HasCoordinate)// && locC == this)
                        this._coordinate = Line.ExtendLineToDoubleLength(locA.GetCoordinate(), locB.GetCoordinate());

                    //Console.WriteLine($"Resolved an Inline Location");

                    return; //Once we found a coordinate, we no longer ned to iterate to solve dependencies
                }
            }
        }

        private void ResolveRelativeLocations(List<PointVector> relativeLocationsList)
        {
            if (relativeLocationsList.Count > 0)
            {
                foreach (var relativeLocations in relativeLocationsList)
                {
                    if (!relativeLocations.Location.HasCoordinate)
                        continue;

                    //We can cast to long here, as we know we are working with hole numbers and within the scope of long range
                    var newCoordinate = Coordinate.Create(
                        x: (long)(relativeLocations.Location._coordinate!.X + relativeLocations.Vector.X),
                        y: (long)(relativeLocations.Location._coordinate!.Y + relativeLocations.Vector.Y));
                    this._coordinate = newCoordinate;
                    return; //Once we found a coordinate, we no longer ned to iterate to solve dependencies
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