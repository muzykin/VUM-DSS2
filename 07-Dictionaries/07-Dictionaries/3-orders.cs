using System;
using System.Collections.Generic;

class Orders
{
	static void Main()
	{
		Dictionary<string, (double price, int quantity)> products
			= new Dictionary<string, (double, int)>();

		string input;
		while ((input = Console.ReadLine()) != "buy")
		{
			string[] parts = input.Split();
			string name = parts[0];
			double price = double.Parse(parts[1]);
			int quantity = int.Parse(parts[2]);

			if (!products.ContainsKey(name))
			{
				products[name] = (price, quantity);
			}
			else
			{
				products[name] = (price, products[name].quantity + quantity);
			}
		}

		foreach (var kvp in products)
		{
			double total = kvp.Value.price * kvp.Value.quantity;
			Console.WriteLine($"{kvp.Key} -> {total:F2}");
		}
	}
}