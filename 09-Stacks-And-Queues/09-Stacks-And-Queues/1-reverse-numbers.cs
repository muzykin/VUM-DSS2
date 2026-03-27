using System;
using System.Collections.Generic;
using System.Linq;

class ReverseNumbers
{
	static void Main()
	{
		Stack<int> stack = new Stack<int>(
			Console.ReadLine().Split().Select(int.Parse)
		);

		Console.WriteLine(string.Join(" ", stack));
	}
}