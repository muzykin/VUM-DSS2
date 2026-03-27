using System;

class Squares2x2
{
	static void Main()
	{
		int[] rc = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
		int rows = rc[0];
		int cols = rc[1];

		string[,] matrix = new string[rows, cols];

		for (int i = 0; i < rows; i++)
		{
			string[] row = Console.ReadLine().Split();
			for (int j = 0; j < cols; j++)
				matrix[i, j] = row[j];
		}

		int count = 0;

		for (int i = 0; i < rows - 1; i++)
		{
			for (int j = 0; j < cols - 1; j++)
			{
				if (matrix[i, j] == matrix[i, j + 1] &&
					matrix[i, j] == matrix[i + 1, j] &&
					matrix[i, j] == matrix[i + 1, j + 1])
				{
					count++;
				}
			}
		}

		Console.WriteLine(count);
	}
}