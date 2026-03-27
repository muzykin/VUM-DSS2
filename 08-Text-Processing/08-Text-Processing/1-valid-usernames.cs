using System;
using System.Linq;

class ValidUsernames
{
	static void Main()
	{
		string[] usernames = Console.ReadLine().Split(", ");

		foreach (var user in usernames)
		{
			if (IsValid(user))
			{
				Console.WriteLine(user);
			}
		}
	}

	static bool IsValid(string s)
	{
		if (s.Length < 3 || s.Length > 16)
			return false;

		foreach (char c in s)
		{
			if (!char.IsLetterOrDigit(c) && c != '-' && c != '_')
				return false;
		}

		return true;
	}
}