using ToolsFramework.LinearyAlgebra;

namespace ToolsFrameworkUnitTests.LinearyAlgebra
{
    [TestFixture]
    public class GaussEliminationTest
    {
        [Ignore("Functionality not yet implemented")]
        [Test]
        public void ProcessMatrix_MediumComplexScenario_SolvesMatrix()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var solver = new GaussElimination(matrix);

            //act & 
            solver.ProcessMatrix();
            var coordinateA = solver.GetConstantXY("A");

            //assert
            Assert.Multiple(() =>
            {
                Assert.That(coordinateA.X, Is.EqualTo(4));
                Assert.That(coordinateA.Y, Is.EqualTo(2));
            });
        }

        [Test]
        public void ProcessMatrix_TooFewFacts_Throws()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var solver = new GaussElimination(matrix);

            //act & 



            //assert
        }

        [Test]
        public void ProcessMatrix_InconsistentLengthOnRows_Throws()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var solver = new GaussElimination(matrix);

            //act & 



            //assert
        }

        [Test]
        public void ProcessMatrix_InnerMatrixIsNull_Throws()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var solver = new GaussElimination(matrix);

            //act & 



            //assert
        }
    }
}
