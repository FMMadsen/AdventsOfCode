using AdventOfCode2026Solutions.Day07.Instructions;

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

        [TestCase("SHOVEL is between F and C", "SHOVEL", "F", "C")]
        [TestCase("A is between FFFF and CC", "A", "FFFF", "CC")]
        public void InstructionTypeInBetween_VariousInput_InitializeCorrectObject(string input, string expectedInstructionName, string expectedLocationA, string expectedLocationB)
        {
            //prepare & act
            var instruction = AdventOfCode2026Solutions.Day07.Instructions.Instruction.Create(input);
            var inBetweenInst = instruction as InBetweenInstruction;

            //assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(instruction, Is.TypeOf<InBetweenInstruction>());
                Assert.That(instruction.InstructionType, Is.EqualTo(InstructionTypes.IsBetween));
                Assert.That(inBetweenInst, Is.Not.Null);
            }
            using (Assert.EnterMultipleScope())
            {
                Assert.That(instruction.LocationName, Is.EqualTo(expectedInstructionName));
                Assert.That(instruction.InstructionString, Is.EqualTo(input));
                Assert.That(inBetweenInst!.LocationBetweenNameA, Is.EqualTo(expectedLocationA));
                Assert.That(inBetweenInst!.LocationBetweenNameB, Is.EqualTo(expectedLocationB));
            }
        }

        [TestCase("A is at 10606,13707", "A", 10606, 13707)]
        [TestCase("AB2C is at 4,0", "AB2C", 4, 0)]
        public void InstructionTypeFixedLocation_VariousInput_InitializeCorrectObject(string input, string expectedInstructionName, int expectedX, int expectedY)
        {
            //prepare & act
            var instruction = AdventOfCode2026Solutions.Day07.Instructions.Instruction.Create(input);
            var fixedPosInst = instruction as FixedPositionInstruction;

            //assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(instruction, Is.TypeOf<FixedPositionInstruction>());
                Assert.That(instruction.InstructionType, Is.EqualTo(InstructionTypes.FixedPosition));
                Assert.That(fixedPosInst, Is.Not.Null);
            }
            Assert.That(fixedPosInst!.Coordinate, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(instruction.LocationName, Is.EqualTo(expectedInstructionName));
                Assert.That(instruction.InstructionString, Is.EqualTo(input));
                Assert.That(fixedPosInst!.Coordinate!.X, Is.EqualTo(expectedX));
                Assert.That(fixedPosInst!.Coordinate!.Y, Is.EqualTo(expectedY));
            }
        }

        [TestCase("C is -91,+60 from D", "C", -91, 60, "C")]
        [TestCase("ABC123 is -91001,+6 from DYZ", "ABC123", -91001, 6, "DYZ")]
        public void InstructionTypeRelativeLocation_VariousInput_InitializeCorrectObject(string input, string expectedInstructionName, int expectedVectorX, int expectedVectorY, string expectedRelation)
        {
            //prepare & act
            var instruction = AdventOfCode2026Solutions.Day07.Instructions.Instruction.Create(input);
            var relativePosInst = instruction as RelativePositionInstruction;

            //assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(instruction, Is.TypeOf<RelativePositionInstruction>());
                Assert.That(instruction.InstructionType, Is.EqualTo(InstructionTypes.RelativePosition));
                Assert.That(relativePosInst, Is.Not.Null);
            }
            using (Assert.EnterMultipleScope())
            {
                Assert.That(instruction.LocationName, Is.EqualTo(expectedInstructionName));
                Assert.That(instruction.InstructionString, Is.EqualTo(input));
                Assert.That(relativePosInst!.RelativePosition.X, Is.EqualTo(expectedVectorX));
                Assert.That(relativePosInst!.RelativePosition.Y, Is.EqualTo(expectedVectorY));
            }
        }

        [TestCase("SHOVEL is between F and C")]
        [TestCase("SHOVEL is +17,-161 from A")]
        [TestCase("SHOVEL is at 9960,13817")]

        public void Instructions_ShovelIncluded_IsShovel(string instructionString)
        {
            //prepare
            //act
            var instruction = AdventOfCode2026Solutions.Day07.Instructions.Instruction.Create(instructionString);
            //assert
            Assert.That(instruction.IsShovel, Is.True);
        }

        [TestCase("A is between F and C")]
        [TestCase("B is +17,-161 from A")]
        [TestCase("C is at 9960,13817")]

        public void Instructions_ShoveNotlIncluded_IsNotShovel(string instructionString)
        {
            //prepare
            //act
            var instruction = AdventOfCode2026Solutions.Day07.Instructions.Instruction.Create(instructionString);
            //assert
            Assert.That(instruction.IsShovel, Is.False);
        }
    }
}
