using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>
/// Writes a <see cref="GanttDocument"/> as <c>gantt.jison</c> reads it: the settings first, one statement each, then
/// the accessibility statements, then the sections, tasks and <c>click</c> statements in order, each on its own line
/// indented two spaces. A task is written as <c>name:data</c>, and a <c>click</c> as
/// <c>click ids call callback(arguments) href "url"</c>. The annotations of a statement stand above it.
/// </summary>
/// <remarks>
/// The grammar has no quotes, and a value can read as something else where it is written: a name that starts with a
/// keyword such as <c>section</c> or <c>call</c>, text with a <c>%</c> that starts a comment, data with a <c>#</c> or
/// <c>;</c> outside an entity code, which ends it, or space at the start of a value the lexer skips. The writer reads
/// its text back with <see cref="GanttParser"/> and refuses a document whose text reads as another one.
/// </remarks>
internal static class GanttWriter
{
	public static void Write(GanttDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var start = output.Length;
		output.Append("gantt\n");
		Setting(output, "title", document.DiagramTitle);
		Setting(output, "dateFormat", document.DateFormat);
		Setting(output, "axisFormat", document.AxisFormat);
		Setting(output, "tickInterval", document.TickInterval);
		Setting(output, "todayMarker", document.TodayMarker);
		if (document.InclusiveEndDates)
		{
			output.Append("  inclusiveEndDates\n");
		}

		if (document.Weekday is { } weekday)
		{
			output.Append("  weekday ").Append(DayName(weekday)).Append('\n');
		}

		if (document.WeekendStart is { } weekend)
		{
			if (weekend is not (DayOfWeek.Friday or DayOfWeek.Saturday))
			{
				throw new ArgumentException($"A weekend starts on Friday or Saturday, not {weekend}.", nameof(document));
			}

			output.Append("  weekend ").Append(DayName(weekend)).Append('\n');
		}

		foreach (var excludes in document.Excludes)
		{
			Setting(output, "excludes", excludes);
		}

		foreach (var includes in document.Includes)
		{
			Setting(output, "includes", includes);
		}

		PreambleWriter.WriteAccessibility(output, document, "  ");
		foreach (var statement in document.Statements)
		{
			WriteStatement(statement, output);
		}

		Check(document, output.ToString(start, output.Length - start));
	}

	private static void Setting(StringBuilder output, string keyword, string? value)
	{
		if (value is not null)
		{
			output.Append("  ").Append(keyword).Append(' ').Append(value).Append('\n');
		}
	}

	private static void WriteStatement(GanttStatement statement, StringBuilder output)
	{
		if (statement is not null)
		{
			AnnotationWriter.Write(output, statement.Annotations, "  ");
		}

		output.Append("  ");
		switch (statement)
		{
			case GanttSection section:
				output.Append("section ").Append(section.Name);
				break;
			case GanttTask task:
				output.Append(task.Name).Append(':').Append(task.Data);
				break;
			case GanttClick click:
				output.Append("click ").Append(click.Ids);
				if (click.Callback is { } callback)
				{
					output.Append(" call ").Append(callback).Append('(').Append(click.CallbackArguments).Append(')');
				}

				if (click.Href is { } href)
				{
					output.Append(" href \"").Append(href).Append('"');
				}

				break;
			default:
				throw new ArgumentException($"A gantt chart holds sections, tasks and click statements, not {statement?.GetType().Name}.", nameof(statement));
		}

		output.Append('\n');
	}

	private static string DayName(DayOfWeek day) => day switch
	{
		DayOfWeek.Monday => "monday",
		DayOfWeek.Tuesday => "tuesday",
		DayOfWeek.Wednesday => "wednesday",
		DayOfWeek.Thursday => "thursday",
		DayOfWeek.Friday => "friday",
		DayOfWeek.Saturday => "saturday",
		DayOfWeek.Sunday => "sunday",
		_ => throw new ArgumentOutOfRangeException(nameof(day), day, null),
	};

	/// <summary>Reads <paramref name="text"/> back and throws when it is not <paramref name="document"/>.</summary>
	private static void Check(GanttDocument document, string text)
	{
		var context = new DiagramParseContext("gantt", 0, ResourceLimits.Unlimited, []);
		var read = GanttParser.Parse(text, context);
		if (read is null)
		{
			var error = "";
			foreach (var diagnostic in context.Diagnostics)
			{
				if (diagnostic.Severity == DiagnosticSeverity.Error)
				{
					error = diagnostic.Message;
					break;
				}
			}

			throw new ArgumentException($"The gantt chart's text does not parse: {error}", nameof(document));
		}

		if (Difference(document, read) is { } difference)
		{
			throw new ArgumentException($"The gantt chart cannot be written so that it reads back as itself: {difference}.", nameof(document));
		}
	}

	/// <summary>The first value that <paramref name="read"/> has otherwise than <paramref name="document"/>, or <c>null</c>.</summary>
	private static string? Difference(GanttDocument document, GanttDocument read)
	{
		if (!Same(document.DiagramTitle, read.DiagramTitle))
		{
			return $"the title {document.DiagramTitle} reads as {read.DiagramTitle}";
		}

		if (!Same(document.DateFormat, read.DateFormat) || !Same(document.AxisFormat, read.AxisFormat)
			|| !Same(document.TickInterval, read.TickInterval) || !Same(document.TodayMarker, read.TodayMarker))
		{
			return "a setting reads as another value";
		}

		if (!Same(document.AccessibilityTitle, read.AccessibilityTitle) || !Same(document.AccessibilityDescription, read.AccessibilityDescription))
		{
			return "the accessibility text reads as other text";
		}

		if (!Same(document.Excludes, read.Excludes) || !Same(document.Includes, read.Includes))
		{
			return "an excludes or includes statement reads as another";
		}

		if (document.Statements.Count != read.Statements.Count)
		{
			return $"its {document.Statements.Count} statements read as {read.Statements.Count}";
		}

		for (var i = 0; i < document.Statements.Count; i++)
		{
			var left = document.Statements[i];
			var right = read.Statements[i];
			var same = false;
			if (left is GanttSection sectionA && right is GanttSection sectionB)
			{
				same = sectionA.Name == sectionB.Name;
			}
			else if (left is GanttTask taskA && right is GanttTask taskB)
			{
				same = taskA.Name == taskB.Name && taskA.Data == taskB.Data;
			}
			else if (left is GanttClick clickA && right is GanttClick clickB)
			{
				same = clickA.Ids == clickB.Ids && clickA.Callback == clickB.Callback && clickA.CallbackArguments == clickB.CallbackArguments && clickA.Href == clickB.Href;
			}

			if (!same)
			{
				return $"statement {i + 1} reads as another";
			}

			if (!Same(left.Annotations, right.Annotations))
			{
				return $"the annotations of statement {i + 1} read as others";
			}
		}

		return null;
	}

	private static bool Same(string? a, string? b) => string.Equals(a, b, StringComparison.Ordinal);

	private static bool Same(IReadOnlyList<MermaidAnnotation> a, IReadOnlyList<MermaidAnnotation> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}

		for (var i = 0; i < a.Count; i++)
		{
			if (a[i].Word != b[i].Word || !Same(a[i].Value, b[i].Value))
			{
				return false;
			}
		}

		return true;
	}

	private static bool Same(List<string> a, List<string> b)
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
