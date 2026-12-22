using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// A pass over the drawing of a host's <see cref="ILayoutEngine"/>, such as DeathRattleDazzle, after its routes are
/// final. A cluster's title that a route runs through moves along its band to the nearest place, inside the cluster's
/// side padding, where it keeps <see cref="Gap"/> from every route that runs through the band. On a tie the left place
/// wins. A title no route runs through, or one with no such place, stays. Routes and sizes do not change.
/// </summary>
/// <remarks>
/// It follows <c>clearTitles</c> of mermaid 13's <c>packages/core/src/layout/layered/titles.ts</c>, MIT, which does the
/// same for its <c>layered</c> engine.
/// </remarks>
internal static class FlowchartTitleClearing
{
	/// <summary>The room a moved title keeps from a route beside it.</summary>
	public const double Gap = 4;

	/// <summary>The cluster's side padding, which a moved title stays inside.</summary>
	public const double Inset = 8;

	public static void Apply(FlowchartDrawing drawing)
	{
		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				Apply(subgraph);
			}
		}

		List<List<ShapePoint>>? routes = null;
		var spans = new List<(double Low, double High)>();
		foreach (var cluster in drawing.Clusters)
		{
			var label = cluster.Label;
			if (!label.HasText || cluster.LabelTurned || cluster.LaneTitle is not null || cluster.BoundaryTab is not null)
			{
				continue;
			}

			routes ??= Routes(drawing);
			var half = label.Width / 2;
			var top = cluster.LabelY;
			var bottom = cluster.LabelY + label.Height;
			spans.Clear();
			foreach (var points in routes)
			{
				for (var i = 1; i < points.Count; i++)
				{
					var a = points[i - 1];
					var b = points[i];
					if (Math.Min(a.Y, b.Y) < bottom && Math.Max(a.Y, b.Y) > top)
					{
						spans.Add((Math.Min(a.X, b.X) - Gap - half, Math.Max(a.X, b.X) + Gap + half));
					}
				}
			}

			var centre = cluster.LabelX + half;
			if (!Hit(spans, centre, Gap))
			{
				continue;
			}

			var middle = cluster.X + (cluster.Width / 2);
			var room = (cluster.Width / 2) - Inset - half;
			double? best = null;
			foreach (var (low, high) in spans)
			{
				foreach (var c in (ReadOnlySpan<double>)[low, high])
				{
					if (Math.Abs(c - middle) > room || Hit(spans, c, 0))
					{
						continue;
					}

					if (best is not { } b || Math.Abs(c - centre) < Math.Abs(b - centre) || (Math.Abs(c - centre) == Math.Abs(b - centre) && c < b))
					{
						best = c;
					}
				}
			}

			if (best is { } place)
			{
				cluster.LabelX = place - half;
			}
		}
	}

	/// <summary>Whether a title centred at <paramref name="c"/> lies inside a span by more than <paramref name="d"/>.</summary>
	private static bool Hit(List<(double Low, double High)> spans, double c, double d)
	{
		foreach (var (low, high) in spans)
		{
			if (c > low + d && c < high - d)
			{
				return true;
			}
		}

		return false;
	}

	private static List<List<ShapePoint>> Routes(FlowchartDrawing drawing)
	{
		var routes = new List<List<ShapePoint>>(drawing.Edges.Count);
		foreach (var edge in drawing.Edges)
		{
			routes.Add(FlowchartLabelSeparation.PathPoints(edge.PathData));
		}

		return routes;
	}
}
