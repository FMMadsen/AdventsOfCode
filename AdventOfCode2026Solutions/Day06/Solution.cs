using System.Numerics;
using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day06
{
    [Puzzle(2026, 6)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 6: Obscured Airfield";

        public string SolvePart1(string[] datasetLines)
        {
            var airfield = new Airfield(datasetLines);
            var middle = airfield.AirfieldSize / 2;
            var middleLight = airfield.LightGrid[middle, middle];
            return middleLight.LightID.ToString();
        }

        /// <summary>
        /// This is for the non-unit test
        /// </summary>
        public string SolvePart2(string[] datasetLines)
        {
            return SolvePart2(datasetLines, Coordinate.Create(47, 30), Coordinate.Create(29, 59), Coordinate.Create(56, 35), 2026);
        }

        public string SolvePart2(string[] datasetLines, Coordinate correctLight1, Coordinate correctLight2, Coordinate correctLight3, int inputID)
        {
            var airfield = new Airfield(datasetLines);
            //airfield.PrintToConsoleWithAxis();

            var currentLightId1 = airfield.DictionraryOfLights[1].Coordinate!;
            var currentLightId2 = airfield.DictionraryOfLights[2].Coordinate!;
            var currentLightId3 = airfield.DictionraryOfLights[3].Coordinate!;

            var current12Vector = new Vector2(currentLightId2.X - currentLightId1.X, currentLightId2.Y - currentLightId1.Y);
            var current13Vector = new Vector2(currentLightId3.X - currentLightId1.X, currentLightId3.Y - currentLightId1.Y);

            var correct12Vector = new Vector2(correctLight2.X - correctLight1.X, correctLight2.Y - correctLight1.Y);
            var correct13Vector = new Vector2(correctLight3.X - correctLight1.X, correctLight3.Y - correctLight1.Y);

            // Determine and apply what kind of rotation and/or mirror to apply to the airfield light matrix
            var isMatrixMirrored = CheckIfTriangleIsMirrored(current12Vector, current13Vector, correct12Vector, correct13Vector);

            if (isMatrixMirrored)
            {
                var current12VectorMirrored = MirrorVectorHorizontal(current12Vector);
                var numberOfRotations = CheckNumberOfClockwiseRotations(current12VectorMirrored, correct12Vector);
                airfield.TransformAirfield_MirrorHorizontally();
                airfield.TransformAirfield_RotateClockwise(numberOfRotations);
            }
            else
            {
                var numberOfRotations = CheckNumberOfClockwiseRotations(current12Vector, correct12Vector);
                airfield.TransformAirfield_RotateClockwise(numberOfRotations);
            }

            var offSetX = correctLight1.X - currentLightId1.X;
            var offSetY = correctLight1.Y - currentLightId1.Y;

            var lightSearchedFor = airfield.DictionraryOfLights[inputID];

            return $"{lightSearchedFor.Coordinate!.X + offSetX},{lightSearchedFor.Coordinate!.Y + offSetY}";
        }

        private static bool CheckIfTriangleIsMirrored(Vector2 vectorSideABefore, Vector2 vectorSideBBefore, Vector2 vectorSideAAfter, Vector2 vectorSideBAfter)
        {
            // Check if there are any mirroring - using math determinant check
            var determinantTriangeBefore = (vectorSideABefore.X * vectorSideBBefore.Y) - (vectorSideABefore.Y * vectorSideBBefore.X);
            var determinantTriangeAfter = (vectorSideAAfter.X * vectorSideBAfter.Y) - (vectorSideAAfter.Y * vectorSideBAfter.X);

            var hasMirror = (determinantTriangeBefore < 0 && determinantTriangeAfter > 0) || (determinantTriangeBefore > 0 && determinantTriangeAfter < 0);
            return hasMirror;
        }

        private static int CheckNumberOfClockwiseRotations(Vector2 vectorFrom, Vector2 vectorTo)
        {
            if ((vectorFrom.X == vectorTo.X) && (vectorFrom.Y == vectorTo.Y))
                return 0;

            if ((vectorTo.X == -vectorFrom.Y) && (vectorTo.Y == vectorFrom.X))
                return 1;

            if ((vectorTo.X == -vectorFrom.X) && (vectorTo.Y == -vectorFrom.Y))
                return 2;

            if ((vectorTo.X == vectorFrom.Y) && (vectorTo.Y == -vectorFrom.X))
                return 3;

            throw new Exception("VectorFrom cannot become VectorTo by 90dg's clockwise rotations");
        }

        private static Vector2 MirrorVectorHorizontal(Vector2 vector) => new(vector.X, -vector.Y);
    }
}
