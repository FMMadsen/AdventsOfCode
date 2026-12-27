namespace AdventOfCode2026Solutions.Day08
{
    [Puzzle(2026, 8)]
    public class Solution : IAOCSolution
    {
        public string PuzzleName => "Day 8: Word Pass";

        // -----------------------< PART 1 >-----------------------

        public string SolvePart1(string[] datasetLines)
        {
            ReadInput(datasetLines, out string seed, out int passwordStart, out int passwordLength);
            var password = DeterminePassword_Part1(seed, passwordStart, passwordLength);
            return password;
        }

        public static string DeterminePassword_Part1(string seed, int passwordStartPosition, int passwordLength)
        {
            var arrayMinimumLenght = passwordStartPosition + passwordLength;
            string stringOfLetters = ExtendPassword_part1(seed.ToArray(), arrayMinimumLenght);
            string password = stringOfLetters.Substring(passwordStartPosition - 1, passwordLength);
            return password;
        }

        private static string ExtendPassword_part1(char[] letters, int minimumLength, int step = 1)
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

            return ExtendPassword_part1(newLetters, minimumLength, ++step);
        }


        // -----------------------< PART 2 >-----------------------


        private const long passwordBaseStartPosition = 100000000000000;
        private const bool PRINT_INFO = false;


        public string SolvePart2(string[] datasetLines)
        {
            ReadInput(datasetLines, out string seed, out int passwordStart, out int passwordLength);

            long stringOfLettersInitialLength = seed.Length;
            long passwordActualStart = passwordBaseStartPosition + passwordStart;

            PRINT_LINE();
            PRINT($"Password start position: {passwordStart:N0}");
            PRINT($"Password base start position: {passwordBaseStartPosition:N0}");
            PRINT($"Password ACTUAL start position: {passwordActualStart:N0}");
            PRINT($"Password length: {passwordLength:N0}");
            PRINT_LINE();

            var password = DeterminePassword_Part2(seed, passwordActualStart, passwordLength);
            return password;
        }

        public static string DeterminePassword_Part2(string seed, long passwordStartPosition, int passwordLength)
        {
            long arraySeedLength = seed.Length;
            long arrayMinimumLength = passwordStartPosition + passwordLength - 1;

            long minimumNumberOfStepsNeeded = CalculateNumberOfIterations(arraySeedLength, arrayMinimumLength);
            long arrayLengthAfterStepsTheoretical = arraySeedLength + minimumNumberOfStepsNeeded * (minimumNumberOfStepsNeeded + 1) / 2;

            PRINT_LINE();
            PRINT($"Theoretical array length needed: {arrayMinimumLength:N0}");
            PRINT($"Array seed: {seed:N0}");
            PRINT($"Minimum steps needed:{minimumNumberOfStepsNeeded:N0}");
            PRINT($"Theoretical array length after steps:{arrayLengthAfterStepsTheoretical:N0}");

            var practicallySizeOfLArrayNeeded = Math.Max(arraySeedLength, (minimumNumberOfStepsNeeded + (minimumNumberOfStepsNeeded - 1)));

            PRINT($"Practically needed only array of lenght {practicallySizeOfLArrayNeeded:N0}");

            char[] array = new char[practicallySizeOfLArrayNeeded];
            PRINT($"Created array with length: {array.Length:N0}");
            PRINT_LINE();

            //populate initial feed
            for (int x = 0; x < arraySeedLength; x++)
                array[x] = seed[x];

            //Creating variables to use in each of the loops
            long i = arraySeedLength;
            double Step, StepRoundedUp, SOURCE;
            long source;

            //Starting at position (P) after initial, and populate from there
            for (long P = arraySeedLength + 1; P <= array.Length; P++)
            {
                Step = (-1 + Math.Sqrt(1 + 8 * (P - i))) / 2;  //S = Step the position is calculated in
                StepRoundedUp = Math.Round(Step, 0, MidpointRounding.ToPositiveInfinity);
                SOURCE = i - P + StepRoundedUp + StepRoundedUp * (StepRoundedUp + 1) / 2;
                source = (long)Math.Round(SOURCE, 0, MidpointRounding.ToPositiveInfinity);
                array[P - 1] = array[source - 1];
            }

            char[] password = new char[passwordLength];
            int pwLetter = 0;
            for (long P = passwordStartPosition; pwLetter < passwordLength; P++, pwLetter++)
            {
                if (P <= arraySeedLength)
                {
                    password[pwLetter] = array[P - 1];
                    continue;
                }

                Step = (-1 + Math.Sqrt(1 + 8 * (P - i))) / 2;  //S = Step the position is calculated in
                StepRoundedUp = Math.Round(Step, 0, MidpointRounding.ToPositiveInfinity);
                SOURCE = i - P + StepRoundedUp + StepRoundedUp * (StepRoundedUp + 1) / 2;
                source = (long)Math.Round(SOURCE, 0, MidpointRounding.ToPositiveInfinity);
                password[pwLetter] = array[source - 1];
            }

            return string.Concat(password);
        }

        public static long CalculateNumberOfIterations(long initialLength, long desiredLength)
        {
            double result = (-1 + Math.Sqrt(1 + 8 * (desiredLength - initialLength))) / 2;
            long roundedUp = (long)Math.Round(result, 0, MidpointRounding.ToPositiveInfinity);
            return roundedUp;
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

        private static void PRINT(string line)
        {
            if (PRINT_INFO) Console.WriteLine(line);
        }

        private static void PRINT_LINE()
        {
            if (PRINT_INFO) Console.WriteLine();
        }
    }
}