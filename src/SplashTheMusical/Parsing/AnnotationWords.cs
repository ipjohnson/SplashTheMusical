using System.Globalization;
using System.Numerics;
using System.Text;

namespace SplashTheMusical.Parsing;

/// <summary>How much of its line a word of an annotation takes for its value.</summary>
internal enum AnnotationForm : byte
{
	/// <summary>The rest of the line. A word STM does not know has this form.</summary>
	Text,

	/// <summary>The text up to the next annotation on the line.</summary>
	Short,
}

/// <summary>What <see cref="AnnotationReader"/> checks of a word's value. A type checks more of its own words itself.</summary>
internal enum AnnotationValue : byte
{
	/// <summary>The word has no value.</summary>
	None,

	/// <summary>A value or none, for a word whose type does not read it yet.</summary>
	Unchecked,

	/// <summary>Any value, which may not be missing.</summary>
	Some,

	/// <summary>A number from 0 to 100 and <c>%</c>.</summary>
	Percentage,

	/// <summary>A number and a unit of time, as <see cref="AnnotationWords.Duration"/> reads it.</summary>
	Duration,
}

/// <summary>A word a diagram type takes.</summary>
/// <param name="name">The word, without its <c>@</c>.</param>
/// <param name="value">What its value is held to.</param>
/// <param name="takes">Its value in words, such as <c>a name</c>, for a warning.</param>
/// <param name="places">The places it may stand at, a bit <c>1 &lt;&lt; place</c> for each.</param>
/// <param name="repeats">Whether it may be given more than once at one place.</param>
internal sealed class AnnotationWord(string name, AnnotationValue value, string takes, int places, bool repeats = false)
{
	public string Name { get; } = name;

	public AnnotationValue Value { get; } = value;

	public string Takes { get; } = takes;

	public int Places { get; } = places;

	public bool Repeats { get; } = repeats;

	/// <summary>Whether the word is about the whole diagram wherever it stands, as <c>@subtitle</c> is.</summary>
	public bool OfDiagram => Places == 1 << AnnotationWords.Diagram;

	public bool StandsAt(int place) => (Places & (1 << place)) != 0;
}

/// <summary>
/// The words one diagram type takes, with the places they stand at. <see cref="Diagram"/> and <see cref="Setting"/> are
/// places of every type, and a type numbers its statements from <see cref="FirstStatement"/>.
/// </summary>
internal sealed class AnnotationWords
{
	/// <summary>Above the keyword line.</summary>
	public const int Diagram = 0;

	/// <summary>Above a statement that sets something of the whole diagram, such as <c>title</c>, and has no model element.</summary>
	public const int Setting = 1;

	public const int FirstStatement = 2;

	private readonly string _subject;
	private readonly string[] _places;
	private readonly AnnotationWord[] _words;

	/// <param name="subject">The type as a warning names it, such as <c>A gantt chart</c>.</param>
	/// <param name="statements">The type's statements as a warning names them, such as <c>a task</c>, from <see cref="FirstStatement"/> on.</param>
	/// <param name="own">The type's own words. The words of every type come after them.</param>
	public AnnotationWords(string subject, string[] statements, AnnotationWord[] own)
	{
		_subject = subject;
		_places = ["the keyword line", "a setting of the diagram", .. statements];
		var everywhere = (1 << _places.Length) - 1;
		const int Whole = 1 << Diagram;
		_words =
		[
			.. own,
			new AnnotationWord("title", AnnotationValue.Some, "a text", Whole),
			new AnnotationWord("subtitle", AnnotationValue.Some, "a text", Whole),
			new AnnotationWord("source", AnnotationValue.Some, "a text", Whole, repeats: true),
			new AnnotationWord("leftout", AnnotationValue.Some, "a text", Whole, repeats: true),
			new AnnotationWord("look", AnnotationValue.Some, "the name of a look", Whole),
			new AnnotationWord("note", AnnotationValue.Some, "a text", everywhere, repeats: true),
		];
	}

	private AnnotationWords(string subject, AnnotationWord[] words)
	{
		_subject = subject;
		_places = ["the keyword line", "a setting of the diagram"];
		_words = words;
		IgnoresOthers = true;
	}

	/// <summary>The words of a figure, which has lines of its own for what the other words say.</summary>
	public static AnnotationWords LookAlone { get; } = BuildLookAlone();

	private static AnnotationWords BuildLookAlone() => new("A figure", [new AnnotationWord("look", AnnotationValue.Some, "the name of a look", 1 << Diagram)]);

	/// <summary>
	/// <c>@focus</c>, which says that the diagram's title is about the part under it, for the own words of a type that
	/// draws <see cref="Rendering.PartStrength"/>.
	/// </summary>
	/// <param name="places">The places of the statements that draw a part.</param>
	public static AnnotationWord Focus(int places) => new("focus", AnnotationValue.None, "", places);

	/// <summary>Whether a comment with another word is a plain comment, which gets no warning.</summary>
	public bool IgnoresOthers { get; }

	public AnnotationWord? Find(ReadOnlySpan<char> name)
	{
		foreach (var word in _words)
		{
			if (name.SequenceEqual(word.Name))
			{
				return word;
			}
		}

		return null;
	}

	/// <summary>
	/// The form of a word, which is the same in every type, so a word that stands in the wrong type still ends where its
	/// author ended it.
	/// </summary>
	public static AnnotationForm FormOf(ReadOnlySpan<char> word) => word switch
	{
		"look" or "view" or "owner" or "progress" or "planned" or "asof" or "took" or "fail" or "retry" or "ok" or "rows" or "date" or "focus" => AnnotationForm.Short,
		_ => AnnotationForm.Text,
	};

	/// <summary>Whether <c>@</c>, letters from <c>a</c> to <c>z</c> and then space or the end stand at <paramref name="at"/>.</summary>
	public static bool IsWordAt(ReadOnlySpan<char> line, int at)
	{
		if (at >= line.Length || line[at] != '@')
		{
			return false;
		}

		var end = WordEnd(line, at + 1);
		return end > at + 1 && (end == line.Length || PreambleParser.IsSpace(line[end]));
	}

	/// <summary>The end of the letters from <c>a</c> to <c>z</c> at <paramref name="at"/>.</summary>
	public static int WordEnd(ReadOnlySpan<char> line, int at)
	{
		while (at < line.Length && char.IsAsciiLetterLower(line[at]))
		{
			at++;
		}

		return at;
	}

	/// <summary>The next annotation of <paramref name="line"/> from <paramref name="from"/> on, after a space or at the start, or its end.</summary>
	public static int NextWord(ReadOnlySpan<char> line, int from)
	{
		for (var i = from; i < line.Length; i++)
		{
			if (line[i] == '@' && (i == 0 || PreambleParser.IsSpace(line[i - 1])) && IsWordAt(line, i))
			{
				return i;
			}
		}

		return line.Length;
	}

	public string Unknown(string word)
	{
		var message = new StringBuilder();
		_ = message.Append(_subject).Append(" has no word '@").Append(word).Append("'.");
		if (Closest(word) is { } closest)
		{
			_ = message.Append(" Did you mean '@").Append(closest).Append("'?");
		}

		_ = message.Append(" Its words are ");
		for (var i = 0; i < _words.Length; i++)
		{
			_ = message.Append(i == 0 ? "@" : i == _words.Length - 1 ? " and @" : ", @").Append(_words[i].Name);
		}

		return message.Append('.').ToString();
	}

	public string Misplaced(AnnotationWord word, int place)
	{
		var message = new StringBuilder();
		_ = message.Append("'@").Append(word.Name).Append("' stands above ");
		var count = BitOperations.PopCount((uint)word.Places);
		var named = 0;
		for (var i = 0; i < _places.Length; i++)
		{
			if (word.StandsAt(i))
			{
				_ = message.Append(named == 0 ? "" : named == count - 1 ? " or " : ", ").Append(_places[i]);
				named++;
			}
		}

		return message.Append(", not above ").Append(_places[place]).Append('.').ToString();
	}

	public string Unkept(AnnotationWord word) => $"{_subject} does not keep '@{word.Name}' above a statement yet, so a write leaves it out.";

	/// <summary>Why <paramref name="value"/> is not one that <paramref name="word"/> takes, or <c>null</c>.</summary>
	public static string? ValueProblem(AnnotationWord word, string? value) => word.Value switch
	{
		AnnotationValue.None => value is null ? null : $"'@{word.Name}' takes no value, and '{value}' is one.",
		AnnotationValue.Unchecked => null,
		_ when value is null => $"'@{word.Name}' takes {word.Takes}, and none is given.",
		AnnotationValue.Percentage when Percentage(value) is null => Unreadable(word, value),
		AnnotationValue.Duration when Duration(value) is null => Unreadable(word, value),
		_ => null,
	};

	public static string Unreadable(AnnotationWord word, string value) => $"'@{word.Name}' takes {word.Takes}, and '{value}' is none.";

	/// <summary>The number of a percentage from <c>0%</c> to <c>100%</c>, such as <c>12.5%</c>, or <c>null</c>.</summary>
	public static double? Percentage(string value)
	{
		if (value.Length < 2 || value[^1] != '%')
		{
			return null;
		}

		return Number(value.AsSpan(0, value.Length - 1)) is { } percent && percent <= 100 ? percent : null;
	}

	/// <summary>
	/// The milliseconds of a number with <c>ms</c>, <c>s</c>, <c>min</c>, <c>h</c> or <c>d</c> after it, such as
	/// <c>24 ms</c> or <c>1.5s</c>, or <c>null</c>.
	/// </summary>
	public static double? Duration(string value)
	{
		ArgumentNullException.ThrowIfNull(value);
		var end = value.Length;
		while (end > 0 && char.IsAsciiLetterLower(value[end - 1]))
		{
			end--;
		}

		double? unit = value.AsSpan(end) switch
		{
			"ms" => 1,
			"s" => 1000,
			"min" => 60_000,
			"h" => 3_600_000,
			"d" => 86_400_000,
			_ => null,
		};
		while (end > 0 && PreambleParser.IsSpace(value[end - 1]))
		{
			end--;
		}

		return unit is { } size && Number(value.AsSpan(0, end)) is { } number && double.IsFinite(number * size) ? number * size : null;
	}

	/// <summary>A number in digits, with a point and more digits after them or without, or <c>null</c>.</summary>
	private static double? Number(ReadOnlySpan<char> number)
	{
		var points = 0;
		for (var i = 0; i < number.Length; i++)
		{
			if (number[i] == '.' && i > 0 && i < number.Length - 1)
			{
				points++;
			}
			else if (!char.IsAsciiDigit(number[i]))
			{
				return null;
			}
		}

		return points < 2 && double.TryParse(number, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var read) ? read : null;
	}

	/// <summary>The type's word that <paramref name="word"/> most likely stands for, one wrong letter in three at most, or <c>null</c>.</summary>
	private string? Closest(string word)
	{
		string? closest = null;
		var fewest = Math.Max(1, word.Length / 3) + 1;
		foreach (var candidate in _words)
		{
			if (Math.Abs(candidate.Name.Length - word.Length) < fewest && Edits(word, candidate.Name) is var edits && edits < fewest)
			{
				closest = candidate.Name;
				fewest = edits;
			}
		}

		return closest;
	}

	/// <summary>The letters to add, drop, change or swap with the next one to make <paramref name="b"/> of <paramref name="a"/>.</summary>
	private static int Edits(string a, string b)
	{
		var before = new int[b.Length + 1];
		var last = new int[b.Length + 1];
		var row = new int[b.Length + 1];
		for (var j = 0; j <= b.Length; j++)
		{
			last[j] = j;
		}

		for (var i = 1; i <= a.Length; i++)
		{
			row[0] = i;
			for (var j = 1; j <= b.Length; j++)
			{
				var change = last[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1);
				row[j] = Math.Min(change, Math.Min(last[j], row[j - 1]) + 1);
				if (i > 1 && j > 1 && a[i - 1] == b[j - 2] && a[i - 2] == b[j - 1])
				{
					row[j] = Math.Min(row[j], before[j - 2] + 1);
				}
			}

			var free = before;
			before = last;
			last = row;
			row = free;
		}

		return last[b.Length];
	}
}
