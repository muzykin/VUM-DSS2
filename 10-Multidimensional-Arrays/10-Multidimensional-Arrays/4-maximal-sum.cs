using System;

class MaximalSum
{
	static void Main()
	{
		int[] rc = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
		int rows = rc[0];
		int cols = rc[1];

		int[,] matrix = new int[rows, cols];

		for (int i = 0; i < rows; i++)
		{
			int[] row = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
			for (int j = 0; j < cols; j++)
				matrix[i, j] = row[j];
		}

		int maxSum = int.MinValue;
		int bestRow = 0, bestCol = 0;

		for (int i = 0; i < rows - 2; i++)
		{
			for (int j = 0; j < cols - 2; j++)
			{
				int sum =
					matrix[i, j] + matrix[i, j + 1] + matrix[i, j + 2] +
					matrix[i + 1, j] + matrix[i + 1, j + 1] + matrix[i + 1, j + 2] +
					matrix[i + 2, j] + matrix[i + 2, j + 1] + matrix[i + 2, j + 2];

				if (sum > maxSum)
				{
					maxSum = sum;
					bestRow = i;
					bestCol = j;
				}
			}
		}

		Console.WriteLine($"Sum = {maxSum}");
		for (int i = bestRow; i < bestRow + 3; i++)
		{
			for (int j = bestCol; j < bestCol + 3; j++)
			{
				Console.Write(matrix[i, j] + " ");
			}
			Console.WriteLine();
		}
	}
}