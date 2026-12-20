using System;
using ToolsFramework.Geometry;

namespace ToolsFramework.LinearyAlgebra
{
    public class GaussElimination(CoefficientMatrix coefficientMatrix)
    {
        public ProcessStage Stage { get; private set; } = ProcessStage.Stage0_NotStarted;

        private CoefficientMatrix matrix = coefficientMatrix;

        public Coordinate GetConstantXY(string variable)
        {
            var column = matrix.GetColumn(variable);
            var rowWithPivot = FindSingleOneIndex(column);
            var coordinate = matrix.GetCoordinate(rowWithPivot);
            return coordinate;
        }

        public void ProcessMatrix()
        {
            Stage = ProcessStage.Stage1_ValidatingMatrix;
            ProcessStage1_ValidatingMatrix();
            Stage = ProcessStage.Stage2_ForwardElimination;
            ProcessStage2_ForwardElimination();
        }

        private void ProcessStage1_ValidatingMatrix()
        {
            if (matrix == null)
                throw new Exception("Missing matrix");

            var innerMatrix = matrix.GetMatrix();
            var variables = matrix.GetVariables();

            if (variables.Length > innerMatrix.Length)
                throw new Exception("Fewer constraints/facts than variables. Unable to solve");

            foreach (var row in innerMatrix)
            {
                if (row.Length != variables.Length)
                    throw new Exception("Some rows do not match expected length of variables. Unable to process.");
            }
        }

        private void ProcessStage2_ForwardElimination()
        {

        }

        private static int FindSingleOneIndex(float[] numbers)
        {
            int foundIndex = -1;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == 0)
                    continue;

                if (foundIndex != -1)
                    throw new InvalidOperationException(
                        $"More than one non-zero element found (at indexes {foundIndex} and {i}).");

                if (numbers[i] != 1)
                    throw new InvalidOperationException(
                        $"The non-zero element at index {i} must be 1, but was {numbers[i]}.");

                foundIndex = i;
            }

            if (foundIndex == -1)
                throw new InvalidOperationException("No non-zero element found.");

            return foundIndex;
        }
    }

    public enum ProcessStage
    {
        Stage0_NotStarted,
        Stage1_ValidatingMatrix,
        Stage2_ForwardElimination,
        Stage3_ConsistencyCheck,
        Stage4_BackSubstitution,
        Stage5_Verification,

    }
}