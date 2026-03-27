using System;

class TopIntegers
{
	static void Main()
	{
		int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

		for (int i = 0; i < arr.Length; i++)
		{
			bool isTop = true;

			for (int j = i + 1; j < arr.Length; j++)
			{
				if (arr[i] <= arr[j])
				{
					isTop = false;
					break;
				}
			}

			if (isTop)
			{
				Console.Write(arr[i] + " ");
			}
		}
	}
}