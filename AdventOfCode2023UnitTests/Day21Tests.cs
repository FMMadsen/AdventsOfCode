namespace AdventOfCode2023UnitTests
{
    [Ignore("Solution not yet implemented")]
    [TestFixture]
    [Ignore("Challenge not yet started implement")]
    public class Day21Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay21.txt");
            var solution = new AdventOfCode2023Solutions.Day21.Solution();
            var stepsGoal = 6;
            var expectedGardenPlotReached = 16;

            //act
            var result = solution.SolvePart1(dataset, stepsGoal);

            //assert
            Assert.That(result, Is.EqualTo($"{expectedGardenPlotReached}"));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay21.txt");
            var solution = new AdventOfCode2023Solutions.Day21.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(""));
        }
    }
}