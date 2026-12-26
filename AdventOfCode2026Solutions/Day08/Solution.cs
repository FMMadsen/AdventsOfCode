namespace AdventOfCode2026Solutions.Day08
{
    [Puzzle(2026, 8)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 8: Word Pass";

        public string SolvePart1(string[] datasetLines)
        {
            ReadInput(datasetLines, out string seed, out int passwordStart, out int passwordLength);

            string stringOfLetters = ExtendPassword([.. seed], minimumLength: passwordStart + passwordLength);

            string password = stringOfLetters.Substring(passwordStart-1, passwordLength);

            return password;
        }

        public string SolvePart2(string[] datasetLines)
        {
            return "To be implemented";
        }

        //Numbers are working 1-based, not 0-based
        private static string ExtendPassword(char[] letters, int minimumLength, int step = 1)
        {
            char[] newLetters = new char[letters.Length + step];

            int extentionSize = step;
            int letterFrom = step - 1;//turn into 0 based indexing
            int letterTo = letterFrom + extentionSize;//turn into 0 based indexing
            int letterNewPosition = letters.Length + extentionSize - 1;//turn into 0 based indexing

            for (int p = 0; p < letters.Length; p++)
            {
                newLetters[p] = letters[p];

                if (p >= letterFrom && p <= letterTo)
                    newLetters[letterNewPosition--] = letters[p];
            }

            if (newLetters.Length > minimumLength)
                return string.Concat(newLetters);

            return ExtendPassword(newLetters, minimumLength, ++step);
        }

        private static void ReadInput(string[] datasetLines, out string seed, out int passwordStart, out int passwordLength)
        {
            {
                passwordStart = 0;
                passwordLength = 0;
                seed = string.Empty;

                seed = datasetLines[0].Split(' ')[1];
                passwordStart = int.Parse(datasetLines[1].Split(' ')[2]);
                passwordLength = int.Parse(datasetLines[2].Split(' ')[2]);

                if (passwordLength <= 0)
                    throw new ArgumentException("Password length not found in input ", nameof(datasetLines));

                if (passwordStart < 0)
                    throw new ArgumentException("Password start not found in input ", nameof(datasetLines));

                if (seed.Length == 0)
                    throw new ArgumentException("Initial Password not found in input ", nameof(datasetLines));
            }
        }
    }
}