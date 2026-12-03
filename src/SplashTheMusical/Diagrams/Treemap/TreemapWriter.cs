using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// Writes a <see cref="TreemapDocument"/> as <c>treemap.langium</c> reads it: the keyword, then the title and the
/// accessibility statements, then one row per node, indented two spaces per level below the top, and the
/// <c>classDef</c> statements last. A name is written in double quotes, or in single quotes when it has a double quote.
/// A value is written in full, without an exponent, which <c>NUMBER2</c> does not read, and NaN as <c>.</c>.
/// A <c>classDef</c> without styles ends with <c>;</c>, so that the styles do not reach into the next line.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: a name with both quotes, a class name that is not one
/// <c>ID2</c> token, a <c>classDef</c> name shorter than two characters or styles that start with a space or hold a
/// <c>;</c> or a line break, a negative value, a leaf with children, a title or an accessibility text that the value
/// converter changes or that has a <c>%%</c>, an <c>accDescr</c> block with a <c>}</c>, text with the placeholders of
/// <c>encodeEntities</c>, and text that mermaid.js rewrites before the lexer reads it.
/// </remarks>
internal static class TreemapWriter
{
	public static void Write(TreemapDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var body = new StringBuilder();
		body.Append(document.Beta ? "treemap-beta\n" : "treemap\n");
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, TreemapTokenKind.Title);
			body.Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, TreemapTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			CheckLine(
				accDescr.AsSpan().IndexOfAny('\r', '\n') < 0 ? "accDescr: " + accDescr : "accDescr {\n" + accDescr + "\n}",
				accDescr,
				TreemapTokenKind.AccDescr);
		}

		PreambleWriter.WriteAccessibility(body, document, "");
		foreach (var node in document.Nodes)
		{
			WriteNode(body, node, 0);
		}

		foreach (var classDef in document.ClassDefs)
		{
			WriteClassDef(body, classDef);
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	private static void WriteNode(StringBuilder output, TreemapNode node, int depth)
	{
		ArgumentNullException.ThrowIfNull(node);
		ArgumentNullException.ThrowIfNull(node.Name);
		output.Append(' ', depth * 2);
		var quote = !node.Name.Contains('"', StringComparison.Ordinal) ? '"'
			: !node.Name.Contains('\'', StringComparison.Ordinal) ? '\''
			: throw new ArgumentException($"The treemap node name {node.Name} has both quotes, which no string holds.", nameof(node));
		output.Append(quote).Append(node.Name).Append(quote);
		if (node.Value is { } value)
		{
			if (node.Children.Count > 0)
			{
				throw new ArgumentException($"The treemap leaf {node.Name} has children, which only a section has.", nameof(node));
			}

			output.Append(": ");
			WriteNumber(output, value);
		}

		if (node.ClassName is { } className)
		{
			if (!IsClassName(className))
			{
				throw new ArgumentException($"The class name {className} of treemap node {node.Name} does not read back as one ID2 token.", nameof(node));
			}

			output.Append(":::").Append(className);
		}

		output.Append('\n');
		foreach (var child in node.Children)
		{
			WriteNode(output, child, depth + 1);
		}
	}

	private static void WriteClassDef(StringBuilder output, TreemapClassDef classDef)
	{
		ArgumentNullException.ThrowIfNull(classDef);
		var name = classDef.Name ?? "";
		var styles = classDef.Styles ?? "";
		if (name.Length < 2 || TreemapLexer.Id(name) != name.Length
			|| (styles.Length > 0 && PreambleParser.IsSpace(styles[0])) || styles.AsSpan().IndexOfAny(";\r\n") >= 0)
		{
			throw new ArgumentException($"The classDef {name} {styles} does not read back as itself.", nameof(classDef));
		}

		output.Append("classDef ").Append(name);
		if (styles.Length == 0)
		{
			output.Append(";\n");
		}
		else
		{
			output.Append(' ').Append(styles).Append('\n');
		}
	}

	/// <summary>
	/// Whether <paramref name="name"/> is one <c>ID2</c> token where the writer puts it: before a line break, where
	/// <c>TITLE</c> and <c>TREEMAP_KEYWORD</c> would take a prefix of it and <c>CLASS_DEF</c> would take
	/// <c>classDef</c> with a <c>classDef</c> statement on the next line.
	/// </summary>
	private static bool IsClassName(string name) =>
		name.Length > 0 && TreemapLexer.Id(name) == name.Length && name != "classDef"
		&& !name.StartsWith("title", StringComparison.Ordinal) && !name.StartsWith("treemap", StringComparison.Ordinal);

	private static void WriteNumber(StringBuilder output, double value)
	{
		if (double.IsNaN(value))
		{
			output.Append('.');
			return;
		}

		if (double.IsNegative(value))
		{
			throw new ArgumentException($"A treemap leaf's value {value} is negative, which NUMBER2 does not read.", nameof(value));
		}

		PieWriter.WriteNumber(output, value);
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, TreemapTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind switch
			{
				TreemapTokenKind.Title => CommonTerminals.Title(statement),
				TreemapTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case TreemapTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case TreemapTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a treemap's {kind} statement does not read back as itself.", nameof(value));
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
