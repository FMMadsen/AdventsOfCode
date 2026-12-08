using System.Numerics;

namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class RelativePositionInstruction : Instruction
    {
        public Vector2 RelativePosition { get; init; }
        public string RelativePositionedLocationName { get; init; }

        public RelativePositionInstruction(string instructionString, string locationName) : base(InstructionTypes.RelativePosition, instructionString, locationName) 
        {
            var splitParts = instructionString.Split(' ');

            RelativePositionedLocationName = splitParts.Last();
            var relativeDistancesParts = splitParts[2].Split(',');

            var xLength = int.Parse(relativeDistancesParts[0]);
            var yLength = int.Parse(relativeDistancesParts[1]);

            RelativePosition = new Vector2(xLength, yLength);
        }
    }
}
