using System;
using System.Collections.Generic;
using System.Linq;

class BombNumbers
{
	static void Main()
	{
		List<int> nums = Console.ReadLine().Split().Select(int.Parse).ToList();
		int[] bombData = Console.ReadLine().Split().Select(int.Parse).ToArray();

		int bomb = bombData[0];
		int power = bombData[1];

		while (nums.Contains(bomb))
		{
			int index = nums.IndexOf(bomb);

			int left = Math.Max(0, index - power);
			int right = Math.Min(nums.Count - 1, index + power);

			int count = right - left + 1;
			nums.RemoveRange(left, count);
		}

		Console.WriteLine(nums.Sum());
	}
}