using System;
using System.Collections.Generic;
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
        private int numberOfColumns;
        private string[] variables;
        private Dictionary<string, int> variableDictionary;

        private int numberOfRows;
        private float[] xColumn;
        private float[] yColumn;
        private float[][] A;

        public float[][] GetMatrix() => this.A;
        public Coordinate GetCoordinate(int row) => Coordinate.Create((int)this.xColumn[row], (int)this.yColumn[row]);
        public string[] GetVariables() => this.variables;
        public float[] GetColumn(string variableName)
        {
            var columnNumber = variableDictionary[variableName];
            float[] column = new float[numberOfRows];

            for (int r = 0; r < numberOfRows; r++)
            {
                column[r] = A[r][columnNumber];
            }
            return column;
        }

        public void SwapRows(int r1, int r2)
        {
            var row1 = A[r1];
            var row1X = xColumn[r1];
            var row1Y = yColumn[r1];

            var row2 = A[r2];
            var row2X = xColumn[r2];
            var row2Y = yColumn[r2];

            A[r1] = row2;
            xColumn[r1] = row2X;
            yColumn[r1] = row2Y;

            A[r2] = row1;
            xColumn[r2] = row1X;
            yColumn[r2] = row1Y;
        }

        public void AddRowToRow(int thisRowNum, float times, int toThisRowNum)
        {
            var thisRow = A[thisRowNum];
            var toThisRow = A[toThisRowNum];

            for (int c = 0; c < numberOfColumns; c++)
                toThisRow[c] += (thisRow[c] * times);

            xColumn[toThisRowNum] += (xColumn[thisRowNum] * times);
            yColumn[toThisRowNum] += (yColumn[thisRowNum] * times);
        }

        public void SubtractRowFromRow(int thisRowNum, float times, int fromThisRowNum)
        {
            var thisRow = A[thisRowNum];
            var toThisRow = A[fromThisRowNum];

            for (int c = 0; c < numberOfColumns; c++)
                toThisRow[c] -= (thisRow[c] * times);

            xColumn[fromThisRowNum] -= (xColumn[thisRowNum] * times);
            yColumn[fromThisRowNum] -= (yColumn[thisRowNum] * times);
        }

        public CoefficientMatrix(string[] variables, List<Constraint> constraintList)
        {
            // Prepare columns and variables
            this.variables = variables;
            this.numberOfColumns = variables.Length;
            this.variableDictionary = variables.Select((v, i) => (v, i)).ToDictionary();

            // Prepare rows
            var constraints = constraintList.ToArray();
            this.numberOfRows = constraints.Length;
            this.xColumn = new float[numberOfRows];
            this.yColumn = new float[numberOfRows];
            this.A = new float[numberOfRows][];

            for (int r = 0; r < numberOfRows; r++)
            {
                var constraint = constraints[r];
                AddConstraint(constraint, r);
            }
        }

        private void AddConstraint(Constraint constraint, int rowNumber)
        {
            float[] constraintRow = new float[numberOfColumns];

            //initialize row to 0's
            for (var c = 0; c < numberOfColumns; c++)
                constraintRow[c] = 0;

            foreach (var c in constraint.Coefficients)
            {
                var columnNumber = variableDictionary[c.VariableName];
                constraintRow[columnNumber] = c.CoefficientValue;
            }

            this.xColumn[rowNumber] = constraint.ConstantX;
            this.yColumn[rowNumber] = constraint.ConstantY;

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
                WriteCellToConsole("R" + r, cellWidth, HeaderColorForPrint);

                for (int c = 0; c < numberOfColumns; c++)
                    WriteCellToConsole(FormatValueForPrint(A[r][c]), cellWidth, r == c ? DiagonalColorForPrint : defaultColor);

                WriteCellToConsole(FormatValueForPrint(xColumn[r]), cellWidth, ConstantColorForPrint);
                WriteCellToConsole(FormatValueForPrint(yColumn[r]), cellWidth, ConstantColorForPrint);

                Console.WriteLine("|");
                Console.WriteLine(separator);
            }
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

        private static string FormatValueForPrint(float value)
        {
            if (value == (long)value)
                return ((long)value).ToString();

            return value.ToString("0.##");
        }


    }
}