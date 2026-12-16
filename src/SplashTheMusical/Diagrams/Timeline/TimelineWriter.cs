using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// Writes a <see cref="TimelineDocument"/> as <c>timeline.jison</c> reads it: the header, the accessibility
/// statements, the title, the periods before the first section, then each section and its periods, one statement per
/// line. A period is written with its events after it on its line, as <c>period: event: event</c>, so a period that
/// ends in a space, as one before <c>2002 : event</c> does, is written as <c>2002 : event</c> again.
/// </summary>
/// <remarks>
/// The grammar has no quotes, and a value can read as something else where it is written: a period that starts with a
/// keyword such as <c>section</c> or <c>title</c>, or holds a <c>:</c>, a <c>#</c> outside an entity code or a line
/// break, an event that ends in a <c>:</c> or holds a <c>:</c> before a space, text with a <c>%</c> that starts a
/// comment, or space at the start of a period, which the lexer skips. The writer reads its text back with
/// <see cref="TimelineParser"/> and refuses a document whose text reads as another one.
/// </remarks>
internal static class TimelineWriter
{
	private const string Indent = "    ";

	public static void Write(TimelineDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var start = output.Length;
		output.Append(document.Direction switch
		{
			null => "timeline\n",
			TimelineDirection.LeftToRight => "timeline LR\n",
			TimelineDirection.TopDown => "timeline TD\n",
			_ => throw new ArgumentException($"A timeline has no direction {document.Direction}.", nameof(document)),
		});
		PreambleWriter.WriteAccessibility(output, document, Indent);
		if (document.DiagramTitle is { } title)
		{
			output.Append(Indent).Append("title ").Append(title).Append('\n');
		}

		foreach (var period in document.Periods)
		{
			WritePeriod(period, Indent, output);
		}

		foreach (var section in document.Sections)
		{
			output.Append(Indent).Append("section ").Append(section.Text).Append('\n');
			foreach (var period in section.Periods)
			{
				WritePeriod(period, Indent + Indent, output);
			}
		}

		Check(document, output.ToString(start, output.Length - start));
	}

	private static void WritePeriod(TimelinePeriod period, string indent, StringBuilder output)
	{
		output.Append(indent).Append(period.Text);
		foreach (var text in period.Events)
		{
			output.Append(": ").Append(text);
		}

		output.Append('\n');
	}

	/// <summary>Reads <paramref name="text"/> back and throws when it is not <paramref name="document"/>.</summary>
	private static void Check(TimelineDocument document, string text)
	{
		var context = new DiagramParseContext("timeline", 0, ResourceLimits.Unlimited, []);
		var read = TimelineParser.Parse(text, context);
		if (read is null)
		{
			var error = context.Diagnostics.Count > 0 ? context.Diagnostics[0].Message : "";
			throw new ArgumentException($"The timeline's text does not parse: {error}", nameof(document));
		}

		if (Difference(document, read) is { } difference)
		{
			throw new ArgumentException($"The timeline cannot be written so that it reads back as itself: {difference}.", nameof(document));
		}
	}

	/// <summary>The first value that <paramref name="read"/> has otherwise than <paramref name="document"/>, or <c>null</c>.</summary>
	private static string? Difference(TimelineDocument document, TimelineDocument read)
	{
		if (!Same(document.DiagramTitle, read.DiagramTitle))
		{
			return $"the title {document.DiagramTitle} reads as {read.DiagramTitle}";
		}

		if (!Same(document.AccessibilityTitle, read.AccessibilityTitle) || !Same(document.AccessibilityDescription, read.AccessibilityDescription))
		{
			return "the accessibility text reads as other text";
		}

		if (Difference(document.Periods, read.Periods) is { } periods)
		{
			return periods;
		}

		if (document.Sections.Count != read.Sections.Count)
		{
			return $"its {document.Sections.Count} sections read as {read.Sections.Count}";
		}

		for (var i = 0; i < document.Sections.Count; i++)
		{
			if (!Same(document.Sections[i].Text, read.Sections[i].Text))
			{
				return $"the section {document.Sections[i].Text} reads as {read.Sections[i].Text}";
			}

			if (Difference(document.Sections[i].Periods, read.Sections[i].Periods) is { } sectionPeriods)
			{
				return sectionPeriods;
			}
		}

		return null;
	}

	private static string? Difference(List<TimelinePeriod> periods, List<TimelinePeriod> read)
	{
		if (periods.Count != read.Count)
		{
			return $"its {periods.Count} periods read as {read.Count}";
		}

		for (var i = 0; i < periods.Count; i++)
		{
			if (!Same(periods[i].Text, read[i].Text))
			{
				return $"the period {periods[i].Text} reads as {read[i].Text}";
			}

			if (!SameEvents(periods[i].Events, read[i].Events))
			{
				return $"the events of the period {periods[i].Text} read as other events";
			}
		}

		return null;
	}

	private static bool Same(string? a, string? b) => string.Equals(a, b, StringComparison.Ordinal);

	private static bool SameEvents(List<string> a, List<string> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}

		for (var i = 0; i < a.Count; i++)
		{
			if (!Same(a[i], b[i]))
			{
				return false;
			}
		}

		return true;
	}
}
