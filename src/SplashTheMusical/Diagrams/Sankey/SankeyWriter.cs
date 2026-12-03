using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// Writes a <see cref="SankeyDocument"/> as <c>sankey.jison</c> reads it: the header, then one record per link. A
/// source or target text of printable ASCII without <c>"</c> or <c>,</c> is written as it is, an empty one as a space,
/// which the action trims, and any other in quotes with each <c>"</c> doubled. A value is written as
/// <see cref="SankeyNumber.Format"/> gives it.
/// </summary>
/// <remarks>
/// A document that no text reads back as itself is refused: one without links or with accessibility text, which the
/// grammar has no statement for, and a source or target text with space at either end, a character outside printable
/// ASCII other than a line break, or two line breaks in a row, none of which a parse gives. Text that mermaid.js changes
/// before the lexer reads it is refused too, such as a line of a quoted text that starts with <c>%%</c>.
/// </remarks>
internal static class SankeyWriter
{
	public static void Write(SankeyDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (document.AccessibilityTitle is not null || document.AccessibilityDescription is not null)
		{
			throw new ArgumentException("A sankey diagram has no accessibility statements, so its accessibility text cannot be written.", nameof(document));
		}

		if (document.Links.Count == 0)
		{
			throw new ArgumentException("A sankey diagram needs a link.", nameof(document));
		}

		var start = output.Length;
		output.Append(document.Beta ? "sankey-beta" : "sankey").Append('\n');
		foreach (var link in document.Links)
		{
			Field(link.Source, output);
			output.Append(',');
			Field(link.Target, output);
			output.Append(',').Append(SankeyNumber.Format(link.Value)).Append('\n');
		}

		CheckPrepared(output.ToString(start, output.Length - start));
	}

	private static void Field(string text, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(text);
		if (text.Length == 0)
		{
			output.Append(' ');
			return;
		}

		if (PreambleParser.IsSpace(text[0]) || PreambleParser.IsSpace(text[^1]) || text.Contains("\n\n", StringComparison.Ordinal))
		{
			throw new ArgumentException($"The text {text} cannot be written so that it reads back as itself.", nameof(text));
		}

		var bare = true;
		foreach (var c in text)
		{
			if (!SankeyLexer.IsTextData(c))
			{
				bare = false;
				if (c is not ('"' or ',' or '\n'))
				{
					throw new ArgumentException($"The text {text} has a character that no field holds.", nameof(text));
				}
			}
		}

		if (bare)
		{
			output.Append(text);
			return;
		}

		output.Append('"').Append(text.Replace("\"", "\"\"", StringComparison.Ordinal)).Append('"');
	}

	/// <summary>Fails when the text mermaid.js hands the lexer is not <paramref name="text"/> without its last line break.</summary>
	private static void CheckPrepared(string text)
	{
		var prepared = new PooledList<char>(text.Length + 16);
		var parsed = new PooledList<char>(text.Length + 16);
		try
		{
			FlowchartText.Prepare(text, ref prepared, foldSpaceAfterBraces: false);
			SankeyParser.PrepareForParsing(prepared.AsSpan(), ref parsed);
			if (!parsed.AsSpan().SequenceEqual(text.AsSpan(0, text.Length - 1)))
			{
				throw new ArgumentException($"The text {text} has a value that mermaid.js changes before it parses it.", nameof(text));
			}
		}
		finally
		{
			prepared.Dispose();
			parsed.Dispose();
		}
	}
}
