using System;

namespace ToolsFramework.Geometry
{
    public class Line(Coordinate pointA, Coordinate pointB)
    {
        public Coordinate PointA { get; set; } = pointA;
        public Coordinate PointB { get; set; } = pointB;

        public Coordinate DetermineMiddlePosition()
        {
            return DetermineMiddlePosition(PointA, PointB);
        }

        public void ExtendLineInDirectionA2DoubleLengt(Coordinate pointA, Coordinate pointB)
        {
            PointA = ExtendLineToDoubleLength(pointB, pointA);
        }

        public void ExtendLineInDirectionB2DoubleLengt(Coordinate pointA, Coordinate pointB)
        {
            PointB = ExtendLineToDoubleLength(pointA, pointB);

        }

        /// <summary>
        /// For a given line, there is a middle position. This method will calculate that and return the point
        /// </summary>
        /// <param name="pointA">One end of line</param>
        /// <param name="pointB">The other end of line</param>
        /// <returns>The middle point of the line</returns>
        public static Coordinate DetermineMiddlePosition(Coordinate pointA, Coordinate pointB)
        {
            ArgumentNullException.ThrowIfNull(pointA, nameof(pointA));
            ArgumentNullException.ThrowIfNull(pointB, nameof(pointB));

            var xMin = Math.Min(pointA.X, pointB.X);
            var xMax = Math.Max(pointA.X, pointB.X);
            var yMin = Math.Min(pointA.Y, pointB.Y);
            var yMax = Math.Max(pointA.Y, pointB.Y);

            var deltaX = xMax - xMin;
            var deltaY = yMax - yMin;

            return Coordinate.Create(
                x: xMin + (deltaX / 2),
                y: yMin + (deltaY / 2));
        }

        /// <summary>
        /// Extending a line, so it becomes double lenght. So Given point A and B 
        /// is input, then there will be calculated a Point C in continuation.
        /// </summary>
        /// <param name="pointA">One end of line</param>
        /// <param name="pointB">The other end of line, which will be extended</param>
        /// <returns>Returning the new point, that replaces point B.</returns>
        public static Coordinate ExtendLineToDoubleLength(Coordinate pointA, Coordinate pointB)
        {
            var pointC = Coordinate.Create(
                x: (pointB.X - pointA.X) + pointB.X,
                y: (pointB.Y - pointA.Y) + pointB.Y);
            return pointC;
        }

    }
}
