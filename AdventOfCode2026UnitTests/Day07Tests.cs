namespace AdventOfCode2026UnitTests
{
    
    [TestFixture]
    public class Day07Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay07.txt");
            var solution = new AdventOfCode2026Solutions.Day07.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("10185,13797"));
        }

        [Ignore("Solution not yet implemented")]
        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay07.txt");
            var solution = new AdventOfCode2026Solutions.Day07.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(""));
        }

        [TestCase("A 1213 is", "A")]
        [TestCase("A3R is at 1213,334", "A3R")]
        [TestCase("A 1213 is", "A")]
        [TestCase("SDSMV is +87,-135 from MQCWWT", "SDSMV")]
        [TestCase("1 2 3", "1")]
        public void FetchFirstSectionOfLetters_MultipleSections_FindFirstOne(string input, string expected)
        {
            //prepare & act
            var result = AdventOfCode2026Solutions.Day07.Instructions.Instruction.FetchFirstSectionOfLetters(input);
            //assert
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
