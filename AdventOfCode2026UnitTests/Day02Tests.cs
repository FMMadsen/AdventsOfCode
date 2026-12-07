namespace AdventOfCode2026UnitTests
{
    [Ignore("Solution not yet implemented")]
    [TestFixture]
    public class Day02Tests
    {
        [Test]
        [TestCase("obbvb", "16")]
        [TestCase("roygbv", "11")]
        [TestCase("vbgyor", "30")]
        [TestCase("vvvvvv", "35")]
        public void Part1(string input, string expectedResult)
        {
            //Prepare
            string[] dataset = [input];
            var solution = new AdventOfCode2026Solutions.Day02.Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo(expectedResult));
        }

        [Test]
        [TestCase("rybryb", "32")]
        [TestCase("vrvbvg", "33")]
        [TestCase("groovyyoyo", "55")]
        [TestCase("roygbvroygbvroygbv", "103")]
        public void Part2(string input, string expectedResult)
        {
            //Prepare
            string[] dataset = [input];
            var solution = new AdventOfCode2026Solutions.Day02.Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo(expectedResult));
        }
    }
}