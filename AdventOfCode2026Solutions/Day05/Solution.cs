using ToolsFramework;

namespace AdventOfCode2026Solutions.Day05
{
    [Puzzle(2026, 5)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 5: Rhythmic Factory";

        public string SolvePart1(string[] datasetLines)
        {
            var microwave = new Microwave(datasetLines[0]);
            var sequenceGenerator = new SequenceGeneator(maxLength: 3, maxNumber: microwave.Buttons.Length - 1);
            var clickSequences = sequenceGenerator.Generate();

            var clickSequenceStrings = clickSequences.Select(s => string.Join(',', s));

            List<long> displayValueResults = [];

            foreach (var sequence in clickSequences)
            {
                microwave.PushButtons(sequence);
                displayValueResults.Add(microwave.DisplayValue);
            }

            var distinctiveResults = displayValueResults.Distinct();
            var sumOfDistinctiveDisplays = distinctiveResults.Sum();

            return sumOfDistinctiveDisplays.ToString();
        }

        public string SolvePart2(string[] datasetLines)
        {
            return "To be implemented";
        }
    }
}
