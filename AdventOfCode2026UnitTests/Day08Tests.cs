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

        [Ignore("Solution not yet implemented")]
        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay08.txt");
            var solution = new AdventOfCode2026Solutions.Day08.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(""));
        }
    }
}
