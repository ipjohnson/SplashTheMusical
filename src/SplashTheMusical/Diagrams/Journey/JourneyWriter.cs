using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// Writes a <see cref="JourneyDocument"/> as <c>journey.jison</c> reads it: <c>journey</c>, the title, the
/// accessibility statements, then the sections and tasks in order, each on its own line indented four spaces. A task
/// is written as <c>name: score</c>, with <c>: people</c> after it, separated by <c>, </c>, when it has people. The
/// annotations of a statement stand above it.
/// </summary>
/// <remarks>
/// The grammar has no quotes, and a value can read as something else where it is written: a name that starts with a
/// keyword such as <c>section</c> or <c>title</c>, text with a <c>%%</c> that starts a comment, a <c>#</c> or <c>;</c>
/// outside an entity code, which ends it, a <c>:</c> in a name or a score, a <c>,</c> in a person, or space at the
/// start or end of a value the db trims. The writer reads its text back with <see cref="JourneyParser"/> and refuses a
/// document whose text reads as another one.
/// </remarks>
internal static class JourneyWriter
{
	private const string Indent = "    ";

	public static void Write(JourneyDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var start = output.Length;
		output.Append("journey\n");
		if (document.DiagramTitle is { } title)
		{
			output.Append(Indent).Append("title ").Append(title).Append('\n');
		}

		PreambleWriter.WriteAccessibility(output, document, Indent);
		foreach (var statement in document.Statements)
		{
			if (statement is not null)
			{
				AnnotationWriter.Write(output, statement.Annotations, Indent);
			}

			output.Append(Indent);
			switch (statement)
			{
				case JourneySection section:
					output.Append("section ").Append(section.Name);
					break;
				case JourneyTask task:
					output.Append(task.Name).Append(": ").Append(task.Score);
					if (task.People.Count > 0)
					{
						output.Append(": ").AppendJoin(", ", task.People);
					}

					break;
				default:
					throw new ArgumentException($"A user journey holds sections and tasks, not {statement?.GetType().Name}.", nameof(document));
			}

			output.Append('\n');
		}

		Check(document, output.ToString(start, output.Length - start));
	}

	/// <summary>Reads <paramref name="text"/> back and throws when it is not <paramref name="document"/>.</summary>
	private static void Check(JourneyDocument document, string text)
	{
		var context = new DiagramParseContext("journey", 0, ResourceLimits.Unlimited, []);
		var read = JourneyParser.Parse(text, context);
		if (read is null)
		{
			var error = context.Diagnostics.Count > 0 ? context.Diagnostics[0].Message : "";
			throw new ArgumentException($"The user journey's text does not parse: {error}", nameof(document));
		}

		if (Difference(document, read) is { } difference)
		{
			throw new ArgumentException($"The user journey cannot be written so that it reads back as itself: {difference}.", nameof(document));
		}
	}

	/// <summary>The first value that <paramref name="read"/> has otherwise than <paramref name="document"/>, or <c>null</c>.</summary>
	private static string? Difference(JourneyDocument document, JourneyDocument read)
	{
		if (!Same(document.DiagramTitle, read.DiagramTitle))
		{
			return $"the title {document.DiagramTitle} reads as {read.DiagramTitle}";
		}

		if (!Same(document.AccessibilityTitle, read.AccessibilityTitle) || !Same(document.AccessibilityDescription, read.AccessibilityDescription))
		{
			return "the accessibility text reads as other text";
		}

		if (document.Statements.Count != read.Statements.Count)
		{
			return $"its {document.Statements.Count} statements read as {read.Statements.Count}";
		}

		for (var i = 0; i < document.Statements.Count; i++)
		{
			var written = document.Statements[i];
			var readBack = read.Statements[i];
			var same = false;
			if (written is JourneySection writtenSection && readBack is JourneySection readSection)
			{
				same = writtenSection.Name == readSection.Name;
			}
			else if (written is JourneyTask writtenTask && readBack is JourneyTask readTask)
			{
				same = writtenTask.Name == readTask.Name && writtenTask.Score == readTask.Score && SamePeople(writtenTask.People, readTask.People);
			}

			if (!same)
			{
				return $"statement {i + 1} reads as another";
			}

			if (!SameAnnotations(written.Annotations, readBack.Annotations))
			{
				return $"the annotations of statement {i + 1} read as others";
			}
		}

		return null;
	}

	private static bool Same(string? a, string? b) => string.Equals(a, b, StringComparison.Ordinal);

	private static bool SameAnnotations(IReadOnlyList<MermaidAnnotation> a, IReadOnlyList<MermaidAnnotation> b)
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

	private static bool SamePeople(List<string> a, List<string> b)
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
