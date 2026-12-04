using System.Text;

namespace AdventOfCode2026Solutions.Day04
{
    public static class PrinterInstructionsTool
    {
        public static string CreateCompressedInstructions(string barcode)
        {
            StringBuilder compressedInstructions = new();

            for (int testLength = 1; testLength <= barcode.Length - 1; testLength++)
            {
                if (TestInstructionLength(barcode, testLength, ref compressedInstructions))
                    return compressedInstructions.ToString();
                else
                    compressedInstructions.Clear();
            }
            
            return barcode;
        }

        private static bool TestInstructionLength(string barcode, int testLength, ref StringBuilder compressedInstructions)
        {
            for (int charNo = 0; charNo < testLength; charNo++)
            {
                char characterInFocus = barcode[charNo];
                char characterToCompareWith;

                int numberOfNextCharacter = charNo + testLength;
                while (numberOfNextCharacter < barcode.Length)
                {
                    characterToCompareWith = barcode[numberOfNextCharacter];
                    var result = CompareColors(characterInFocus, characterToCompareWith);

                    if (result == null)
                    {
                        compressedInstructions.Clear();
                        return false;    //If any number do not match, then this testLength is failed
                    }

                    characterInFocus = (char)result; //if the one was ? and other was Color, then use the Color
                    numberOfNextCharacter += testLength;
                }
                compressedInstructions.Append(characterInFocus);
            }
            return true;
        }

        private static char? CompareColors(char c1, char c2)
        {
            if (c1 == '?')
                return c2;

            if (c2 == '?')
                return c1;

            return c1 == c2 ? c1 : null;
        }
    }
}