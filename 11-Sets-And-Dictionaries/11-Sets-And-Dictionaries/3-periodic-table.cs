using System;
using System.Collections.Generic;

class PeriodicTable
{
	static void Main()
	{
		int n = int.Parse(Console.ReadLine());

		SortedSet<string> elements = new SortedSet<string>();

		for (int i = 0; i < n; i++)
		{
			string[] input = Console.ReadLine().Split();
			foreach (var el in input)
			{
				elements.Add(el);
			}
		}

		Console.WriteLine(string.Join(" ", elements));
	}
}