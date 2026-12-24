using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using ToolsFramework.Geometry;

namespace ToolsFramework.LinearyAlgebra
{
    /// <summary>
    /// Used to solve unknown coordinates based on a number of constraints (factual informaion)
    /// Essentially a lineary algebra approach to solving unknown locations.
    /// The right side constants, are here the x and y column.
    /// This implementation does not use named constraints but numberd constraints
    /// </summary>
    public class CoefficientMatrix
    {
        private readonly int numberOfColumns;
        private readonly string[] variables;
        private readonly Dictionary<string, int> variableDictionary;

        private readonly int numberOfRows;
        private readonly string[] rowIDs;
        private readonly double[][] A;
        private readonly double[] xColumn;
        private readonly double[] yColumn;

        public CoefficientMatrix(string[] variables, List<Constraint> constraintList)
        {
            // Prepare columns and variables
            this.variables = variables;
            this.numberOfColumns = variables.Length;
            this.variableDictionary = variables.Select((v, i) => (v, i)).ToDictionary();

            // Prepare rows
            var constraints = constraintList.ToArray();
            this.numberOfRows = constraints.Length;
            this.rowIDs = new string[numberOfRows];
            this.A = new double[numberOfRows][];
            this.xColumn = new double[numberOfRows];
            this.yColumn = new double[numberOfRows];

            for (int r = 0; r < numberOfRows; r++)
                AddConstraint(constraints[r], r);
        }

        public double[][] GetMatrix() => this.A;
        public int GetNumberOfRows() => this.A.Length;
        public CoordinateDouble GetCoordinate(int row) => CoordinateDouble.Create(this.xColumn[row], this.yColumn[row]);
        public string[] GetVariables() => this.variables;
        public double[] GetColumn(string variableName)
        {
            var columnNumber = variableDictionary[variableName];
            double[] column = new double[numberOfRows];

            for (int r = 0; r < numberOfRows; r++)
            {
                column[r] = A[r][columnNumber];
            }
            return column;
        }

        public void SwapRows(int r1, int r2, bool doPrintToConsole = false)
        {
            if (doPrintToConsole)
                Console.WriteLine($"Swap {rowIDs[r1]} with {rowIDs[r2]}");

            var row1 = A[r1];
            var row1X = xColumn[r1];
            var row1Y = yColumn[r1];
            var row1Id = rowIDs[r1];

            var row2 = A[r2];
            var row2X = xColumn[r2];
            var row2Y = yColumn[r2];
            var row2Id = rowIDs[r2];

            A[r1] = row2;
            xColumn[r1] = row2X;
            yColumn[r1] = row2Y;
            rowIDs[r1] = row2Id;

            A[r2] = row1;
            xColumn[r2] = row1X;
            yColumn[r2] = row1Y;
            rowIDs[r2] = row1Id;
        }

        public void MultiplyRowByScalar(int thisRowNum, double scalar, bool doPrintToConsole = false)
        {
            if (doPrintToConsole)
                Console.WriteLine($"Multiply {rowIDs[thisRowNum]} by {scalar} times");

            if (scalar == 0) throw new ArgumentException("Scalar must bo nonzero", nameof(scalar));

            var thisRow = A[thisRowNum];

            for (int c = 0; c < numberOfColumns; c++)
                thisRow[c] *= scalar;

            xColumn[thisRowNum] *= scalar;
            yColumn[thisRowNum] *= scalar;
        }

        public void AddRowToRow(int thisRowNum, double times, int toThisRowNum, bool doPrintToConsole = false)
        {
            if (doPrintToConsole)
                Console.WriteLine($"Add {rowIDs[thisRowNum]} {times} times to {rowIDs[toThisRowNum]}");

            var thisRow = A[thisRowNum];
            var toThisRow = A[toThisRowNum];

            for (int c = 0; c < numberOfColumns; c++)
                toThisRow[c] += (thisRow[c] * times);

            xColumn[toThisRowNum] += (xColumn[thisRowNum] * times);
            yColumn[toThisRowNum] += (yColumn[thisRowNum] * times);
        }

        public void SubtractRowFromRow(int thisRowNum, double times, int fromThisRowNum, bool doPrintToConsole = false)
        {
            if (doPrintToConsole)
                Console.WriteLine($"Subtract {rowIDs[thisRowNum]} {times} times from {rowIDs[fromThisRowNum]}");

            var thisRow = A[thisRowNum];
            var toThisRow = A[fromThisRowNum];

            for (int c = 0; c < numberOfColumns; c++)
                toThisRow[c] -= (thisRow[c] * times);

            xColumn[fromThisRowNum] -= (xColumn[thisRowNum] * times);
            yColumn[fromThisRowNum] -= (yColumn[thisRowNum] * times);

        }

        private void AddConstraint(Constraint constraint, int rowNumber)
        {
            double[] constraintRow = new double[numberOfColumns];

            //initialize row to 0's in all columns
            for (var c = 0; c < numberOfColumns; c++)
                constraintRow[c] = 0;

            foreach (var c in constraint.Coefficients)
            {
                var columnNumber = variableDictionary[c.VariableName];
                constraintRow[columnNumber] = c.CoefficientValue;
            }
            this.rowIDs[rowNumber] = "R" + rowNumber;
            this.xColumn[rowNumber] = constraint.ConstantX;
            this.yColumn[rowNumber] = constraint.ConstantY;

            this.A[rowNumber] = constraintRow;
        }

        private void AddDummyConstraint(int rowNumber)
        {
            double[] constraintRow = new double[numberOfColumns];

            for (var c = 0; c < numberOfColumns; c++)
                constraintRow[c] = 0;

            this.rowIDs[rowNumber] = "DUMMY" + rowNumber;
            this.xColumn[rowNumber] = 0;
            this.yColumn[rowNumber] = 0;

            this.A[rowNumber] = constraintRow;
        }

        private const ConsoleColor HeaderColorForPrint = ConsoleColor.Blue;
        private const ConsoleColor ConstantColorForPrint = ConsoleColor.DarkYellow; // closest console colour to orange
        private const ConsoleColor DiagonalColorForPrint = ConsoleColor.Yellow;

        /// <summary>
        /// Prints the matrix to the console as a grid.
        /// Left most column holds the row numbers, the top most row holds the variable names,
        /// and the two right most columns hold the X and Y constants.
        /// Column headers and the row numbers are blue, the X and Y values orange,
        /// and the coefficients on the diagonal yellow.
        /// </summary>
        /// <param name="cellWidth">Inner width of each table cell. Defaults to 3 characters.</param>
        public void PrintToConsole(int cellWidth = 3)
        {
            if (cellWidth < 1)
                cellWidth = 1;

            // Row number column + one column per variable + the X and Y columns
            var totalColumns = 1 + numberOfColumns + 2;
            var separator = string.Concat(Enumerable.Repeat("+" + new string('-', cellWidth + 2), totalColumns)) + "+";

            var defaultColor = Console.ForegroundColor;

            Console.WriteLine();
            Console.WriteLine(separator);

            WriteCellToConsole(string.Empty, cellWidth, defaultColor);
            foreach (var variable in variables)
                WriteCellToConsole(variable, cellWidth, HeaderColorForPrint);
            WriteCellToConsole("X", cellWidth, HeaderColorForPrint);
            WriteCellToConsole("Y", cellWidth, HeaderColorForPrint);
            Console.WriteLine("|");
            Console.WriteLine(separator);

            for (int r = 0; r < numberOfRows; r++)
            {
                //WriteCellToConsole("R" + r, cellWidth, HeaderColorForPrint);
                WriteCellToConsole(rowIDs[r], cellWidth, HeaderColorForPrint);

                for (int c = 0; c < numberOfColumns; c++)
                    WriteCellToConsole(FormatValueForPrint(A[r][c]), cellWidth, r == c ? DiagonalColorForPrint : defaultColor);

                WriteCellToConsole(FormatValueForPrint(xColumn[r]), cellWidth, ConstantColorForPrint);
                WriteCellToConsole(FormatValueForPrint(yColumn[r]), cellWidth, ConstantColorForPrint);

                Console.WriteLine("|");
                Console.WriteLine(separator);
            }
            Console.WriteLine();
        }

        private static void WriteCellToConsole(string content, int cellWidth, ConsoleColor color)
        {
            Console.Write("| ");

            var previousColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.Write(CreateCellForPrint(content, cellWidth));
            Console.ForegroundColor = previousColor;

            Console.Write(" ");
        }

        private static string CreateCellForPrint(string content, int cellWidth)
        {
            if (content.Length > cellWidth)
                content = content.Substring(0, cellWidth);

            return content.PadLeft(cellWidth);
        }

        private static string FormatValueForPrint(double value)
        {
            if (value == (long)value)
                return ((long)value).ToString();

            return value.ToString("0.##");
        }


    }
}