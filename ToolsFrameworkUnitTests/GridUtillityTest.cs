using System;
using ToolsFramework;

namespace ToolsFrameworkUnitTests
{
    [TestFixture]
    public class GridUtillityTest
    {
        [Test]
        public void Transpose_Input3x3grid_GridIsTransposed()
        {
            //arrange
            int[,] input =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            int[,] expected =
            {
                { 1, 4, 7 },
                { 2, 5, 8 },
                { 3, 6, 9 }
            };

            //act
            var result = GridUtillity.Transpose(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void Transpose_Input3x2grid_GridIsTransposed()
        {
            //arrange
            int[,] input =
            {
                { 1, 2 },
                { 4, 5 },
                { 7, 8 }
            };

            int[,] expected =
            {
                { 1, 4, 7 },
                { 2, 5, 8 }
            };

            //act
            var result = GridUtillity.Transpose(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void FlipHorizontal_Input3x3grid_GridIsFlipped()
        {
            //arrange
            int[,] input =
            {
                { 1, 4, 7 },
                { 2, 5, 8 },
                { 3, 6, 9 }
            };

            int[,] expected =
            {
                { 7, 4, 1 },
                { 8, 5, 2 },
                { 9, 6, 3 }
            };

            //act
            var result = GridUtillity.FlipHorizontal(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void FlipHorizontal_Input3x2grid_GridIsFlipped()
        {
            //arrange
            int[,] input = new int[3, 2];
            input[0, 0] = 1;    //First row, column 0
            input[1, 0] = 2;    //First row, column 1
            input[2, 0] = 3;    //First row, column 2
            input[0, 1] = 4;    //Second row, column 0
            input[1, 1] = 5;    //Second row, column 1
            input[2, 1] = 6;    //Second row, column 2

            int[,] expected = new int[3, 2];
            expected[0, 0] = 4;    //First row, column 0
            expected[1, 0] = 5;    //First row, column 1
            expected[2, 0] = 6;    //First row, column 2
            expected[0, 1] = 1;    //Second row, column 0
            expected[1, 1] = 2;    //Second row, column 1
            expected[2, 1] = 3;    //Second row, column 2

            //act
            var result = GridUtillity.FlipHorizontal(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }


        [Test]
        public void FlipVertical_Input3x3grid_GridIsFlipped()
        {
            //arrange
            int[,] input =
            {
                { 1, 4, 7 },
                { 2, 5, 8 },
                { 3, 6, 9 }
            };

            int[,] expected =
            {
                { 3, 6, 9 },
                { 2, 5, 8 },
                { 1, 4, 7 }
            };

            //act
            var result = GridUtillity.FlipVertical(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void FlipVertical_Input3x2grid_GridIsFlipped()
        {
            //arrange
            int[,] input = new int[3, 2];
            input[0, 0] = 1;    //First row, column 0
            input[1, 0] = 2;    //First row, column 1
            input[2, 0] = 3;    //First row, column 2
            input[0, 1] = 4;    //Second row, column 0
            input[1, 1] = 5;    //Second row, column 1
            input[2, 1] = 6;    //Second row, column 2

            int[,] expected = new int[3, 2];
            expected[0, 0] = 3;    //First row, column 0
            expected[1, 0] = 2;    //First row, column 1
            expected[2, 0] = 1;    //First row, column 2
            expected[0, 1] = 6;    //Second row, column 0
            expected[1, 1] = 5;    //Second row, column 1
            expected[2, 1] = 4;    //Second row, column 2

            //act
            var result = GridUtillity.FlipVertical(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void RotateClockwise90_Input3x3grid_GridIsRotated()
        {
            //arrange
            int[,] input =
            {
                { 1, 4, 7 },
                { 2, 5, 8 },
                { 3, 6, 9 }
            };

            int[,] expected =
            {
                { 7, 8, 9 },
                { 4, 5, 6 },
                { 1, 2, 3 }
            };

            //act
            var result = GridUtillity.RotateClockwise90(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void RotateClockwise180_Input3x3grid_GridIsRotated()
        {
            //arrange
            int[,] input =
            {
                { 1, 4, 7 },
                { 2, 5, 8 },
                { 3, 6, 9 }
            };

            int[,] expected =
            {
                { 9, 6, 3 },
                { 8, 5, 2 },
                { 7, 4, 1 }
            };

            //act
            var result = GridUtillity.RotateClockwise180(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void RotateClockwise270_Input3x3grid_GridIsRotated()
        {
            //arrange
            int[,] input =
            {
                { 1, 4, 7 },
                { 2, 5, 8 },
                { 3, 6, 9 }
            };

            int[,] expected =
            {
                { 3, 2, 1 },
                { 6, 5, 4 },
                { 9, 8, 7 }
            };

            //act
            var result = GridUtillity.RotateClockwise270(input);

            //assert
            Assert.That(result, Is.EqualTo(expected));
        }
    }
}
