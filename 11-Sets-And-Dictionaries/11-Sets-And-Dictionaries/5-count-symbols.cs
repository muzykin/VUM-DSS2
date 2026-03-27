using System;
using System.Collections.Generic;

class CountSymbols
{
	static void Main()
	{
		string text = Console.ReadLine();

		SortedDictionary<char, int> counts = new SortedDictionary<char, int>();

		foreach (char c in text)
		{
			if (!counts.ContainsKey(c))
				counts[c] = 0;

			counts[c]++;
		}

		foreach (var kvp in counts)
		{
			Console.WriteLine($"{kvp.Key}: {kvp.Value} time/s");
		}
	}
}