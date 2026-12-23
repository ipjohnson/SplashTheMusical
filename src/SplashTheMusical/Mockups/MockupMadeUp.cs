using System.Globalization;
using System.Text;

namespace SplashTheMusical.Mockups;

/// <summary>The kinds of value STM makes up, as docs/mockup.md's Values STM makes up gives them.</summary>
internal enum MockupKind
{
	None,
	Name,
	FirstName,
	LastName,
	UserName,
	Email,
	Phone,
	Company,
	Address,
	City,
	Country,
	Url,
	Date,
	Number,
	Amount,
	Status,
	Password,
	Text,
}

/// <summary>
/// The values STM makes up for <c>value: auto</c>, <c>fill</c> and a set given as a number of rows. Each is chosen from
/// the read-only tables here by its kind, the number of its made-up person and the seed, so the same source always gets
/// the same values. The first and last names of one person make its email, user name and web address.
/// </summary>
internal static class MockupMadeUp
{
	/// <summary>The kinds in the order their words are tried, so <c>Email address</c> is an email and <c>First name</c> a first name.</summary>
	private static readonly (MockupKind Kind, string[] Words)[] KindWords = BuildKindWords();

	private static (MockupKind Kind, string[] Words)[] BuildKindWords() =>
	[
		(MockupKind.Email, ["email", "e mail"]),
		(MockupKind.Phone, ["phone", "mobile", "tel", "telephone"]),
		(MockupKind.Password, ["password"]),
		(MockupKind.UserName, ["user", "username", "user name", "handle"]),
		(MockupKind.FirstName, ["first", "given", "firstname"]),
		(MockupKind.LastName, ["last", "family", "surname", "lastname"]),
		(MockupKind.Company, ["company", "organisation", "organization", "team"]),
		(MockupKind.Url, ["url", "website", "web site", "link"]),
		(MockupKind.Address, ["address", "street"]),
		(MockupKind.City, ["city"]),
		(MockupKind.Country, ["country"]),
		(MockupKind.Date, ["date", "due", "birthday"]),
		(MockupKind.Amount, ["price", "amount", "total", "cost"]),
		(MockupKind.Number, ["count", "quantity", "age"]),
		(MockupKind.Status, ["status", "state"]),
		(MockupKind.Text, ["title", "subject", "description", "notes", "note", "message"]),
		(MockupKind.Name, ["name", "full name", "display name"]),
	];

	internal static readonly string[] FirstNames = BuildFirstNames();

	private static string[] BuildFirstNames() =>
	[
		"Alex", "Sam", "Jordan", "Taylor", "Casey", "Riley", "Jamie", "Avery", "Quinn", "Drew",
		"Robin", "Charlie", "Emery", "Rowan", "Harper", "Elliot", "Finley", "Hayden", "Jesse", "Kai",
		"Logan", "Micah", "Noel", "Reese", "Sage", "Skyler", "Blair", "Dana", "Ellis", "Frankie",
		"Maya", "Liam", "Noah", "Emma", "Olivia", "Lucas", "Mia", "Ethan", "Ava", "Leo",
		"Zoe", "Omar", "Priya", "Chen", "Aisha", "Mateo", "Sofia", "Yuki", "Nina", "Ivan",
	];

	internal static readonly string[] LastNames = BuildLastNames();

	private static string[] BuildLastNames() =>
	[
		"Morgan", "Lee", "Patel", "Garcia", "Kim", "Nguyen", "Smith", "Johnson", "Brown", "Davis",
		"Miller", "Wilson", "Moore", "Clark", "Lewis", "Walker", "Hall", "Young", "Allen", "King",
		"Wright", "Scott", "Green", "Baker", "Adams", "Nelson", "Hill", "Campbell", "Mitchell", "Roberts",
		"Carter", "Phillips", "Evans", "Turner", "Torres", "Collins", "Edwards", "Stewart", "Flores", "Morris",
		"Murphy", "Rivera", "Cook", "Rogers", "Reed", "Bailey", "Bell", "Cooper", "Ward", "Fischer",
	];

	internal static readonly string[] Companies = BuildCompanies();

	private static string[] BuildCompanies() =>
	[
		"Northwind Labs", "Bluefield Works", "Cedar Studio", "Harbor and Hill", "Lumen Supply",
		"Brightpath Goods", "Ironleaf Systems", "Quiet Fox Design", "Tidewater Group", "Maple Row Foods",
		"Copper Kettle Co", "Fieldstone Partners", "Kitebird Studio", "Oakmoss Works", "Red Lantern Labs",
		"Silverpine Labs", "Stonebridge Works", "Summit Row", "Westbay Tools", "Yellowfin Media",
	];

	internal static readonly string[] Streets = BuildStreets();

	private static string[] BuildStreets() =>
	[
		"Elm Street", "Oak Avenue", "Maple Road", "Cedar Lane", "Pine Street", "Birch Way", "Willow Court",
		"Harbor Road", "Mill Lane", "Park Avenue", "River Road", "Hill Street", "Station Road", "Church Lane",
		"Bridge Street", "Garden Way", "Orchard Road", "Lake Drive", "Meadow Lane", "Spring Street",
	];

	internal static readonly string[] Cities = BuildCities();

	private static string[] BuildCities() =>
	[
		"Portland", "Austin", "Denver", "Leeds", "Bristol", "Lyon", "Porto", "Utrecht", "Ghent", "Turku",
		"Graz", "Bergen", "Malmo", "Cork", "Halifax", "Hobart", "Dunedin", "Kyoto", "Busan", "Tartu",
	];

	internal static readonly string[] Countries = BuildCountries();

	private static string[] BuildCountries() =>
	[
		"Canada", "Ireland", "Portugal", "Norway", "Finland", "Japan", "Chile", "Kenya", "Iceland", "Austria",
		"Belgium", "Denmark", "Estonia", "Ghana", "India", "Mexico", "Peru", "Spain", "Sweden", "Uruguay",
	];

	internal static readonly string[] Amounts = BuildAmounts();

	private static string[] BuildAmounts() =>
	[
		"$1,204.00", "$48.50", "$320.00", "$12.99", "$2,750.00", "$89.00", "$640.25", "$15.00", "$1,080.00", "$230.40",
		"$5.75", "$410.00", "$3,199.00", "$72.10", "$960.00", "$27.30", "$1,500.00", "$118.00", "$64.95", "$845.60",
	];

	internal static readonly string[] Statuses = BuildStatuses();

	private static string[] BuildStatuses() => ["Active", "Pending", "Paused"];

	internal static readonly string[] Passwords = BuildPasswords();

	private static string[] BuildPasswords() =>
	[
		"maple-4821", "river-7350", "cedar-1964", "amber-5032", "stone-8817", "cloud-2409", "otter-6173",
		"frost-3586", "lemon-9241", "quill-0758", "tiger-4426", "brick-1395", "ocean-7062", "plume-5814",
		"grove-2637", "spark-9180", "delta-3471", "maize-6209", "comet-8543", "flint-0926",
	];

	internal static readonly string[] Texts = BuildTexts();

	private static string[] BuildTexts() =>
	[
		"Review the draft before Friday", "Send the notes to the team", "Plan the next release",
		"Update the welcome page", "Fix the sign in on mobile", "Book a room for the review",
		"Write the guide for new users", "Check the numbers for March", "Move the old files to the archive",
		"Ask for feedback on the design", "Clean up the test data", "Share the plan with the board",
		"Order new parts for the lab", "Call back about the invoice", "Draft the summer schedule",
		"Test the import on a large file", "Tidy the shared folder", "Prepare the slides for Monday",
		"Read the support tickets", "Sort the backlog by priority",
	];

	private static readonly string[] Months = BuildMonths();

	private static string[] BuildMonths() => ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

	/// <summary>The kind an input's <c>type</c> names, or <see cref="MockupKind.None"/>.</summary>
	public static MockupKind OfType(string? type) => type switch
	{
		"email" => MockupKind.Email,
		"tel" => MockupKind.Phone,
		"number" => MockupKind.Number,
		"date" => MockupKind.Date,
		"password" => MockupKind.Password,
		"url" => MockupKind.Url,
		_ => MockupKind.None,
	};

	/// <summary>
	/// The kind the words of <paramref name="text"/> name, in English, or <see cref="MockupKind.None"/>. A word ends at a
	/// character that is not a letter or a digit and before a capital letter after a small one, so <c>e-mail</c>,
	/// <c>first_name</c> and <c>firstName</c> are read as <c>e mail</c>, <c>first name</c> and <c>first name</c>.
	/// </summary>
	public static MockupKind OfWords(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty)
		{
			return MockupKind.None;
		}

		var words = new StringBuilder(text.Length + 2).Append(' ');
		var previous = '\0';
		foreach (var c in text)
		{
			if (!char.IsLetterOrDigit(c))
			{
				if (words[^1] != ' ')
				{
					words.Append(' ');
				}
			}
			else
			{
				if (char.IsAsciiLetterUpper(c) && char.IsAsciiLetterLower(previous))
				{
					words.Append(' ');
				}

				words.Append(char.ToLowerInvariant(c));
			}

			previous = c;
		}

		if (words[^1] != ' ')
		{
			words.Append(' ');
		}

		var spaced = words.ToString();
		foreach (var (kind, names) in KindWords)
		{
			foreach (var name in names)
			{
				if (HasWord(spaced, name))
				{
					return kind;
				}
			}
		}

		return MockupKind.None;
	}

	/// <summary>Whether <paramref name="spaced"/>, words with a space before and after each, holds <paramref name="name"/> as whole words.</summary>
	private static bool HasWord(string spaced, string name)
	{
		var at = spaced.IndexOf(name, StringComparison.Ordinal);
		while (at >= 0)
		{
			if (spaced[at - 1] == ' ' && at + name.Length < spaced.Length && spaced[at + name.Length] == ' ')
			{
				return true;
			}

			at = spaced.IndexOf(name, at + 1, StringComparison.Ordinal);
		}

		return false;
	}

	/// <summary>The value of a field of a made-up row: of the kind its name gives, or the name and the row's number.</summary>
	public static string Field(ReadOnlySpan<char> field, int person, int seed)
	{
		var kind = OfWords(field);
		return kind == MockupKind.None ? Unknown(Caption(field), person) : Value(kind, person, seed);
	}

	/// <summary>The value of a field of no kind: <paramref name="label"/> and the person's number, as <c>Field 1</c>.</summary>
	public static string Unknown(string label, int person) =>
		$"{(label.Length == 0 ? "Field" : label)} {person.ToString(CultureInfo.InvariantCulture)}";

	/// <summary>A field's name as a label: its words with spaces between them, and its first letter capital.</summary>
	private static string Caption(ReadOnlySpan<char> field)
	{
		var caption = new StringBuilder(field.Length);
		foreach (var c in field)
		{
			caption.Append(c == '_' ? ' ' : c);
		}

		var text = caption.ToString().Trim();
		return text.Length == 0 ? text : char.ToUpperInvariant(text[0]) + text[1..];
	}

	/// <summary>The value of <paramref name="kind"/> for the made-up person <paramref name="person"/>, from 1, and the seed.</summary>
	public static string Value(MockupKind kind, int person, int seed)
	{
		var first = FirstNames[Index(person, seed, 7, 11, 0, FirstNames.Length)];
		var last = LastNames[Index(person, seed, 13, 3, 0, LastNames.Length)];
		var step = (int)kind;
		return kind switch
		{
			MockupKind.Name => $"{first} {last}",
			MockupKind.FirstName => first,
			MockupKind.LastName => last,
			MockupKind.UserName => UserName(first, last),
			MockupKind.Email => $"{first.ToLowerInvariant()}.{last.ToLowerInvariant()}@example.com",
			MockupKind.Phone => $"+1 555 01{Index(person, seed, 37, 53, 11, 100).ToString("D2", CultureInfo.InvariantCulture)}",
			MockupKind.Company => Companies[Index(person, seed, 7, 11, step, Companies.Length)],
			MockupKind.Address => $"{(1 + Index(person, seed, 29, 7, 11, 198)).ToString(CultureInfo.InvariantCulture)} {Streets[Index(person, seed, 7, 11, step, Streets.Length)]}",
			MockupKind.City => Cities[Index(person, seed, 7, 11, step, Cities.Length)],
			MockupKind.Country => Countries[Index(person, seed, 7, 11, step, Countries.Length)],
			MockupKind.Url => $"https://example.com/{UserName(first, last)}",
			MockupKind.Date => $"{Months[Index(person, seed, 5, 7, 2, Months.Length)]} {(1 + Index(person, seed, 11, 5, 13, 28)).ToString(CultureInfo.InvariantCulture)}, 2027",
			MockupKind.Number => (1 + Index(person, seed, 17, 23, 41, 99)).ToString(CultureInfo.InvariantCulture),
			MockupKind.Amount => Amounts[Index(person, seed, 7, 11, step, Amounts.Length)],
			MockupKind.Status => Statuses[Index(person, seed, 1, 2, 0, Statuses.Length)],
			MockupKind.Password => Passwords[Index(person, seed, 7, 11, step, Passwords.Length)],
			MockupKind.Text => Texts[Index(person, seed, 7, 11, step, Texts.Length)],
			_ => Unknown("", person),
		};
	}

	private static string UserName(string first, string last) => first.ToLowerInvariant() + char.ToLowerInvariant(last[0]);

	/// <summary>
	/// An index into a table of <paramref name="length"/>: a step for each person and one for each seed past the first,
	/// from <paramref name="offset"/>. Person 1 with the seed 1 takes the first first name and the first last name.
	/// </summary>
	private static int Index(int person, int seed, int byPerson, int bySeed, int offset, int length) =>
		((((person - 1) % length * byPerson) + ((seed - 1) % length * bySeed) + offset) % length + length) % length;
}
