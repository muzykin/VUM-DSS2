using System;
using System.Collections.Generic;
using System.Linq;

class Students
{
	class Student
	{
		public string FirstName;
		public string LastName;
		public double Grade;

		public Student(string first, string last, double grade)
		{
			FirstName = first;
			LastName = last;
			Grade = grade;
		}
	}

	static void Main()
	{
		int n = int.Parse(Console.ReadLine());
		List<Student> students = new List<Student>();

		for (int i = 0; i < n; i++)
		{
			string[] data = Console.ReadLine().Split();
			students.Add(new Student(data[0], data[1], double.Parse(data[2])));
		}

		var sorted = students.OrderByDescending(s => s.Grade);

		foreach (var s in sorted)
		{
			Console.WriteLine($"{s.FirstName} {s.LastName}: {s.Grade:F2}");
		}
	}
}