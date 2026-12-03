namespace AdventOfCode2026UnitTests
{
    [TestFixture]
    public class Day03Tests
    {

        [Test]
        [TestCase("TestDataSetDay03_example0.txt", "1")]
        [TestCase("TestDataSetDay03_example1.txt", "1")]
        [TestCase("TestDataSetDay03_example2.txt", "1")]
        [TestCase("TestDataSetDay03_example3.txt", "1")]
        [TestCase("TestDataSetDay03_example4.txt", "2")]
        [TestCase("TestDataSetDay03_example5.txt", "2")]
        [TestCase("TestDataSetDay03_example6.txt", "2")]
        [TestCase("TestDataSetDay03_example7.txt", "2")]
        [TestCase("TestDataSetDay03_example8.txt", "5")]
        [TestCase("TestDataSetDay03_example9.txt", "30")]
        [TestCase("TestDataSetDay03_my_example01.txt", "3")]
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

        [Ignore("Solution not yet implemented")]
        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay03.txt");
            var solution = new AdventOfCode2026Solutions.Day03.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(""));
        }
    }
}
