using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// Writes a <see cref="QuadrantDocument"/> as <c>quadrant.jison</c> reads it: <c>quadrantChart</c>, then the
/// accessibility title and description, the title and the statements, one per line and indented four spaces. A text
/// is written as it is when the lexer reads it back as a <c>text</c> of the same characters, and in double quotes
/// otherwise. A point's styles follow it after a space, separated by <c>, </c>.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: text that is not trimmed, or holds a <c>"</c> or starts with
/// <c>`</c> and is not read as it is, a title or single-line accessibility text with a line end, an empty
/// accessibility text, a description with a line end and a <c>}</c>, a class that is not a word, a <c>classDef</c>
/// name that is not one <c>idString</c>, a position the lexer does not read as one, a style the lexer does not read
/// as one <c>style</c> or that <c>parseStyles</c> refuses, a <c>classDef</c> without styles, an axis with an end and
/// no arrow, and text that mermaid.js changes before the lexer reads it.
/// </remarks>
internal static class QuadrantWriter
{
	private const string Indent = "    ";

	public static void Write(QuadrantDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var body = new StringBuilder();
		body.Append("quadrantChart\n");
		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine(accTitle, "accessibility title", allowEmpty: false);
			body.Append(Indent).Append("accTitle: ").Append(accTitle).Append('\n');
		}

		if (document.AccessibilityDescription is { } description)
		{
			if (description.Contains('\n', StringComparison.Ordinal))
			{
				if (description.Contains('}', StringComparison.Ordinal) || StateLexer.Trim(description).Length != description.Length)
				{
					throw new ArgumentException($"The accessibility description {description} cannot be written so that it reads back as itself.", nameof(document));
				}

				body.Append(Indent).Append("accDescr {\n").Append(description).Append("\n}\n");
			}
			else
			{
				CheckLine(description, "accessibility description", allowEmpty: false);
				body.Append(Indent).Append("accDescr: ").Append(description).Append('\n');
			}
		}

		if (document.DiagramTitle is { } title)
		{
			CheckLine(title, "title", allowEmpty: true);
			body.Append(Indent).Append("title");
			if (title.Length > 0)
			{
				body.Append(' ').Append(title);
			}

			body.Append('\n');
		}

		foreach (var statement in document.Statements)
		{
			body.Append(Indent);
			WriteStatement(statement, body);
			body.Append('\n');
		}

		var written = body.ToString();
		CheckPrepared(written);
		output.Append(written);
	}

	private static void WriteStatement(QuadrantStatement statement, StringBuilder output)
	{
		switch (statement)
		{
			case QuadrantAxis axis:
				output.Append(axis.Axis == QuadrantAxisKind.X ? "x-axis " : "y-axis ");
				Text(axis.Start, output);
				if (axis.End is not null && !axis.Arrow)
				{
					throw new ArgumentException($"The axis that ends at {axis.End} has no arrow.", nameof(statement));
				}

				if (axis.Arrow)
				{
					output.Append(" -->");
				}

				if (axis.End is { } end)
				{
					output.Append(' ');
					Text(end, output);
				}

				break;
			case QuadrantLabel label:
				if (label.Quadrant is < 1 or > 4)
				{
					throw new ArgumentException($"There is no quadrant {label.Quadrant}.", nameof(statement));
				}

				output.Append("quadrant-").Append((char)('0' + label.Quadrant)).Append(' ');
				Text(label.Text, output);
				break;
			case QuadrantPoint point:
				Text(point.Text, output);
				if (point.ClassName is { } className)
				{
					if (className.Length == 0 || className.AsSpan().ContainsAnyExcept(WordChars))
					{
						throw new ArgumentException($"The class {className} is not a word.", nameof(statement));
					}

					output.Append(":::").Append(className);
				}

				output.Append(": [");
				Coordinate(point.X, output);
				output.Append(", ");
				Coordinate(point.Y, output);
				output.Append(']');
				if (point.Styles.Count > 0)
				{
					output.Append(' ');
					Styles(point.Styles, output);
				}

				break;
			case QuadrantClassDef classDef:
				if (!QuadrantLexer.IsRunOf(classDef.Name, t => t.IsIdStringToken, t => t.IsIdStringToken))
				{
					throw new ArgumentException($"The class name {classDef.Name} cannot be written so that it reads back as itself.", nameof(statement));
				}

				if (classDef.Styles.Count == 0)
				{
					throw new ArgumentException($"The class {classDef.Name} has no styles.", nameof(statement));
				}

				output.Append("classDef ").Append(classDef.Name).Append(' ');
				Styles(classDef.Styles, output);
				break;
			default:
				throw new ArgumentException($"A quadrant chart has no {statement.GetType().Name} statement.", nameof(statement));
		}
	}

	/// <summary>
	/// A <c>text</c>: as it is when the lexer reads it back so, and otherwise in double quotes. Empty text is a space in
	/// quotes, because <c>""</c> gives the lexer no <c>STR</c> and the db trims the space.
	/// </summary>
	private static void Text(string text, StringBuilder output)
	{
		if (StateLexer.Trim(text).Length != text.Length)
		{
			throw new ArgumentException($"The text {text} is not trimmed, and mermaid.js trims it.", nameof(text));
		}

		if (text.Length == 0)
		{
			output.Append("\" \"");
			return;
		}

		if (QuadrantLexer.IsRunOf(text, t => t.IsAlphaNum, t => t.IsTextPart))
		{
			output.Append(text);
			return;
		}

		if (text.Contains('"', StringComparison.Ordinal) || text.StartsWith('`'))
		{
			throw new ArgumentException($"The text {text} cannot be written so that it reads back as itself.", nameof(text));
		}

		output.Append('"').Append(text).Append('"');
	}

	private static void Coordinate(string value, StringBuilder output)
	{
		if (value.Length == 0 || QuadrantLexer.Coordinate(value) != value.Length)
		{
			throw new ArgumentException($"The position {value} is not one the lexer reads.", nameof(value));
		}

		output.Append(value);
	}

	private static void Styles(List<string> styles, StringBuilder output)
	{
		for (var i = 0; i < styles.Count; i++)
		{
			var style = styles[i];
			if (style.Length == 0
				|| StateLexer.Trim(style).Length != style.Length
				|| !QuadrantLexer.IsRunOf(style, t => t.IsStyleComponent, t => t.IsStyleComponent)
				|| QuadrantDb.StyleError(style) is not null)
			{
				throw new ArgumentException($"The style {style} cannot be written so that mermaid.js reads it back as itself.", nameof(styles));
			}

			if (i > 0)
			{
				output.Append(", ");
			}

			output.Append(style);
		}
	}

	/// <summary>Refuses a title or a single-line accessibility text that <c>[^\n]*</c> and <c>trim</c> do not read back as itself.</summary>
	private static void CheckLine(string text, string what, bool allowEmpty)
	{
		if ((!allowEmpty && text.Length == 0) || text.Contains('\n', StringComparison.Ordinal) || StateLexer.Trim(text).Length != text.Length)
		{
			throw new ArgumentException($"The {what} {text} cannot be written so that it reads back as itself.", nameof(text));
		}
	}

	/// <summary>
	/// Refuses text that mermaid.js changes before the lexer reads it: <see cref="FlowchartText.Prepare"/>, with its
	/// entity placeholders turned back, must give the text and the line end it adds.
	/// </summary>
	private static void CheckPrepared(string text)
	{
		var prepared = new PooledList<char>(text.Length + 16);
		var restored = new PooledList<char>(text.Length + 16);
		try
		{
			FlowchartText.Prepare(text, ref prepared, foldSpaceAfterBraces: false);
			FlowchartText.Restore(prepared.AsSpan(), ref restored);
			var same = restored.AsSpan();
			if (same.Length != text.Length + 1 || !same[..text.Length].SequenceEqual(text) || same[^1] != '\n')
			{
				throw new ArgumentException($"The text {text} has a value that mermaid.js changes before it parses it.", nameof(text));
			}
		}
		finally
		{
			prepared.Dispose();
			restored.Dispose();
		}
	}

	private static readonly System.Buffers.SearchValues<char> WordChars =
		System.Buffers.SearchValues.Create("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_");
}
