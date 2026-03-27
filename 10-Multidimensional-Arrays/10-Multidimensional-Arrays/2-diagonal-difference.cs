using System;

class DiagonalDifference
{
	static void Main()
	{
		int n = int.Parse(Console.ReadLine());
		int[,] matrix = new int[n, n];

		for (int i = 0; i < n; i++)
		{
			int[] row = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
			for (int j = 0; j < n; j++)
				matrix[i, j] = row[j];
		}

		int primary = 0, secondary = 0;

		for (int i = 0; i < n; i++)
		{
			primary += matrix[i, i];
			secondary += matrix[i, n - i - 1];
		}

		Console.WriteLine(Math.Abs(primary - secondary));
	}
}