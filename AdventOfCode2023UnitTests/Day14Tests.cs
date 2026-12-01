using NUnit.Framework;

namespace AdventOfCode2023UnitTests
{
    [Ignore("Solution not yet implemented")]
    [TestFixture]
    public class Day14Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay14.txt");
            var solution = new AdventOfCode2023Solutions.Day14.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("136"));
        }

        [Test]
        public void Part2_CustomExample1()
        {
            //Prepare
            var inputDataset = TestDataReader.ReadDataSet("TestDataSetDay14 Part1_Example1.txt");
            var solution = new AdventOfCode2023Solutions.Day14.Solution();

            //act
            var result = solution.SolvePart2(inputDataset);

            //assert
            Assert.That(result, Is.EqualTo("1"));
        }

        [Test]
        public void Part2_CustomExample2()
        {
            //Prepare
            var inputDataset = TestDataReader.ReadDataSet("TestDataSetDay14 Part1_Example2.txt");
            var solution = new AdventOfCode2023Solutions.Day14.Solution();

            //act
            var result = solution.SolvePart2(inputDataset);

            //assert
            Assert.That(result, Is.EqualTo("6"));
        }

        [Test]
        [Ignore("Not sure solution works for the unit test")]
        public void Part2()
        {
            //Prepare
            var inputDataset = TestDataReader.ReadDataSet("TestDataSetDay14.txt");
            var solution = new AdventOfCode2023Solutions.Day14.Solution();

            //act
            var result = solution.SolvePart2(inputDataset);

            //assert
            Assert.That(result, Is.EqualTo("64"));
        }
    }
}