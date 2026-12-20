using System.Numerics;

namespace AdventOfCode2026Solutions.Day07.Instructions
{
    public class RelativePositionInstruction : Instruction
    {
        public Vector2 RelativePosition { get; init; }
        public string RelativePositionedLocationName { get; private set; }
        public string InstructionStringWithoutRelativeLocation { get; private set; }

        public RelativePositionInstruction(string instructionString, string instructionStringShort, string locationName)
            : base(InstructionTypes.RelativePosition, instructionString, instructionStringShort, locationName)
        {
            var splitParts = instructionString.Split(' ');

            RelativePositionedLocationName = splitParts.Last();
            var relativeDistancesParts = splitParts[2].Split(',');

            var xLength = int.Parse(relativeDistancesParts[0]);
            var yLength = int.Parse(relativeDistancesParts[1]);

            RelativePosition = new Vector2(xLength, yLength);

            InstructionStringWithoutRelativeLocation = instructionString[..instructionString.LastIndexOf(' ')];
        }

        public override string ToString() => $"{LocationName,30} is {RelativePosition.X,5},{RelativePosition.Y,5} from {RelativePositionedLocationName,30}";

        public new void TryReplaceName(string oldName, string newName)
        {
            if (RelativePositionedLocationName == oldName)
                RelativePositionedLocationName = newName;

            base.TryReplaceName(oldName, newName);
        }
    }
}
