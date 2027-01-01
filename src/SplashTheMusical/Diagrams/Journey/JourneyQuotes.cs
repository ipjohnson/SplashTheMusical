using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// Places the quotes of a user journey, each over or under its task's point and as near to it as the curve, the faces, the
/// scores and the quotes before it allow.
/// </summary>
/// <remarks>
/// The places are those of a journey in one endless row: from the left of its first column, and from the line of the highest
/// score down. A card may stand over or under the lines, and the row grows for it. So every quote has a place.
/// </remarks>
/// <param name="curve">The curve in columns across.</param>
internal sealed class JourneyQuotes(int columns, double columnWidth, List<JourneyBezier> curve, in FontSpec font, ITextMeasurer measurer, Checkpoint checkpoint)
{
	public const double PaddingX = 7;
	public const double PaddingY = 5;
	public const double LineHeight = 14;

	/// <summary>The room between a card and the sides of its column.</summary>
	public const double Inset = 4;

	/// <summary>The length of the shortest line from a point to its card.</summary>
	private const double LeastStem = 8;
	private const double CurveGap = 5;
	private const double Gap = 4;
	private const double Slack = 1e-3;
	private const string Open = "“";
	private const string Close = "”";

	/// <summary>How far a card reaches to both sides of its point.</summary>
	private const double LeastReach = 10;

	/// <summary>How many columns without a quote a card may reach into at each side.</summary>
	private const int MostColumnsAside = 2;

	/// <summary>The widths of a card that is wider than its column.</summary>
	private static readonly double[] Widths = [120, 150, 180, 220, 260];

	/// <summary>The part of a card that is at the left of its point.</summary>
	private static readonly double[] Shares = [0.5, 0.3, 0.7, 0.1, 0.9];

	private readonly FontSpec _font = font;
	private readonly List<ShapeBounds>[] _blocks = new List<ShapeBounds>[columns];
	private readonly JourneyAnchor?[] _anchors = new JourneyAnchor?[columns];

	/// <summary>Keeps the cards off something in a column, such as a face.</summary>
	public void Block(int column, ShapeBounds box) => (_blocks[column] ??= []).Add(box);

	/// <summary>Says that the column's task has a quote, before any is placed.</summary>
	public void Add(int column, JourneyAnchor anchor) => _anchors[column] = anchor;

	/// <summary>A quote as it is drawn. The source gives it without the marks.</summary>
	public static string Marked(string text) => Open + text + Close;

	/// <summary>Finds the card of a column that has an anchor.</summary>
	/// <param name="start">The first column of the row.</param>
	/// <param name="end">The column after the last of the row.</param>
	/// <param name="over">The room over the lines that the row has without a quote.</param>
	/// <param name="under">The room under the lowest line.</param>
	/// <param name="height">The height of the lines.</param>
	public JourneyQuote Place(int column, string text, int start, int end, double over, double under, double height)
	{
		var anchor = _anchors[column]!;
		var center = (column + 0.5) * columnWidth;
		var (from, to) = (column, column + 1);
		while (from > start && column - from < MostColumnsAside && _anchors[from - 1] is null)
		{
			from--;
		}

		while (to < end && to - column <= MostColumnsAside && _anchors[to] is null)
		{
			to++;
		}

		var (left, right) = ((from * columnWidth) + Inset, (to * columnWidth) - Inset);
		JourneyQuote? best = null;
		var least = double.PositiveInfinity;
		var tried = 0.0;
		for (var i = -1; i < Widths.Length; i++)
		{
			var most = Math.Min(i < 0 ? columnWidth - (2 * Inset) : Widths[i], right - left);
			if (most <= tried)
			{
				continue;
			}

			tried = most;
			var lines = Wrap(text, most - (2 * PaddingX));
			var width = Math.Max(2 * LeastReach, Math.Ceiling(WrappedText.Widest(lines, _font, measurer)) + (2 * PaddingX));
			var tall = (lines.Count * LineHeight) + (2 * PaddingY);
			foreach (var share in Shares)
			{
				var x = Math.Max(left, Math.Min(right - width, center - Math.Max(LeastReach, Math.Min(width - LeastReach, width * share))));
				foreach (var above in (ReadOnlySpan<bool>)[true, false])
				{
					var y = Free(x, x + width, tall, above, anchor);
					var box = new ShapeBounds(x, y, x + width, y + tall);
					var cost = CostOf(box, above, anchor, center, over, height + under);
					if (cost < least)
					{
						least = cost;
						best = new JourneyQuote(lines, box, center, above ? anchor.Top : anchor.Bottom, above);
					}
				}
			}
		}

		Block(column, best!.Box);
		return best;
	}

	/// <summary>The lines of a quote in its marks, none of which is a mark alone.</summary>
	private List<string> Wrap(string text, double width)
	{
		var lines = WrappedText.Lines(Marked(text), width, _font, measurer, checkpoint);
		if (lines[^1] != Close && lines[0] != Open)
		{
			return lines;
		}

		lines = WrappedText.Lines(text, width - measurer.Measure(Marked(""), _font).Width, _font, measurer, checkpoint);
		if (lines.Count == 0)
		{
			return [Marked("")];
		}

		lines[0] = Open + lines[0];
		lines[^1] += Close;
		return lines;
	}

	/// <summary>What is bad about a place: a long way to the point, a row that grows, a tall card and one under another task's point.</summary>
	private double CostOf(ShapeBounds box, bool above, JourneyAnchor anchor, double center, double over, double floor)
	{
		var away = above ? anchor.Top - box.MaxY : box.MinY - anchor.Bottom;
		var growth = Math.Max(0, -over - box.MinY) + Math.Max(0, box.MaxY - floor);
		var others = Math.Max(0, Math.Round((box.MaxX + (columnWidth / 2)) / columnWidth) - Math.Round((box.MinX + (columnWidth / 2)) / columnWidth) - 1);
		return (2 * away)
			+ (0.5 * growth)
			+ (0.5 * (box.MaxY - box.MinY))
			+ (0.1 * Math.Abs(((box.MinX + box.MaxX) / 2) - center))
			+ (12 * others)
			+ (above == anchor.PrefersAbove ? 0 : 60);
	}

	/// <summary>The top of the nearest free place for a card, straight up or down from the point.</summary>
	private double Free(double left, double right, double height, bool above, JourneyAnchor anchor)
	{
		checkpoint.Check();
		var (high, low) = CurveOver(left - Gap, right + Gap);
		var y = above
			? Math.Min(anchor.Top - LeastStem, high - CurveGap) - height
			: Math.Max(anchor.Bottom + LeastStem, low + CurveGap);

		// A card of another column reaches over the columns beside it, and so does this one.
		var first = Math.Max(0, (int)Math.Floor(left / columnWidth) - MostColumnsAside);
		var last = Math.Min(columns - 1, (int)Math.Floor(right / columnWidth) + MostColumnsAside);
		while (true)
		{
			var moved = false;
			for (var column = first; column <= last; column++)
			{
				foreach (var block in _blocks[column] ?? [])
				{
					// Without the slack, a card that was moved to a gap could still seem to be in it.
					if (left < block.MaxX + Gap && block.MinX - Gap < right && y < block.MaxY + Gap - Slack && block.MinY - Gap < y + height - Slack)
					{
						y = above ? block.MinY - Gap - height : block.MaxY + Gap;
						moved = true;
					}
				}
			}

			if (!moved)
			{
				return y;
			}
		}
	}

	/// <summary>The highest and the lowest place of the curve between two sides.</summary>
	private (double High, double Low) CurveOver(double left, double right)
	{
		var (from, to) = (left / columnWidth, right / columnWidth);
		var (low, high) = (0, curve.Count);
		while (low < high)
		{
			var middle = (low + high) / 2;
			if (curve[middle].X2 < from)
			{
				low = middle + 1;
			}
			else
			{
				high = middle;
			}
		}

		var (top, bottom) = (double.PositiveInfinity, double.NegativeInfinity);
		for (var i = low; i < curve.Count && curve[i].X1 <= to; i++)
		{
			// A piece rises or falls all the way, so its ends are its highest and its lowest place.
			var piece = curve[i];
			var length = piece.X2 - piece.X1;
			var a = piece.HeightAt(Math.Max(0, (from - piece.X1) / length));
			var b = piece.HeightAt(Math.Min(1, (to - piece.X1) / length));
			top = Math.Min(top, Math.Min(a, b));
			bottom = Math.Max(bottom, Math.Max(a, b));
		}

		return (top, bottom);
	}
}

/// <summary>What a quote leads to: a face with its score, or the words of a task without a score.</summary>
/// <param name="prefersAbove">Whether the card is over the point unless it has a much nearer place under it.</param>
internal sealed class JourneyAnchor(double top, double bottom, bool prefersAbove)
{
	public double Top { get; } = top;

	public double Bottom { get; } = bottom;

	public bool PrefersAbove { get; } = prefersAbove;
}

/// <summary>A quote's card with the line to its point.</summary>
/// <param name="stemX">The middle of the task's column.</param>
/// <param name="stemY">The end of the line at the point.</param>
internal sealed class JourneyQuote(List<string> lines, ShapeBounds box, double stemX, double stemY, bool isAbove)
{
	public List<string> Lines { get; } = lines;

	public ShapeBounds Box { get; } = box;

	public double StemX { get; } = stemX;

	public double StemY { get; } = stemY;

	public bool IsAbove { get; } = isAbove;
}
