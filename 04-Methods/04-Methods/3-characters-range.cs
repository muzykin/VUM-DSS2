using System;

class CharactersRange
{
	static void Main()
	{
		char a = char.Parse(Console.ReadLine());
		char b = char.Parse(Console.ReadLine());

		PrintCharsInRange(a, b);
	}

	static void PrintCharsInRange(char a, char b)
	{
		if (a > b)
		{
			char temp = a;
			a = b;
			b = temp;
		}

		for (int i = a + 1; i < b; i++)
		{
			Console.Write((char)i + " ");
		}
	}
}