using System;

class ExtractFile
{
	static void Main()
	{
		string path = Console.ReadLine();

		string file = path.Substring(path.LastIndexOf('\\') + 1);

		string name = file.Substring(0, file.LastIndexOf('.'));
		string extension = file.Substring(file.LastIndexOf('.') + 1);

		Console.WriteLine($"File name: {name}");
		Console.WriteLine($"File extension: {extension}");
	}
}