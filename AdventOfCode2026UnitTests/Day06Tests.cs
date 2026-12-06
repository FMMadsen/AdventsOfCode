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

        [Ignore("Solution not yet implemented")]
        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay06.txt");
            var solution = new AdventOfCode2026Solutions.Day06.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(""));
        }
    }
}
