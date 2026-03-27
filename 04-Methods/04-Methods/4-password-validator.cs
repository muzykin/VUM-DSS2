using System;

class PasswordValidator
{
	static void Main()
	{
		string password = Console.ReadLine();

		bool isLengthValid = IsLengthValid(password);
		bool isOnlyLettersDigits = IsOnlyLettersAndDigits(password);
		bool hasTwoDigits = HasAtLeastTwoDigits(password);

		if (isLengthValid && isOnlyLettersDigits && hasTwoDigits)
		{
			Console.WriteLine("Password is valid");
		}
		else
		{
			if (!isLengthValid)
				Console.WriteLine("Password must be between 6 and 10 characters");

			if (!isOnlyLettersDigits)
				Console.WriteLine("Password must consist only of letters and digits");

			if (!hasTwoDigits)
				Console.WriteLine("Password must have at least 2 digits");
		}
	}

	static bool IsLengthValid(string password)
	{
		return password.Length >= 6 && password.Length <= 10;
	}

	static bool IsOnlyLettersAndDigits(string password)
	{
		foreach (char ch in password)
		{
			if (!char.IsLetterOrDigit(ch))
				return false;
		}
		return true;
	}

	static bool HasAtLeastTwoDigits(string password)
	{
		int count = 0;

		foreach (char ch in password)
		{
			if (char.IsDigit(ch))
				count++;
		}

		return count >= 2;
	}
}