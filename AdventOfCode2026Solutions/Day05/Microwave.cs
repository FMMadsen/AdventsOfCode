using AdventOfCode2026Solutions.Day05.Buttons;

namespace AdventOfCode2026Solutions.Day05
{
    public class Microwave
    {
        public Button[] Buttons { get; init; }

        public long DisplayValue { get; private set; }

        public Microwave(string buttonInitString)
        {
            string[] buttonInitStrings = buttonInitString.Split(' ');
            Buttons = new Button[buttonInitStrings.Length];

            for (int i = 0; i < buttonInitStrings.Length; i++)
            {
                var buttonInstruction = buttonInitStrings[i].Substring(1, buttonInitStrings[i].Length - 2);
                Buttons[i] = Button.Create(buttonInstruction);
            }
            DisplayValue = 0;
        }

        public void PushButtons(int[] buttonSequence)
        {
            DisplayValue = 0;
            for (int i = 0; i < buttonSequence.Length; i++)
                DisplayValue = Buttons[buttonSequence[i]].Operate(DisplayValue);
        }
    }
}