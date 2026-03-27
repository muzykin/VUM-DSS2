using System;

class MatrixOfPalindromes
{
	static void Main()
	{
		int[] rc = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
		int r = rc[0];
		int c = rc[1];

		for (int row = 0; row < r; row++)
		{
			for (int col = 0; col < c; col++)
			{
				char firstLast = (char)('a' + row);
				char middle = (char)('a' + row + col);

				Console.Write($"{firstLast}{middle}{firstLast} ");
			}
			Console.WriteLine();
		}
	}
}