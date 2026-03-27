using System;
using System.Collections.Generic;

class MaximumElement
{
	static void Main()
	{
		int n = int.Parse(Console.ReadLine());

		Stack<int> stack = new Stack<int>();
		Stack<int> maxStack = new Stack<int>();

		for (int i = 0; i < n; i++)
		{
			string[] parts = Console.ReadLine().Split();

			if (parts[0] == "1")
			{
				int x = int.Parse(parts[1]);
				stack.Push(x);

				if (maxStack.Count == 0 || x >= maxStack.Peek())
					maxStack.Push(x);
			}
			else if (parts[0] == "2")
			{
				if (stack.Peek() == maxStack.Peek())
					maxStack.Pop();

				stack.Pop();
			}
			else if (parts[0] == "3")
			{
				Console.WriteLine(maxStack.Peek());
			}
		}
	}
}