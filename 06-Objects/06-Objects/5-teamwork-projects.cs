using System;
using System.Collections.Generic;
using System.Linq;

class TeamworkProjects
{
	class Team
	{
		public string Name;
		public string Creator;
		public List<string> Members = new List<string>();
	}

	static void Main()
	{
		int n = int.Parse(Console.ReadLine());

		List<Team> teams = new List<Team>();
		HashSet<string> users = new HashSet<string>();

		for (int i = 0; i < n; i++)
		{
			string[] parts = Console.ReadLine().Split('-');
			string user = parts[0];
			string teamName = parts[1];

			if (teams.Any(t => t.Name == teamName))
			{
				Console.WriteLine($"Team {teamName} was already created!");
			}
			else if (users.Contains(user))
			{
				Console.WriteLine($"{user} cannot create another team!");
			}
			else
			{
				Team team = new Team { Name = teamName, Creator = user };
				teams.Add(team);
				users.Add(user);
				Console.WriteLine($"Team {teamName} has been created by {user}!");
			}
		}

		string command;
		while ((command = Console.ReadLine()) != "end of assignment")
		{
			string[] parts = command.Split("->");
			string user = parts[0];
			string teamName = parts[1];

			Team team = teams.FirstOrDefault(t => t.Name == teamName);

			if (team == null)
			{
				Console.WriteLine($"Team {teamName} does not exist!");
			}
			else if (users.Contains(user))
			{
				Console.WriteLine($"Member {user} cannot join team {teamName}!");
			}
			else
			{
				team.Members.Add(user);
				users.Add(user);
			}
		}

		var validTeams = teams
			.Where(t => t.Members.Count > 0)
			.OrderByDescending(t => t.Members.Count)
			.ThenBy(t => t.Name);

		foreach (var t in validTeams)
		{
			Console.WriteLine(t.Name);
			Console.WriteLine($"- {t.Creator}");
			foreach (var m in t.Members.OrderBy(x => x))
			{
				Console.WriteLine($"-- {m}");
			}
		}

		Console.WriteLine("Teams to disband:");
		foreach (var t in teams.Where(t => t.Members.Count == 0).OrderBy(t => t.Name))
		{
			Console.WriteLine(t.Name);
		}
	}
}