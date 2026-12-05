// Upstream: packages/mermaid/src/diagrams/timeline/svgDraw.js
using System.Text;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>
/// The text of a timeline node: <c>wrap</c> in <c>svgDraw.js</c>, which breaks it into <c>tspan</c>s no wider than the
/// node, and the <c>getBBox</c> Chromium gives the <c>text</c>.
/// </summary>
/// <remarks>
/// <para>
/// <c>wrap</c> splits the text with <c>/(\s+|&lt;br&gt;)/</c>, which keeps the separators as words, and joins a line's
/// words with a space, so a line keeps every space of the source and two more around each. Chromium collapses them when
/// it measures and draws the line. A word that makes the line wider than the node, or a <c>&lt;br&gt;</c>, starts a
/// <c>tspan</c> that holds that word until the next word replaces its text, and a first word wider than the node
/// leaves the first <c>tspan</c> empty.
/// </para>
/// <para>
/// mermaid.js measures the text with its entity codes as its placeholders, such as <c>ﬂ°quot¶ß</c>, and the SVG shows
/// them as the characters they name.
/// </para>
/// <para>
/// Chromium's box of a line reaches the ascent and descent, each rounded to whole pixels, and the ink of a glyph that
/// goes further below the baseline. <see cref="InkDescent"/> holds those glyphs of Liberation Sans, the oracle's font.
/// A <c>tspan</c> without text adds nothing to the box, and its <c>dy</c> is lost, because the next <c>tspan</c>'s
/// replaces it.
/// </para>
/// </remarks>
internal sealed class TimelineText
{
	private const double FirstLine = 1;
	private const double LineHeight = 1.1;
	private const string Break = "<br>";

	private TimelineText(IReadOnlyList<string> lines, double left, double top, double right, double bottom)
	{
		Lines = lines;
		Left = left;
		Top = top;
		Right = right;
		Bottom = bottom;
	}

	/// <summary>The text of each <c>tspan</c> as the SVG shows it. The first has <c>dy="1em"</c> and the others <c>dy="1.1em"</c>.</summary>
	public IReadOnlyList<string> Lines { get; }

	/// <summary>The box of the text around its origin, empty when no line has text.</summary>
	public double Left { get; }

	public double Top { get; }

	public double Right { get; }

	public double Bottom { get; }

	public double Height => Bottom - Top;

	public bool IsEmpty => Bottom <= Top && Right <= Left;

	/// <summary>
	/// Wraps <paramref name="text"/> at <paramref name="width"/> and measures it in <paramref name="font"/> with
	/// <c>dominant-baseline: middle</c>, as <c>drawNode</c> and <c>getVirtualNodeHeight</c> do.
	/// </summary>
	public static TimelineText Of(string text, double width, ITextMeasurer measurer, in FontSpec font, Checkpoint checkpoint)
	{
		var words = Words(text);
		var raw = new List<string> { "" };
		var line = new List<string>();
		foreach (var word in words)
		{
			checkpoint.Check();
			line.Add(word);
			var joined = Joined(line);
			raw[^1] = joined;
			if (Width(joined, measurer, font) > width || word == Break)
			{
				line.RemoveAt(line.Count - 1);
				raw[^1] = Joined(line);
				line.Clear();
				line.Add(word == Break ? "" : word);
				raw.Add(word);
			}
		}

		var lines = new string[raw.Count];
		for (var i = 0; i < raw.Count; i++)
		{
			lines[i] = Shown(raw[i]);
		}

		var metrics = measurer.Measure("x", font);
		var ascent = JsMath.Round(metrics.Ascent);
		var descent = JsMath.Round(metrics.Descent);
		var shift = metrics.XHeight > 0 ? metrics.XHeight / 2 : font.Size / 4;
		double? first = null;
		double last = 0;
		double baseline = 0;
		double half = 0;
		string? lastText = null;
		for (var i = 0; i < raw.Count; i++)
		{
			var collapsed = Collapsed(Measured(raw[i]));
			if (collapsed.Length == 0)
			{
				continue;
			}

			baseline += font.Size * (first is null && i == 0 ? FirstLine : LineHeight);
			first ??= baseline;
			last = baseline;
			lastText = collapsed;
			half = Math.Max(half, Width(collapsed, measurer, font) / 2);
		}

		if (first is not { } top || lastText is null)
		{
			return new TimelineText(lines, 0, 0, 0, 0);
		}

		var ink = 0.0;
		foreach (var c in lastText)
		{
			ink = Math.Max(ink, InkDescent(c) * font.Size);
		}

		return new TimelineText(lines, -half, top + shift - ascent, half, last + shift + Math.Max(descent, ink));
	}

	/// <summary>The width <c>getComputedTextLength</c> gives a line: its text with the spaces collapsed.</summary>
	public static double Width(string line, ITextMeasurer measurer, in FontSpec font)
	{
		var collapsed = Collapsed(Measured(line));
		return collapsed.Length == 0 ? 0 : Math.Ceiling(measurer.Measure(collapsed, font).Width * 64) / 64;
	}

	/// <summary>A db text as the SVG shows it, with mermaid.js's entity codes as the characters they name.</summary>
	public static string Shown(string text) => text.Length == 0 ? text : EntityCodes.Decode(text);

	/// <summary>A db text as mermaid.js measures it, with its entity codes as their placeholders.</summary>
	public static string Measured(string text) => XyChartEntities.Encode(text);

	/// <summary>
	/// How far below the baseline, in ems, the ink of a glyph of Liberation Sans reaches when it reaches past the
	/// rounded descent of a 16 pixel font, or 0.
	/// </summary>
	public static double InkDescent(char c) => c switch
	{
		'(' or ')' => 424.0 / 2048,
		'Q' => 387.0 / 2048,
		'_' => 407.0 / 2048,
		'|' => 434.0 / 2048,
		'[' or ']' or '{' or '}' or 'g' or 'j' or 'p' or 'q' or 'y' => 425.0 / 2048,
		_ => 0,
	};

	/// <summary><c>text.split(/(\s+|&lt;br&gt;)/)</c>: the text between the separators, and each separator.</summary>
	private static List<string> Words(string text)
	{
		var words = new List<string>();
		var start = 0;
		var i = 0;
		while (i < text.Length)
		{
			var end = i;
			while (end < text.Length && IsJsSpace(text[end]))
			{
				end++;
			}

			if (end == i && string.CompareOrdinal(text, i, Break, 0, Break.Length) == 0)
			{
				end = i + Break.Length;
			}

			if (end == i)
			{
				i++;
				continue;
			}

			words.Add(text[start..i]);
			words.Add(text[i..end]);
			start = i = end;
		}

		words.Add(text[start..]);
		return words;
	}

	/// <summary><c>line.join(' ').trim()</c>.</summary>
	private static string Joined(List<string> line)
	{
		var builder = new StringBuilder();
		for (var i = 0; i < line.Count; i++)
		{
			if (i > 0)
			{
				builder.Append(' ');
			}

			builder.Append(line[i]);
		}

		var start = 0;
		var end = builder.Length;
		while (start < end && IsJsSpace(builder[start]))
		{
			start++;
		}

		while (end > start && IsJsSpace(builder[end - 1]))
		{
			end--;
		}

		return builder.ToString(start, end - start);
	}

	/// <summary>A line as Chromium lays out SVG text: tabs and line breaks as spaces, runs of spaces as one, and none at the ends.</summary>
	private static string Collapsed(string line)
	{
		var builder = new StringBuilder(line.Length);
		var space = false;
		foreach (var c in line)
		{
			if (c is ' ' or '\t' or '\n' or '\r')
			{
				space = builder.Length > 0;
				continue;
			}

			if (space)
			{
				builder.Append(' ');
				space = false;
			}

			builder.Append(c);
		}

		return builder.ToString();
	}

	/// <summary>JavaScript's <c>\s</c>, which <c>trim</c> also removes.</summary>
	private static bool IsJsSpace(char c) => c is ' ' or '\t' or '\n' or '\v' or '\f' or '\r' or (char)0xa0 or (char)0x1680
		or (>= (char)0x2000 and <= (char)0x200a) or (char)0x2028 or (char)0x2029 or (char)0x202f or (char)0x205f or (char)0x3000 or (char)0xfeff;
}
