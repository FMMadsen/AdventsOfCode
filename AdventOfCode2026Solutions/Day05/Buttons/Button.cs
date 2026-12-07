namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public abstract class Button
    {
        private string _buttonString = string.Empty;

        public string InstructionString => _buttonString;

        public ButtonTypes ButtonType { get; init; }

        public static Button Create(string buttonString)
        {
            if (buttonString.StartsWith('*'))
                return new Multiply(buttonString) { _buttonString = $"[{buttonString}]" };

            if (buttonString.StartsWith('/'))
                return new Divide(buttonString) { _buttonString = $"[{buttonString}]" };

            if (buttonString.Contains("->"))
                return new Replace(buttonString) { _buttonString = $"[{buttonString}]" };

            if (buttonString == "oct")
                return new Octify() { _buttonString = $"[{buttonString}]" };

            if (buttonString == "bksp")
                return new Backspace() { _buttonString = $"[{buttonString}]" };

            return new Append(buttonString) { _buttonString = $"[{buttonString}]" };
        }

        public abstract long Operate(long input);
    }
}
