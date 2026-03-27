using System;
using System.Collections.Generic;
using System.Linq;

class ListOperations
{
	static void Main()
	{
		List<int> nums = Console.ReadLine().Split().Select(int.Parse).ToList();

		string command;
		while ((command = Console.ReadLine()) != "End")
		{
			string[] parts = command.Split();

			if (parts[0] == "Add")
			{
				nums.Add(int.Parse(parts[1]));
			}
			else if (parts[0] == "Insert")
			{
				int num = int.Parse(parts[1]);
				int index = int.Parse(parts[2]);

				if (index < 0 || index >= nums.Count)
				{
					Console.WriteLine("Invalid index");
				}
				else
				{
					nums.Insert(index, num);
				}
			}
			else if (parts[0] == "Remove")
			{
				int index = int.Parse(parts[1]);

				if (index < 0 || index >= nums.Count)
				{
					Console.WriteLine("Invalid index");
				}
				else
				{
					nums.RemoveAt(index);
				}
			}
			else if (parts[0] == "Shift")
			{
				int count = int.Parse(parts[2]);

				if (parts[1] == "left")
				{
					for (int i = 0; i < count; i++)
					{
						int first = nums[0];
						nums.RemoveAt(0);
						nums.Add(first);
					}
				}
				else if (parts[1] == "right")
				{
					for (int i = 0; i < count; i++)
					{
						int last = nums[nums.Count - 1];
						nums.RemoveAt(nums.Count - 1);
						nums.Insert(0, last);
					}
				}
			}
		}

		Console.WriteLine(string.Join(" ", nums));
	}
}