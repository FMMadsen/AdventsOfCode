using System;
using ToolsFramework.Geometry;

namespace ToolsFrameworkUnitTests.Geometry
{
    internal class LineTest
    {
        // ────────── FIND MIDDLE POSITION ON LINE ──────────

        [Test]
        public void FindPositionBetweenCoordinates_SameCoordinates_ReturnsSameCoordinate()
        {
            //arrange
            var c1 = Coordinate.Create(5L, 7L);
            var c2 = Coordinate.Create(5L, 7L);

            //act
            var result = Line.DetermineMiddlePosition(c1, c2);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(result.X, Is.EqualTo(5L), "X");
                Assert.That(result.Y, Is.EqualTo(7L), "Y");
            });
        }

        [Test]
        public void FindPositionBetweenCoordinates_HorizontalPair_ReturnsMidpoint()
        {
            //arrange
            var c1 = Coordinate.Create(0L, 5L);
            var c2 = Coordinate.Create(10L, 5L);

            //act
            var result = Line.DetermineMiddlePosition(c1, c2);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(result.X, Is.EqualTo(5L), "X midpoint");
                Assert.That(result.Y, Is.EqualTo(5L), "Y unchanged");
            });
        }

        [Test]
        public void FindPositionBetweenCoordinates_VerticalPair_ReturnsMidpoint()
        {
            //arrange
            var c1 = Coordinate.Create(5L, 0L);
            var c2 = Coordinate.Create(5L, 10L);

            //act
            var result = Line.DetermineMiddlePosition(c1, c2);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(result.X, Is.EqualTo(5L), "X unchanged");
                Assert.That(result.Y, Is.EqualTo(5L), "Y midpoint");
            });
        }

        [Test]
        public void FindPositionBetweenCoordinates_Diagonal1Pair_ReturnsMidpoint()
        {
            //arrange
            var c1 = Coordinate.Create(1L, 1L);
            var c2 = Coordinate.Create(5L, 5L);

            //act
            var result = Line.DetermineMiddlePosition(c1, c2);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(result.X, Is.EqualTo(3L), "X midpoint");
                Assert.That(result.Y, Is.EqualTo(3L), "Y midpoint");
            });
        }

        [Test]
        public void FindPositionBetweenCoordinates_Diagonal2Pair_ReturnsMidpoint()
        {
            //arrange
            var c1 = Coordinate.Create(-2L, -5L);
            var c2 = Coordinate.Create(14L, 3L);

            //act
            var result = Line.DetermineMiddlePosition(c1, c2);

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(result.X, Is.EqualTo(6L), "X midpoint");
                Assert.That(result.Y, Is.EqualTo(-1L), "Y midpoint");
            });
        }

        [Test]
        public void FindPositionBetweenCoordinates_NullFirstCoordinate_ThrowsArgumentNullException()
        {
            //arrange
            var c2 = Coordinate.Create(5L, 5L);

            //act + assert
            Assert.That(() => Line.DetermineMiddlePosition(null!, c2), Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public void FindPositionBetweenCoordinates_NullSecondCoordinate_ThrowsArgumentNullException()
        {
            //arrange
            var c1 = Coordinate.Create(5L, 5L);

            //act + assert
            Assert.That(() => Line.DetermineMiddlePosition(c1, null!), Throws.TypeOf<ArgumentNullException>());
        }

        // ────────── FIND MIDDLE POSITION ON LINE ──────────

        [TestCase("0,0", "1,1", 2, 2)]
        [TestCase("1,1", "0,0", -1, -1)]
        public void FindPositionBetweenCoordinates_NullSecondCoordinate_ThrowsArgumentNullException(string pointAString, string pointBString, int expectedX, int expectedY)
        {
            //arrange
            var pointA = Coordinate.FromCoordinateStringXY<Coordinate>(pointAString);
            var pointB = Coordinate.FromCoordinateStringXY<Coordinate>(pointBString);

            //act
            var pointC = Line.ExtendLineToDoubleLength(pointA, pointB);

            //assert
            using (Assert.EnterMultipleScope())
            {
                Assert.That(pointC.X, Is.EqualTo(expectedX), "pointA.X");
                Assert.That(pointC.Y, Is.EqualTo(expectedY), "pointA.Y");
            }
        }
    }
}
