using System;
using System.Collections.Generic;

class Articles2
{
	class Article
	{
		public string Title;
		public string Content;
		public string Author;

		public Article(string title, string content, string author)
		{
			Title = title;
			Content = content;
			Author = author;
		}

		public override string ToString()
		{
			return $"{Title} - {Content}: {Author}";
		}
	}

	static void Main()
	{
		int n = int.Parse(Console.ReadLine());
		List<Article> articles = new List<Article>();

		for (int i = 0; i < n; i++)
		{
			string[] data = Console.ReadLine().Split(", ");
			articles.Add(new Article(data[0], data[1], data[2]));
		}

		foreach (var a in articles)
		{
			Console.WriteLine(a);
		}
	}
}