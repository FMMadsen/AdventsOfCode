using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class InBetweenInstruction : Instruction
    {
        public string LocationBetweenNameA { get; private set; }
        public string LocationBetweenNameC { get; private set; }

        public InBetweenInstruction(string instructionString, string instructionStringShort, string locationName)
            : base(InstructionTypes.IsBetween, instructionString, instructionStringShort, locationName)
        {
            var splitParts = instructionString.Split(' ');

            LocationBetweenNameA = splitParts[3];
            LocationBetweenNameC = splitParts[5];
        }

        public override string ToString() => $"{LocationName,30} is between {LocationBetweenNameA,30} and {LocationBetweenNameC,30}";

        public new void TryReplaceName(string oldName, string newName)
        {
            if (LocationBetweenNameA == oldName)
                LocationBetweenNameA = newName;

            if (LocationBetweenNameC == oldName)
                LocationBetweenNameC = newName;

            base.TryReplaceName(oldName, newName);
        }
    }
}
