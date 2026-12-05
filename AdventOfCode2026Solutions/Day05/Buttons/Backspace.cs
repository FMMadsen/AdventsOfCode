namespace AdventOfCode2026Solutions.Day05.Buttons
{
    public class Backspace : Button
    {
        public Backspace()
        {
            ButtonType = ButtonTypes.Backspace;
        }

        public override long Operate(long input)
        {
            //var ones = input % 10;
            //return (input - ones) / 10;
            return input / 10; //Standard divition operator, rounds down and removes the "ones"
        }
    }
}