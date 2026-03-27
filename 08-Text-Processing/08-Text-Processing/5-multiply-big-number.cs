using System;
using System.Text;

class MultiplyBigNumber
{
	static void Main()
	{
		string number = Console.ReadLine().TrimStart('0');
		int digit = int.Parse(Console.ReadLine());

		if (digit == 0 || number == "")
		{
			Console.WriteLine("0");
			return;
		}

		int carry = 0;
		StringBuilder result = new StringBuilder();

		for (int i = number.Length - 1; i >= 0; i--)
		{
			int n = number[i] - '0';
			int product = n * digit + carry;

			result.Insert(0, product % 10);
			carry = product / 10;
		}

		if (carry > 0)
			result.Insert(0, carry);

		Console.WriteLine(result.ToString());
	}
}