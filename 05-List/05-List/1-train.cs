using System;
using System.Collections.Generic;
using System.Linq;

class Train
{
	static void Main()
	{
		List<int> wagons = Console.ReadLine().Split().Select(int.Parse).ToList();
		int capacity = int.Parse(Console.ReadLine());

		string command;
		while ((command = Console.ReadLine()) != "end")
		{
			string[] parts = command.Split();

			if (parts[0] == "Add")
			{
				int passengers = int.Parse(parts[1]);
				wagons.Add(passengers);
			}
			else
			{
				int passengers = int.Parse(parts[0]);

				for (int i = 0; i < wagons.Count; i++)
				{
					if (wagons[i] + passengers <= capacity)
					{
						wagons[i] += passengers;
						break;
					}
				}
			}
		}

		Console.WriteLine(string.Join(" ", wagons));
	}
}