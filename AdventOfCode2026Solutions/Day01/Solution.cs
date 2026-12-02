namespace AdventOfCode2026Solutions.Day01
{
    [Puzzle(2026, 1)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 1: Dusty Shed";

        public string SolvePart1(string[] datasetLines)
        {
            var manifest = new Manifest();

            foreach (var line in datasetLines)
                manifest.AddContainer(line);

            var sortedIndex = manifest.GetSortedIndexDesc();

            if (sortedIndex.Count < 3)
                throw new Exception("Exception: Promised at least 3 of a kind, which is not found.");

            long id1 = sortedIndex[0].IDNumber;
            long id2 = sortedIndex[1].IDNumber;
            long id3 = sortedIndex[2].IDNumber;

            long result = id1 * id2 * id3;

            return $"{result}";
        }

        public string SolvePart2(string[] datasetLines)
        {
            var manifest = new Manifest();

            foreach (var line in datasetLines)
                manifest.AddContainer(line);

            var sortedIndex = manifest.GetSortedIndexAsc();

            if (sortedIndex.Count < 3)
                throw new Exception("Exception: Promised at least 3 of a kind, which is not found.");

            long id1 = sortedIndex[0].IDNumber;
            long id2 = sortedIndex[1].IDNumber;
            long id3 = sortedIndex[2].IDNumber;

            long result = id1 * id2 * id3;

            return $"{result}";
        }
    }
}
