using System;
using System.Collections.Generic;

class CalculateSequence
{
	static void Main()
	{
		long n = long.Parse(Console.ReadLine());

		Queue<long> queue = new Queue<long>();
		List<long> result = new List<long>();

		queue.Enqueue(n);

		while (result.Count < 50)
		{
			long current = queue.Dequeue();
			result.Add(current);

			queue.Enqueue(current + 1);
			queue.Enqueue(2 * current + 1);
			queue.Enqueue(current + 2);
		}

		Console.WriteLine(string.Join(" ", result));
	}
}