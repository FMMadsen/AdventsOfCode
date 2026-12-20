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

        public void ProcessMatrix(bool doPrintToConsole = false)
        {
            Stage = ProcessStage.Stage1_ValidatingMatrix;
            ProcessStage1_ValidatingMatrix();
            Stage = ProcessStage.Stage2_ForwardElimination;
            ProcessStage2_ForwardElimination(doPrintToConsole);
            Stage = ProcessStage.Stage3_ConsistencyCheck;
            ProcessStage3_ConsistencyCheck();
            Stage = ProcessStage.Stage4_BackSubstitution;
            ProcessStage4_BackSubstitution(doPrintToConsole);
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

        private void ProcessStage2_ForwardElimination(bool doPrintToConsole = false)
        {
            matrix.PrintToConsole();

            var variables = matrix.GetVariables();

            // Loop over all variables, one by one do forwared elimination by providing 0's in every place under diagonal downgoing line
            for (int v = 0; v < variables.Length; v++)
            {
                ProcessStage2_ForwardElimination_SwapIfNeeded(variables, v);
                Console.WriteLine();
                matrix.PrintToConsole();
                
                // At this point, correct row is swapped up. Now we need to eliminate all numbers below, and make them as 0's
                ProcessStage2_ForwardElimination_EliminateKoefficients(variables, v);
                Console.WriteLine();
                matrix.PrintToConsole();
            }
        }

        private void ProcessStage2_ForwardElimination_SwapIfNeeded(string[] variables, int currentVariableNumber)
        {
            var column = matrix.GetColumn(variables[currentVariableNumber]);

            //Attempt to find a 1 in the column, begining from the current row (=column number also, because diagonal line down)
            var rowWith1 = -1;
            for (int r = currentVariableNumber; r < column.Length; r++)
            {
                if (column[r] == 1)
                {
                    rowWith1 = r;
                    break;
                }
            }
            if (rowWith1 != -1 && rowWith1 != currentVariableNumber)
            {
                // there is a row with 1, but it is not the desired one, so swap it up
                matrix.SwapRows(currentVariableNumber, rowWith1);
                Console.WriteLine($"Swap R{currentVariableNumber} with R{rowWith1}");
            }
            else if (rowWith1 != -1 && rowWith1 == currentVariableNumber)
            {
                //great, no swap is needed
            }
            else if (rowWith1 == -1)
            {
                var rowWithNumber = -1;
                for (int r = currentVariableNumber; r < column.Length; r++)
                {
                    if (column[r] != 0)
                    {
                        rowWithNumber = r;
                        break;
                    }
                }
                if (rowWithNumber == -1)
                    throw new Exception($"Error, found a column with no facts (number) to use. All are 0 below the diagonal. Variable:{variables[currentVariableNumber]} ({currentVariableNumber})");

                Console.WriteLine($"Swap R{currentVariableNumber} with R{rowWithNumber}");
                matrix.SwapRows(currentVariableNumber, rowWithNumber);
            }
        }

        private void ProcessStage2_ForwardElimination_EliminateKoefficients(string[] variables, int currentVariableNumber)
        {
            var column = matrix.GetColumn(variables[currentVariableNumber]);

            var currentColumnRowValue = column[currentVariableNumber];

            //Leep through all rows below the current one, and modify all rows with values, so that coefficient becomes 0 "Eliminate!"
            for (int r = currentVariableNumber + 1; r < column.Length; r++)
            {
                var rowValue = column[r];

                if (rowValue == 0)
                    continue;

                //Value is not null here - modify row to create 0 in this column
                float eliminiationFactor = rowValue / currentColumnRowValue;
                Console.WriteLine($"Subtract R{currentVariableNumber} {eliminiationFactor} times from R{r}");
                matrix.SubtractRowFromRow(currentVariableNumber, eliminiationFactor, r);
            }
        }

        private void ProcessStage3_ConsistencyCheck()
        {

        }

        private void ProcessStage4_BackSubstitution(bool doPrintToConsole = false)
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