using System;
using System.Collections.Generic;
using ToolsFramework.Geometry;

namespace ToolsFramework.LinearyAlgebra
{
    public class GaussElimination(CoefficientMatrix coefficientMatrix)
    {
        public ProcessStage Stage { get; private set; } = ProcessStage.Stage0_NotStarted;

        private readonly CoefficientMatrix matrix = coefficientMatrix;

        public CoordinateDouble GetConstantXY(string variable)
        {
            var column = matrix.GetColumn(variable);
            var rowWithPivot = FindSingleOneIndex(column);
            var coordinate = matrix.GetCoordinate(rowWithPivot);
            return coordinate;
        }

        public Dictionary<string, CoordinateDouble> GetCoordinates()
        {
            var variables = matrix.GetVariables();
            var innerMatrix = matrix.GetMatrix();

            Dictionary<string, CoordinateDouble> coordinates = [];

            for (var rowNumber = 0; rowNumber < innerMatrix.Length; rowNumber++)
            {
                var row = innerMatrix[rowNumber];
                var pivotColumn = -1;
                var numbersFound = 0;
                for (var c = 0; c < variables.Length; c++)
                {
                    if (row[c] != 0)
                    {
                        numbersFound++;
                        pivotColumn = c;
                    }
                }
                if (numbersFound == 1)
                {
                    coordinates.Add(variables[pivotColumn], matrix.GetCoordinate(rowNumber));
                }
            }

            return coordinates;
        }

        public void ProcessMatrix(bool doPrintToConsole = false)
        {
            Stage = ProcessStage.Stage1_ValidatingMatrix;
            var determined = ProcessStage1_ValidateMatrix();
            Stage = ProcessStage.Stage2_ForwardElimination;
            ProcessStage2_ForwardEliminationRowBased(doPrintToConsole);
            Stage = ProcessStage.Stage4_BackSubstitution;
            ProcessStage4_GaussJordanElimination(doPrintToConsole);
        }

        private Determined ProcessStage1_ValidateMatrix()
        {
            ArgumentNullException.ThrowIfNull(matrix, nameof(matrix));

            var innerMatrix = matrix.GetMatrix();
            var variables = matrix.GetVariables();

            foreach (var row in innerMatrix)
            {
                if (row.Length != variables.Length)
                    throw new Exception("Some rows do not match expected length of variables. Unable to process.");
            }

            if (innerMatrix.Length < variables.Length)
                return Determined.Underdetermined;

            else if (innerMatrix.Length > variables.Length)
                return Determined.Overdetermined;

            return Determined.Welldetermined;
        }

        private void ProcessStage2_ForwardEliminationRowBased(bool doPrintToConsole = false)
        {
            if (doPrintToConsole)
            {
                Console.WriteLine("STARTING FORWARD ELIMINATION (find Pivots based on rows)");
                matrix.PrintToConsole();
            }

            var inner_matrix = matrix.GetMatrix();
            var variables = matrix.GetVariables();

            // Loop through all rows, onw by one, to ensure a pivot is found in every row, if possible, with 0's under every pivot number
            for (var rowNumber = 0; rowNumber < inner_matrix.Length; rowNumber++)
            {
                var pivotColumn = ProcessStage2_ForwardElimination_ForSpecificRow_SwapIfNeeded(inner_matrix, variables, rowNumber, doPrintToConsole);

                if (doPrintToConsole)
                    matrix.PrintToConsole();

                if (pivotColumn == -1) //No pivot found for given row
                    continue;

                // At this point, correct row is swapped up. Now we need to eliminate all numbers below, and make them as 0's
                ProcessStage2_ForwardElimination_ForSpecificRow_EliminateKoefficientsBelow(inner_matrix, rowNumber, pivotColumn, doPrintToConsole);

                if (doPrintToConsole)
                    matrix.PrintToConsole();
            }
        }

        private int ProcessStage2_ForwardElimination_ForSpecificRow_SwapIfNeeded(double[][] inner_matrix, string[] variables, int currentRowNumber, bool doPrintToConsole = false)
        {
            //Attempt to find a number in each column that can be Pivot, preferabley a 1, and earluer column prefered.
            var pivotColumn = -1;

            for (var columnNumber = 0; columnNumber < variables.Length; columnNumber++)
            {
                var pivotNumberRow = -1;
                for (var rowNumber = currentRowNumber; rowNumber < inner_matrix.Length; rowNumber++)
                {
                    var coefficient = inner_matrix[rowNumber][columnNumber];
                    if (coefficient != 0 && pivotNumberRow == -1)
                        pivotNumberRow = rowNumber;
                    if (coefficient == 1)
                    {
                        pivotNumberRow = rowNumber;
                        break;
                    }
                }
                if (pivotNumberRow != -1)
                {
                    // Number found in the column that can be pivot for the current row - either use it where it is, or swap it up
                    if (pivotNumberRow > currentRowNumber)
                    {
                        // there is a row with 1, but it is not at the desired row, so swap it up
                        matrix.SwapRows(currentRowNumber, pivotNumberRow, doPrintToConsole);
                    }
                    pivotColumn = columnNumber;
                    break;
                }
            }

            return pivotColumn;
        }

        private void ProcessStage2_ForwardElimination_ForSpecificRow_EliminateKoefficientsBelow(double[][] inner_matrix, int pivotRow, int pivotColumn, bool doPrintToConsole = false)
        {
            var pivotValue = inner_matrix[pivotRow][pivotColumn];

            for (var rowNumber = pivotRow + 1; rowNumber < inner_matrix.Length; rowNumber++)
            {
                var coefficientValue = inner_matrix[rowNumber][pivotColumn];

                if (coefficientValue == 0)
                    continue;

                //Value is not 0 here - modify row to create 0 in this column
                double eliminiationFactor = coefficientValue / pivotValue;

                matrix.SubtractRowFromRow(pivotRow, eliminiationFactor, rowNumber, doPrintToConsole);
            }
        }

        private void ProcessStage4_GaussJordanElimination(bool doPrintToConsole = false)
        {
            // Make 0's above all pivot cells and make the pivot a 1
            if (doPrintToConsole)
                Console.WriteLine("STARTING BACK SUBSTITUTION/GAUSS JORDAN ELIMINATION");

            var innerMatrix = matrix.GetMatrix();

            //For each row that has only 1 number - use that for eliminate any above that.
            for (var pivotRowNumber = innerMatrix.Length - 1; pivotRowNumber >= 0; pivotRowNumber--)
            {
                var pivotRow = innerMatrix[pivotRowNumber];

                int countNumbersInRow = 0;
                double pivotNumber = 0;
                var pivotColumnNumber = 0;
                for (var columnNumber = 0; columnNumber < pivotRow.Length; columnNumber++)
                {
                    var number = pivotRow[columnNumber];
                    if (number != 0)
                    {
                        pivotNumber = number;
                        pivotColumnNumber = columnNumber;
                        countNumbersInRow++;
                    }
                }
                if (countNumbersInRow == 1)
                {
                    // Row is only interesting if it has exactly one number

                    // If this is not 1 already, then multiply to fix it to 1
                    if (pivotNumber != 1)
                    {
                        matrix.MultiplyRowByScalar(pivotRowNumber, pivotNumber, doPrintToConsole);
                        if (doPrintToConsole)
                            matrix.PrintToConsole();
                    }

                    if (pivotRowNumber == 0)
                        return;

                    // Now ensure that all above numbers are turned into 0, by using subtraction
                    for (var rowNumber = pivotRowNumber - 1; rowNumber >= 0; rowNumber--)
                    {
                        var columnRowValue = innerMatrix[rowNumber][pivotColumnNumber];
                        if (columnRowValue != 0)
                        {
                            // because pivot row is per definition now 1, then this is the exact multiply factor needed to eliminate the coefficient
                            var multiplyFactor = columnRowValue;
                            matrix.SubtractRowFromRow(pivotRowNumber, multiplyFactor, rowNumber, doPrintToConsole);

                            if (doPrintToConsole)
                                matrix.PrintToConsole();
                        }
                    }

                }

            }

        }



















        private static int FindSingleOneIndex(double[] numbers)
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

    public enum Determined
    {
        Underdetermined,
        Welldetermined,
        Overdetermined,
    }
}