using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// Writes an <see cref="ArchitectureDocument"/> as <c>architecture.langium</c> reads it: <c>architecture-beta</c>, then
/// the title, the accessibility statements, the groups, the services, the junctions, the edges and the alignments, one
/// per line and indented four spaces. A title is written in brackets as it is, or quoted when the brackets alone would
/// not give it back, and an icon text is a string with <c>"</c>, <c>\</c> and line breaks escaped.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: an id that the lexer reads as a keyword or another token, such
/// as <c>in</c>, <c>Backend</c>, which starts with the direction <c>B</c>, or <c>titles</c>, an icon outside
/// <c>[\w-:]+</c>, a title that neither form gives back, a service with both an icon and an icon text, an alignment of
/// fewer than two members, text with a <c>%%</c> that mermaid.js takes out before the lexer reads it, and text with the
/// placeholders of <c>encodeEntities</c>.
/// </remarks>
internal static class ArchitectureWriter
{
	private const string Indent = "    ";

	public static void Write(ArchitectureDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var body = new StringBuilder();
		body.Append("architecture-beta\n");
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, ArchitectureTokenKind.Title);
			body.Append(Indent).Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, ArchitectureTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			CheckLine(
				accDescr.AsSpan().IndexOfAny('\r', '\n') < 0 ? "accDescr: " + accDescr : "accDescr {\n" + accDescr + "\n}",
				accDescr,
				ArchitectureTokenKind.AccDescr);
		}

		PreambleWriter.WriteAccessibility(body, document, Indent);
		foreach (var group in document.Groups)
		{
			body.Append(Indent).Append("group ");
			WriteId(body, group.Id, group.Icon is not null ? "(" : group.Title is not null ? "[" : group.Parent is not null ? " " : "\n");
			WriteIcon(body, group.Icon);
			WriteTitle(body, group.Title);
			WriteParent(body, group.Parent);
		}

		foreach (var service in document.Services)
		{
			body.Append(Indent).Append("service ");
			WriteId(body, service.Id, service.Icon is not null ? "(" : service.Title is not null ? "[" : " ");
			if (service.IconText is not null)
			{
				if (service.Icon is not null)
				{
					throw new ArgumentException($"The service {service.Id} has both an icon and an icon text, which the grammar does not read.", nameof(document));
				}

				body.Append(' ');
				WriteString(body, service.IconText);
			}

			WriteIcon(body, service.Icon);
			WriteTitle(body, service.Title);
			WriteParent(body, service.Parent);
		}

		foreach (var junction in document.Junctions)
		{
			body.Append(Indent).Append("junction ");
			WriteId(body, junction.Id, junction.Parent is not null ? " " : "\n");
			WriteParent(body, junction.Parent);
		}

		foreach (var edge in document.Edges)
		{
			WriteEdge(body, edge);
		}

		foreach (var alignment in document.Alignments)
		{
			if (alignment.Members.Count < 2)
			{
				throw new ArgumentException("An align statement needs at least two members.", nameof(document));
			}

			body.Append(Indent).Append(alignment.Direction == ArchitectureAlignmentDirection.Row ? "align row" : "align column");
			for (var i = 0; i < alignment.Members.Count; i++)
			{
				body.Append(' ');
				WriteId(body, alignment.Members[i], i + 1 < alignment.Members.Count ? " " : "\n");
			}

			body.Append('\n');
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	private static void WriteEdge(StringBuilder body, ArchitectureEdge edge)
	{
		body.Append(Indent);
		WriteId(body, edge.LhsId, edge.LhsGroup ? "{group}:" : ":");
		if (edge.LhsGroup)
		{
			body.Append("{group}");
		}

		body.Append(':').Append(Letter(edge.LhsDir)).Append(' ');
		if (edge.LhsInto)
		{
			body.Append('<');
		}

		if (edge.Title is { } title)
		{
			body.Append('-');
			WriteTitle(body, title);
			body.Append('-');
		}
		else
		{
			body.Append("--");
		}

		if (edge.RhsInto)
		{
			body.Append('>');
		}

		body.Append(' ').Append(Letter(edge.RhsDir)).Append(':');
		WriteId(body, edge.RhsId, edge.RhsGroup ? "{group}\n" : "\n");
		if (edge.RhsGroup)
		{
			body.Append("{group}");
		}

		body.Append('\n');
	}

	private static char Letter(ArchitectureDirection direction) =>
		direction switch
		{
			ArchitectureDirection.Left => 'L',
			ArchitectureDirection.Right => 'R',
			ArchitectureDirection.Top => 'T',
			ArchitectureDirection.Bottom => 'B',
			_ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
		};

	/// <summary>Writes <paramref name="id"/> after checking that the lexer reads it as one <c>ID</c> before <paramref name="next"/>.</summary>
	private static void WriteId(StringBuilder body, string id, string next)
	{
		ArgumentNullException.ThrowIfNull(id);
		var text = id + next;
		if (!ArchitectureLexer.Match(text, out var kind, out var length) || kind != ArchitectureTokenKind.Id || length != id.Length)
		{
			throw new ArgumentException($"The id {id} does not read back as an id of an architecture diagram.", nameof(id));
		}

		body.Append(id);
	}

	private static void WriteParent(StringBuilder body, string? parent)
	{
		if (parent is not null)
		{
			body.Append(" in ");
			WriteId(body, parent, "\n");
		}

		body.Append('\n');
	}

	private static void WriteIcon(StringBuilder body, string? icon)
	{
		if (icon is null)
		{
			return;
		}

		var text = "(" + icon + ")";
		if (ArchitectureLexer.Icon(text) != text.Length)
		{
			throw new ArgumentException($"The icon {icon} is not a name of word characters, - and :.", nameof(icon));
		}

		body.Append(text);
	}

	/// <summary>
	/// Writes <c>[title]</c>, <c>["title"]</c> with <c>"</c> escaped, or <c>['title']</c> with <c>'</c> escaped: the first
	/// that the lexer and <c>ArchitectureValueConverter</c> read back as <paramref name="title"/>. A title that starts with
	/// a quote is always quoted, because <c>ARCH_TITLE</c> reads <c>[</c> and a quote as the start of a quoted title,
	/// which can end at a quote and <c>]</c> on a later line.
	/// </summary>
	private static void WriteTitle(StringBuilder body, string? title)
	{
		if (title is null)
		{
			return;
		}

		string[] forms = ["[" + title + "]", "[\"" + title.Replace("\"", "\\\"", StringComparison.Ordinal) + "\"]", "['" + title.Replace("'", "\\'", StringComparison.Ordinal) + "']"];
		for (var i = title.Length > 0 && title[0] is '"' or '\'' ? 1 : 0; i < forms.Length; i++)
		{
			if (ReadsBack(forms[i], title))
			{
				body.Append(forms[i]);
				return;
			}
		}

		throw new ArgumentException($"The title {title} does not read back as itself in brackets.", nameof(title));
	}

	private static bool ReadsBack(string text, string title)
	{
		if (ArchitectureLexer.ArchTitle(text) != text.Length)
		{
			return false;
		}

		var read = new PooledList<char>(text.Length);
		try
		{
			ArchitectureParser.ReadTitle(text, ref read);
			return read.AsSpan().SequenceEqual(title);
		}
		finally
		{
			read.Dispose();
		}
	}

	private static void WriteString(StringBuilder body, string value)
	{
		body.Append('"');
		foreach (var c in value)
		{
			_ = c switch
			{
				'"' => body.Append("\\\""),
				'\\' => body.Append(@"\\"),
				'\n' => body.Append(@"\n"),
				'\r' => body.Append(@"\r"),
				_ => body.Append(c),
			};
		}

		body.Append('"');
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, ArchitectureTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind switch
			{
				ArchitectureTokenKind.Title => CommonTerminals.Title(statement),
				ArchitectureTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case ArchitectureTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case ArchitectureTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of an architecture diagram's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}

	/// <summary>Whether mermaid.js's rewrites of <paramref name="text"/> give it back.</summary>
	private static bool Survives(string text)
	{
		var prepared = new PooledList<char>(text.Length + 1);
		var restored = new PooledList<char>(text.Length + 1);
		try
		{
			FlowchartText.Prepare(text, ref prepared, foldSpaceAfterBraces: false);
			FlowchartText.Restore(prepared.AsSpan(), ref restored);
			return restored.AsSpan().SequenceEqual(text + "\n");
		}
		finally
		{
			prepared.Dispose();
			restored.Dispose();
		}
	}
}
