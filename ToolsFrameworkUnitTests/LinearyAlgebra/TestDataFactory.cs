using System.Collections.Generic;
using System.Linq;
using ToolsFramework.LinearyAlgebra;

namespace ToolsFrameworkUnitTests.LinearyAlgebra
{
    internal static class TestDataFactory
    {
        public static CoefficientMatrixTestData CreateCoefficientMatrixTestData()
        {
            string[] variables = ["A", "B", "C", "D", "E", "F", "G", "K", "L"];

            List<Constraint> constraintList =
                [
                    CreateConstraint("D is exactly between K and L", 0, 0, [("D", 2), ("K", -1), ("L", -1)]),
                    CreateConstraint("E is exactly between F and G", 0, 0, [("E", 2), ("F", -1), ("G", -1)]),
                    CreateConstraint("A is exactly between B and C", 0, 0, [("A", 2), ("B", -1), ("C", -1)]),
                    CreateConstraint("C is <3,-1> from E", 3, -1, [("C", 1), ("E", -1)]),
                    CreateConstraint("D is <1,-2> from B", 1, -2, [("D", 1), ("B", -1)]),
                    CreateConstraint("A = <-2,1> from K", -2, 1, [("A", 1), ("K", -1)]),
                    CreateConstraint("C = (1,1)", 1, 1, [("C", 1)]),
                    CreateConstraint("F = (-1,3)", -1, 3, [("F", 1)]),
                    CreateConstraint("K = (6,1)", 6, 1, [("K", 1)]),
                ];


            // B is at 7,3
            // E is -3,1 from C

            return new CoefficientMatrixTestData()
            {
                ConstraintList = constraintList,
                Variables = variables,
            };
        }

        public static CoefficientMatrixTestData CreateCoefficientMatrixTestDataRedundantFacts()
        {
            string[] variables = ["A", "B", "C", "D", "E", "F", "G", "K", "L"];

            List<Constraint> constraintList =
                [
                    CreateConstraint("E is <-3,1> from C", -3, 1, [("E", 1), ("C", -1)]), //Additional redundant facts
                    CreateConstraint("B = (7,3)", 7, 3, [("B", 1)]), //Additional redundant facts

                    CreateConstraint("D is exactly between K and L", 0, 0, [("D", 2), ("K", -1), ("L", -1)]),
                    CreateConstraint("E is exactly between F and G", 0, 0, [("E", 2), ("F", -1), ("G", -1)]),
                    CreateConstraint("A is exactly between B and C", 0, 0, [("A", 2), ("B", -1), ("C", -1)]),
                    CreateConstraint("C is <3,-1> from E", 3, -1, [("C", 1), ("E", -1)]),
                    CreateConstraint("D is <1,-2> from B", 1, -2, [("D", 1), ("B", -1)]),
                    CreateConstraint("A = <-2,1> from K", -2, 1, [("A", 1), ("K", -1)]),
                    CreateConstraint("C = (1,1)", 1, 1, [("C", 1)]),
                    CreateConstraint("F = (-1,3)", -1, 3, [("F", 1)]),
                    CreateConstraint("K = (6,1)", 6, 1, [("K", 1)]),
                ];

            return new CoefficientMatrixTestData()
            {
                ConstraintList = constraintList,
                Variables = variables,
            };
        }

        public static CoefficientMatrixTestData CreateCoefficientMatrixTestDataWithRedundantAndUnrelatedFacts()
        {
            string[] variables = ["A", "B", "C", "D", "E", "F", "G", "K", "L", "S", "T"];

            List<Constraint> constraintList =
                [
                    CreateConstraint("S is <8,3> from T", 8, 3, [("S", 1), ("T", -1)]), //Unrelated facts

                    CreateConstraint("E is <-3,1> from C", -3, 1, [("E", 1), ("C", -1)]), //Additional redundant facts
                    CreateConstraint("B = (7,3)", 7, 3, [("B", 1)]), //Additional redundant facts

                    CreateConstraint("D is exactly between K and L", 0, 0, [("D", 2), ("K", -1), ("L", -1)]),
                    CreateConstraint("E is exactly between F and G", 0, 0, [("E", 2), ("F", -1), ("G", -1)]),
                    CreateConstraint("A is exactly between B and C", 0, 0, [("A", 2), ("B", -1), ("C", -1)]),
                    CreateConstraint("C is <3,-1> from E", 3, -1, [("C", 1), ("E", -1)]),
                    CreateConstraint("D is <1,-2> from B", 1, -2, [("D", 1), ("B", -1)]),
                    CreateConstraint("A = <-2,1> from K", -2, 1, [("A", 1), ("K", -1)]),
                    CreateConstraint("C = (1,1)", 1, 1, [("C", 1)]),
                    CreateConstraint("F = (-1,3)", -1, 3, [("F", 1)]),
                    CreateConstraint("K = (6,1)", 6, 1, [("K", 1)]),
                ];

            return new CoefficientMatrixTestData()
            {
                ConstraintList = constraintList,
                Variables = variables,
            };
        }

        private static Constraint CreateConstraint(string name, float x, float y, (string, float)[] coefficients)
        {
            return new Constraint()
            {
                ConstraintName = name,
                ConstantX = x,
                ConstantY = y,
                Coefficients = coefficients.Select(c => new Coefficient() { VariableName = c.Item1, CoefficientValue = c.Item2 }).ToArray(),
            };
        }
    }

    internal class CoefficientMatrixTestData
    {
        public required string[] Variables { get; init; }
        public required List<Constraint> ConstraintList { get; init; }
    }
}