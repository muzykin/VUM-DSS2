using System;
using System.Linq;

class Sum
{
	static void Main()
	{
		string username = Console.ReadLine();
		string password = new string(username.Reverse().ToArray());

		int attempts = 0;

		while (attempts < 4)
		{
			string input = Console.ReadLine();

			if (input == password)
			{
				Console.WriteLine($"User {username} logged in.");
				break;
			}
			else
			{
				attempts++;

				if (attempts == 4)
				{
					Console.WriteLine($"User {username} blocked!");
					break;
				}

				Console.WriteLine("Incorrect password. Try again.");
			}
		}
	}
}