using AdventOfCode2026Solutions.Day04;

namespace AdventOfCode2026UnitTests
{
    [TestFixture]
    [Ignore("Solution not yet implemented")]
    public class Day04Tests
    {
        [Test]
        public void Part1()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay04_part1.txt");
            var solution = new Solution();

            //act
            var result = solution.SolvePart1(dataset);

            //assert
            Assert.That(result, Is.EqualTo("16"));
        }

        [Test]
        [TestCase("rgbrgbrgbr", 3)]
        [TestCase("?rv", 2)]
        [TestCase("o??v???y", 5)]
        [TestCase("??bg?v??", 4)]
        [TestCase("??b?????", 1)]
        [TestCase("???", 1)]
        [TestCase("?", 1)]
        [TestCase("r", 1)]
        [TestCase("rgb", 3)]
        [TestCase("rgbbgaobr", 8)]
        [TestCase("rgbbgaobb", 9)]
        [TestCase("rgboyvrgb", 6)]
        public void Part2(string barcode, int expectedInstructionLink)
        {
            //Prepare

            //act
            var printerInst = PrinterInstructionsTool.CreateCompressedInstructions(barcode);
            var noOfInstructions = printerInst.Length;

            //assert
            Assert.That(noOfInstructions, Is.EqualTo(expectedInstructionLink));
        }

        [Test]
        public void Part2()
        {
            //Prepare
            var dataset = TestDataReader.ReadDataSet("TestDataSetDay04_part2.txt");
            var solution = new Solution();

            //act
            var result = solution.SolvePart2(dataset);

            //assert
            Assert.That(result, Is.EqualTo("16"));
        }
    }
}