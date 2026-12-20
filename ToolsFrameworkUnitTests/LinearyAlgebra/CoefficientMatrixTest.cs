using System.Collections.Generic;
using ToolsFramework.LinearyAlgebra;

namespace ToolsFrameworkUnitTests.LinearyAlgebra
{
    [TestFixture]
    public class CoefficientMatrixTest
    {
        [Test]
        public void Costruct_MinimumInitialization_InitializeMatrixWithoutErrors()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();

            string[] variables = ["A", "B", "C", "D", "E", "F", "G", "K", "L"];
            List<Constraint> constraintListEmpty = [];

            //act & assert
            var matrix = new CoefficientMatrix(testData.Variables, constraintListEmpty);
        }

        [Test]
        public void AddConstraints_AddMany_InitializeWithoutErrors()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();

            //act & 
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var A = matrix.GetMatrix();
            var coordianteRow0 = matrix.GetCoordinate(0);
            var coordianteRow3 = matrix.GetCoordinate(3);
            var coordianteRow8 = matrix.GetCoordinate(8);

            //assert
            Assert.That(A, Is.Not.Null);
            Assert.That(A, Has.Length.EqualTo(9));

            Assert.Multiple(() =>
                {
                    Assert.That(A[0], Has.Length.EqualTo(9));
                    Assert.That(A[3], Has.Length.EqualTo(9));
                    Assert.That(A[8], Has.Length.EqualTo(9));
                });

            Assert.Multiple(() =>
                {
                    Assert.That(A[0][0], Is.EqualTo(0));
                    Assert.That(A[0][1], Is.EqualTo(0));
                    Assert.That(A[0][2], Is.EqualTo(0));
                    Assert.That(A[0][3], Is.EqualTo(2));
                    Assert.That(A[0][4], Is.EqualTo(0));
                    Assert.That(A[0][5], Is.EqualTo(0));
                    Assert.That(A[0][6], Is.EqualTo(0));
                    Assert.That(A[0][7], Is.EqualTo(-1));
                    Assert.That(A[0][8], Is.EqualTo(-1));
                    Assert.That(coordianteRow0.X, Is.EqualTo(0));
                    Assert.That(coordianteRow0.Y, Is.EqualTo(0));

                    Assert.That(A[3][0], Is.EqualTo(0));
                    Assert.That(A[3][1], Is.EqualTo(0));
                    Assert.That(A[3][2], Is.EqualTo(1));
                    Assert.That(A[3][3], Is.EqualTo(0));
                    Assert.That(A[3][4], Is.EqualTo(-1));
                    Assert.That(A[3][5], Is.EqualTo(0));
                    Assert.That(A[3][6], Is.EqualTo(0));
                    Assert.That(A[3][7], Is.EqualTo(0));
                    Assert.That(A[3][8], Is.EqualTo(0));
                    Assert.That(coordianteRow3.X, Is.EqualTo(3));
                    Assert.That(coordianteRow3.Y, Is.EqualTo(-1));

                    Assert.That(A[8][0], Is.EqualTo(0));
                    Assert.That(A[8][1], Is.EqualTo(0));
                    Assert.That(A[8][2], Is.EqualTo(0));
                    Assert.That(A[8][3], Is.EqualTo(0));
                    Assert.That(A[8][4], Is.EqualTo(0));
                    Assert.That(A[8][5], Is.EqualTo(0));
                    Assert.That(A[8][6], Is.EqualTo(0));
                    Assert.That(A[8][7], Is.EqualTo(1));
                    Assert.That(A[8][8], Is.EqualTo(0));
                    Assert.That(coordianteRow8.X, Is.EqualTo(6));
                    Assert.That(coordianteRow8.Y, Is.EqualTo(1));
                });
        }
    }
}
