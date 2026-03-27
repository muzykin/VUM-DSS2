using System;
using System.Collections.Generic;

class SoftUniParking
{
	static void Main()
	{
		int n = int.Parse(Console.ReadLine());
		Dictionary<string, string> users = new Dictionary<string, string>();

		for (int i = 0; i < n; i++)
		{
			string[] parts = Console.ReadLine().Split();

			if (parts[0] == "register")
			{
				string username = parts[1];
				string plate = parts[2];

				if (users.ContainsKey(username))
				{
					Console.WriteLine($"ERROR: already registered with plate number {users[username]}");
				}
				else
				{
					users[username] = plate;
					Console.WriteLine($"{username} registered {plate} successfully");
				}
			}
			else if (parts[0] == "unregister")
			{
				string username = parts[1];

				if (!users.ContainsKey(username))
				{
					Console.WriteLine($"ERROR: user {username} not found");
				}
				else
				{
					users.Remove(username);
					Console.WriteLine($"{username} unregistered successfully");
				}
			}
		}

		foreach (var kvp in users)
		{
			Console.WriteLine($"{kvp.Key} => {kvp.Value}");
		}
	}
}