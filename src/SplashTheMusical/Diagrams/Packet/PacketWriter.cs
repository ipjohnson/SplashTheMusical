using System.Runtime.InteropServices;
using System.Text;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// Writes a <see cref="PacketDocument"/> as <c>packet.langium</c> reads it: <c>packet</c>, then the title, the
/// accessibility statements and the blocks, one per line and indented four spaces. A block is written in the form the
/// model gives, <c>start: </c>, <c>start-end: </c> or <c>+bits: </c>, with its numbers in full and its label as
/// <see cref="PieWriter.WriteLabel"/> writes a pie label.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: a title or an accessibility text that the value converter
/// changes, that has a <c>%%</c>, which starts a comment, or that mermaid.js rewrites before the lexer reads it, an
/// <c>accDescr</c> block with a <c>}</c>, text with the placeholders of <c>encodeEntities</c>, a block with both or
/// neither of a start and a width or with an end and no start, and a number that is negative, -0 or not whole, which
/// <c>INT</c> does not read. So are blocks that <c>populate</c> refuses, as <see cref="PacketParser.BlockError"/> names
/// them.
/// </remarks>
internal static class PacketWriter
{
	private const string Indent = "    ";

	public static void Write(PacketDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var body = new StringBuilder();
		body.Append("packet\n");
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, PacketTokenKind.Title);
			body.Append(Indent).Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, PacketTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			if (accDescr.AsSpan().IndexOfAny('\r', '\n') < 0)
			{
				CheckLine("accDescr: " + accDescr, accDescr, PacketTokenKind.AccDescr);
			}
			else
			{
				CheckLine("accDescr {\n" + accDescr + "\n}", accDescr, PacketTokenKind.AccDescr);
			}
		}

		PreambleWriter.WriteAccessibility(body, document, Indent);
		if (PacketParser.BlockError(CollectionsMarshal.AsSpan(document.Blocks)) is { } error)
		{
			throw new ArgumentException($"mermaid.js refuses the blocks: {error}", nameof(document));
		}

		foreach (var block in document.Blocks)
		{
			body.Append(Indent);
			WriteRange(body, block);
			body.Append(": ");
			PieWriter.WriteLabel(body, block.Label);
			body.Append('\n');
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !PieWriter.Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		output.Append(written);
	}

	private static void WriteRange(StringBuilder output, PacketBlock block)
	{
		ArgumentNullException.ThrowIfNull(block.Label, nameof(block));
		var start = block.Start;
		var bits = block.Bits;
		if (start.HasValue && !bits.HasValue)
		{
			WriteNumber(output, start.Value);
			if (block.End is { } end)
			{
				output.Append('-');
				WriteNumber(output, end);
			}
		}
		else if (!start.HasValue && block.End is null && bits.HasValue)
		{
			output.Append('+');
			WriteNumber(output, bits.Value);
		}
		else
		{
			throw new ArgumentException("A packet block has a start, with or without an end, or a width alone.", nameof(block));
		}
	}

	/// <summary>A whole number in positional notation, which <c>INT</c> reads and <c>parseInt</c> reads back as the same double.</summary>
	private static void WriteNumber(StringBuilder output, double value)
	{
		if (double.IsNegative(value) || !(double.IsInteger(value) || double.IsPositiveInfinity(value)))
		{
			throw new ArgumentException($"A packet block's number {value} is not a whole number of 0 or more, which INT does not read.", nameof(value));
		}

		PieWriter.WriteNumber(output, value);
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, PacketTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind switch
			{
				PacketTokenKind.Title => CommonTerminals.Title(statement),
				PacketTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case PacketTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case PacketTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a packet diagram's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}
}
