using System;

class CharacterMultiplier
{
	static void Main()
	{
		string[] input = Console.ReadLine().Split();
		string a = input[0];
		string b = input[1];

		int minLen = Math.Min(a.Length, b.Length);
		int maxLen = Math.Max(a.Length, b.Length);

		int sum = 0;

		for (int i = 0; i < minLen; i++)
		{
			sum += a[i] * b[i];
		}

		if (a.Length > b.Length)
		{
			for (int i = minLen; i < a.Length; i++)
				sum += a[i];
		}
		else
		{
			for (int i = minLen; i < b.Length; i++)
				sum += b[i];
		}

		Console.WriteLine(sum);
	}
}