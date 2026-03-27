using System;

class ArrayRotation
{
	static void Main()
	{
		int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
		int rotations = int.Parse(Console.ReadLine());

		for (int i = 0; i < rotations; i++)
		{
			int first = arr[0];

			for (int j = 0; j < arr.Length - 1; j++)
			{
				arr[j] = arr[j + 1];
			}

			arr[arr.Length - 1] = first;
		}

		Console.WriteLine(string.Join(" ", arr));
	}
}