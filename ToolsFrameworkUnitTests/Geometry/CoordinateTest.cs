using System;
using ToolsFramework.Geometry;

namespace ToolsFrameworkUnitTests.Geometry
{
    [TestFixture]
    public class CoordinateTest
    {
        // ────────── CREATE FROM X & Y ──────────

        [TestCase(0L, 0L)]
        [TestCase(5L, 10L)]
        [TestCase(-3L, -7L)]
        [TestCase(long.MaxValue, long.MinValue)]
        public void Create_ReturnsCoordinateWithCorrectXAndY(long x, long y)
        {
            //act
            var result = Coordinate.Create(x, y);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(result.X, Is.EqualTo(x), "X");
                Assert.That(result.Y, Is.EqualTo(y), "Y");
            });
        }

        // ────────── CREATE FROM COORDINATE STRING ──────────

        [TestCase("5,10", 5L, 10L)]
        [TestCase("-3,-7", -3L, -7L)]
        [TestCase(" 5 , 10 ", 5L, 10L)]
        public void FromCoordinateStringXY_ValidInput_ReturnsExpectedCoordinate(string input, long expectedX, long expectedY)
        {
            //act
            var result = Coordinate.FromCoordinateStringXY<Coordinate>(input);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(result.X, Is.EqualTo(expectedX), "X");
                Assert.That(result.Y, Is.EqualTo(expectedY), "Y");
            });
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void FromCoordinateStringXY_NullOrWhitespace_ThrowsArgumentException(string? input)
        {
            //act + assert
            Assert.That(() => Coordinate.FromCoordinateStringXY<Coordinate>(input!), Throws.TypeOf<ArgumentException>());
        }

        [TestCase("5")]
        [TestCase("5,10,15")]
        public void FromCoordinateStringXY_WrongPartCount_ThrowsFormatException(string input)
        {
            //act + assert
            Assert.That(() => Coordinate.FromCoordinateStringXY<Coordinate>(input), Throws.TypeOf<FormatException>());
        }

        [TestCase("abc,10")]
        public void FromCoordinateStringXY_NonNumericX_ThrowsFormatException(string input)
        {
            //act + assert
            Assert.That(() => Coordinate.FromCoordinateStringXY<Coordinate>(input), Throws.TypeOf<FormatException>());
        }

        [TestCase("5,xyz")]
        public void FromCoordinateStringXY_NonNumericY_ThrowsFormatException(string input)
        {
            //act + assert
            Assert.That(() => Coordinate.FromCoordinateStringXY<Coordinate>(input), Throws.TypeOf<FormatException>());
        }

        // ────────── TO STRING ──────────

        [TestCase(5L, 10L, "5,10")]
        [TestCase(-3L, -7L, "-3,-7")]
        [TestCase(0L, 0L, "0,0")]
        public void ToString_ReturnsXCommaYFormat(long x, long y, string expected)
        {
            //arrange
            var coordinate = Coordinate.Create(x, y);

            //act
            var result = coordinate.ToString();

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        // ────────── CHANGE COORDINATES ──────────

        [Test]
        public void ChangeCoordinates_UpdatesXAndY()
        {
            //arrange
            var coordinate = Coordinate.Create(1L, 2L);

            //act
            coordinate.ChangeCoordinates(10L, 20L);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(coordinate.X, Is.EqualTo(10L), "X");
                Assert.That(coordinate.Y, Is.EqualTo(20L), "Y");
            });
        }

        [Test]
        public void ChangeCoordinates_NegativeValues_UpdatesXAndY()
        {
            //arrange
            var coordinate = Coordinate.Create(1L, 2L);

            //act
            coordinate.ChangeCoordinates(-5L, -9L);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(coordinate.X, Is.EqualTo(-5L), "X");
                Assert.That(coordinate.Y, Is.EqualTo(-9L), "Y");
            });
        }
    }
}
