namespace AdventOfCode2026UnitTests
{
    [TestFixture]
    [Ignore("Solution not yet implemented")]
    public class Day03Tests
    {

        [Test]
        [TestCase("TestDataSetDay03_part1_example0.txt", "1")]
        [TestCase("TestDataSetDay03_part1_example1.txt", "1")]
        [TestCase("TestDataSetDay03_part1_example2.txt", "1")]
        [TestCase("TestDataSetDay03_part1_example3.txt", "1")]
        [TestCase("TestDataSetDay03_part1_example4.txt", "2")]
        [TestCase("TestDataSetDay03_part1_example5.txt", "2")]
        [TestCase("TestDataSetDay03_part1_example6.txt", "2")]
        [TestCase("TestDataSetDay03_part1_example7.txt", "2")]
        [TestCase("TestDataSetDay03_part1_example8.txt", "5")]
        [TestCase("TestDataSetDay03_part1_example9.txt", "30")]
        [TestCase("TestDataSetDay03_part1_my_example01.txt", "3")]
        public void Part1(string dataSetInput, string expectedResult)
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet(dataSetInput);
            var solution = new AdventOfCode2026Solutions.Day03.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo(expectedResult));
        }

        [Test]
        [TestCase("TestDataSetDay03_part2_example0.txt", "1")]
        [TestCase("TestDataSetDay03_part2_example1.txt", "1")]
        [TestCase("TestDataSetDay03_part2_example2.txt", "1")]
        [TestCase("TestDataSetDay03_part2_example3.txt", "1")]
        [TestCase("TestDataSetDay03_part2_example4.txt", "6")]
        [TestCase("TestDataSetDay03_part2_example5.txt", "6")]
        [TestCase("TestDataSetDay03_part2_example6.txt", "5")]
        [TestCase("TestDataSetDay03_part2_example7.txt", "196")]
        public void Part2(string dataSetInput, string expectedResult)
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet(dataSetInput);
            var solution = new AdventOfCode2026Solutions.Day03.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(expectedResult));
        }
    }
}