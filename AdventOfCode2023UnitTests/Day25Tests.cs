using NUnit.Framework;

namespace AdventOfCode2023UnitTests
{
    [Ignore("Solution not yet implemented")]
    [TestFixture]
    public class Day25Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay25.txt");
            var solution = new AdventOfCode2023Solutions.Day25.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("54"));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay25.txt");
            var solution = new AdventOfCode2023Solutions.Day25.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(""));
        }
    }
}