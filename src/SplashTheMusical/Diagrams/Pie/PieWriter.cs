using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// Writes a <see cref="PieDocument"/> as <c>pie.langium</c> reads it: <c>pie</c> with <c>showData</c> when it is set,
/// then the title, the accessibility statements and the sections, one per line and indented four spaces. A label is
/// written in double quotes with <c>"</c>, <c>\</c> and line breaks escaped, and with <c>style</c> and
/// <c>classDef</c> broken by an escape, so that <c>encodeEntities</c> does not take a <c>;</c> out of its line. A
/// value is written in full, without an exponent, which <c>NUMBER_PIE</c> does not read.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: a title or an accessibility text that the value converter
/// changes, that has a <c>%%</c>, which starts a comment, or that mermaid.js rewrites before the lexer reads it, an
/// <c>accDescr</c> block with a <c>}</c>, text with the placeholders of <c>encodeEntities</c>, and a negative or NaN
/// value, which mermaid.js refuses.
/// </remarks>
internal static class PieWriter
{
	private const string Indent = "    ";

	public static void Write(PieDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var body = new StringBuilder();
		body.Append(document.ShowData ? "pie showData\n" : "pie\n");
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, PieTokenKind.Title);
			body.Append(Indent).Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, PieTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			if (accDescr.AsSpan().IndexOfAny('\r', '\n') < 0)
			{
				CheckLine("accDescr: " + accDescr, accDescr, PieTokenKind.AccDescr);
			}
			else
			{
				CheckLine("accDescr {\n" + accDescr + "\n}", accDescr, PieTokenKind.AccDescr);
			}
		}

		PreambleWriter.WriteAccessibility(body, document, Indent);
		foreach (var section in document.Sections)
		{
			body.Append(Indent);
			WriteLabel(body, section.Label);
			body.Append(" : ");
			WriteNumber(body, section.Value);
			body.Append('\n');
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	/// <summary>
	/// <paramref name="label"/> as a <c>STRING</c> in double quotes, with <c>style</c> and <c>classDef</c> broken by an
	/// escape. The packet and radar writers write their labels with it too.
	/// </summary>
	internal static void WriteLabel(StringBuilder output, string label)
	{
		output.Append('"');
		for (var i = 0; i < label.Length; i++)
		{
			var c = label[i];
			switch (c)
			{
				case '"':
					output.Append("\\\"");
					break;
				case '\\':
					output.Append(@"\\");
					break;
				case '\n':
					output.Append(@"\n");
					break;
				case '\r':
					output.Append(@"\r");
					break;
				case 's' when label.AsSpan(i).StartsWith("style", StringComparison.Ordinal):
					output.Append(@"st\yle");
					i += "style".Length - 1;
					break;
				case 'c' when label.AsSpan(i).StartsWith("classDef", StringComparison.Ordinal):
					output.Append(@"cl\assDef");
					i += "classDef".Length - 1;
					break;
				default:
					output.Append(c);
					break;
			}
		}

		output.Append('"');
	}

	/// <summary>
	/// The value in positional notation, which <c>NUMBER_PIE</c> reads and JavaScript's <c>Number</c> reads back as the
	/// same double: the shortest digits that round-trip, padded with zeros. Infinity, which a long enough number reads
	/// as, is written as 1 followed by 309 zeros.
	/// </summary>
	internal static void WriteNumber(StringBuilder output, double value)
	{
		if (double.IsNaN(value) || value < 0)
		{
			throw new ArgumentException($"A pie section's value {value} is negative or NaN, which mermaid.js refuses.", nameof(value));
		}

		if (double.IsPositiveInfinity(value))
		{
			output.Append('1').Append('0', 309);
			return;
		}

		if (value == 0)
		{
			output.Append(double.IsNegative(value) ? "-0" : "0");
			return;
		}

		Span<char> text = stackalloc char[JsNumber.MaxLength];
		ReadOnlySpan<char> js = text[..JsNumber.Format(value, text)];
		var e = js.IndexOf('e');
		if (e < 0)
		{
			output.Append(js);
			return;
		}

		var mantissa = js[..e];
		var exponent = int.Parse(js[(e + 1)..], System.Globalization.CultureInfo.InvariantCulture);
		Span<char> digits = stackalloc char[JsNumber.MaxLength];
		var count = 0;
		foreach (var c in mantissa)
		{
			if (c != '.')
			{
				digits[count++] = c;
			}
		}

		if (exponent > 0)
		{
			output.Append(digits[..count]).Append('0', Math.Max(0, exponent + 1 - count));
			return;
		}

		output.Append("0.").Append('0', -exponent - 1).Append(digits[..count]);
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, PieTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind switch
			{
				PieTokenKind.Title => CommonTerminals.Title(statement),
				PieTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case PieTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case PieTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a pie chart's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}

	/// <summary>Whether mermaid.js's rewrites of <paramref name="text"/> give it back.</summary>
	internal static bool Survives(string text)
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
