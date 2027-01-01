using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// Writes an <see cref="XyChartDocument"/> as <c>xychart.jison</c> reads it: the header with its orientation, the
/// title and the accessibility text, then one statement per line in order. Every text is quoted, so it keeps its
/// space, and every number is written without an exponent, which the grammar's numbers do not have. The annotations of a
/// statement stand above it.
/// </summary>
/// <remarks>
/// A document that no text reads back as itself is refused: an empty text or one with a <c>"</c>, which no quoted text
/// holds, an axis with neither a title nor data, an x-axis with both categories and a range, a y-axis with categories,
/// an empty list of categories or values, a number that is not finite, an accessibility text that is empty, not
/// trimmed, or a description on more than one line with a <c>}</c>, and text that mermaid.js changes before the lexer
/// reads it. So is an annotation that reads back as another one or above another statement.
/// </remarks>
internal static class XyChartWriter
{
	public static void Write(XyChartDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		var start = output.Length;
		var annotated = Append(document, output);
		var text = output.ToString(start, output.Length - start);
		if (annotated)
		{
			CheckReadsBack(text);
		}
		else
		{
			CheckPrepared(text);
		}
	}

	/// <summary>Appends the text and returns whether a statement has an annotation.</summary>
	private static bool Append(XyChartDocument document, StringBuilder output)
	{
		output.Append(document.Beta ? "xychart-beta" : "xychart");
		if (document.Orientation is { } orientation)
		{
			output.Append(orientation == XyChartOrientation.Horizontal ? " horizontal" : " vertical");
		}

		output.Append('\n');
		if (document.DiagramTitle is { } title)
		{
			output.Append("  title ");
			Quoted(title, output);
			output.Append('\n');
		}

		if (document.AccessibilityTitle is { } accTitle)
		{
			if (!IsTrimmedLine(accTitle))
			{
				throw new ArgumentException($"The accessibility title {accTitle} cannot be written so that it reads back as itself.", nameof(document));
			}

			output.Append("  accTitle: ").Append(accTitle).Append('\n');
		}

		if (document.AccessibilityDescription is { } description)
		{
			WriteDescription(description, output);
		}

		var annotated = false;
		foreach (var statement in document.Statements)
		{
			if (statement is not null && statement.Annotations.Count > 0)
			{
				annotated = true;
				AnnotationWriter.Write(output, statement.Annotations, "  ");
			}

			switch (statement)
			{
				case XyChartAxis axis:
					WriteAxis(axis, output);
					break;
				case XyChartPlot plot:
					WritePlot(plot, output);
					break;
				default:
					throw new ArgumentException($"The statement {statement} is not an axis or a plot.", nameof(document));
			}
		}

		return annotated;
	}

	/// <summary>
	/// Refuses text that does not read as a chart whose text it is. <see cref="CheckPrepared"/> cannot hold text with
	/// annotations, because mermaid.js takes comments out before the lexer reads it.
	/// </summary>
	private static void CheckReadsBack(string text)
	{
		var read = new StringBuilder(text.Length);
		if (XyChartParser.Parse(text, new DiagramParseContext("xychart", 0, ResourceLimits.Unlimited, [])) is { } document)
		{
			_ = Append(document, read);
		}

		if (read.ToString() != text)
		{
			throw new ArgumentException($"The text {text} has a value or an annotation that does not read back as itself.", nameof(text));
		}
	}

	private static void WriteDescription(string description, StringBuilder output)
	{
		if (IsTrimmedLine(description))
		{
			output.Append("  accDescr: ").Append(description).Append('\n');
		}
		else if (description.Length > 0 && StateLexer.Trim(description).Length == description.Length && !description.Contains('}', StringComparison.Ordinal))
		{
			output.Append("  accDescr {\n").Append(description).Append("\n  }\n");
		}
		else
		{
			throw new ArgumentException($"The description {description} cannot be written so that it reads back as itself.", nameof(description));
		}
	}

	private static void WriteAxis(XyChartAxis axis, StringBuilder output)
	{
		output.Append(axis.Axis == XyChartAxisKind.X ? "  x-axis" : "  y-axis");
		if (axis.Title is null && axis.Categories is null && axis.Range is null)
		{
			throw new ArgumentException("An axis needs a title, categories or a range.", nameof(axis));
		}

		if (axis.Title is { } title)
		{
			output.Append(' ');
			Quoted(title, output);
		}

		if (axis.Categories is { } categories)
		{
			if (axis.Axis == XyChartAxisKind.Y || axis.Range is not null)
			{
				throw new ArgumentException("Only an x-axis has categories, and then no range.", nameof(axis));
			}

			if (categories.Count == 0)
			{
				throw new ArgumentException("An axis's categories need one category.", nameof(axis));
			}

			output.Append(" [");
			for (var i = 0; i < categories.Count; i++)
			{
				if (i > 0)
				{
					output.Append(", ");
				}

				Quoted(categories[i], output);
			}

			output.Append(']');
		}

		if (axis.Range is { } range)
		{
			output.Append(' ');
			WriteNumber(range.Min, output);
			output.Append(" --> ");
			WriteNumber(range.Max, output);
		}

		output.Append('\n');
	}

	private static void WritePlot(XyChartPlot plot, StringBuilder output)
	{
		if (plot.Points.Count == 0)
		{
			throw new ArgumentException("A plot needs one value.", nameof(plot));
		}

		output.Append(plot.Kind == XyChartPlotKind.Line ? "  line" : "  bar");
		if (plot.Title is { } title)
		{
			output.Append(' ');
			Quoted(title, output);
		}

		output.Append(" [");
		for (var i = 0; i < plot.Points.Count; i++)
		{
			if (i > 0)
			{
				output.Append(", ");
			}

			var point = plot.Points[i];
			WriteNumber(point.Value, output);
			if (point.Label is { } label)
			{
				output.Append(' ');
				Quoted(label, output);
			}
		}

		output.Append("]\n");
	}

	private static void Quoted(string text, StringBuilder output)
	{
		if (text.Length == 0 || text.Contains('"', StringComparison.Ordinal))
		{
			throw new ArgumentException($"The text {text} is empty or has a \", which no quoted text holds.", nameof(text));
		}

		output.Append('"').Append(text).Append('"');
	}

	/// <summary>
	/// The shortest text that reads back as <paramref name="value"/>, in <c>[+-]?(?:\d+(?:\.\d+)?|\.\d+)</c>, which has no
	/// exponent.
	/// </summary>
	internal static void WriteNumber(double value, StringBuilder output)
	{
		if (!double.IsFinite(value))
		{
			throw new ArgumentException($"The number {value} is not finite.", nameof(value));
		}

		var text = value.ToString("R", CultureInfo.InvariantCulture);
		var exponentAt = text.IndexOf('E', StringComparison.Ordinal);
		if (exponentAt < 0)
		{
			output.Append(text);
			return;
		}

		var exponent = int.Parse(text.AsSpan(exponentAt + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
		var mantissa = text.AsSpan(0, exponentAt);
		if (mantissa[0] == '-')
		{
			output.Append('-');
			mantissa = mantissa[1..];
		}

		var point = mantissa.IndexOf('.');
		var digits = point < 0 ? mantissa.ToString() : string.Concat(mantissa[..point], mantissa[(point + 1)..]);
		var at = (point < 0 ? mantissa.Length : point) + exponent;
		if (at <= 0)
		{
			output.Append("0.").Append('0', -at).Append(digits);
		}
		else if (at >= digits.Length)
		{
			output.Append(digits).Append('0', at - digits.Length);
		}
		else
		{
			output.Append(digits, 0, at).Append('.').Append(digits, at, digits.Length - at);
		}
	}

	private static bool IsTrimmedLine(string text) =>
		text.Length > 0 && !text.Contains('\n', StringComparison.Ordinal) && StateLexer.Trim(text).Length == text.Length;

	/// <summary>
	/// Refuses text that mermaid.js changes before the lexer reads it: <see cref="FlowchartText.Prepare"/>, with its
	/// entity placeholders turned back, must give the text and the line end it adds.
	/// </summary>
	private static void CheckPrepared(string text)
	{
		var prepared = new PooledChars(text.Length + 16);
		var restored = new PooledChars(text.Length + 16);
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
}
