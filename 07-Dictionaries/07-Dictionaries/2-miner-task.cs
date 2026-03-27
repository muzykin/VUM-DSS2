using System;
using System.Collections.Generic;

class MinerTask
{
	static void Main()
	{
		Dictionary<string, long> resources = new Dictionary<string, long>();

		string input;
		while ((input = Console.ReadLine()) != "stop")
		{
			string resource = input;
			long quantity = long.Parse(Console.ReadLine());

			if (!resources.ContainsKey(resource))
				resources[resource] = 0;

			resources[resource] += quantity;
		}

		foreach (var kvp in resources)
		{
			Console.WriteLine($"{kvp.Key} -> {kvp.Value}");
		}
	}
}