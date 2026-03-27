using System;
using System.Collections.Generic;

class UniqueUsernames
{
	static void Main()
	{
		int n = int.Parse(Console.ReadLine());

		HashSet<string> users = new HashSet<string>();
		List<string> order = new List<string>();

		for (int i = 0; i < n; i++)
		{
			string user = Console.ReadLine();

			if (!users.Contains(user))
			{
				users.Add(user);
				order.Add(user);
			}
		}

		foreach (var u in order)
		{
			Console.WriteLine(u);
		}
	}
}