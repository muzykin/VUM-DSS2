using System;

class AddAndSubtract
{
	static void Main()
	{
		int a = int.Parse(Console.ReadLine());
		int b = int.Parse(Console.ReadLine());
		int c = int.Parse(Console.ReadLine());

		int sum = Add(a, b);
		int result = Subtract(sum, c);

		Console.WriteLine(result);
	}

	static int Add(int x, int y)
	{
		return x + y;
	}

	static int Subtract(int sum, int z)
	{
		return sum - z;
	}
}