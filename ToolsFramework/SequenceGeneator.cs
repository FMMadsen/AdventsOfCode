using System.Collections.Generic;

namespace ToolsFramework
{
    public class SequenceGeneator(int maxLength, int maxNumber)
    {
        public List<int[]> Generate(List<int> startOnlyWith)
        {
            List<int[]> seqences = [];

            for (int number = 0; number <= maxNumber; number++)
            {
                if (!startOnlyWith.Contains(number))
                    continue;

                int[] newArray = [number];
                seqences.Add(newArray);
                GenerateSequences(seqences, newArray);
            }
            return seqences;
        }

        public List<int[]> Generate()
        {
            List<int[]> seqences = [];
            GenerateSequences(seqences, []);
            return seqences;
        }

        private void GenerateSequences(List<int[]> seqences, int[] sequence)
        {
            if (sequence.Length == maxLength)
                return;

            for (int number = 0; number <= maxNumber; number++)
            {
                var newArray = new int[sequence.Length + 1];
                sequence.CopyTo(newArray, 0);
                newArray[sequence.Length] = number;
                seqences.Add(newArray);
                GenerateSequences(seqences, newArray);
            }
        }
    }
}
