using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>One line of a text: its place in the text, and its width.</summary>
internal readonly record struct MockupLine(int Start, int Length, double Width);

/// <summary>
/// The texts of a drawing, which <see cref="PwtLayout"/> measures by index. A text breaks at its spaces, and a word
/// wider than its box stays whole.
/// </summary>
internal sealed class MockupTexts(ITextMeasurer measurer) : IPwtContent
{
	/// <summary>
	/// The line gap of the bundled Liberation Sans, of its font size: 67 of its 2048 units. <see cref="ITextMeasurer"/>
	/// gives a font's ascent and descent and no line gap, so every font takes this one.
	/// </summary>
	private const double LineGap = 67.0 / 2048;

	public const string Ellipsis = "…";

	private readonly List<Run> _runs = [];

	/// <summary>Adds a text in a style's font, with its runs of white space as one space each, and gives its index.</summary>
	public int Add(string text, MockupStyle style)
	{
		var collapsed = string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
		var font = Font(style);
		_runs.Add(new Run(style.Uppercase ? collapsed.ToUpperInvariant() : collapsed, font, LineHeight(style, font), style.NoWrap, style.LetterSpacing));
		return _runs.Count - 1;
	}

	/// <summary>The height of a line of text in a style.</summary>
	public double LineHeight(MockupStyle style) => LineHeight(style, Font(style));

	private static FontSpec Font(MockupStyle style) =>
		new(style.FontFamily, style.FontSize, style.FontWeight, style.Italic ? FontStyle.Italic : FontStyle.Normal);

	private double LineHeight(MockupStyle style, FontSpec font)
	{
		if (style.LineHeight != 0)
		{
			return style.LineHeightIsFactor ? style.LineHeight * style.FontSize : style.LineHeight;
		}

		// line-height: normal, as Chromium has it: the ascent, the descent and the line gap, each in whole pixels.
		var metrics = measurer.Measure("x", font);
		return Whole(metrics.Ascent) + Whole(metrics.Descent) + Whole(LineGap * style.FontSize);
	}

	public string Text(int index) => _runs[index].Text;

	public FontSpec Font(int index) => _runs[index].Font;

	public double LineHeight(int index) => _runs[index].LineHeight;

	/// <summary>The space after each character of a run, its <c>letter-spacing</c>.</summary>
	public double LetterSpacing(int index) => _runs[index].LetterSpacing;

	/// <summary>
	/// Where a line's glyphs stand in its height, as Chromium places them: the font's ascent and descent are whole
	/// pixels, and the half of the leading above them is rounded down. <c>Top</c> is from the top of the line to the
	/// top of the ascent, and the baseline is <c>Ascent</c> under that.
	/// </summary>
	public (double Top, double Ascent, double Height) LineBox(int index)
	{
		var run = _runs[index];
		var metrics = measurer.Measure("x", run.Font);
		var ascent = Whole(metrics.Ascent);
		var descent = Whole(metrics.Descent);
		return (Math.Floor((run.LineHeight - ascent - descent) / 2), ascent, ascent + descent);
	}

	/// <summary>How far under the top of a line its baseline is.</summary>
	public double Baseline(int index)
	{
		var (top, ascent, _) = LineBox(index);
		return top + ascent;
	}

	/// <summary>The width of a text in a run's font, with the run's <c>letter-spacing</c> after each character, the last too, as Chromium spaces it.</summary>
	public double Width(int index, ReadOnlySpan<char> text)
	{
		var run = _runs[index];
		var width = measurer.Measure(text, run.Font).Width;
		return run.LetterSpacing == 0 ? width : width + (run.LetterSpacing * Characters(text));
	}

	/// <summary>
	/// How many characters of a line an ellipsis keeps in <paramref name="room"/>, or -1 when the whole line fits. A space
	/// before the ellipsis stays, as Chromium keeps it.
	/// </summary>
	public int Kept(int index, ReadOnlySpan<char> text, double room)
	{
		if (Width(index, text) <= room + 0.01)
		{
			return -1;
		}

		var ellipsis = Width(index, Ellipsis);
		for (var keep = text.Length - 1; keep > 0; keep--)
		{
			if (!char.IsHighSurrogate(text[keep - 1]) && Width(index, text[..keep]) + ellipsis <= room)
			{
				return keep;
			}
		}

		return 0;
	}

	/// <summary>The characters of a text, with a surrogate pair as one.</summary>
	public static int Characters(ReadOnlySpan<char> text)
	{
		var count = 0;
		foreach (var c in text)
		{
			count += char.IsLowSurrogate(c) ? 0 : 1;
		}

		return count;
	}

	public double MinWidth(int content)
	{
		var run = _runs[content];
		if (run.NoWrap)
		{
			return MaxWidth(content);
		}

		var widest = 0.0;
		var text = run.Text.AsSpan();
		var at = 0;
		while (at < text.Length)
		{
			var (end, next) = NextBreak(text, at);
			widest = Math.Max(widest, Width(content, text[at..end]));
			at = next;
		}

		return widest;
	}

	public double MaxWidth(int content) => Width(content, _runs[content].Text);

	public double Height(int content, double width) => Lines(content, width).Count * _runs[content].LineHeight;

	/// <summary>The lines of a text in a box <paramref name="width"/> wide.</summary>
	public IReadOnlyList<MockupLine> Lines(int index, double width)
	{
		var run = _runs[index];
		if (run.Lines is not null && run.LinesWidth == width)
		{
			return run.Lines;
		}

		var text = run.Text.AsSpan();
		var lines = new List<MockupLine>();
		if (run.NoWrap || text.Length == 0)
		{
			if (text.Length > 0)
			{
				lines.Add(new(0, text.Length, Width(index, text)));
			}
		}
		else
		{
			var start = 0;
			var end = -1;
			var lineWidth = 0.0;
			var at = 0;
			while (at < text.Length)
			{
				var (pieceEnd, next) = NextBreak(text, at);
				var candidate = Width(index, text[start..pieceEnd]);
				if (end >= 0 && candidate > width + 0.01)
				{
					lines.Add(new(start, end - start, lineWidth));
					start = at;
					candidate = Width(index, text[start..pieceEnd]);
				}

				end = pieceEnd;
				lineWidth = candidate;
				at = next;
			}

			lines.Add(new(start, end - start, lineWidth));
		}

		run.Lines = lines;
		run.LinesWidth = width;
		return lines;
	}

	/// <summary>
	/// The first place at or after <paramref name="from"/> where a line may end: the end of the piece before it, and
	/// where the next piece starts, which is past a space. A line may end at a space, after a hyphen between a letter
	/// and a letter, after <c>?</c> and <c>!</c> before a letter or a digit, after an en dash, and on either side of an
	/// em dash, as Chromium breaks the text of the corpus. The rest of Unicode's line breaking is not here.
	/// </summary>
	private static (int End, int Next) NextBreak(ReadOnlySpan<char> text, int from)
	{
		for (var i = from; i < text.Length - 1; i++)
		{
			var c = text[i];
			var next = text[i + 1];
			if (c == ' ')
			{
				return (i, i + 1);
			}

			if (next == ' ')
			{
				continue;
			}

			var breaks = c switch
			{
				'-' => i > from && char.IsLetterOrDigit(text[i - 1]) && char.IsLetter(next),
				'?' or '!' => char.IsLetterOrDigit(next),
				'\u2013' => true,
				'\u2014' => next != '\u2014',
				_ => next == '\u2014',
			};
			if (breaks)
			{
				return (i + 1, i + 1);
			}
		}

		return (text.Length, text.Length);
	}

	private static double Whole(double value) => Math.Round(value, MidpointRounding.AwayFromZero);

	private sealed class Run(string text, FontSpec font, double lineHeight, bool noWrap, double letterSpacing)
	{
		public string Text { get; } = text;

		public FontSpec Font { get; } = font;

		public double LineHeight { get; } = lineHeight;

		public bool NoWrap { get; } = noWrap;

		public double LetterSpacing { get; } = letterSpacing;

		public List<MockupLine>? Lines { get; set; }

		public double LinesWidth { get; set; }
	}
}
