using System;

namespace ToolsFramework
{
    public static class GridUtillity
    {

        /// <summary>
        /// Returns a transposed copy of the given 2D array (rows <-> columns).
        /// For an array of size [rows, cols], the result is [cols, rows].
        /// </summary>
        /// <typeparam name="T">The element type</typeparam>
        /// <param name="grid">The source 2D array</param>
        /// <returns>A new 2D grid array where result[r, c] = grid[c, r].</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="grid"/> is null.</exception>
        public static T[,] Transpose<T>(T[,] grid)
        {
            ArgumentNullException.ThrowIfNull(grid);

            int dim0 = grid.GetLength(0); // first dimension
            int dim1 = grid.GetLength(1); // second dimension
            var result = new T[dim1, dim0];

            for (int i = 0; i < dim0; i++)
                for (int j = 0; j < dim1; j++)
                    result[j, i] = grid[i, j];

            return result;
        }

        /// <summary>
        /// Mirror "Flip" horizontally a 2D grid.
        /// </summary>
        /// <typeparam name="T">The element type</typeparam>
        /// <param name="grid">The source 2D grid array</param>
        /// <returns>A new 2D grid array that are horizontally mirroed</returns>
        public static T[,] FlipHorizontal<T>(T[,] grid)
        {
            ArgumentNullException.ThrowIfNull(grid);

            int dimX = grid.GetLength(0); // first dimension
            int dimY = grid.GetLength(1); // second dimension
            var result = new T[dimX, dimY];

            for (int x = 0; x < dimX; x++)
                for (int y = 0; y < dimY; y++)
                    result[x, y] = grid[x, dimY - 1 - y];
            return result;
        }

        /// <summary>
        /// Mirror "Flip" vertically a 2D grid.
        /// </summary>
        /// <typeparam name="T">The element type</typeparam>
        /// <param name="grid">The source 2D grid array</param>
        /// <returns>A new 2D grid array that are vertically mirroed</returns>
        public static T[,] FlipVertical<T>(T[,] grid)
        {
            ArgumentNullException.ThrowIfNull(grid);

            int dimX = grid.GetLength(0); // first dimension
            int dimY = grid.GetLength(1); // second dimension
            var result = new T[dimX, dimY];

            for (int x = 0; x < dimX; x++)
                for (int y = 0; y < dimY; y++)
                    result[x, y] = grid[dimX - 1 - x, y];
            return result;
        }

        /// <summary>
        /// Rotad a 2D grid clockwise 90 degree.
        /// </summary>
        /// <typeparam name="T">The element type</typeparam>
        /// <param name="grid">The source 2D grid array</param>
        /// <returns>A new rotated 2D grid array</returns>
        public static T[,] RotateClockwise90<T>(T[,] grid)
        {
            ArgumentNullException.ThrowIfNull(grid);

            int dimX = grid.GetLength(0); // first dimension
            int dimY = grid.GetLength(1); // second dimension
            var result = new T[dimX, dimY];

            for (int x = 0; x < dimX; x++)
                for (int y = 0; y < dimY; y++)
                    result[dimY - 1 - y, x] = grid[x, y];
            return result;
        }

        /// <summary>
        /// Rotad a 2D grid clockwise 180 degree.
        /// </summary>
        /// <typeparam name="T">The element type</typeparam>
        /// <param name="grid">The source 2D grid array</param>
        /// <returns>A new rotated 2D grid array</returns>
        public static T[,] RotateClockwise180<T>(T[,] grid)
        {
            ArgumentNullException.ThrowIfNull(grid);

            int dimX = grid.GetLength(0); // first dimension
            int dimY = grid.GetLength(1); // second dimension
            var result = new T[dimX, dimY];

            for (int x = 0; x < dimX; x++)
                for (int y = 0; y < dimY; y++)
                    result[dimX - 1 - x, dimY - 1 - y] = grid[x, y];
            return result;
        }

        /// <summary>
        /// Rotad a 2D grid clockwise 180 degree.
        /// </summary>
        /// <typeparam name="T">The element type</typeparam>
        /// <param name="grid">The source 2D grid array</param>
        /// <returns>A new rotated 2D grid array</returns>
        public static T[,] RotateClockwise270<T>(T[,] grid)
        {
            ArgumentNullException.ThrowIfNull(grid);

            int dimX = grid.GetLength(0); // first dimension
            int dimY = grid.GetLength(1); // second dimension
            var result = new T[dimX, dimY];

            for (int x = 0; x < dimX; x++)
                for (int y = 0; y < dimY; y++)
                    result[y, dimX - 1 - x] = grid[x, y];
            return result;
        }
    }
}