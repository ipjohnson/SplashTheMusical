using System.Text;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// Writes a <see cref="CynefinDocument"/> as <c>cynefin.langium</c> reads it: <c>cynefin-beta</c>, then the title, the
/// accessibility statements, the domain blocks and the transitions, one per line and indented four spaces. A domain
/// block's items follow it on lines of their own, indented eight spaces. A label is written as
/// <see cref="PieWriter.WriteLabel"/> writes a pie label.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: a title or an accessibility text that the value converter
/// changes, that has a <c>%%</c>, which starts a comment, or that mermaid.js rewrites before the lexer reads it, an
/// <c>accDescr</c> block with a <c>}</c>, and text with the placeholders of <c>encodeEntities</c>.
/// </remarks>
internal static class CynefinWriter
{
	private const string Indent = "    ";

	public static void Write(CynefinDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var body = new StringBuilder();
		body.Append("cynefin-beta\n");
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, CynefinTokenKind.Title);
			body.Append(Indent).Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, CynefinTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			if (accDescr.AsSpan().IndexOfAny('\r', '\n') < 0)
			{
				CheckLine("accDescr: " + accDescr, accDescr, CynefinTokenKind.AccDescr);
			}
			else
			{
				CheckLine("accDescr {\n" + accDescr + "\n}", accDescr, CynefinTokenKind.AccDescr);
			}
		}

		PreambleWriter.WriteAccessibility(body, document, Indent);
		foreach (var block in document.Domains)
		{
			ArgumentNullException.ThrowIfNull(block, nameof(document));
			body.Append(Indent).Append(CynefinLexer.Name(block.Domain)).Append('\n');
			foreach (var item in block.Items)
			{
				ArgumentNullException.ThrowIfNull(item, nameof(document));
				body.Append(Indent).Append(Indent);
				PieWriter.WriteLabel(body, item);
				body.Append('\n');
			}
		}

		foreach (var transition in document.Transitions)
		{
			ArgumentNullException.ThrowIfNull(transition, nameof(document));
			body.Append(Indent).Append(CynefinLexer.Name(transition.From)).Append(" --> ").Append(CynefinLexer.Name(transition.To));
			if (transition.Label is { } label)
			{
				body.Append(" : ");
				PieWriter.WriteLabel(body, label);
			}

			body.Append('\n');
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !PieWriter.Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, CynefinTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind switch
			{
				CynefinTokenKind.Title => CommonTerminals.Title(statement),
				CynefinTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case CynefinTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case CynefinTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a Cynefin diagram's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}
}
