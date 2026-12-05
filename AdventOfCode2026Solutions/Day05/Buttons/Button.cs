namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public abstract class Button
    {
        public ButtonTypes ButtonType { get; init; }

        public static Button Create(string buttonString)
        {
            if(buttonString.StartsWith('*'))
                return new Multiply(buttonString);

            if (buttonString.StartsWith('/'))
                return new Divide(buttonString);

            if (buttonString.Contains("->"))
                return new Replace(buttonString);

            if (buttonString == "oct")
                return new Octify();

            if (buttonString == "bksp")
                return new Backspace();

            return new Append(buttonString);
        }

        public abstract long Operate(long input);
    }
}
