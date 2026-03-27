using System;
using System.Collections.Generic;
using System.Linq;

class BasicStackOperations
{
	static void Main()
	{
		int[] first = Console.ReadLine().Split().Select(int.Parse).ToArray();
		int N = first[0];
		int S = first[1];
		int X = first[2];

		int[] nums = Console.ReadLine().Split().Select(int.Parse).ToArray();

		Stack<int> stack = new Stack<int>();

		for (int i = 0; i < N; i++)
		{
			stack.Push(nums[i]);
		}

		for (int i = 0; i < S && stack.Count > 0; i++)
		{
			stack.Pop();
		}

		if (stack.Contains(X))
		{
			Console.WriteLine("true");
		}
		else if (stack.Count > 0)
		{
			Console.WriteLine(stack.Min());
		}
		else
		{
			Console.WriteLine(0);
		}
	}
}