using System.Text;
using SplashTheMusical.Diagrams.Pie;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// Writes a <see cref="VennDocument"/> as <c>venn.jison</c> reads it: <c>venn-beta</c>, then the title, the
/// <c>set</c> and <c>union</c> statements, the <c>text</c> statements and the <c>style</c> statements, one per line
/// and indented four spaces. A text whose sets are those of the statement before it, in the same order, is written
/// under it, indented eight spaces, as <c>text id["label"]</c>. The other texts follow the subsets as
/// <c>text sets id["label"]</c> at the start of their line, because the lexer reads an indented <c>text</c> after a
/// <c>set</c> or <c>union</c> statement as one without sets.
/// </summary>
/// <remarks>
/// An id, a style name or a style value is written as it is when the lexer reads it as one token, or each of its words
/// as one, and otherwise in double quotes. A label is written as <c>["label"]</c>, and an empty one as <c>[" "]</c>. A
/// size is written in full, without an exponent, which <c>NUMERIC</c> does not read. The writer reads its text back
/// with <see cref="VennParser"/> and refuses a document whose text reads as another one: text with a <c>"</c>, a
/// label with space at either end, a quoted value that starts with <c>%%</c>, which starts a comment, a title with
/// <c>#</c>, <c>;</c> or a line break, a subset or text without sets, a NaN size, and accessibility text, which the
/// grammar has no statement for.
/// </remarks>
internal static class VennWriter
{
	private const string Indent = "    ";

	public static void Write(VennDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (document.AccessibilityTitle is not null || document.AccessibilityDescription is not null)
		{
			throw new ArgumentException("venn.jison has no accTitle or accDescr statement.", nameof(document));
		}

		var body = new StringBuilder();
		body.Append("venn-beta\n");
		if (document.DiagramTitle is { } title)
		{
			body.Append(Indent).Append("title ").Append(title).Append('\n');
		}

		var next = 0;
		foreach (var subset in document.Subsets)
		{
			body.Append(Indent).Append(subset.Sets.Count == 1 ? "set " : "union ");
			WriteIds(body, subset.Sets);
			WriteLabel(body, subset.Label);
			if (subset.Size is { } size)
			{
				body.Append(':');
				WriteNumber(body, size);
			}

			body.Append('\n');
			while (next < document.Texts.Count && SameIds(document.Texts[next].Sets, subset.Sets))
			{
				var text = document.Texts[next++];
				body.Append(Indent).Append(Indent).Append("text ");
				WriteTextTail(body, text);
			}
		}

		for (; next < document.Texts.Count; next++)
		{
			var text = document.Texts[next];
			body.Append("text ");
			WriteIds(body, text.Sets);
			body.Append(' ');
			WriteTextTail(body, text);
		}

		foreach (var style in document.Styles)
		{
			body.Append(Indent).Append("style ");
			WriteIds(body, style.Targets);
			for (var i = 0; i < style.Properties.Count; i++)
			{
				var property = style.Properties[i];
				body.Append(i == 0 ? " " : ", ").Append(property.Name).Append(':');
				WriteValue(body, property.Value);
			}

			body.Append('\n');
		}

		var written = body.ToString();
		Check(document, written);
		output.Append(written);
	}

	private static void WriteTextTail(StringBuilder output, VennText text)
	{
		WriteWord(output, text.Id);
		WriteLabel(output, text.Label);
		output.Append('\n');
	}

	private static void WriteIds(StringBuilder output, List<string> ids)
	{
		for (var i = 0; i < ids.Count; i++)
		{
			if (i > 0)
			{
				output.Append(", ");
			}

			WriteWord(output, ids[i]);
		}
	}

	/// <summary>An id as an <c>IDENTIFIER</c> when the lexer reads it as one, and otherwise as a <c>STRING</c>.</summary>
	private static void WriteWord(StringBuilder output, string word)
	{
		if (IsToken(word, identifierOnly: true))
		{
			output.Append(word);
		}
		else
		{
			output.Append('"').Append(word).Append('"');
		}
	}

	private static void WriteLabel(StringBuilder output, string? label)
	{
		if (label is not null)
		{
			output.Append("[\"").Append(label.Length == 0 ? " " : label).Append("\"]");
		}
	}

	/// <summary>A style value as its words when the lexer reads each as one <c>valueToken</c>, and otherwise as a <c>STRING</c>.</summary>
	private static void WriteValue(StringBuilder output, string value)
	{
		var words = value.Length > 0 && (IsToken(value, identifierOnly: false) || EachWordIsToken(value));
		if (words)
		{
			output.Append(value);
		}
		else
		{
			output.Append('"').Append(value).Append('"');
		}
	}

	private static bool EachWordIsToken(string value)
	{
		foreach (var word in value.Split(' '))
		{
			if (!IsToken(word, identifierOnly: false))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Whether the lexer reads <paramref name="word"/> as one <c>IDENTIFIER</c>, or with
	/// <paramref name="identifierOnly"/> false as one <c>valueToken</c>. <c>title</c> is refused, because with the
	/// space after it the lexer reads it and the rest of the line as a title.
	/// </summary>
	private static bool IsToken(string word, bool identifierOnly)
	{
		if (word.Length == 0 || VennLexer.Keyword(word, "title") > 0 || word.AsSpan(1).StartsWith("%%"))
		{
			return false;
		}

		var (kind, length) = VennLexer.Match(word);
		var token = new VennToken(kind, 0, length);
		return length == word.Length && (identifierOnly ? kind == VennTokenKind.Identifier : token.IsValueToken);
	}

	/// <summary>
	/// <see cref="PieWriter.WriteNumber"/> of the value's magnitude, with <c>-</c> before a negative one. NaN, which no
	/// <c>NUMERIC</c> reads as, is refused.
	/// </summary>
	private static void WriteNumber(StringBuilder output, double value)
	{
		if (double.IsNaN(value))
		{
			throw new ArgumentException("A venn subset's size is NaN, which no number reads as.", nameof(value));
		}

		if (double.IsNegative(value))
		{
			output.Append('-');
			value = -value;
		}

		PieWriter.WriteNumber(output, value);
	}

	/// <summary>Reads <paramref name="text"/> back and throws when it is not <paramref name="document"/>.</summary>
	private static void Check(VennDocument document, string text)
	{
		var context = new DiagramParseContext("venn", 0, ResourceLimits.Unlimited, []);
		var read = VennParser.Parse(text, context);
		if (read is null)
		{
			var error = context.Diagnostics.Count > 0 ? context.Diagnostics[0].Message : "";
			throw new ArgumentException($"The venn diagram's text does not parse: {error}", nameof(document));
		}

		if (Difference(document, read) is { } difference)
		{
			throw new ArgumentException($"The venn diagram cannot be written so that it reads back as itself: {difference}.", nameof(document));
		}
	}

	/// <summary>The first part that <paramref name="read"/> has otherwise than <paramref name="document"/>, or <c>null</c>.</summary>
	private static string? Difference(VennDocument document, VennDocument read)
	{
		if (!Same(document.DiagramTitle, read.DiagramTitle))
		{
			return $"the title {document.DiagramTitle} reads as {read.DiagramTitle}";
		}

		if (document.Subsets.Count != read.Subsets.Count || document.Texts.Count != read.Texts.Count || document.Styles.Count != read.Styles.Count)
		{
			return "a statement reads as another number of statements";
		}

		for (var i = 0; i < document.Subsets.Count; i++)
		{
			var (a, b) = (document.Subsets[i], read.Subsets[i]);
			if (!SameIds(a.Sets, b.Sets) || !Same(a.Label, b.Label) || a.Size.HasValue != b.Size.HasValue
				|| (a.Size is { } size && BitConverter.DoubleToInt64Bits(size) != BitConverter.DoubleToInt64Bits(b.Size!.Value)))
			{
				return $"subset {i + 1} reads as another";
			}
		}

		for (var i = 0; i < document.Texts.Count; i++)
		{
			var (a, b) = (document.Texts[i], read.Texts[i]);
			if (!SameIds(a.Sets, b.Sets) || !Same(a.Id, b.Id) || !Same(a.Label, b.Label))
			{
				return $"text {i + 1} reads as another";
			}
		}

		for (var i = 0; i < document.Styles.Count; i++)
		{
			var (a, b) = (document.Styles[i], read.Styles[i]);
			if (!SameIds(a.Targets, b.Targets) || !SameProperties(a.Properties, b.Properties))
			{
				return $"style {i + 1} reads as another";
			}
		}

		return null;
	}

	private static bool SameProperties(List<VennStyleProperty> a, List<VennStyleProperty> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}

		for (var i = 0; i < a.Count; i++)
		{
			if (!Same(a[i].Name, b[i].Name) || !Same(a[i].Value, b[i].Value))
			{
				return false;
			}
		}

		return true;
	}

	internal static bool SameIds(IReadOnlyList<string> a, IReadOnlyList<string> b)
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

	private static bool Same(string? a, string? b) => string.Equals(a, b, StringComparison.Ordinal);
}
