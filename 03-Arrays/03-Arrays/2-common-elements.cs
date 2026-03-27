using System;

class CommonElements
{
	static void Main()
	{
		string[] first = Console.ReadLine().Split();
		string[] second = Console.ReadLine().Split();

		foreach (string element2 in second)
		{
			foreach (string element1 in first)
			{
				if (element1 == element2)
				{
					Console.Write(element2 + " ");
					break;
				}
			}
		}
	}
}