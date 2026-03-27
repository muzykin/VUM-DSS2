using System;

class ZigZagArrays
{
	static void Main()
	{
		int n = int.Parse(Console.ReadLine());

		int[] arr1 = new int[n];
		int[] arr2 = new int[n];

		for (int i = 0; i < n; i++)
		{
			int[] nums = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

			if (i % 2 == 0)
			{
				arr1[i] = nums[0];
				arr2[i] = nums[1];
			}
			else
			{
				arr1[i] = nums[1];
				arr2[i] = nums[0];
			}
		}

		Console.WriteLine(string.Join(" ", arr1));
		Console.WriteLine(string.Join(" ", arr2));
	}
}