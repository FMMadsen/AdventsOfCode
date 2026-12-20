namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class Instruction(
        InstructionTypes instructionType,
        string instructionString,
        string instructionStringShort,
        string locationName)
    {
        public string InstructionString { get; private set; } = instructionString;
        public string InstructionStringWithoutLocation { get; private set; } = instructionStringShort;
        public string LocationName { get; private set; } = locationName;
        public InstructionTypes InstructionType { get; init; } = instructionType;

        public static Instruction Create(string instructionString)
        {
            Instruction instructionObject;
            var locationName = FetchFirstSectionOfLetters(instructionString);
            var instructionStringShort = instructionString[(instructionString.IndexOf(" ")+1)..];

            if (instructionString.Contains("is at"))
            {
                instructionObject = new FixedPositionInstruction(instructionString, instructionStringShort, locationName);
            }
            else if (instructionString.Contains("is between"))
            {
                instructionObject = new InBetweenInstruction(instructionString, instructionStringShort, locationName);
            }
            else
            {
                instructionObject = new RelativePositionInstruction(instructionString, instructionStringShort, locationName);
            }

            return instructionObject;
        }

        public static string FetchFirstSectionOfLetters(string input)
        {
            return input.Substring(0, input.IndexOf(" "));
        }

        public void TryReplaceName(string oldName, string newName)
        {
            if (LocationName == oldName)
            {
                LocationName = newName;
                InstructionString = InstructionString.Replace(oldName, newName);
                InstructionStringWithoutLocation = InstructionStringWithoutLocation.Replace(oldName, newName);
            }
        }
    }
}