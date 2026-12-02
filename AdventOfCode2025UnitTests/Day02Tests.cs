using AdventOfCode2025Solutions.Day02;

namespace AdventOfCode2025UnitTests
{
    [Ignore("Not implemented yet")]
    [TestFixture]
    public class Day02Tests
    {
        Solution _sut;

        [SetUp]
        public void Setup() => _sut = new Solution();

        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay02.txt");

            //act
            var result = _sut.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("1227775554"));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay02.txt");

            //act
            var result = _sut.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo("4174379265"));
        }
    }
}