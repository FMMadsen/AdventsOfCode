namespace AdventOfCode2026UnitTests
{
    [Ignore("Solution not yet implemented")]
    [TestFixture]
    public class Day09Tests
    {
        [Test]
        public void Part1_Example_1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay09_part1_example1.txt");
            var solution = new AdventOfCode2026Solutions.Day09.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("290521"));
        }

        [Test]
        public void Part1_Example_2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay09_part1_example2.txt");
            var solution = new AdventOfCode2026Solutions.Day09.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("50104"));
        }

        [Test]
        public void Part1_Example_3()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay09_part1_example3.txt");
            var solution = new AdventOfCode2026Solutions.Day09.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("1853455"));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay09.txt");
            var solution = new AdventOfCode2026Solutions.Day09.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(""));
        }
    }
}
