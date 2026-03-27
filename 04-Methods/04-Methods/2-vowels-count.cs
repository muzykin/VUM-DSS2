using System;

class VowelsCount
{
	static void Main()
	{
		string text = Console.ReadLine();
		Console.WriteLine(CountVowels(text));
	}

	static int CountVowels(string text)
	{
		int count = 0;
		text = text.ToLower();

		foreach (char ch in text)
		{
			if (ch == 'a' || ch == 'e' || ch == 'i' || ch == 'o' || ch == 'u')
			{
				count++;
			}
		}

		return count;
	}
}