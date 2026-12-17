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
	/// <summary>What <c>line-height: normal</c> is of the font size, about what Chromium gives Liberation Sans.</summary>
	private const double NormalLineHeight = 1.15;

	private readonly List<Run> _runs = [];

	/// <summary>Adds a text in a style's font, with its runs of white space as one space each, and gives its index.</summary>
	public int Add(string text, MockupStyle style)
	{
		var collapsed = string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
		_runs.Add(new Run(
			style.Uppercase ? collapsed.ToUpperInvariant() : collapsed,
			new FontSpec(style.FontFamily, style.FontSize, style.FontWeight, style.Italic ? FontStyle.Italic : FontStyle.Normal),
			style.LineHeight == 0 ? style.FontSize * NormalLineHeight : style.LineHeightIsFactor ? style.LineHeight * style.FontSize : style.LineHeight,
			style.NoWrap));
		return _runs.Count - 1;
	}

	public string Text(int index) => _runs[index].Text;

	public FontSpec Font(int index) => _runs[index].Font;

	public double LineHeight(int index) => _runs[index].LineHeight;

	/// <summary>How far under the top of a line its baseline is: the font's ascent under half of the line's leading.</summary>
	public double Baseline(int index)
	{
		var run = _runs[index];
		var metrics = measurer.Measure("x", run.Font);
		return ((run.LineHeight - metrics.Ascent - metrics.Descent) / 2) + metrics.Ascent;
	}

	public double Width(int index, ReadOnlySpan<char> text) => measurer.Measure(text, _runs[index].Font).Width;

	public double MinWidth(int content)
	{
		var run = _runs[content];
		if (run.NoWrap)
		{
			return MaxWidth(content);
		}

		var widest = 0.0;
		foreach (var word in run.Text.AsSpan().Split(' '))
		{
			widest = Math.Max(widest, Width(content, run.Text.AsSpan()[word]));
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
			foreach (var word in text.Split(' '))
			{
				var (offset, length) = word.GetOffsetAndLength(text.Length);
				var wordEnd = offset + length;
				var candidate = Width(index, text[start..wordEnd]);
				if (end >= 0 && candidate > width + 0.01)
				{
					lines.Add(new(start, end - start, lineWidth));
					start = offset;
					candidate = Width(index, text[start..wordEnd]);
				}

				end = wordEnd;
				lineWidth = candidate;
			}

			lines.Add(new(start, end - start, lineWidth));
		}

		run.Lines = lines;
		run.LinesWidth = width;
		return lines;
	}

	private sealed class Run(string text, FontSpec font, double lineHeight, bool noWrap)
	{
		public string Text { get; } = text;

		public FontSpec Font { get; } = font;

		public double LineHeight { get; } = lineHeight;

		public bool NoWrap { get; } = noWrap;

		public List<MockupLine>? Lines { get; set; }

		public double LinesWidth { get; set; }
	}
}
