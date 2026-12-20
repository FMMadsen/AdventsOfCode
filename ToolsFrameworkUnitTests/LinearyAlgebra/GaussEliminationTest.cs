using System;
using System.Linq;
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

            // one fact less than the number of variables, leaving the system underdetermined
            var tooFewConstraints = testData.ConstraintList.Take(testData.Variables.Length - 1).ToList();

            var matrix = new CoefficientMatrix(testData.Variables, tooFewConstraints);
            var solver = new GaussElimination(matrix);

            //act & assert
            Assert.That(() => solver.ProcessMatrix(),
                Throws.TypeOf<Exception>()
                      .With.Message.EqualTo("Fewer constraints/facts than variables. Unable to solve"));

            Assert.That(solver.Stage, Is.EqualTo(ProcessStage.Stage1_ValidatingMatrix));
        }

        [Test]
        public void ProcessMatrix_InconsistentLengthOnRows_Throws()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);

            // GetMatrix() hands out the inner array itself, so a row can be replaced with a shorter one
            matrix.GetMatrix()[0] = new float[testData.Variables.Length - 1];

            var solver = new GaussElimination(matrix);

            //act & assert
            Assert.That(() => solver.ProcessMatrix(),
                Throws.TypeOf<Exception>()
                      .With.Message.EqualTo("Some rows do not match expected length of variables. Unable to process."));

            Assert.That(solver.Stage, Is.EqualTo(ProcessStage.Stage1_ValidatingMatrix));
        }

        [Test]
        public void ProcessMatrix_InnerMatrixIsNull_Throws()
        {
            //arrange
            var solver = new GaussElimination(null!);

            //act & assert
            Assert.That(() => solver.ProcessMatrix(),
                Throws.TypeOf<Exception>()
                      .With.Message.EqualTo("Missing matrix"));

            Assert.That(solver.Stage, Is.EqualTo(ProcessStage.Stage1_ValidatingMatrix));
        }
    }
}
