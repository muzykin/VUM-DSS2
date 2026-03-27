using System;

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

	public void Edit(string newContent)
	{
		Content = newContent;
	}

	public void ChangeAuthor(string newAuthor)
	{
		Author = newAuthor;
	}

	public void Rename(string newTitle)
	{
		Title = newTitle;
	}

	public override string ToString()
	{
		return $"{Title} - {Content}: {Author}";
	}

	static void Main()
	{
		string[] data = Console.ReadLine().Split(", ");
		Article article = new Article(data[0], data[1], data[2]);

		int n = int.Parse(Console.ReadLine());

		for (int i = 0; i < n; i++)
		{
			string input = Console.ReadLine();
			string[] parts = input.Split(": ");

			if (parts[0] == "Edit")
				article.Edit(parts[1]);
			else if (parts[0] == "ChangeAuthor")
				article.ChangeAuthor(parts[1]);
			else if (parts[0] == "Rename")
				article.Rename(parts[1]);
		}

		Console.WriteLine(article);
	}
}