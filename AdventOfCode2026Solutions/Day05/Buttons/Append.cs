namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public class Append : Button
    {
        public long Value { get; init; }

        public Append(string buttonInstruction)
        {
            if (long.TryParse(buttonInstruction, out long result))
                Value = result;
            else
                throw new ArgumentException($"Wrong instruction string: {buttonInstruction}", buttonInstruction);

            ButtonType = ButtonTypes.Append;
        }

        public override long Operate(long input)
        {
            if (input == 0)
                return Value;

            return long.Parse($"{input}{Value}");
        }
    }
}