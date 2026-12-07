using AdventOfCode2026Solutions.Day05.Buttons;
using System.Linq;

namespace AdventOfCode2026UnitTests
{
    [TestFixture]
    public class Day05Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay05.txt");
            var solution = new AdventOfCode2026Solutions.Day05.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("4268"));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay05.txt");
            var solution = new AdventOfCode2026Solutions.Day05.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo("35332647"));
        }

        [Test]
        public void Microwave_InstantiateWithButtons_InitializeButtonTypeCorrect()
        {
            //Prepare & act
            var microwave = new AdventOfCode2026Solutions.Day05.Microwave("[9] [*9] [/2] [1->9] [oct] [bksp]");

            using (Assert.EnterMultipleScope())
            {
                //assert
                Assert.That(microwave.Buttons[0].ButtonType, Is.EqualTo(ButtonTypes.Append));
                Assert.That(microwave.Buttons[1].ButtonType, Is.EqualTo(ButtonTypes.Multiply));
                Assert.That(microwave.Buttons[2].ButtonType, Is.EqualTo(ButtonTypes.Divide));
                Assert.That(microwave.Buttons[3].ButtonType, Is.EqualTo(ButtonTypes.Replace));
                Assert.That(microwave.Buttons[4].ButtonType, Is.EqualTo(ButtonTypes.Octify));
                Assert.That(microwave.Buttons[5].ButtonType, Is.EqualTo(ButtonTypes.Backspace));
            }
        }

        [Test]
        public void Microwave_InstantiateWithButtons_InitializeButtonClassCorrect()
        {
            //Prepare & act
            var microwave = new AdventOfCode2026Solutions.Day05.Microwave("[9] [*9] [/2] [1->9] [oct] [bksp]");

            using (Assert.EnterMultipleScope())
            {
                //assert
                Assert.That(microwave.Buttons[0], Is.InstanceOf<Append>());
                Assert.That(microwave.Buttons[1], Is.InstanceOf<Multiply>());
                Assert.That(microwave.Buttons[2], Is.InstanceOf<Divide>());
                Assert.That(microwave.Buttons[3], Is.InstanceOf<Replace>());
                Assert.That(microwave.Buttons[4], Is.InstanceOf<Octify>());
                Assert.That(microwave.Buttons[5], Is.InstanceOf<Backspace>());
            }
        }

        [Test]
        public void Microwave_InstantiateWithButtons_InitializeButtonValuesCorrect()
        {
            //Prepare & act
            var microwave = new AdventOfCode2026Solutions.Day05.Microwave("[9] [*9] [/2] [1->9] [oct] [bksp]");

            using (Assert.EnterMultipleScope())
            {
                //assert
                Assert.That((microwave.Buttons[0] as Append)!.Value, Is.EqualTo(9));
                Assert.That((microwave.Buttons[1] as Multiply)!.Multiplier, Is.EqualTo(9));
                Assert.That((microwave.Buttons[2] as Divide)!.Divisor, Is.EqualTo(2));
                Assert.That((microwave.Buttons[3] as Replace)!.ValueFrom, Is.EqualTo(1));
                Assert.That((microwave.Buttons[3] as Replace)!.ValueTo, Is.EqualTo(9));
            }
        }

        [Test]
        [TestCase("0,4,5", 1)]
        [TestCase("0,2,2", 2)]
        [TestCase("0,2", 4)]
        [TestCase("0,4,2", 5)]
        [TestCase("0,1,5", 8)]
        [TestCase("0", 9)]
        [TestCase("0,4", 11)]
        [TestCase("0,4,4", 13)]
        [TestCase("0,0,0", 999)]
        public void Microwave_PushButtons_ProduceExpectedDisplayValue(string buttons, long expectedResult)
        {
            //Prepare
            var microwave = new AdventOfCode2026Solutions.Day05.Microwave("[9] [*9] [/2] [1->9] [oct] [bksp]");
            int[] clickSequence = buttons.Split(',').Select(int.Parse).ToArray();

            //act
            long displayValue = 0;
            foreach (var buttonId in clickSequence)
            {
                displayValue = microwave.PushButton(buttonId, displayValue);

            }

            //assert
            Assert.That(displayValue, Is.EqualTo(expectedResult));
        }


        [Test]
        [TestCase("5", 0, 5)]
        [TestCase("5", 5, 55)]
        [TestCase("3", 2, 23)]
        [TestCase("3", 11, 113)]
        [TestCase("122", 800000, 800000122)]
        public void ButtonAppend_VariousScenarios_ReturnExpectedOutput(string instruction, long input, long expectedOutput)
        {
            //Prepare
            var button = new AdventOfCode2026Solutions.Day05.Buttons.Append(instruction);

            //act
            var result = button.Operate(input);

            //assert
            Assert.That(result, Is.EqualTo(expectedOutput));
        }

        [Test]
        [TestCase("*5", 0, 0)]
        [TestCase("*5", 5, 25)]
        [TestCase("*3", 2, 6)]
        [TestCase("*3", 11, 33)]
        [TestCase("*122", 800000, 97600000)]
        public void ButtonMultiply_VariousScenarios_ReturnExpectedOutput(string instruction, long input, long expectedOutput)
        {
            //Prepare
            var button = new AdventOfCode2026Solutions.Day05.Buttons.Multiply(instruction);

            //act
            var result = button.Operate(input);

            //assert
            Assert.That(result, Is.EqualTo(expectedOutput));
        }

        [Test]
        [TestCase("/5", 0, 0)]
        [TestCase("/5", 5, 1)]
        [TestCase("/3", 2, 0)]
        [TestCase("/7", 118, 16)]
        [TestCase("/7", 16, 2)]
        [TestCase("/11", 2, 0)]
        [TestCase("/2", 11, 5)]
        [TestCase("/6", 11, 1)]
        [TestCase("/122", 97600000, 800000)]
        public void ButtonDivide_VariousScenarios_ReturnExpectedOutput(string instruction, long input, long expectedOutput)
        {
            //Prepare
            var button = new AdventOfCode2026Solutions.Day05.Buttons.Divide(instruction);

            //act
            var result = button.Operate(input);

            //assert
            Assert.That(result, Is.EqualTo(expectedOutput));
        }

        [TestCase(2, 0)]
        [TestCase(0, 0)]
        [TestCase(11, 1)]
        [TestCase(17, 1)]
        [TestCase(234, 23)]
        public void ButtonBackspace_VariousScenarios_ReturnExpectedOutput(long input, long expectedOutput)
        {
            //Prepare
            var button = new AdventOfCode2026Solutions.Day05.Buttons.Backspace();

            //act
            var result = button.Operate(input);

            //assert
            Assert.That(result, Is.EqualTo(expectedOutput));
        }

        [Test]
        [TestCase("1->8", 101, 808)]
        [TestCase("1->8", 0, 0)]
        [TestCase("1->8", 1, 8)]
        [TestCase("1->8", 111, 888)]
        [TestCase("1->8", 2001, 2008)]
        [TestCase("10->8", 101, 81)]
        public void ButtonReplace_VariousScenarios_ReturnExpectedOutput(string instruction, long input, long expectedOutput)
        {
            //Prepare
            var button = new AdventOfCode2026Solutions.Day05.Buttons.Replace(instruction);

            //act
            var result = button.Operate(input);

            //assert
            Assert.That(result, Is.EqualTo(expectedOutput));
        }

        [TestCase(1, 1)]
        [TestCase(2, 2)]
        [TestCase(3, 3)]
        [TestCase(4, 4)]
        [TestCase(5, 5)]
        [TestCase(6, 6)]
        [TestCase(7, 7)]
        [TestCase(8, 10)]
        [TestCase(9, 11)]
        [TestCase(10, 12)]
        [TestCase(11, 13)]
        [TestCase(12, 14)]
        [TestCase(13, 15)]
        [TestCase(14, 16)]
        [TestCase(15, 17)]
        [TestCase(16, 20)]
        [TestCase(64, 100)]
        [TestCase(65, 101)]
        [TestCase(93, 135)]
        [TestCase(123, 173)]
        [TestCase(512, 1000)]
        public void ButtonOctify_VariousScenarios_ReturnExpectedOutput(long input, long expectedOutput)
        {
            //Prepare
            var button = new AdventOfCode2026Solutions.Day05.Buttons.Octify();

            //act
            var result = button.Operate(input);

            //assert
            Assert.That(result, Is.EqualTo(expectedOutput));
        }
    }
}
