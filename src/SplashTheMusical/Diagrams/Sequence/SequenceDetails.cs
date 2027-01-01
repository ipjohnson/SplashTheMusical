using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// What the annotations above a message say, which <c>docs/enhanced-diagrams.md</c> gives: how long it took, what its
/// sender waited for and how it went. An annotation that the parse refused says nothing.
/// </summary>
internal sealed class SequenceDetails
{
	private SequenceDetails()
	{
	}

	/// <summary>How long the message took, in milliseconds.</summary>
	public double? Took { get; private set; }

	/// <summary>The time as the source writes it, with a space before its unit, such as <c>24 ms</c>.</summary>
	public string? TookText { get; private set; }

	/// <summary>What the sender waited for before it sent the message.</summary>
	public string? Wait { get; private set; }

	public bool Failed { get; private set; }

	public bool Retried { get; private set; }

	public bool Worked { get; private set; }

	/// <summary>The number of signs that tell how the message went.</summary>
	public int Signs => (Retried ? 1 : 0) + (Failed || Worked ? 1 : 0);

	/// <summary>The details of a message, or <c>null</c> for one without an annotation.</summary>
	public static SequenceDetails? Of(IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		if (annotations.Count == 0)
		{
			return null;
		}

		var details = new SequenceDetails();
		foreach (var annotation in annotations)
		{
			if (annotation.Ignored)
			{
				continue;
			}

			switch (annotation.Word)
			{
				case "took":
					if (annotation.Value is { } value && AnnotationWords.Duration(value) is { } took)
					{
						details.Took = took;
						details.TookText = Spaced(value);
					}

					break;
				case "wait":
					details.Wait = annotation.Value;
					break;
				case "fail":
					details.Failed = true;
					break;
				case "retry":
					details.Retried = true;
					break;
				case "ok":
					details.Worked = true;
					break;
				default:
					break;
			}
		}

		return details;
	}

	/// <summary>The last value of <paramref name="word"/> that the parse did not refuse, or <c>null</c>.</summary>
	public static string? ValueOf(IReadOnlyList<MermaidAnnotation> annotations, string word)
	{
		ArgumentNullException.ThrowIfNull(annotations);
		string? value = null;
		foreach (var annotation in annotations)
		{
			if (!annotation.Ignored && annotation.Word == word)
			{
				value = annotation.Value;
			}
		}

		return value;
	}

	/// <summary>
	/// A sum of times in milliseconds as a text: in <c>ms</c> or <c>s</c> with three digits that count, and from a minute on
	/// in its largest unit and the one under it, such as <c>2 min 5 s</c>.
	/// </summary>
	public static string TimeText(double milliseconds)
	{
		if (Digits(milliseconds) < 1000)
		{
			return JsNumber.ToString(Digits(milliseconds)) + " ms";
		}

		if (Digits(milliseconds / 1000) < 60)
		{
			return JsNumber.ToString(Digits(milliseconds / 1000)) + " s";
		}

		var seconds = Math.Round(milliseconds / 1000, MidpointRounding.AwayFromZero);
		if (seconds < 3600)
		{
			return Two(seconds, 60, "min", "s");
		}

		var minutes = Math.Round(seconds / 60, MidpointRounding.AwayFromZero);
		return minutes < 1440 ? Two(minutes, 60, "h", "min") : Two(Math.Round(minutes / 60, MidpointRounding.AwayFromZero), 24, "d", "h");
	}

	private static string Two(double count, double size, string unit, string under)
	{
		var whole = Math.Floor(count / size);
		var rest = count - (whole * size);
		var text = string.Concat(JsNumber.ToString(whole), " ", unit);
		return rest == 0 ? text : string.Concat(text, " ", JsNumber.ToString(rest), " ", under);
	}

	/// <summary>The number with three digits that count, or more for one over 999.</summary>
	private static double Digits(double value)
	{
		var scale = value < 10 ? 100.0 : value < 100 ? 10 : 1;
		return Math.Round(value * scale, MidpointRounding.AwayFromZero) / scale;
	}

	private static string Spaced(string value)
	{
		var unit = value.Length;
		while (unit > 0 && char.IsAsciiLetterLower(value[unit - 1]))
		{
			unit--;
		}

		return string.Concat(value.AsSpan(0, unit).TrimEnd(), " ", value.AsSpan(unit));
	}
}
