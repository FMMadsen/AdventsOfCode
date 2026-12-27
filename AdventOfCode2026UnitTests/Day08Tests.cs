namespace AdventOfCode2026UnitTests
{
    [TestFixture]
    public class Day08Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay08.txt");
            var solution = new AdventOfCode2026Solutions.Day08.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("dceacbed"));
        }

        [Test]
        public void Part1_custom_example_1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay08_part1_custom_example1.txt");
            var solution = new AdventOfCode2026Solutions.Day08.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("FACBE"));
        }

        [Test]
        public void Part1_custom_example_2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay08_part1_custom_example2.txt");
            var solution = new AdventOfCode2026Solutions.Day08.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("12345"));
        }

        [TestCase("ABCDEF", 6, 5, "FACBE")]
        [TestCase("9876543210", 21, 5, "12345")]
        [TestCase("abcde", 60, 8, "dceacbed")]
        public void DeterminePasswordPart1_VariousInput_ReturnCorrectPassword(string seed, int passwordStartPosition, int passwordLength, string expectedPassword)
        {
            // prepare + act
            var password = AdventOfCode2026Solutions.Day08.Solution.DeterminePassword_Part1(seed, passwordStartPosition, passwordLength);

            // assert
            Assert.That(password, Is.EqualTo(expectedPassword));
        }

        [TestCase("ABCDEF", 6, 5, "FACBE")]
        [TestCase("9876543210", 21, 5, "12345")]
        [TestCase("abcde", 60, 8, "dceacbed")]
        public void DeterminePasswordPart2_VariousInput_ReturnCorrectPassword(string seed, int passwordStartPosition, int passwordLength, string expectedPassword)
        {
            // prepare + act
            var password = AdventOfCode2026Solutions.Day08.Solution.DeterminePassword_Part2(seed, passwordStartPosition, passwordLength);

            // assert
            Assert.That(password, Is.EqualTo(expectedPassword));
        }

        [TestCase(0, 1, 1)]
        [TestCase(0, 2, 2)]
        [TestCase(0, 3, 2)]
        [TestCase(0, 4, 3)]
        [TestCase(0, 5, 3)]
        [TestCase(0, 6, 3)]
        [TestCase(0, 54, 10)]
        [TestCase(0, 55, 10)]
        [TestCase(0, 56, 11)]
        [TestCase(5, 5, 0)]
        [TestCase(5, 6, 1)]
        [TestCase(5, 7, 2)]
        [TestCase(5, 8, 2)]
        [TestCase(5, 9, 3)]
        [TestCase(5, 10, 3)]
        [TestCase(5, 11, 3)]
        [TestCase(5, 59, 10)]
        [TestCase(5, 60, 10)]
        [TestCase(5, 61, 11)]
        public void CalculateNumberOfIterations_VariousInput_ReturnCorrectMinimumIterationsNeeded(int startingLength, int neededLength, int expectedNumberOfStepsCalculated)
        {
            // prepare + act
            var numberOfStepsCalculated = AdventOfCode2026Solutions.Day08.Solution.CalculateNumberOfIterations(startingLength, neededLength);

            // assert
            Assert.That(numberOfStepsCalculated, Is.EqualTo(expectedNumberOfStepsCalculated));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay08.txt");
            var solution = new AdventOfCode2026Solutions.Day08.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo("edebcaac"));
        }

        [TestCase("ABCDEF", 6, 5, "FACBE")]
        public void DeterminePassword_VariousInput_ReturnCorrectPassword(string seed, long passwordStartPosition, long passwordLength, string expectedPassword)
        {
        }
    }
}
