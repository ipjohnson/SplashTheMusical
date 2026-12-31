using SplashTheMusical.Layout.PickwickTriplets;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// One line of a text: its place in the text, its width, how far its top is under the text's top, its height, and
/// how far under its top its baseline is.
/// </summary>
internal readonly struct MockupLine(int start, int length, double width, double top, double height, double baseline)
{
	public int Start { get; } = start;

	public int Length { get; } = length;

	public double Width { get; } = width;

	public double Top { get; } = top;

	public double Height { get; } = height;

	public double Baseline { get; } = baseline;
}

/// <summary>
/// A part of a text in one style: the element's own text, with <see cref="Owner"/> <c>null</c>, or the text of the run
/// <see cref="Owner"/>. <see cref="Above"/> and <see cref="Below"/> are what the part and the runs around it need of a
/// line's height over and under its baseline, as CSS's inline boxes do.
/// </summary>
internal sealed class MockupSegment(int start, int length, MockupStyle style, FontSpec font, MockupNode? owner, double above, double below)
{
	public int Start { get; } = start;

	public int Length { get; } = length;

	public MockupStyle Style { get; } = style;

	public FontSpec Font { get; } = font;

	public MockupNode? Owner { get; } = owner;

	public double Above { get; } = above;

	public double Below { get; } = below;

	public int End => Start + Length;

	public MockupSegment WithLength(int length) => new(Start, length, Style, Font, Owner, Above, Below);
}

/// <summary>The part of a segment on one line, with its place from the line's start and its width.</summary>
internal readonly struct MockupFragment(MockupSegment segment, int start, int length, double x, double width)
{
	public MockupSegment Segment { get; } = segment;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public double X { get; } = x;

	public double Width { get; } = width;
}

/// <summary>
/// The texts of a drawing, which <see cref="PwtLayout"/> measures by index. A text is one or more segments, each in its
/// own font. It breaks at its spaces, in any segment, and a word wider than its box stays whole.
/// </summary>
internal sealed class MockupTexts(ITextMeasurer measurer) : IPwtContent
{
	/// <summary>
	/// The line gap of the bundled Liberation Sans, of its font size: 67 of its 2048 units. <see cref="ITextMeasurer"/>
	/// gives a font's ascent and descent and no line gap, so every font takes this one.
	/// </summary>
	private const double LineGap = 67.0 / 2048;

	public const string Ellipsis = "…";

	private readonly List<Entry> _entries = [];

	/// <summary>Adds a text in a style's font, with its runs of white space as one space each unless the style keeps them, and gives its index.</summary>
	public int Add(string text, MockupStyle style) => Add([new MockupPiece(text, style, null)], style);

	/// <summary>
	/// Adds a text of pieces in their own styles, which is one text in <paramref name="style"/>, the element's, and gives
	/// its index. A run of white space is one space across pieces too, and the text has none at either end. A break is a
	/// <c>\n</c> in the text, in no segment, with no space on either side. A break at the end ends the last line and
	/// starts none, as a <c>br</c> does in CSS. A style that keeps spaces, <c>white-space: pre</c>, keeps each space
	/// and each line break of the pieces. Such a line break is a break inside its piece's segment. A tab is spaces to
	/// the next column of 8, which is CSS's <c>tab-size</c> in a monospaced font.
	/// </summary>
	public int Add(List<MockupPiece> pieces, MockupStyle style)
	{
		var font = FontOf(style);
		var (strutAbove, strutBelow) = InlineBox(font, LineHeightOf(style, font));
		var text = new System.Text.StringBuilder();
		var segments = new List<MockupSegment>();
		var keeps = style.KeepsSpaces;
		var space = true;
		foreach (var piece in pieces)
		{
			if (piece.Break)
			{
				if (!keeps)
				{
					TrimSpace(text, segments);
				}

				text.Append('\n');
				space = true;
				continue;
			}

			var start = text.Length;
			foreach (var c in piece.Text)
			{
				if (keeps)
				{
					Keep(text, c);
				}
				else if (char.IsWhiteSpace(c))
				{
					if (!space)
					{
						text.Append(' ');
						space = true;
					}
				}
				else
				{
					text.Append(c);
					space = false;
				}
			}

			if (text.Length == start)
			{
				continue;
			}

			if (segments.Count > 0 && segments[^1] is { } last && last.End == start && ReferenceEquals(last.Owner, piece.Owner) && ReferenceEquals(last.Style, piece.Style))
			{
				segments[^1] = last.WithLength(text.Length - last.Start);
				continue;
			}

			var (above, below) = (strutAbove, strutBelow);
			for (var owner = piece.Owner; owner is { IsRun: true }; owner = owner.Parent)
			{
				var ownerFont = FontOf(owner.Style);
				var (a, b) = InlineBox(ownerFont, LineHeightOf(owner.Style, ownerFont));
				(above, below) = (Math.Max(above, a), Math.Max(below, b));
			}

			segments.Add(new MockupSegment(start, text.Length - start, piece.Style, FontOf(piece.Style), piece.Owner, above, below));
		}

		if (!keeps)
		{
			TrimSpace(text, segments);
		}

		if (text.Length > 0 && text[^1] == '\n')
		{
			text.Length--;
			Shorten(segments, text.Length);
		}

		_entries.Add(new Entry(style.Uppercase ? text.ToString().ToUpperInvariant() : text.ToString(), [.. segments], font, LineHeightOf(style, font), strutAbove, style.NoWrap, keeps, style.LetterSpacing));
		return _entries.Count - 1;
	}

	/// <summary>Adds a character of a text that keeps its spaces: a tab as spaces to the next column of 8, and no carriage return.</summary>
	private static void Keep(System.Text.StringBuilder text, char c)
	{
		if (c == '\t')
		{
			var column = 0;
			while (column < text.Length && text[text.Length - 1 - column] != '\n')
			{
				column++;
			}

			text.Append(' ', 8 - (column % 8));
		}
		else if (c != '\r')
		{
			text.Append(c);
		}
	}

	/// <summary>Takes a space off the end of the text and of its last segment, which holds it.</summary>
	private static void TrimSpace(System.Text.StringBuilder text, List<MockupSegment> segments)
	{
		if (text.Length == 0 || text[^1] != ' ')
		{
			return;
		}

		text.Length--;
		Shorten(segments, text.Length);
	}

	/// <summary>Ends the last segment at <paramref name="end"/>, the text's new end, when it reached past it.</summary>
	private static void Shorten(List<MockupSegment> segments, int end)
	{
		if (segments.Count == 0 || segments[^1].End <= end)
		{
			return;
		}

		var last = segments[^1];
		if (last.Start >= end)
		{
			segments.RemoveAt(segments.Count - 1);
		}
		else
		{
			segments[^1] = last.WithLength(end - last.Start);
		}
	}

	public string Text(int index) => _entries[index].Text;

	/// <summary>The font of the element that holds the text, which a text without runs is drawn in.</summary>
	public FontSpec Font(int index) => _entries[index].Font;

	/// <summary>The line height of the element that holds the text, which every line of a text without runs has.</summary>
	public double LineHeight(int index) => _entries[index].LineHeight;

	/// <summary>The height of a line of text in a style.</summary>
	public double LineHeight(MockupStyle style) => LineHeightOf(style, FontOf(style));

	/// <summary>The space after each character of a text, its element's <c>letter-spacing</c>.</summary>
	public double LetterSpacing(int index) => _entries[index].LetterSpacing;

	public IReadOnlyList<MockupSegment> Segments(int index) => _entries[index].Segments;

	/// <summary>
	/// Whether the text is of more than one style, has a break or keeps its spaces, so it is drawn a part at a time and
	/// a viewer collapses none of its spaces.
	/// </summary>
	public bool HasRuns(int index)
	{
		var entry = _entries[index];
		var segments = entry.Segments;
		return segments.Length > 1 || (segments.Length == 1 && segments[0].Owner is not null) || entry.KeepsSpaces || entry.Text.Contains('\n');
	}

	/// <summary>Whether the text keeps its spaces, as <c>white-space: pre</c> does.</summary>
	public bool KeepsSpaces(int index) => _entries[index].KeepsSpaces;

	/// <summary>
	/// Where a line's glyphs stand in its height, as Chromium places them: the font's ascent and descent are whole
	/// pixels, and the half of the leading above them is rounded down. <c>Top</c> is from the top of the line to the
	/// top of the ascent, and the baseline is <c>Ascent</c> under that.
	/// </summary>
	public (double Top, double Ascent, double Height) LineBox(int index)
	{
		var entry = _entries[index];
		var (ascent, height) = Glyphs(entry.Font);
		return (entry.StrutAbove - ascent, ascent, height);
	}

	/// <summary>How far under the top of a line of the element's font its baseline is.</summary>
	public double Baseline(int index) => _entries[index].StrutAbove;

	/// <summary>A font's ascent and the height of its glyphs, its ascent and descent, each in whole pixels as Chromium has them.</summary>
	public (double Ascent, double Height) Glyphs(FontSpec font)
	{
		var metrics = measurer.Measure("x", font);
		var ascent = Whole(metrics.Ascent);
		return (ascent, ascent + Whole(metrics.Descent));
	}

	/// <summary>The width of a text in the element's font, with its <c>letter-spacing</c> after each character, the last too, as Chromium spaces it.</summary>
	public double Width(int index, ReadOnlySpan<char> text)
	{
		var entry = _entries[index];
		var width = measurer.Measure(text, entry.Font).Width;
		return entry.LetterSpacing == 0 ? width : width + (entry.LetterSpacing * Characters(text));
	}

	/// <summary>The width of the characters from <paramref name="start"/> to <paramref name="end"/>, each part in its segment's font.</summary>
	public double Width(int index, int start, int end) => RangeWidth(_entries[index], start, end);

	/// <summary>
	/// How many characters of the text from <paramref name="start"/> an ellipsis keeps in <paramref name="room"/>, or -1
	/// when all <paramref name="length"/> fit. The ellipsis is in the element's font. A space before it stays, as
	/// Chromium keeps it.
	/// </summary>
	public int Kept(int index, int start, int length, double room)
	{
		var entry = _entries[index];
		if (RangeWidth(entry, start, start + length) <= room + 0.01)
		{
			return -1;
		}

		var ellipsis = Width(index, Ellipsis);
		for (var keep = length - 1; keep > 0; keep--)
		{
			if (!char.IsHighSurrogate(entry.Text[start + keep - 1]) && RangeWidth(entry, start, start + keep) + ellipsis <= room)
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
		var entry = _entries[content];
		if (entry.NoWrap)
		{
			return MaxWidth(content);
		}

		var widest = 0.0;
		var text = entry.Text.AsSpan();
		var at = 0;
		while (at < text.Length)
		{
			var (end, next) = NextBreak(text, at);
			widest = Math.Max(widest, RangeWidth(entry, at, end));
			at = next;
		}

		return widest;
	}

	/// <summary>The width of the widest line between two breaks.</summary>
	public double MaxWidth(int content)
	{
		var entry = _entries[content];
		var text = entry.Text.AsSpan();
		var widest = 0.0;
		var start = 0;
		while (true)
		{
			var end = HardEnd(text, start);
			widest = Math.Max(widest, RangeWidth(entry, start, end));
			if (end == text.Length)
			{
				return widest;
			}

			start = end + 1;
		}
	}

	/// <summary>Where the line that starts at <paramref name="start"/> ends at the latest: at the next break, or at the text's end.</summary>
	private static int HardEnd(ReadOnlySpan<char> text, int start)
	{
		var at = text[start..].IndexOf('\n');
		return at < 0 ? text.Length : start + at;
	}

	public double Height(int content, double width)
	{
		var lines = Lines(content, width);
		return lines.Count == 0 ? 0 : lines[^1].Top + lines[^1].Height;
	}

	/// <summary>The lines of a text in a box <paramref name="width"/> wide.</summary>
	public IReadOnlyList<MockupLine> Lines(int index, double width)
	{
		var entry = _entries[index];
		if (entry.Lines is not null && entry.LinesWidth == width)
		{
			return entry.Lines;
		}

		var text = entry.Text.AsSpan();
		var lines = new List<MockupLine>();
		var from = 0;
		while (text.Length > 0)
		{
			var to = HardEnd(text, from);
			Wrap(entry, lines, from, to, width);
			if (to == text.Length)
			{
				break;
			}

			from = to + 1;
		}

		entry.Lines = lines;
		entry.LinesWidth = width;
		return lines;
	}

	/// <summary>
	/// The lines of the text from <paramref name="from"/> to <paramref name="to"/>, which no break is between. An empty
	/// one, between two breaks, is a line as tall as the element's strut.
	/// </summary>
	private void Wrap(Entry entry, List<MockupLine> lines, int from, int to, double width)
	{
		if (entry.NoWrap || to == from)
		{
			AddLine(entry, lines, from, to, RangeWidth(entry, from, to));
			return;
		}

		var text = entry.Text.AsSpan(0, to);
		var start = from;
		var end = -1;
		var lineWidth = 0.0;
		var at = from;
		while (at < to)
		{
			var (pieceEnd, next) = NextBreak(text, at);
			var candidate = RangeWidth(entry, start, pieceEnd);
			if (end >= 0 && candidate > width + 0.01)
			{
				AddLine(entry, lines, start, end, lineWidth);
				start = at;
				candidate = RangeWidth(entry, start, pieceEnd);
			}

			end = pieceEnd;
			lineWidth = candidate;
			at = next;
		}

		AddLine(entry, lines, start, end, lineWidth);
	}

	/// <summary>The parts of each segment on a line, in the order of the text, with their places from the line's start.</summary>
	public void Fragments(int index, MockupLine line, List<MockupFragment> into)
	{
		var entry = _entries[index];
		var end = line.Start + line.Length;
		foreach (var segment in entry.Segments)
		{
			var from = Math.Max(line.Start, segment.Start);
			var to = Math.Min(end, segment.End);
			if (to > from)
			{
				into.Add(new MockupFragment(segment, from, to - from, RangeWidth(entry, line.Start, from), RangeWidth(entry, from, to)));
			}
		}
	}

	/// <summary>
	/// Adds the line from <paramref name="start"/> to <paramref name="end"/>, as tall as CSS's line box: the most that the
	/// element's own font, its strut, and each segment on the line with the runs around it need over and under the
	/// baseline.
	/// </summary>
	private static void AddLine(Entry entry, List<MockupLine> lines, int start, int end, double width)
	{
		var above = entry.StrutAbove;
		var below = entry.LineHeight - entry.StrutAbove;
		foreach (var segment in entry.Segments)
		{
			if (segment.Start < end && segment.End > start)
			{
				above = Math.Max(above, segment.Above);
				below = Math.Max(below, segment.Below);
			}
		}

		var top = lines.Count == 0 ? 0 : lines[^1].Top + lines[^1].Height;
		lines.Add(new MockupLine(start, end - start, width, top, above + below, above));
	}

	private double RangeWidth(Entry entry, int start, int end)
	{
		if (end <= start)
		{
			return 0;
		}

		var text = entry.Text.AsSpan();
		var width = 0.0;
		foreach (var segment in entry.Segments)
		{
			var from = Math.Max(start, segment.Start);
			var to = Math.Min(end, segment.End);
			if (to > from)
			{
				width += measurer.Measure(text[from..to], segment.Font).Width;
			}
		}

		return entry.LetterSpacing == 0 ? width : width + (entry.LetterSpacing * Characters(text[start..end]));
	}

	public static FontSpec FontOf(MockupStyle style) =>
		new(style.FontFamily, style.FontSize, style.FontWeight, style.Italic ? FontStyle.Italic : FontStyle.Normal);

	/// <summary>A style's line height in pixels. <c>normal</c> is Chromium's: the ascent, the descent and the line gap, each in whole pixels.</summary>
	private double LineHeightOf(MockupStyle style, FontSpec font)
	{
		if (style.LineHeight == 0)
		{
			var metrics = measurer.Measure("x", font);
			return Whole(metrics.Ascent) + Whole(metrics.Descent) + Whole(LineGap * font.Size);
		}

		return style.LineHeightIsFactor ? style.LineHeight * font.Size : style.LineHeight;
	}

	/// <summary>What an inline box of a font and a line height needs over and under the baseline, with the half of its leading above rounded down.</summary>
	private (double Above, double Below) InlineBox(FontSpec font, double lineHeight)
	{
		var (ascent, height) = Glyphs(font);
		var above = Math.Floor((lineHeight - height) / 2) + ascent;
		return (above, lineHeight - above);
	}

	/// <summary>
	/// The first place at or after <paramref name="from"/> where a line may end: the end of the piece before it, and
	/// where the next piece starts, which is past a space. A line may end at a space, after a hyphen between a letter
	/// and a letter, after <c>?</c> and <c>!</c> before a letter or a digit, after an en dash, and on either side of an
	/// em dash, as Chromium breaks the text of the corpus. The rest of Unicode's line breaking is not here. A line
	/// ends at a break too, which <see cref="Lines"/> makes it end at.
	/// </summary>
	private static (int End, int Next) NextBreak(ReadOnlySpan<char> text, int from)
	{
		for (var i = from; i < text.Length - 1; i++)
		{
			var c = text[i];
			var next = text[i + 1];
			if (c is ' ' or '\n')
			{
				return (i, i + 1);
			}

			if (next is ' ' or '\n')
			{
				continue;
			}

			var breaks = c switch
			{
				'-' => i > from && char.IsLetterOrDigit(text[i - 1]) && char.IsLetter(next),
				'?' or '!' => char.IsLetterOrDigit(next),
				'–' => true,
				'—' => next != '—',
				_ => next == '—',
			};
			if (breaks)
			{
				return (i + 1, i + 1);
			}
		}

		return (text.Length, text.Length);
	}

	private static double Whole(double value) => Math.Round(value, MidpointRounding.AwayFromZero);

	private sealed class Entry(string text, MockupSegment[] segments, FontSpec font, double lineHeight, double strutAbove, bool noWrap, bool keepsSpaces, double letterSpacing)
	{
		public string Text { get; } = text;

		public MockupSegment[] Segments { get; } = segments;

		public FontSpec Font { get; } = font;

		public double LineHeight { get; } = lineHeight;

		/// <summary>How far over the baseline a line of the element's font reaches, which is where its baseline is.</summary>
		public double StrutAbove { get; } = strutAbove;

		public bool NoWrap { get; } = noWrap;

		public bool KeepsSpaces { get; } = keepsSpaces;

		public double LetterSpacing { get; } = letterSpacing;

		public List<MockupLine>? Lines { get; set; }

		public double LinesWidth { get; set; }
	}
}

/// <summary>
/// A text of a line in the style it is drawn in, and the run it is the text of, or <c>null</c> for the element's own.
/// A piece that is a break, a <c>br</c>, has no text and ends the line.
/// </summary>
internal readonly struct MockupPiece(string text, MockupStyle style, MockupNode? owner, bool isBreak = false)
{
	public string Text { get; } = text;

	public MockupStyle Style { get; } = style;

	public MockupNode? Owner { get; } = owner;

	public bool Break { get; } = isBreak;
}
