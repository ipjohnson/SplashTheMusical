using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>Measures the blocks of a figure, with everything that stands in them.</summary>
internal sealed class FigureCards(FigureDocument document, FigureTexts texts, DiagramTones tones, string fontFamily, ITextMeasurer measurer)
{
	/// <summary>What a height is a multiple of, so the middle of a block is on the grid of 4 too.</summary>
	public const double HeightStep = 8;

	/// <summary>The room at the left and the right of a card's texts.</summary>
	public const double Padding = 14;

	/// <summary>The same for an end, which has round sides.</summary>
	public const double EndPadding = 20;

	public const double SignSize = 14;

	/// <summary>The gap between a name and the sign, the number or a mark beside it.</summary>
	public const double Gap = 6;

	private const double PaddingTop = 12;
	private const double PaddingBottom = 10;
	private const double Corner = 6;
	private const double EndCorner = 24;
	private const double PillPadding = 7;
	private const double LeastPill = 16;
	private const double SmallGap = 2;

	/// <summary>The smallest multiple of <paramref name="step"/> that is not less than <paramref name="value"/>.</summary>
	public static double Up(double value, double step = HeightStep) => Math.Ceiling(value / step) * step;

	/// <summary>The block in a card of a width.</summary>
	/// <param name="number">The block's number on the path, or 0.</param>
	/// <param name="numbers">The blocks on the path, whose names start at one distance from their cards.</param>
	public FigureCard Measure(FigureBlock block, double width, int number = 0, int numbers = 0)
	{
		var card = new FigureCard(block, FigureTones.OfRole(document, FigureTones.RoleOf(block)), width) { Number = number };
		var padding = block.End ? EndPadding : Padding;
		var right = width - padding;
		var used = PlaceHead(card, padding, right, PaddingTop + FigureShapes.TopRoom(block.Shape), numbers, out var y);
		y = Add(card, FigureTextKind.Sentence, FigureTexts.Runs(block.Sentence), padding, right, y, SmallGap, ref used);
		for (var i = 0; i < block.Rows.Count; i++)
		{
			var row = block.Rows[i];
			var runs = new List<FigureRun>();
			if (row.Heading is { } heading)
			{
				runs.AddRange(FigureTexts.Runs(heading + ":", bold: true));
				runs.Add(new FigureRun(" "));
			}

			runs.AddRange(FigureTexts.Runs(row.Text));
			y = Add(card, FigureTextKind.Row, runs, padding, right, y, i == 0 ? Gap : SmallGap, ref used);
		}

		foreach (var note in block.Notes)
		{
			y = Add(card, FigureTextKind.Note, FigureTexts.Runs(note), padding, right, y, Gap, ref used);
		}

		card.LeastWidth = used + (2 * padding);
		card.Height = Up(y + PaddingBottom + FigureShapes.BottomRoom(block.Shape));
		card.Radius = block.End ? Math.Min(EndCorner, card.Height / 2) : Corner;
		return card;
	}

	/// <summary>The least width of a block in which no word breaks.</summary>
	public double WordWidth(FigureBlock block)
	{
		var sign = tones[FigureTones.OfRole(document, FigureTones.RoleOf(block))].Sign == ToneSign.None ? 0 : SignSize + Gap;
		var word = texts.WidestWord(FigureTextKind.Name, FigureTexts.Runs(block.Names)) + sign;
		word = Math.Max(word, texts.WidestWord(FigureTextKind.Sentence, FigureTexts.Runs(block.Sentence)));
		foreach (var row in block.Rows)
		{
			word = Math.Max(word, texts.WidestWord(FigureTextKind.Row, FigureTexts.Runs(row.Heading is null ? null : row.Heading + ":", bold: true)));
			word = Math.Max(word, texts.WidestWord(FigureTextKind.Row, FigureTexts.Runs(row.Text)));
		}

		foreach (var note in block.Notes)
		{
			word = Math.Max(word, texts.WidestWord(FigureTextKind.Note, FigureTexts.Runs(note)));
		}

		foreach (var mark in block.Marks)
		{
			word = Math.Max(word, texts.WidestWord(FigureTextKind.Mark, [new FigureRun(mark)]) + (2 * PillPadding));
		}

		return Math.Ceiling(word) + (2 * (block.End ? EndPadding : Padding));
	}

	/// <summary>Makes a card as high as the others of its row. Its texts stay at its top.</summary>
	public static void Stretch(FigureCard card, double height)
	{
		card.Height = height;
		card.Radius = card.Block.End ? Math.Min(EndCorner, height / 2) : Corner;
	}

	/// <summary>
	/// Places the number, the name, the marks and the sign. The marks stand between the name and the sign, or in lines
	/// of their own under the name when they have no room there. Returns the width that is used.
	/// </summary>
	private double PlaceHead(FigureCard card, double left, double right, double top, int numbers, out double bottom)
	{
		var line = texts.LineHeight(FigureTextKind.Name);
		var middle = top + (line / 2);
		var nameLeft = left;
		if (card.Number > 0)
		{
			var width = NumberedMark.Width(numbers, fontFamily, measurer);
			card.NumberBox = new FigureBox(left, middle - (NumberedMark.Height / 2), width, NumberedMark.Height);
			nameLeft += width + Gap;
		}

		var nameRight = right;
		if (tones[card.Tone].Sign != ToneSign.None)
		{
			card.SignBox = new FigureBox(right - SignSize, middle - (SignSize / 2), SignSize, SignSize);
			nameRight -= SignSize + Gap;
		}

		var runs = FigureTexts.Runs(card.Block.Names);
		var name = texts.Wrap(FigureTextKind.Name, runs, nameRight - nameLeft);
		card.Labels.Add(new FigureLabel(name, nameLeft, top));
		bottom = top + name.Height;
		var used = nameLeft - left + name.Width + (right - nameRight);
		if (card.Block.Marks.Count == 0)
		{
			return used;
		}

		var pills = new List<FigureLines>();
		var beside = 0.0;
		foreach (var mark in card.Block.Marks)
		{
			var pill = texts.Wrap(FigureTextKind.Mark, [new FigureRun(mark)], right - left - (2 * PillPadding));
			pills.Add(pill);
			beside += Gap + PillWidth(pill);
		}

		if (name.Lines.Count == 1 && nameLeft + name.Width + beside <= nameRight)
		{
			var x = nameRight - beside + Gap;
			for (var i = 0; i < pills.Count; i++)
			{
				x = AddPill(card, i, pills[i], x, middle - (PillHeight(pills[i]) / 2)) + Gap;
			}

			return used + beside;
		}

		var (next, y, height) = (left, bottom + Gap, 0.0);
		for (var i = 0; i < pills.Count; i++)
		{
			if (next > left && next + PillWidth(pills[i]) > right)
			{
				(next, y, height) = (left, y + height + (Gap / 2), 0);
			}

			next = AddPill(card, i, pills[i], next, y);
			used = Math.Max(used, next - left);
			next += Gap;
			height = Math.Max(height, PillHeight(pills[i]));
		}

		bottom = y + height + (Gap / 2);
		return used;
	}

	/// <summary>The width of a mark whose name is <paramref name="pill"/>.</summary>
	public static double PillWidth(FigureLines pill) => Math.Ceiling(pill.Width) + (2 * PillPadding);

	public static double PillHeight(FigureLines pill) => Math.Max(LeastPill, pill.Height + 2);

	/// <summary>Adds a mark and returns its right.</summary>
	private static double AddPill(FigureCard card, int index, FigureLines pill, double x, double y)
	{
		var mark = PillAt(card.Block.Marks[index], pill, x, y + (PillHeight(pill) / 2));
		card.Marks.Add(mark);
		return mark.Box.Right;
	}

	/// <summary>A mark by its left and its middle.</summary>
	public static FigurePlacedMark PillAt(string name, FigureLines pill, double x, double middle)
	{
		var box = new FigureBox(x, middle - (PillHeight(pill) / 2), PillWidth(pill), PillHeight(pill));
		return new FigurePlacedMark(name, box, new FigureLabel(pill, x + PillPadding, box.MiddleY - (pill.Height / 2)));
	}

	private double Add(FigureCard card, FigureTextKind kind, List<FigureRun> runs, double left, double right, double y, double gap, ref double used)
	{
		var lines = texts.Wrap(kind, runs, right - left);
		if (lines.Lines.Count == 0)
		{
			return y;
		}

		card.Labels.Add(new FigureLabel(lines, left, y + gap));
		used = Math.Max(used, lines.Width);
		return y + gap + lines.Height;
	}
}
