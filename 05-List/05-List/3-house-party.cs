using System;
using System.Collections.Generic;

class HouseParty
{
	static void Main()
	{
		int n = int.Parse(Console.ReadLine());
		List<string> guests = new List<string>();

		for (int i = 0; i < n; i++)
		{
			string input = Console.ReadLine();
			string[] parts = input.Split();

			string name = parts[0];

			if (input.Contains("is going"))
			{
				if (guests.Contains(name))
				{
					Console.WriteLine($"{name} is already in the list!");
				}
				else
				{
					guests.Add(name);
				}
			}
			else
			{
				if (!guests.Contains(name))
				{
					Console.WriteLine($"{name} is not in the list!");
				}
				else
				{
					guests.Remove(name);
				}
			}
		}

		foreach (var g in guests)
		{
			Console.WriteLine(g);
		}
	}
}