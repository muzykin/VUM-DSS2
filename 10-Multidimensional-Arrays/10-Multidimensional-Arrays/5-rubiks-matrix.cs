using System;

class RubiksMatrix
{
	static void Main()
	{
		int[] rc = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
		int rows = rc[0];
		int cols = rc[1];

		int[,] matrix = new int[rows, cols];

		int value = 1;
		for (int i = 0; i < rows; i++)
			for (int j = 0; j < cols; j++)
				matrix[i, j] = value++;

		int n = int.Parse(Console.ReadLine());

		for (int i = 0; i < n; i++)
		{
			string[] cmd = Console.ReadLine().Split();
			int index = int.Parse(cmd[0]);
			string direction = cmd[1];
			int moves = int.Parse(cmd[2]);

			moves %= (direction == "left" || direction == "right") ? cols : rows;

			for (int m = 0; m < moves; m++)
			{
				if (direction == "left")
				{
					int first = matrix[index, 0];
					for (int j = 0; j < cols - 1; j++)
						matrix[index, j] = matrix[index, j + 1];
					matrix[index, cols - 1] = first;
				}
				else if (direction == "right")
				{
					int last = matrix[index, cols - 1];
					for (int j = cols - 1; j > 0; j--)
						matrix[index, j] = matrix[index, j - 1];
					matrix[index, 0] = last;
				}
				else if (direction == "up")
				{
					int first = matrix[0, index];
					for (int j = 0; j < rows - 1; j++)
						matrix[j, index] = matrix[j + 1, index];
					matrix[rows - 1, index] = first;
				}
				else if (direction == "down")
				{
					int last = matrix[rows - 1, index];
					for (int j = rows - 1; j > 0; j--)
						matrix[j, index] = matrix[j - 1, index];
					matrix[0, index] = last;
				}
			}
		}

		int expected = 1;

		for (int i = 0; i < rows; i++)
		{
			for (int j = 0; j < cols; j++)
			{
				if (matrix[i, j] == expected)
				{
					Console.WriteLine("No swap required");
				}
				else
				{
					for (int x = 0; x < rows; x++)
					{
						for (int y = 0; y < cols; y++)
						{
							if (matrix[x, y] == expected)
							{
								int temp = matrix[i, j];
								matrix[i, j] = matrix[x, y];
								matrix[x, y] = temp;

								Console.WriteLine($"Swap ({i}, {j}) with ({x}, {y})");
								break;
							}
						}
					}
				}
				expected++;
			}
		}
	}
}