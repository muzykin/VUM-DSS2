using System;
using System.Collections.Generic;

class CountChars
{
	static void Main()
	{
		string text = Console.ReadLine();
		Dictionary<char, int> counts = new Dictionary<char, int>();

		foreach (char c in text)
		{
			if (c == ' ') continue;

			if (!counts.ContainsKey(c))
				counts[c] = 0;

			counts[c]++;
		}

		foreach (var kvp in counts)
		{
			Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
		}
	}
}