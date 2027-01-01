using System.Globalization;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>The short text on each person's mark, which no other person of the journey has.</summary>
internal static class JourneyInitials
{
	private const int MostDigits = 3;

	/// <summary>
	/// The initials of each name's first two words, such as <c>DE</c> for <c>DataEngineer</c> and <c>U12</c> for
	/// <c>User 12</c>. People who would share them get a later character of their name, as <c>Be</c> and <c>Bo</c>, or a
	/// number.
	/// </summary>
	public static List<string> Of(List<string> names)
	{
		ArgumentNullException.ThrowIfNull(names);
		var initials = names.ConvertAll(First);
		var counts = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var text in initials)
		{
			counts[text] = counts.GetValueOrDefault(text) + 1;
		}

		var taken = new HashSet<string>(StringComparer.Ordinal);
		foreach (var text in initials)
		{
			if (counts[text] == 1)
			{
				taken.Add(text);
			}
		}

		var numbers = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < names.Count; i++)
		{
			if (counts[initials[i]] > 1)
			{
				initials[i] = Other(names[i], taken, numbers);
			}
		}

		return initials;
	}

	private static string First(string name)
	{
		var text = "";
		var words = 0;
		for (var i = 0; i < name.Length && words < 2; i++)
		{
			if (!IsWordStart(name, i))
			{
				continue;
			}

			words++;
			if (!char.IsAsciiDigit(name[i]))
			{
				text += char.ToUpperInvariant(name[i]).ToString();
				continue;
			}

			for (var k = i; k < name.Length && k < i + MostDigits && char.IsAsciiDigit(name[k]); k++)
			{
				text += name[k].ToString();
			}
		}

		return text.Length > 0 ? text : Start(name);
	}

	/// <summary>Whether a word starts at a character: after a space or a sign, at a capital after a small letter, or at a number.</summary>
	private static bool IsWordStart(string name, int at)
	{
		if (!char.IsLetterOrDigit(name[at]))
		{
			return false;
		}

		if (at == 0 || !char.IsLetterOrDigit(name[at - 1]))
		{
			// An apostrophe stands inside a word.
			return at < 2 || name[at - 1] is not ('\'' or '’') || !char.IsLetter(name[at - 2]);
		}

		return (char.ToLowerInvariant(name[at]) != name[at] && char.ToUpperInvariant(name[at - 1]) != name[at - 1]) || (char.IsAsciiDigit(name[at]) && !char.IsAsciiDigit(name[at - 1]));
	}

	private static string Other(string name, HashSet<string> taken, Dictionary<string, int> numbers)
	{
		var start = Start(name);
		for (var i = start.Length; i < name.Length; i++)
		{
			if (char.IsLetterOrDigit(name[i]) && taken.Add(start + name[i].ToString()))
			{
				return start + name[i].ToString();
			}
		}

		var number = numbers.GetValueOrDefault(start, 1);
		string text;
		do
		{
			number++;
			text = start + number.ToString(CultureInfo.InvariantCulture);
		}
		while (!taken.Add(text));
		numbers[start] = number;
		return text;
	}

	// The first character, which takes two chars outside the basic plane.
	private static string Start(string name) =>
		name.Length > 1 && char.IsHighSurrogate(name[0]) ? name[..2] : char.ToUpperInvariant(name[0]).ToString();
}
