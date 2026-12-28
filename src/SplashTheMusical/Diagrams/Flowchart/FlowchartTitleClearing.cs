using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// A pass over the drawing of a host's <see cref="ILayoutEngine"/>, such as <see cref="DreadLayoutEngine"/>, after its
/// routes are final. A cluster's title that a route runs through moves along its band to the nearest place, inside the cluster's
/// side padding, where it keeps <see cref="Gap"/> from every route that runs through the band. On a tie the left place
/// wins. A title no route runs through, or one with no such place, stays. Routes and sizes do not change.
/// </summary>
/// <remarks>
/// It follows <c>clearTitles</c> of mermaid 13's <c>packages/core/src/layout/layered/titles.ts</c>, MIT, which does the
/// same for its <c>layered</c> engine. A drawing whose routes reach no title allocates nothing.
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

		List<ShapePoint>? points = null;
		List<(double Low, double High)>? spans = null;
		foreach (var cluster in drawing.Clusters)
		{
			var label = cluster.Label;
			if (!label.HasText || cluster.LabelTurned || cluster.LaneTitle is not null || cluster.BoundaryTab is not null)
			{
				continue;
			}

			var half = label.Width / 2;
			var top = cluster.LabelY;
			var bottom = cluster.LabelY + label.Height;
			var title = new ShapeBounds(cluster.LabelX - Gap, top, cluster.LabelX + label.Width + Gap, bottom);
			if (!Reaches(drawing, title))
			{
				continue;
			}

			points ??= [];
			spans ??= [];
			spans.Clear();
			var band = new ShapeBounds(cluster.X, top, cluster.X + cluster.Width, bottom);
			foreach (var edge in drawing.Edges)
			{
				if (!Overlaps(edge.PathBounds, band))
				{
					continue;
				}

				points.Clear();
				FlowchartLabelSeparation.AddPathPoints(edge.PathData, points);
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
			var found = false;
			var best = 0.0;
			foreach (var (low, high) in spans)
			{
				Consider(low);
				Consider(high);
			}

			if (found)
			{
				cluster.LabelX = best - half;
			}

			void Consider(double c)
			{
				if (Math.Abs(c - middle) > room || Hit(spans, c, 0))
				{
					return;
				}

				var distance = Math.Abs(c - centre);
				var bestDistance = Math.Abs(best - centre);
				if (!found || distance < bestDistance || (distance == bestDistance && c < best))
				{
					best = c;
					found = true;
				}
			}
		}
	}

	/// <summary>Whether the bounds of a route of <paramref name="drawing"/> reach <paramref name="title"/>.</summary>
	private static bool Reaches(FlowchartDrawing drawing, ShapeBounds title)
	{
		foreach (var edge in drawing.Edges)
		{
			if (Overlaps(edge.PathBounds, title))
			{
				return true;
			}
		}

		return false;
	}

	private static bool Overlaps(ShapeBounds a, ShapeBounds b) => a.MinX < b.MaxX && a.MaxX > b.MinX && a.MinY < b.MaxY && a.MaxY > b.MinY;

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
}
