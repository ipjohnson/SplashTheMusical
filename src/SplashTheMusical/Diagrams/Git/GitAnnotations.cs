using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The annotations of a git graph, which <c>docs/enhanced-diagrams.md</c> gives: the words it takes, the values they
/// hold, and the check of them.
/// </summary>
internal static class GitAnnotations
{
	private const int Commit = AnnotationWords.FirstStatement;
	private const int Branch = AnnotationWords.FirstStatement + 1;
	private const int Merge = AnnotationWords.FirstStatement + 2;
	private const int Checkout = AnnotationWords.FirstStatement + 3;
	private const int CherryPick = AnnotationWords.FirstStatement + 4;

	// A write moves an annotation above a setting, such as title, to above the keyword line, so @about says the same at both.
	private const int MainBranch = (1 << AnnotationWords.Diagram) | (1 << AnnotationWords.Setting);

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"A git graph",
		["a commit", "a branch", "a merge", "a checkout", "a cherry-pick"],
		[
			new AnnotationWord("about", AnnotationValue.Some, "a text", MainBranch | (1 << Branch)),
			new AnnotationWord("date", AnnotationValue.Some, "a date as YYYY-MM-DD, with a time as HH:mm after it or without", (1 << Commit) | (1 << Merge) | (1 << CherryPick)),
		]);

	/// <summary>The place of an annotation above the statement that starts with a token of <paramref name="kind"/>.</summary>
	public static int PlaceOf(GitTokenKind kind) => kind switch
	{
		GitTokenKind.Commit => Commit,
		GitTokenKind.Branch => Branch,
		GitTokenKind.Merge => Merge,
		GitTokenKind.Checkout or GitTokenKind.Switch => Checkout,
		GitTokenKind.CherryPick => CherryPick,
		_ => AnnotationWords.Setting,
	};

	/// <summary>Adds a warning for each <c>@date</c> that is no date.</summary>
	public static void Check(GitDocument document, DiagramParseContext context)
	{
		foreach (var statement in document.Statements)
		{
			for (var i = 0; i < statement.Annotations.Count; i++)
			{
				var annotation = statement.Annotations[i];
				if (annotation is { Word: "date", Ignored: false, Value: { } value } && Date(value) is null)
				{
					AnnotationReader.RefuseValue(context, Words, annotation);
				}
			}
		}
	}

	/// <summary>
	/// The milliseconds from 1970 to a <c>@date</c>, <c>YYYY-MM-DD</c> or <c>YYYY-MM-DD HH:mm</c>, or <c>null</c> when
	/// <paramref name="value"/> is none or names a day or a time that does not exist.
	/// </summary>
	public static double? Date(ReadOnlySpan<char> value)
	{
		const int DayLength = 10;
		const int TimeLength = 16;
		if (value.Length is not (DayLength or TimeLength)
			|| value[4] != '-'
			|| value[7] != '-'
			|| Number(value[..4]) is not { } year
			|| Number(value[5..7]) is not (>= 1 and <= 12 and var month)
			|| Number(value[8..DayLength]) is not (>= 1 and var day))
		{
			return null;
		}

		// A day after the month's last one is a day of the next month.
		var date = JsDate.MakeDate(JsDate.MakeDay(year, month - 1, day), 0);
		if ((int)JsDate.Date(date) != day)
		{
			return null;
		}

		if (value.Length == DayLength)
		{
			return date;
		}

		return value[DayLength] == ' '
			&& value[13] == ':'
			&& Number(value[11..13]) is <= 23 and var hours
			&& Number(value[14..]) is <= 59 and var minutes
			? date + JsDate.MakeTime(hours, minutes, 0, 0)
			: null;
	}

	/// <summary>The number of <paramref name="digits"/>, or <c>null</c> when one is no digit.</summary>
	private static int? Number(ReadOnlySpan<char> digits)
	{
		var number = 0;
		foreach (var digit in digits)
		{
			if (!char.IsAsciiDigit(digit))
			{
				return null;
			}

			number = (number * 10) + (digit - '0');
		}

		return number;
	}
}
