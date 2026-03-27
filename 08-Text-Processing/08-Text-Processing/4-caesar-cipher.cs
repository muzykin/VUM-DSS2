using System;

class CaesarCipher
{
	static void Main()
	{
		string text = Console.ReadLine();
		string result = "";

		foreach (char c in text)
		{
			result += (char)(c + 3);
		}

		Console.WriteLine(result);
	}
}