using NUnit.Framework;

namespace AdventOfCode2023UnitTests
{
    [Ignore("Solution not yet implemented")]
    [TestFixture]
    public class Day13Tests
    {
        [Test]
        public void Part1OfficialExample()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay13Example1.txt");
            var solution = new AdventOfCode2023Solutions.Day13.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("405"));
        }

        [Test]
        public void Part1UnofficialExample()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay13Example2.txt");
            var solution = new AdventOfCode2023Solutions.Day13.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("709"));
        }

        [Test]
        public void Part2OfficialExample()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay13Example1.txt");
            var solution = new AdventOfCode2023Solutions.Day13.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo("400"));
        }

        [Test]
        public void Part2UnofficialExample()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay13Example2.txt");
            var solution = new AdventOfCode2023Solutions.Day13.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo("1400"));
        }
    }
}