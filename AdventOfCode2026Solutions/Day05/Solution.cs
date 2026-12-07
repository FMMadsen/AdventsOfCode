using AdventOfCode2026Solutions.Day05.Buttons;

namespace AdventOfCode2026Solutions.Day05
{
    [Puzzle(2026, 5)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 5: Rhythmic Factory";

        private HashSet<long> listOfSums = [];
        private List<string> clickHistory = [];
        private int sequenceCounter = 0;

        public string SolvePart1(string[] datasetLines)
        {
            listOfSums = [];
            clickHistory = [];
            sequenceCounter = 0;

            var microwave = new Microwave(datasetLines[0]);
            listOfSums.Add(0);

            foreach (var button in microwave.Buttons)
            {
                if (button.ButtonType == ButtonTypes.Append || button.ButtonType == ButtonTypes.Replace)
                    ClickButtonPart1(microwave, button, currentDisplayValue: 0, timesClicked: 0, clickHistoryString: string.Empty);
            }
            var totalSum = listOfSums.Sum();

            //Console.WriteLine($"Number of sums found: {listOfSums.Count}");
            //Console.WriteLine($"Sum of sums: {totalSum}");
            //Console.WriteLine("All sequences:");
            //clickHistory.ForEach(Console.WriteLine);

            return totalSum.ToString();
        }

        private void ClickButtonPart1(Microwave microwave, Button buttonToClick, long currentDisplayValue, long timesClicked, string clickHistoryString)
        {
            if (timesClicked >= 3)
                return;

            long newDisplayValue = microwave.PushButton(buttonToClick, currentDisplayValue);
            bool valueIsAdded = listOfSums.Add(newDisplayValue);

            clickHistoryString += $"- {buttonToClick.InstructionString} {newDisplayValue} -";
            clickHistory.Add($"{++sequenceCounter,4}: {newDisplayValue,5} : {clickHistoryString}");
            timesClicked++;

            foreach (var button in microwave.Buttons)
                ClickButtonPart1(microwave, button, newDisplayValue, timesClicked, clickHistoryString);
        }

        public string SolvePart2(string[] datasetLines)
        {
            listOfSums = [];
            clickHistory = [];
            sequenceCounter = 0;

            var microwave = new Microwave(datasetLines[0]);
            listOfSums.Add(0);

            foreach (var button in microwave.Buttons)
            {
                if (button.ButtonType == ButtonTypes.Append || button.ButtonType == ButtonTypes.Replace)
                    ClickButtonPart2(microwave, button, currentDisplayValue: 0, timesClicked: 0, clickHistoryString: string.Empty);
            }
            var totalSum = listOfSums.Sum();

            //Console.WriteLine($"Number of sums found: {listOfSums.Count}");
            //Console.WriteLine($"Sum of sums: {totalSum}");
            //Console.WriteLine("All sequences:");
            //clickHistory.ForEach(Console.WriteLine);

            return totalSum.ToString();
        }

        private void ClickButtonPart2(Microwave microwave, Button buttonToClick, long currentDisplayValue, long timesClicked, string clickHistoryString)
        {
            long newDisplayValue = microwave.PushButton(buttonToClick, currentDisplayValue);

            bool valueIsAdded = newDisplayValue < 10000 ? listOfSums.Add(newDisplayValue) : false;

            if (!valueIsAdded)
                return;

            clickHistoryString += $"- {buttonToClick.InstructionString} {newDisplayValue} -";
            clickHistory.Add($"{++sequenceCounter,4}: {newDisplayValue,5} : {clickHistoryString}");
            timesClicked++;

            foreach (var button in microwave.Buttons)
                ClickButtonPart2(microwave, button, newDisplayValue, timesClicked, clickHistoryString);
        }
    }
}