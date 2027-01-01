namespace SplashTheMusical.Diagrams.Figure;

/// <summary>A point of the picture.</summary>
internal readonly struct FigurePoint(double x, double y)
{
	public double X { get; } = x;

	public double Y { get; } = y;
}

/// <summary>The lines of one net with its texts.</summary>
internal sealed class FigureRoute(FigureEdge edge, bool isDashed)
{
	/// <summary>The edge, whose kind gives the lines their tone. A chain of three stops has two routes.</summary>
	public FigureEdge Edge { get; } = edge;

	/// <summary>Whether it is the line of a stub.</summary>
	public bool IsDashed { get; } = isDashed;

	/// <summary>The line from one end to another first, and then the ones that join it or leave it.</summary>
	public List<FigureStroke> Lines { get; } = [];

	/// <summary>Where a line joins another one of the route or leaves it.</summary>
	public List<FigurePoint> Dots { get; } = [];

	public List<FigureChip> Chips { get; } = [];
}

/// <summary>A line of level and upright parts, in the direction of its edge.</summary>
internal sealed class FigureStroke(List<FigurePoint> points, bool hasArrowAtStart, bool hasArrowAtEnd)
{
	/// <summary>The ends and the corners.</summary>
	public List<FigurePoint> Points { get; } = points;

	public bool HasArrowAtStart { get; } = hasArrowAtStart;

	public bool HasArrowAtEnd { get; } = hasArrowAtEnd;

	/// <summary>The parts that are left out because another line runs over them, in the order of the points.</summary>
	public List<FigureGap> Gaps { get; } = [];

	/// <summary>The parts of the line that are drawn: the line without its gaps.</summary>
	public List<List<FigurePoint>> Pieces()
	{
		var pieces = new List<List<FigurePoint>>();
		var piece = new List<FigurePoint> { Points[0] };
		var next = 0;
		for (var i = 1; i < Points.Count; i++)
		{
			for (; next < Gaps.Count && Gaps[next].Part == i - 1; next++)
			{
				piece.Add(Gaps[next].From);
				pieces.Add(piece);
				piece = [Gaps[next].To];
			}

			piece.Add(Points[i]);
		}

		pieces.Add(piece);
		return pieces;
	}
}

/// <summary>A gap in a line.</summary>
/// <param name="part">The index of the point that the line's part with the gap starts at.</param>
internal sealed class FigureGap(int part, FigurePoint from, FigurePoint to)
{
	public int Part { get; } = part;

	public FigurePoint From { get; } = from;

	public FigurePoint To { get; } = to;
}

/// <summary>A text of an edge with the room around it, which no line, block or other text enters.</summary>
/// <param name="sign">The box of the sign of the edge's kind before the text, or <c>null</c> for a kind without one.</param>
internal sealed class FigureChip(FigureLabel label, FigureBox box, FigureBox? sign)
{
	public FigureBox? Sign { get; } = sign;

	public FigureLabel Label { get; } = label;

	public FigureBox Box { get; } = box;
}
