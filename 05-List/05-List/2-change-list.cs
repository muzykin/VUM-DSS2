using System;
using System.Collections.Generic;
using System.Linq;

class ChangeList
{
	static void Main()
	{
		List<int> nums = Console.ReadLine().Split().Select(int.Parse).ToList();

		string command;
		while ((command = Console.ReadLine()) != "end")
		{
			string[] parts = command.Split();

			if (parts[0] == "Delete")
			{
				int element = int.Parse(parts[1]);
				nums.RemoveAll(x => x == element);
			}
			else if (parts[0] == "Insert")
			{
				int element = int.Parse(parts[1]);
				int index = int.Parse(parts[2]);
				nums.Insert(index, element);
			}
		}

		Console.WriteLine(string.Join(" ", nums));
	}
}