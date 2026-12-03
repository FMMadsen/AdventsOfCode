namespace AdventOfCode2026Solutions.Day03
{
    [Puzzle(2026, 3)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 3: Foggy Forest";

        public string SolvePart1(string[] datasetLines)
        {
            var forest = new Forest(datasetLines);
            var squareCount = CountSquareTreeStructures(forest);
            return squareCount.ToString();
        }

        private static int CountSquareTreeStructures(Forest forest)
        {
            // Concept: loop through each location in the forest. For each tree found, check potential square with remaining trees
            //          to the right in same row, and same distance on the y-axis
            var squareCount = 0;

            for (int y = 0; y < forest.NoOfYTiles; y++)
            {
                for (int x1 = 0; x1 < forest.NoOfXTiles; x1++)
                {
                    if (!forest.IsTree(x1, y))
                        continue;

                    //Check remaining trees further to the right on the row, to find potential squares
                    for (int x2 = x1 + 1; x2 < forest.NoOfXTiles; x2++)
                    {
                        if (!forest.IsTree(x2, y))
                            continue;

                        if (IsSquareOfTrees(forest, x1, y, x2 - x1))
                            squareCount++;
                    }
                }
            }
            return squareCount;
        }

        private static bool IsSquareOfTrees(Forest forest, int x1, int y1, int length)
        {
            var x2 = x1 + length;
            var y2 = y1 + length;

            if (y2 >= forest.NoOfYTiles)
                return false;

            return forest.IsTree(x1, y1) && forest.IsTree(x1, y2) && forest.IsTree(x2, y1) && forest.IsTree(x2, y2);
        }

        public string SolvePart2(string[] datasetLines)
        {
            var forest = new Forest(datasetLines);
            var squareCount = CountSquareTreeStructures(forest);
            var rotatedSquareCount = CountRotatedSquareTreeStructures(forest);
            return (squareCount + rotatedSquareCount).ToString();
        }

        private static int CountRotatedSquareTreeStructures(Forest forest)
        {
            // Working on a structure where a rotated square always have one corner in the top. This is corner A.
            // Remaining corners are B, C, D marked in clockwise order. We are searching for all potential Corner A.
            // And for each found - searhing in a much smaller area that are potential for Corner B.

            var aXmin = 1;
            var aXmax = forest.NoOfXTiles - 2;
            var aYmin = 0;
            var aYmax = forest.NoOfYTiles - 3;

            var squareCount = 0;

            for (int aX = aXmin; aX <= aXmax; aX++)
            {
                for (int aY = aYmin; aY <= aYmax; aY++)
                {
                    if (!forest.IsTree(aX, aY))
                        continue;

                    //Check remaining trees in a subset of the forest where it is possible for corner B to exist
                    var bXmin = aX + 1;
                    var bXmax = Math.Min(aX + (forest.NoOfYTiles - aY - 2), forest.NoOfXTiles - 1);
                    var bYmin = aY + 1;
                    var bYmax = Math.Min(aX + aY, forest.NoOfYTiles - 2);

                    for (int bX = bXmin; bX <= bXmax; bX++)
                    {
                        for (int bY = bYmin; bY <= bYmax; bY++)
                        {
                            if (!forest.IsTree(aX, aY))
                                continue;

                            if (IsRotatedSquareOfTrees(forest, aX, aY, bX, bY))
                                squareCount++;
                        }
                    }
                }
            }
            return squareCount;
        }

        private static bool IsRotatedSquareOfTrees(Forest forest, int aX, int aY, int bX, int bY)
        {
            var delta1 = bX - aX;
            var delta2 = bY - aY;

            var cX = bX - delta2;
            var cY = bY + delta1;
            var dX = cX - delta1;
            var dY = cY - delta2;

            if (cY >= forest.NoOfYTiles || dX < 0)
                return false;

            var a = forest.GetLocation(aX, aY);
            var b = forest.GetLocation(bX, bY);
            var c = forest.GetLocation(cX, cY);
            var d = forest.GetLocation(dX, dY);

            return a.IsTree && b.IsTree && c.IsTree && d.IsTree;
        }
    }
}