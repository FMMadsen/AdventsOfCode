using System.Text;

namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public class Octify : Button
    {
        public Octify()
        {
            ButtonType = ButtonTypes.Octify;
        }

        public override long Operate(long input)
        {
            var cifferMultiplyers = IdentifyCifferMultipliers(input);

            var octal = new StringBuilder();

            long digitValue = input;
            foreach (long cifferMultiplyer in cifferMultiplyers)
            {
                long octalCiffer = digitValue / cifferMultiplyer;
                octal.Append(octalCiffer);
                digitValue = digitValue % cifferMultiplyer;
            }

            return long.Parse(octal.ToString());
        }

        private static long[] IdentifyCifferMultipliers(long digitalNumber)
        {
            List<long> cifferMultiplyers = [];

            long cifferValue = 1;
            cifferMultiplyers.Add(cifferValue);

            while (cifferValue < digitalNumber)
            {
                cifferValue *= 8;
                cifferMultiplyers.Add(cifferValue);
            }
            cifferMultiplyers.Reverse();

            return cifferMultiplyers.ToArray();
        }
    }
}