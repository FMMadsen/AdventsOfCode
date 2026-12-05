namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public class Replace : Button
    {
        public long ValueFrom { get; init; }
        public long ValueTo { get; init; }

        public Replace(string buttonInstruction)
        {
            if (!buttonInstruction.Contains("->"))
                throw new ArgumentException($"Wrong instruction string: {buttonInstruction}", buttonInstruction);

            var values = buttonInstruction.Split("->");
            ValueFrom = long.Parse(values[0]);
            ValueTo= long.Parse(values[1]);

            ButtonType = ButtonTypes.Replace;
        }

        public override long Operate(long input)
        {
            var inputAsString = input.ToString();
            var outputAsString = inputAsString.Replace(ValueFrom.ToString(), ValueTo.ToString());
            return long.Parse(outputAsString);
        }
    }
}