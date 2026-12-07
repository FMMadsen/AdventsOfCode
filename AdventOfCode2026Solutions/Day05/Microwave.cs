using AdventOfCode2026Solutions.Day05.Buttons;

namespace AdventOfCode2026Solutions.Day05
{
    public class Microwave
    {
        public Button[] Buttons { get; init; }

        public Microwave(string buttonInitString)
        {
            string[] buttonInitStrings = buttonInitString.Split(' ');
            Buttons = new Button[buttonInitStrings.Length];

            for (int i = 0; i < buttonInitStrings.Length; i++)
            {
                var buttonInstruction = buttonInitStrings[i].Substring(1, buttonInitStrings[i].Length - 2);
                Buttons[i] = Button.Create(buttonInstruction);
            }
        }

        public long PushButton(int buttonId, long displayValue)
        {
            return Buttons[buttonId].Operate(displayValue);
        }

        public long PushButton(Button button, long displayValue)
        {
            return button.Operate(displayValue);
        }
    }
}