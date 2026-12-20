using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class FixedPositionInstruction : Instruction
    {
        public Coordinate? Coordinate { get; init; }

        public FixedPositionInstruction(string instructionString, string instructionStringShort, string locationName)
            : base(InstructionTypes.FixedPosition, instructionString, instructionStringShort, locationName)
        {
            var splitParts = instructionString.Split(' ', ',');
            Coordinate = Coordinate.Create(
                x: int.Parse(splitParts[splitParts.Length - 2]),
                y: int.Parse(splitParts.Last()));
        }

        public override string ToString() => $"{LocationName,30} is at {Coordinate}";

        public new void TryReplaceName(string oldName, string newName)
        {
            base.TryReplaceName(oldName, newName);
        }
    }
}
