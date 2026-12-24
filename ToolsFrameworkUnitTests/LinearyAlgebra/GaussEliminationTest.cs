using System;
using System.Linq;
using ToolsFramework.LinearyAlgebra;

namespace ToolsFrameworkUnitTests.LinearyAlgebra
{
    [TestFixture]
    public class GaussEliminationTest
    {
        [Test]
        public void ProcessMatrix_MediumComplexScenario_SolvesMatrix()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var solver = new GaussElimination(matrix);

            //act & 
            solver.ProcessMatrix();
            var coordinates = solver.GetCoordinates();

            //assert
            Assert.That(coordinates, Has.Count.EqualTo(9));

            Assert.Multiple(() =>
            {
                Assert.That(coordinates.ContainsKey("A"), Is.True, "A should be solved");
                Assert.That(coordinates.ContainsKey("B"), Is.True, "B should be solved");
                Assert.That(coordinates.ContainsKey("C"), Is.True, "C should be solved");
                Assert.That(coordinates.ContainsKey("D"), Is.True, "D should be solved");
                Assert.That(coordinates.ContainsKey("E"), Is.True, "E should be solved");
                Assert.That(coordinates.ContainsKey("F"), Is.True, "F should be solved");
                Assert.That(coordinates.ContainsKey("G"), Is.True, "G should be solved");
                Assert.That(coordinates.ContainsKey("K"), Is.True, "K should be solved");
                Assert.That(coordinates.ContainsKey("L"), Is.True, "L should be solved");
            });

            Assert.Multiple(() =>
            {
                Assert.That(coordinates["A"].ToString(), Is.EqualTo("4,2"), "Location A");
                Assert.That(coordinates["B"].ToString(), Is.EqualTo("7,3"), "Location B");
                Assert.That(coordinates["C"].ToString(), Is.EqualTo("1,1"), "Location C");
                Assert.That(coordinates["D"].ToString(), Is.EqualTo("8,1"), "Location D");
                Assert.That(coordinates["E"].ToString(), Is.EqualTo("-2,2"), "Location E");
                Assert.That(coordinates["F"].ToString(), Is.EqualTo("-1,3"), "Location F");
                Assert.That(coordinates["G"].ToString(), Is.EqualTo("-3,1"), "Location G");
                Assert.That(coordinates["K"].ToString(), Is.EqualTo("6,1"), "Location K");
                Assert.That(coordinates["L"].ToString(), Is.EqualTo("10,1"), "Location L");
            });
        }

        [Test]
        public void ProcessMatrix_MediumComplexScenarioWithRedundantFacts_SolvesMatrix()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestDataRedundantFacts();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var solver = new GaussElimination(matrix);

            //act & 
            solver.ProcessMatrix();
            var coordinates = solver.GetCoordinates();

            //assert
            Assert.That(coordinates, Has.Count.EqualTo(9));

            Assert.Multiple(() =>
            {
                Assert.That(coordinates.ContainsKey("A"), Is.True);
                Assert.That(coordinates.ContainsKey("B"), Is.True);
                Assert.That(coordinates.ContainsKey("C"), Is.True);
                Assert.That(coordinates.ContainsKey("D"), Is.True);
                Assert.That(coordinates.ContainsKey("E"), Is.True);
                Assert.That(coordinates.ContainsKey("F"), Is.True);
                Assert.That(coordinates.ContainsKey("G"), Is.True);
                Assert.That(coordinates.ContainsKey("K"), Is.True);
                Assert.That(coordinates.ContainsKey("L"), Is.True);
            });

            Assert.Multiple(() =>
            {
                Assert.That(coordinates["A"].ToString(), Is.EqualTo("4,2"));
                Assert.That(coordinates["B"].ToString(), Is.EqualTo("7,3"));
                Assert.That(coordinates["C"].ToString(), Is.EqualTo("1,1"));
                Assert.That(coordinates["D"].ToString(), Is.EqualTo("8,1"));
                Assert.That(coordinates["E"].ToString(), Is.EqualTo("-2,2"));
                Assert.That(coordinates["F"].ToString(), Is.EqualTo("-1,3"));
                Assert.That(coordinates["G"].ToString(), Is.EqualTo("-3,1"));
                Assert.That(coordinates["K"].ToString(), Is.EqualTo("6,1"));
                Assert.That(coordinates["L"].ToString(), Is.EqualTo("10,1"));
            });
        }

        [Test]
        public void ProcessMatrix_MediumComplexScenarioWithRedundantAndUnrelatedFacts_SolvesMatrix()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestDataWithRedundantAndUnrelatedFacts();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);
            var solver = new GaussElimination(matrix);

            //act & 
            solver.ProcessMatrix();
            var coordinates = solver.GetCoordinates();

            //assert
            Assert.That(coordinates, Has.Count.EqualTo(9));

            Assert.Multiple(() =>
            {
                Assert.That(coordinates.ContainsKey("A"), Is.True);
                Assert.That(coordinates.ContainsKey("B"), Is.True);
                Assert.That(coordinates.ContainsKey("C"), Is.True);
                Assert.That(coordinates.ContainsKey("D"), Is.True);
                Assert.That(coordinates.ContainsKey("E"), Is.True);
                Assert.That(coordinates.ContainsKey("F"), Is.True);
                Assert.That(coordinates.ContainsKey("G"), Is.True);
                Assert.That(coordinates.ContainsKey("K"), Is.True);
                Assert.That(coordinates.ContainsKey("L"), Is.True);
            });

            Assert.Multiple(() =>
            {
                Assert.That(coordinates["A"].ToString(), Is.EqualTo("4,2"));
                Assert.That(coordinates["B"].ToString(), Is.EqualTo("7,3"));
                Assert.That(coordinates["C"].ToString(), Is.EqualTo("1,1"));
                Assert.That(coordinates["D"].ToString(), Is.EqualTo("8,1"));
                Assert.That(coordinates["E"].ToString(), Is.EqualTo("-2,2"));
                Assert.That(coordinates["F"].ToString(), Is.EqualTo("-1,3"));
                Assert.That(coordinates["G"].ToString(), Is.EqualTo("-3,1"));
                Assert.That(coordinates["K"].ToString(), Is.EqualTo("6,1"));
                Assert.That(coordinates["L"].ToString(), Is.EqualTo("10,1"));
            });
        }

        [Test]
        public void ProcessMatrix_InconsistentLengthOnRows_Throws()
        {
            //arrange
            var testData = TestDataFactory.CreateCoefficientMatrixTestData();
            var matrix = new CoefficientMatrix(testData.Variables, testData.ConstraintList);

            // GetMatrix() hands out the inner array itself, so a row can be replaced with a shorter one
            matrix.GetMatrix()[0] = new double[testData.Variables.Length - 1];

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
                Throws.TypeOf<ArgumentNullException>());

            Assert.That(solver.Stage, Is.EqualTo(ProcessStage.Stage1_ValidatingMatrix));
        }
    }
}
