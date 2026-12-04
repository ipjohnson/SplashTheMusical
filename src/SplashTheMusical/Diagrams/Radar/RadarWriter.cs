using System.Runtime.InteropServices;
using System.Text;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// Writes a <see cref="RadarDocument"/> as <c>radar.langium</c> reads it: <c>radar-beta</c>, then the title, the
/// accessibility statements, one <c>axis</c> statement per axis, one <c>curve</c> statement per curve and the options
/// that are set, one per line and indented four spaces. A label is written as <see cref="PieWriter"/> writes one, and a
/// number in full, without an exponent, which <c>NUMBER</c> does not read. An entry that names an axis is written
/// without the colon, so that no name reads as the start of an <c>accTitle:</c> statement.
/// </summary>
/// <remarks>
/// A value that no text reads back as itself is refused: a name that the lexer does not read as one <c>ID</c> where it is
/// written, such as a keyword, <c>true</c>, a name that starts with <c>title</c> or a digit, or one with a character
/// outside <c>[-\w]</c>; a title or an accessibility text that the value converter changes, that has a <c>%%</c>, or
/// that mermaid.js rewrites before the lexer reads it; a curve without entries or with entries of both kinds; and a
/// negative or NaN number, which <c>NUMBER</c> does not read. A curve whose entries name axes and leave one out, or name
/// axes when there are none, is refused too, because mermaid.js refuses it.
/// </remarks>
internal static class RadarWriter
{
	private const string Indent = "    ";

	public static void Write(RadarDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		if (RadarParser.EntriesError(CollectionsMarshal.AsSpan(document.Axes), CollectionsMarshal.AsSpan(document.Curves)) is { } entriesError)
		{
			throw new ArgumentException($"mermaid.js refuses the radar chart's curves: {entriesError}.", nameof(document));
		}

		var body = new StringBuilder();
		var names = new List<(int Start, string Name)>();
		body.Append("radar-beta\n");
		if (document.DiagramTitle is { } title)
		{
			var line = title.Length > 0 ? "title " + title : "title";
			CheckLine(line, title, RadarTokenKind.Title);
			body.Append(Indent).Append(line).Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			CheckLine("accTitle: " + accTitle, accTitle, RadarTokenKind.AccTitle);
		}

		if (document.AccessibilityDescription is { } accDescr)
		{
			CheckLine(accDescr.AsSpan().IndexOfAny('\r', '\n') < 0 ? "accDescr: " + accDescr : "accDescr {\n" + accDescr + "\n}", accDescr, RadarTokenKind.AccDescr);
		}

		PreambleWriter.WriteAccessibility(body, document, Indent);
		foreach (var axis in document.Axes)
		{
			body.Append(Indent).Append("axis ");
			WriteName(body, names, axis.Name);
			WriteLabel(body, axis.Label);
			body.Append('\n');
		}

		foreach (var curve in document.Curves)
		{
			body.Append(Indent).Append("curve ");
			WriteName(body, names, curve.Name);
			WriteLabel(body, curve.Label);
			WriteEntries(body, names, curve);
			body.Append('\n');
		}

		if (document.ShowLegend is { } showLegend)
		{
			body.Append(Indent).Append(showLegend ? "showLegend true\n" : "showLegend false\n");
		}

		WriteOption(body, "ticks", document.Ticks);
		WriteOption(body, "max", document.Max);
		WriteOption(body, "min", document.Min);
		if (document.Graticule is { } graticule)
		{
			body.Append(Indent).Append(graticule == RadarGraticule.Polygon ? "graticule polygon\n" : "graticule circle\n");
		}

		var written = body.ToString();
		if (written.Contains("ﬂ°", StringComparison.Ordinal) || written.Contains("¶ß", StringComparison.Ordinal) || !PieWriter.Survives(written))
		{
			throw new ArgumentException($"The text {written} cannot be written so that it reads back as itself.", nameof(document));
		}

		foreach (var (start, name) in names)
		{
			if (!RadarLexer.IsId(written, start, name.Length))
			{
				throw new ArgumentException($"The name {name} of a radar chart does not read back as an ID.", nameof(document));
			}
		}

		output.Append(written);
	}

	private static void WriteName(StringBuilder body, List<(int Start, string Name)> names, string name)
	{
		ArgumentException.ThrowIfNullOrEmpty(name);
		names.Add((body.Length, name));
		body.Append(name);
	}

	private static void WriteLabel(StringBuilder body, string? label)
	{
		if (label is not null)
		{
			body.Append('[');
			PieWriter.WriteLabel(body, label);
			body.Append(']');
		}
	}

	private static void WriteEntries(StringBuilder body, List<(int Start, string Name)> names, RadarCurve curve)
	{
		if (curve.Entries.Count == 0)
		{
			throw new ArgumentException($"The radar curve {curve.Name} has no entries, which radar.langium does not read.", nameof(curve));
		}

		var detailed = curve.Entries[0].Axis is not null;
		body.Append('{');
		for (var i = 0; i < curve.Entries.Count; i++)
		{
			var entry = curve.Entries[i];
			if (entry.Axis is not null != detailed)
			{
				throw new ArgumentException($"The radar curve {curve.Name} has entries with and without an axis, which radar.langium does not read.", nameof(curve));
			}

			if (i > 0)
			{
				body.Append(", ");
			}

			if (entry.Axis is { } axis)
			{
				WriteName(body, names, axis);
				body.Append(' ');
			}

			WriteNumber(body, entry.Value);
		}

		body.Append('}');
	}

	private static void WriteOption(StringBuilder body, string name, double? value)
	{
		if (value is { } number)
		{
			body.Append(Indent).Append(name).Append(' ');
			WriteNumber(body, number);
			body.Append('\n');
		}
	}

	/// <summary><see cref="PieWriter.WriteNumber"/>, refusing negative zero too, because <c>NUMBER</c> has no sign.</summary>
	internal static void WriteNumber(StringBuilder body, double value)
	{
		if (double.IsNaN(value) || double.IsNegative(value))
		{
			throw new ArgumentException($"A radar chart's number {value} is negative or NaN, which radar.langium does not read.", nameof(value));
		}

		PieWriter.WriteNumber(body, value);
	}

	/// <summary>Refuses a value that the statement would not read back as itself.</summary>
	private static void CheckLine(string statement, string value, RadarTokenKind kind)
	{
		var read = new PooledList<char>(statement.Length);
		try
		{
			var length = kind switch
			{
				RadarTokenKind.Title => CommonTerminals.Title(statement),
				RadarTokenKind.AccTitle => CommonTerminals.AccTitle(statement),
				_ => CommonTerminals.AccDescr(statement),
			};
			if (length == statement.Length)
			{
				switch (kind)
				{
					case RadarTokenKind.Title:
						CommonTerminals.TitleValue(statement, ref read);
						break;
					case RadarTokenKind.AccTitle:
						CommonTerminals.AccTitleValue(statement, ref read);
						break;
					default:
						CommonTerminals.AccDescrValue(statement, ref read);
						break;
				}
			}

			if (length != statement.Length || !read.AsSpan().SequenceEqual(value))
			{
				throw new ArgumentException($"The text {value} of a radar chart's {kind} statement does not read back as itself.", nameof(value));
			}
		}
		finally
		{
			read.Dispose();
		}
	}
}
