using ToolsFramework.Geometry;

namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class FixedPositionInstruction : Instruction
    {
        public Coordinate? Coordinate { get; init; }

        public FixedPositionInstruction(string instructionString, string locationName) : base(InstructionTypes.FixedPosition, instructionString, locationName)
        {
            var splitParts = instructionString.Split(' ', ',');
            Coordinate = Coordinate.Create(
                x: int.Parse(splitParts[splitParts.Length - 2]),
                y: int.Parse(splitParts.Last()));
        }
    }
}
