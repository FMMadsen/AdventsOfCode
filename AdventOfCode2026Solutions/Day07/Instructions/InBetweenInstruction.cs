namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class InBetweenInstruction : Instruction
    {
        public string LocationBetweenNameA {  get; init; }
        public string LocationBetweenNameB {  get; init; }

        public InBetweenInstruction(string instructionString, string locationName) : base(InstructionTypes.IsBetween, instructionString, locationName)
        {
            var splitParts = instructionString.Split(' ');

            LocationBetweenNameA = splitParts[3];
            LocationBetweenNameB = splitParts[5];
        }
    }
}
