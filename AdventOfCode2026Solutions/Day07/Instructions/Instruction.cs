namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class Instruction(InstructionTypes instructionType, string instructionString, string locationName)
    {
        public string InstructionString { get; init; } = instructionString;
        public string LocationName { get; init; } = locationName;
        public InstructionTypes InstructionType { get; init; } = instructionType;
        public required bool IsShovel { get; init; }

        public static Instruction Create(string instructionString)
        {
            Instruction instructionObject;
            var locationName = FetchFirstSectionOfLetters(instructionString);
            var isShovel = locationName == "SHOVEL";

            if (instructionString.Contains("is at"))
            {
                instructionObject = new FixedPositionInstruction(instructionString, locationName) { IsShovel = isShovel, };
            }
            else if (instructionString.Contains("is between"))
            {
                instructionObject = new InBetweenInstruction(instructionString, locationName) { IsShovel = isShovel, };
            }
            else
            {
                instructionObject = new RelativePositionInstruction(instructionString, locationName) { IsShovel = isShovel, };
            }
            return instructionObject;
        }

        public static string FetchFirstSectionOfLetters(string input)
        {
            return input.Substring(0, input.IndexOf(" "));
        }
    }
}