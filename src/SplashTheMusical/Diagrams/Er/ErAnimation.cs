using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>What an animation finds of an <see cref="ErEnhancedDrawing"/>: where each element stands and how it is painted.</summary>
/// <remarks>
/// A node is an entity by its id in the db, a group a <c>subgraph</c> by its id and an edge a relationship by
/// <see cref="ErData.EdgeId"/>. No target names the area of a <c>@group</c>, because a comment is not a part of the source's
/// diagram.
/// </remarks>
internal static class ErAnimation
{
	/// <summary>How far a cardinality's signs reach to the side of their line, with the width of their own line.</summary>
	private const double SignReach = 6;

	/// <summary>The fill, the outline and the path that <paramref name="element"/> is drawn with.</summary>
	public static AnimationTarget Target(ErEnhancedDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		switch (element.Kind)
		{
			case AnimationElementKind.Node:
				return CardOf(drawing, element.Id) is { } card ? new(card.Paint.Fill, card.Paint.Outline, null) : default;
			case AnimationElementKind.Group:
				return AreaOf(drawing, element.Id) is { } area ? new(area.Paint.Fill, area.Paint.Outline, null) : default;
			default:
				return new(null, drawing.Colors.Line, LineOf(drawing, element.Id) is { } line ? Path(line) : null, ErEnhancedRenderer.LineWidth);
		}
	}

	/// <summary>
	/// Where <paramref name="element"/> stands: a table's card, a group's area, or a relationship's line with its signs and
	/// its label. A relationship is anchored at its label, or at the middle of its line without one.
	/// </summary>
	public static AttentionPlace? Place(ErEnhancedDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		switch (element.Kind)
		{
			case AnimationElementKind.Node:
				return CardOf(drawing, element.Id) is { } card ? Whole(Of(card.Box)) : null;
			case AnimationElementKind.Group:
				return AreaOf(drawing, element.Id) is { } area ? Whole(Bounds(area)) : null;
		}

		if (LineOf(drawing, element.Id) is not { } line)
		{
			return null;
		}

		if (line.HasLabel)
		{
			return new AttentionPlace(Bounds(line), Of(line.LabelBox));
		}

		return PathSampler.Read(Path(line)) is { } sampler && sampler.PointAtLength(sampler.TotalLength / 2) is { } middle
			? new AttentionPlace(Bounds(line), new ShapeBounds(middle.X, middle.Y, middle.X, middle.Y))
			: Whole(Bounds(line));

		static AttentionPlace Whole(ShapeBounds box) => new(box, box);
	}

	/// <summary>The line of a relationship as <see cref="ErEnhancedRenderer"/> draws it, which a travel follows.</summary>
	public static string Path(ErLine line)
	{
		ArgumentNullException.ThrowIfNull(line);
		return SvgText.Format(new ErLinePath(line.Points));
	}

	/// <summary>All of a relationship: its line, the signs at its ends and its label.</summary>
	public static ShapeBounds Bounds(ErLine line)
	{
		ArgumentNullException.ThrowIfNull(line);
		var box = line.HasLabel ? Of(line.LabelBox) : ShapeBounds.None;
		foreach (var point in line.Points)
		{
			box = box.Add(point.X, point.Y);
		}

		foreach (var end in (ReadOnlySpan<ErEnd>)[line.From, line.To])
		{
			var (x, y) = end.Side is ErSide.Top or ErSide.Bottom ? (SignReach, 0.0) : (0.0, SignReach);
			box = box.Add(end.Point.X - x, end.Point.Y - y).Add(end.Point.X + x, end.Point.Y + y);
		}

		return box;
	}

	/// <summary>A table's card with the room that its shadow is moved by, the same at each side, so a scale is about the card's middle.</summary>
	public static ShapeBounds Bounds(ErCard card, LookShadow? shadow)
	{
		ArgumentNullException.ThrowIfNull(card);
		var room = shadow is null ? 0 : Math.Max(Math.Abs(shadow.OffsetX), Math.Abs(shadow.OffsetY));
		return new(card.Box.X - room, card.Box.Y - room, card.Box.Right + room, card.Box.Bottom + room);
	}

	/// <summary>A group's area with its title.</summary>
	public static ShapeBounds Bounds(ErArea area)
	{
		ArgumentNullException.ThrowIfNull(area);
		return Of(area.Box).Union(Of(new SequenceRect(area.TitleX, area.TitleY, area.TitleWidth, area.TitleHeight)));
	}

	private static ShapeBounds Of(SequenceRect box) => new(box.X, box.Y, box.Right, box.Bottom);

	private static ErCard? CardOf(ErEnhancedDrawing drawing, string id)
	{
		foreach (var card in drawing.Cards)
		{
			if (card.Id == id)
			{
				return card;
			}
		}

		return null;
	}

	private static ErArea? AreaOf(ErEnhancedDrawing drawing, string id)
	{
		foreach (var area in drawing.Areas)
		{
			if (area.Id == id)
			{
				return area;
			}
		}

		return null;
	}

	private static ErLine? LineOf(ErEnhancedDrawing drawing, string id)
	{
		foreach (var line in drawing.Lines)
		{
			if (line.Id == id)
			{
				return line;
			}
		}

		return null;
	}
}

/// <summary>A line through points with round turns, as a path's <c>d</c>.</summary>
internal readonly struct ErLinePath(List<PathPoint> points) : ISvgValue
{
	private const double TurnRadius = 5;

	public bool TryFormat(Span<char> destination, out int written)
	{
		var text = new SvgText(destination);
		text.Append("M");
		Append(ref text, points[0]);
		for (var i = 1; i < points.Count; i++)
		{
			var (here, before) = (points[i], points[i - 1]);
			text.Append("L");
			if (i == points.Count - 1)
			{
				Append(ref text, here);
				break;
			}

			// A turn is round where both of its parts are long enough.
			var after = points[i + 1];
			var (reach, leave) = (Distance(before, here), Distance(here, after));
			var radius = Math.Min(TurnRadius, Math.Min(reach, leave) / 2);
			Append(ref text, Toward(here, before, radius / reach));
			text.Append("Q");
			Append(ref text, here);
			text.Append(",");
			Append(ref text, Toward(here, after, radius / leave));
		}

		written = text.Length;
		return !text.Overflowed;
	}

	private static void Append(ref SvgText text, PathPoint point)
	{
		text.Append(FrameLayout.Round(point.X));
		text.Append(",");
		text.Append(FrameLayout.Round(point.Y));
	}

	private static double Distance(PathPoint a, PathPoint b) => Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)));

	private static PathPoint Toward(PathPoint from, PathPoint to, double share) => new(from.X + ((to.X - from.X) * share), from.Y + ((to.Y - from.Y) * share));
}
