namespace AdventOfCode2026Solutions.Day03
{
    [Puzzle(2026, 3)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 3: Foggy Forest";

        public string SolvePart1(string[] datasetLines)
        {
            // Concept: loop through each location in the forest. For each tree found, check potential square with remaining trees
            //          to the right in same row, and same distance on the y-axis
            var forest = new Forest(datasetLines);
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

                        if (IsSquareOfTrees(forest, x1, y, x2-x1))
                            squareCount++;
                    }
                }
            }
            return squareCount.ToString();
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
            return "To be implemented";
        }
    }
}