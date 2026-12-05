namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public class Multiply : Button
    {
        public long Multiplier { get; init; }

        public Multiply(string buttonInstruction)
        {
            if (!buttonInstruction.StartsWith("*"))
                throw new ArgumentException($"Wrong instruction string: {buttonInstruction}", buttonInstruction);

            Multiplier = long.Parse(buttonInstruction.Substring(1));
            ButtonType = ButtonTypes.Multiply;
        }

        public override long Operate(long multiplicand) => multiplicand * Multiplier;
    }
}
