using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// What an animation names on a quadrant chart: each point by its text or <c>point:&lt;n&gt;</c> in source order. The
/// highlight <c>biggest</c> picks the points nearest the top right corner, and <c>lowest</c> those nearest the bottom left.
/// A highlight moves a point towards the top right corner and back, rather than scaling it, because the stylesheet would
/// scale its text about the text's own centre and the layered output about the circle's.
/// </summary>
internal static class QuadrantAnimation
{
	public const string PointPrefix = "point:";

	/// <summary>The unit direction towards the top right corner, which a highlight moves a point along.</summary>
	private static readonly (double X, double Y) Corner = (Math.Round(Math.Sqrt(0.5), 6), -Math.Round(Math.Sqrt(0.5), 6));

	private const string Hint = "write a point's text, point:<n>, point:<first>..point:<last>, nodes, or the highlight biggest or lowest";

	public static string PointId(int index) => PointPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The animation id of the point the layout draws at <paramref name="index"/>, the last point of the source first.</summary>
	public static string DrawnId(QuadrantLayout layout, int index) => PointId(layout.Points.Count - 1 - index);

	public static AnimationScope Scope(QuadrantDocument document)
	{
		var elements = new List<(string, ScopeElement)>();
		var places = new List<(ScopeElement Point, double X, double Y)>();
		foreach (var statement in document.Statements)
		{
			if (statement is not QuadrantPoint point)
			{
				continue;
			}

			var element = new ScopeElement(new AnimationElement(PointId(elements.Count), AnimationElementKind.Node), null, point.Text.Trim(), null, null, point.ClassName is { } name ? [name] : [])
			{
				Pull = Corner,
			};
			elements.Add((PointPrefix, element));
			if (double.TryParse(point.X, NumberStyles.Float, CultureInfo.InvariantCulture, out var x) && double.TryParse(point.Y, NumberStyles.Float, CultureInfo.InvariantCulture, out var y))
			{
				places.Add((element, x, y));
			}
		}

		IReadOnlyList<ScopeElement> Nearest(double cornerX, double cornerY)
		{
			if (places.Count == 0)
			{
				return [];
			}

			double Distance((ScopeElement, double X, double Y) p) => JsMath.Pow(p.X - cornerX, 2) + JsMath.Pow(p.Y - cornerY, 2);
			var least = Distance(places[0]);
			for (var i = 1; i < places.Count; i++)
			{
				var distance = Distance(places[i]);
				if (distance < least || double.IsNaN(distance))
				{
					least = distance;
				}
			}

			var nearest = new List<ScopeElement>();
			foreach (var place in places)
			{
				if (Distance(place) == least)
				{
					nearest.Add(place.Point);
				}
			}

			return nearest;
		}

		return AnimationScope.Numbered("quadrant chart", "point", Hint, elements, lowest: Nearest(0, 0), biggest: Nearest(1, 1));
	}

	/// <summary>Where a point is drawn: its circle and its text, anchored at its circle.</summary>
	public static AttentionPlace? Place(QuadrantLayout layout, AnimationElement element)
	{
		for (var i = 0; i < layout.Points.Count; i++)
		{
			if (DrawnId(layout, i) == element.Id)
			{
				var circle = Circle(layout.Points[i]);
				var text = layout.Points[i].Text;
				return new AttentionPlace(circle.Add(text.X, text.Y), circle);
			}
		}

		return null;
	}

	public static ShapeBounds Circle(QuadrantDot point) => new(point.X - point.Radius, point.Y - point.Radius, point.X + point.Radius, point.Y + point.Radius);

	/// <summary>The box a mark rings on a point: its circle, and the same moved as far as a highlight moves it.</summary>
	public static ShapeBounds Ring(QuadrantDot point)
	{
		var circle = Circle(point);
		var (x, y) = Corner;
		var pull = AnimationReader.HighlightPull;
		return circle.Union(new ShapeBounds(circle.MinX + (x * pull), circle.MinY + (y * pull), circle.MaxX + (x * pull), circle.MaxY + (y * pull)));
	}
}
