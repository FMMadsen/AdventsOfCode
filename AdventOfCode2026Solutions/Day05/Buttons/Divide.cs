namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public class Divide : Button
    {
        public long Divisor { get; init; }

        public Divide(string buttonInstruction)
        {
            if (!buttonInstruction.StartsWith("/"))
                throw new ArgumentException($"Wrong instruction string: {buttonInstruction}", buttonInstruction);

            Divisor = long.Parse(buttonInstruction.Substring(1));
            ButtonType = ButtonTypes.Divide;
        }

        public override long Operate(long dividend) => dividend / Divisor;
    }
}
