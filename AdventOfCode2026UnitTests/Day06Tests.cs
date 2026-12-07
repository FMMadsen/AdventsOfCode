using ToolsFramework.Geometry;

namespace AdventOfCode2026UnitTests
{
    [TestFixture]
    public class Day06Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay06.txt");
            var solution = new AdventOfCode2026Solutions.Day06.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("6"));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay06.txt");
            var solution = new AdventOfCode2026Solutions.Day06.Solution();

            //act
            var result = solution.SolvePart2(dataset, Coordinate.Create(11, 20), Coordinate.Create(10, 22), Coordinate.Create(12, 20), 7);

            //assert
            Assert.That(result, Is.EqualTo("12,22"));
        }
    }
}
