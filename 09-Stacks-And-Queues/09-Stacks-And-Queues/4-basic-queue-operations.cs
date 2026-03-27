using System;
using System.Collections.Generic;
using System.Linq;

class BasicQueueOperations
{
	static void Main()
	{
		int[] first = Console.ReadLine().Split().Select(int.Parse).ToArray();
		int N = first[0];
		int S = first[1];
		int X = first[2];

		int[] nums = Console.ReadLine().Split().Select(int.Parse).ToArray();

		Queue<int> queue = new Queue<int>();

		for (int i = 0; i < N; i++)
		{
			queue.Enqueue(nums[i]);
		}

		for (int i = 0; i < S && queue.Count > 0; i++)
		{
			queue.Dequeue();
		}

		if (queue.Contains(X))
		{
			Console.WriteLine("true");
		}
		else if (queue.Count > 0)
		{
			Console.WriteLine(queue.Min());
		}
		else
		{
			Console.WriteLine(0);
		}
	}
}