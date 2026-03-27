using System;
using System.Collections.Generic;

class Courses
{
	static void Main()
	{
		Dictionary<string, List<string>> courses = new Dictionary<string, List<string>>();

		string input;
		while ((input = Console.ReadLine()) != "end")
		{
			string[] parts = input.Split(" : ");
			string course = parts[0];
			string student = parts[1];

			if (!courses.ContainsKey(course))
				courses[course] = new List<string>();

			courses[course].Add(student);
		}

		foreach (var kvp in courses)
		{
			Console.WriteLine($"{kvp.Key}: {kvp.Value.Count}");
			foreach (var student in kvp.Value)
			{
				Console.WriteLine($"-- {student}");
			}
		}
	}
}