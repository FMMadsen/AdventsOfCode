using AdventOfCode2026Solutions.Day05.Buttons;
using System.Diagnostics;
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

            List<int> relevantStartButtons = [];
            for (int b = 0; b < microwave.Buttons.Length; b++)
                if (microwave.Buttons[b].ButtonType == Buttons.ButtonTypes.Append)
                    relevantStartButtons.Add(b);

            var sequenceGenerator = new SequenceGeneator(maxLength: 3, maxNumber: microwave.Buttons.Length - 1);
            var clickSequences = sequenceGenerator.Generate(relevantStartButtons);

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

        private void ClickButton(Microwave microwave, HashSet<long> ListOfSums, Button buttonToClick, long currentDisplayValue)
        {
            long newDisplayValue = microwave.PushButton(buttonToClick, currentDisplayValue);
            if (ListOfSums.Contains(newDisplayValue))
                return;
            else
                ListOfSums.Add(newDisplayValue);



        }

        public string SolvePart2(string[] datasetLines)
        {
            Stopwatch sw = Stopwatch.StartNew();
            var microwave = new Microwave(datasetLines[0]);

            HashSet<long> ListOfSums = [];
            ListOfSums.Add(0);

            foreach (var button in microwave.Buttons)
            {
                if (button.ButtonType == Buttons.ButtonTypes.Append)
                    ClickButton(microwave, ListOfSums, button, 0);
            }

            return "not finalized";

            //bool stopButton = false;
            //while (stopButton) for (int number = 0; number <= maxNumber; number++)
            //{
            //    if (!startOnlyWith.Contains(number))
            //        continue;

            //    int[] newArray = [number];
            //    seqences.Add(newArray);
            //    GenerateSequences(seqences, newArray);
            //}
            //return seqences;



            //var sequenceGenerator = new SequenceGeneator(maxLength: microwave.Buttons.Length - 1, maxNumber: microwave.Buttons.Length - 1);

            //sw.Start();
            //List<int> relevantStartButtons = [];
            //for (int b = 0; b < microwave.Buttons.Length; b++)
            //    if (microwave.Buttons[b].ButtonType == Buttons.ButtonTypes.Append)
            //        relevantStartButtons.Add(b);

            //var clickSequences = sequenceGenerator.Generate(relevantStartButtons);
            //sw.Stop();
            //Console.WriteLine($"Number of sequences generated: {clickSequences.Count:N0} - in {sw.ElapsedMilliseconds:N0} ms");
            //sw.Reset();

            //List<long> displayValueResults = [];
            //long numberOfExecuteSequences = 0;
            //long numberOfSkippedResults = 0;

            //sw.Start();
            //foreach (var sequence in clickSequences)
            //{
            //    microwave.PushButtons(sequence);
            //    if (microwave.DisplayValue > 9999)
            //    {
            //        numberOfSkippedResults++;
            //        continue;
            //    }
            //    displayValueResults.Add(microwave.DisplayValue);
            //    numberOfExecuteSequences++;
            //}
            //sw.Stop();

            //Console.WriteLine($"Clicked microwave sequences: {clickSequences.Count:N0} - in {sw.ElapsedMilliseconds:N0} ms");
            //Console.WriteLine($"Number of sequences skipped due to 4 ciffer rule: {numberOfSkippedResults:N0}");
            //Console.WriteLine($"Results generated: {displayValueResults.Count:N0}");
            //sw.Reset();

            //var distinctiveResults = displayValueResults.Distinct();
            //var sumOfDistinctiveDisplays = distinctiveResults.Sum();

            //return sumOfDistinctiveDisplays.ToString();
        }
    }
}