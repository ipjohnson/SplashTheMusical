using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// What the annotations of a git graph's branch, commit, merge or cherry-pick say, for the enhanced layout. One that
/// <see cref="GitAnnotations.Check"/> refuses is left out, also in a document that no source was parsed into.
/// </summary>
internal sealed class GitDetails
{
	/// <summary>What a branch is for.</summary>
	public string? About { get; private set; }

	public GitMoment? Date { get; private set; }

	public List<FrameNote> Notes { get; } = [];

	/// <summary>Adds what the annotations above a statement say.</summary>
	public void Read(IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		foreach (var annotation in annotations)
		{
			if (annotation.Ignored || annotation.Value is not { } value || string.IsNullOrWhiteSpace(value))
			{
				continue;
			}

			switch (annotation.Word)
			{
				case "about":
					About = value;
					break;
				case "date" when GitAnnotations.Date(value) is { } time:
					Date = new GitMoment(time, value.Contains(':', StringComparison.Ordinal));
					break;
				case "note":
					Notes.Add(FrameNote.Of(value));
					break;
				default:
					break;
			}
		}
	}

	/// <summary>Reads the <c>@about</c> above the keyword line, which is about the main branch. A <c>@note</c> there is about the whole graph.</summary>
	public void ReadAbout(IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		foreach (var annotation in annotations)
		{
			if (annotation is { Word: "about", Ignored: false, Value: { } value } && !string.IsNullOrWhiteSpace(value))
			{
				About = value;
			}
		}
	}
}

/// <summary>A <c>@date</c>.</summary>
internal sealed class GitMoment(double time, bool hasTime)
{
	private static readonly string[] _months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];

	/// <summary>The milliseconds from 1970, to the start of the day for a date without a time.</summary>
	public double Time { get; } = time;

	public bool HasTime { get; } = hasTime;

	public double Year => JsDate.Year(Time);

	/// <summary>The date as a reader sees it, such as <c>Feb 9</c>, <c>Feb 9, 2027</c> or <c>Feb 9, 14:30</c>.</summary>
	public string Words(bool withYear)
	{
		var day = $"{_months[(int)JsDate.Month(Time)]} {JsNumber.ToString(JsDate.Date(Time))}";
		var year = withYear ? $", {JsNumber.ToString(Year)}" : "";
		var clock = HasTime ? $", {TwoDigits(JsDate.Hours(Time))}:{TwoDigits(JsDate.Minutes(Time))}" : "";
		return day + year + clock;
	}

	private static string TwoDigits(double number) => (number < 10 ? "0" : "") + JsNumber.ToString(number);

	/// <summary>The time between two dates in its largest unit, such as <c>23 days</c> or <c>5 hours</c>. Days are those of the calendar.</summary>
	public static string Between(double from, double to)
	{
		const double Hour = 3_600_000;
		const double Minute = 60_000;
		var (count, name) = (to - from) switch
		{
			>= JsDate.MsPerDay => (JsDate.Day(to) - JsDate.Day(from), "day"),
			>= Hour and var time => (Math.Floor((time / Hour) + 0.5), "hour"),
			var time => (Math.Floor((time / Minute) + 0.5), "minute"),
		};
		return $"{JsNumber.ToString(count)} {name}{(count == 1 ? "" : "s")}";
	}
}
