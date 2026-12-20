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

            for(int r = 0; r< numberOfRows; r++)
            {
                column[r] = A[r][columnNumber];
            }
            return column;
        }

        public void SwapRows(int r1, int r2)
        {
            throw new System.NotImplementedException();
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
    }
}