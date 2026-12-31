using System.Runtime.InteropServices;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// <see cref="LookOptions.SeparateEdgeLabels"/>: after the layout, an edge label whose box overlaps a node's box or
/// another label's box moves to the nearest place on or beside its own edge where it overlaps neither.
/// </summary>
/// <remarks>
/// Each <see cref="FlowchartDrawing"/> is separated in its own space, an extracted subgraph's before the drawing that
/// holds it. The labels keep their places in an order, and a later one moves off an earlier one: the centre labels of
/// the edges that are not self loops, then those of self loops, then the terminal labels, each in edge order. A label
/// moves to the free place nearest its own, at least <see cref="Gap"/> from every other box, among the places where the
/// edge's path crosses its box or passes at most <see cref="Beside"/> from it. When there is none, it moves across its
/// edge until it is free. When that happens, the self loops' labels go first instead, and the order that moves fewer
/// labels across their edges wins, the first on a tie. The result depends on the drawing alone.
/// </remarks>
internal static class FlowchartLabelSeparation
{
	/// <summary>The most a moved label's box is from its edge's path, as far as mermaid.js puts a self loop's label.</summary>
	public const double Beside = 4;

	/// <summary>The space a moved label leaves to every other box.</summary>
	public const double Gap = 2;

	/// <summary>The spacing of the places tried, along the path and across it.</summary>
	private const double Step = 2;

	/// <summary>How far two boxes overlap before they count as overlapping, which leaves out rounding.</summary>
	private const double Tolerance = 0.01;

	/// <summary>The straight segments a curve of the path is read as.</summary>
	private const int CurveSegments = 16;

	public static void Apply(FlowchartDrawing drawing, Checkpoint checkpoint)
	{
		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				Apply(subgraph, checkpoint);
			}
		}

		var fixedBoxes = NodeBoxes(drawing);
		foreach (var cluster in drawing.Clusters)
		{
			if (cluster.Label.HasText)
			{
				fixedBoxes.Add(new ShapeBounds(cluster.LabelX, cluster.LabelY, cluster.LabelX + cluster.Label.Width, cluster.LabelY + cluster.Label.Height));
			}
		}

		var labels = new List<Label>();
		for (var e = 0; e < drawing.Edges.Count; e++)
		{
			var edge = drawing.Edges[e];
			if (edge.Label is { HasText: true } label)
			{
				labels.Add(new Label(e, -1, label.Width, label.Height, edge.LabelX, edge.LabelY, edge.Start == edge.End));
			}

			for (var t = 0; t < edge.Terminals.Count; t++)
			{
				if (edge.Terminals[t] is { } terminal && terminal.Label is { HasText: true })
				{
					labels.Add(new Label(e, t, terminal.Label.Width, terminal.Label.Height, terminal.X, terminal.Y, false));
				}
			}
		}

		if (labels.Count == 0)
		{
			return;
		}

		var paths = new List<ShapePoint>?[drawing.Edges.Count];
		(double X, double Y)[]? best = null;
		var bestAcross = 0;
		foreach (var loopsFirst in (ReadOnlySpan<bool>)[false, true])
		{
			var keyed = new List<(int Key, int Index)>(labels.Count);
			for (var i = 0; i < labels.Count; i++)
			{
				keyed.Add((labels[i].Terminal >= 0 ? 2 : labels[i].Loop == loopsFirst ? 0 : 1, i));
			}

			keyed.Sort((a, b) => a.Key != b.Key ? a.Key.CompareTo(b.Key) : a.Index.CompareTo(b.Index));
			var order = new List<int>(keyed.Count);
			foreach (var (_, index) in keyed)
			{
				order.Add(index);
			}

			var placed = new List<ShapeBounds>(fixedBoxes);
			var waiting = new ShapeBounds[order.Count];
			for (var k = 0; k < order.Count; k++)
			{
				var label = labels[order[k]];
				waiting[k] = Box(label.X, label.Y, label.Width, label.Height);
			}

			var at = new (double X, double Y)[labels.Count];
			var across = 0;
			for (var k = 0; k < order.Count; k++)
			{
				checkpoint.Check();
				var label = labels[order[k]];
				var (placedX, placedY, moved) = Place(drawing.Edges[label.Edge], ref paths[label.Edge], label, placed, waiting.AsSpan(k + 1));
				at[order[k]] = (placedX, placedY);
				across += moved ? 1 : 0;
			}

			if (best is null || across < bestAcross)
			{
				(best, bestAcross) = (at, across);
			}

			if (across == 0 || !labels.Exists(label => label.Loop))
			{
				break;
			}
		}

		for (var i = 0; i < labels.Count; i++)
		{
			var label = labels[i];
			var (x, y) = best![i];
			var edge = drawing.Edges[label.Edge];
			if (label.Terminal < 0)
			{
				(edge.LabelX, edge.LabelY) = (x, y);
			}
			else if (x != label.X || y != label.Y)
			{
				List<FlowchartTerminalLabel> terminals = [.. edge.Terminals];
				terminals[label.Terminal] = new FlowchartTerminalLabel(terminals[label.Terminal].Label, x, y);
				edge.Terminals = terminals;
			}
		}
	}

	// A label of an edge of the drawing: its centre label, or the terminal label of that index.
	private readonly struct Label(int edge, int terminal, double width, double height, double x, double y, bool loop)
	{
		public int Edge { get; } = edge;

		public int Terminal { get; } = terminal;

		public double Width { get; } = width;

		public double Height { get; } = height;

		public double X { get; } = x;

		public double Y { get; } = y;

		public bool Loop { get; } = loop;
	}

	/// <summary>
	/// The points of path data, with each curve read as <see cref="CurveSegments"/> straight segments and an arc as one.
	/// Reading stops at a command it does not know and at a number it cannot read.
	/// </summary>
	public static List<ShapePoint> PathPoints(ReadOnlySpan<char> data)
	{
		var points = new List<ShapePoint>();
		AddPathPoints(data, points);
		return points;
	}

	/// <summary>Adds the points of a path's data to <paramref name="points"/>, a curve as straight segments.</summary>
	public static void AddPathPoints(ReadOnlySpan<char> data, List<ShapePoint> points)
	{
		var reader = new MarkerEnds.Reader(data);
		double x = 0, y = 0, startX = 0, startY = 0;
		var command = '\0';
		while (reader.Next(ref command))
		{
			var relative = char.IsLower(command);
			var ox = relative ? x : 0;
			var oy = relative ? y : 0;
			switch (char.ToUpperInvariant(command))
			{
				case 'M':
					{
						var mx = reader.Number() + ox;
						var my = reader.Number() + oy;
						if (reader.Failed)
						{
							return;
						}

						(x, y, startX, startY) = (mx, my, mx, my);
						command = relative ? 'l' : 'L';
						break;
					}

				case 'L':
				case 'H':
				case 'V':
					{
						var upper = char.ToUpperInvariant(command);
						var lx = upper == 'V' ? x : reader.Number() + ox;
						var ly = upper == 'H' ? y : reader.Number() + oy;
						if (reader.Failed)
						{
							return;
						}

						(x, y) = (lx, ly);
						break;
					}

				case 'C':
					{
						var c1x = reader.Number() + ox;
						var c1y = reader.Number() + oy;
						var c2x = reader.Number() + ox;
						var c2y = reader.Number() + oy;
						var ex = reader.Number() + ox;
						var ey = reader.Number() + oy;
						if (reader.Failed)
						{
							return;
						}

						for (var i = 1; i < CurveSegments; i++)
						{
							var t = (double)i / CurveSegments;
							var u = 1 - t;
							points.Add(new ShapePoint(
								(u * u * u * x) + (3 * u * u * t * c1x) + (3 * u * t * t * c2x) + (t * t * t * ex),
								(u * u * u * y) + (3 * u * u * t * c1y) + (3 * u * t * t * c2y) + (t * t * t * ey)));
						}

						(x, y) = (ex, ey);
						break;
					}

				case 'Q':
					{
						var qx = reader.Number() + ox;
						var qy = reader.Number() + oy;
						var ex = reader.Number() + ox;
						var ey = reader.Number() + oy;
						if (reader.Failed)
						{
							return;
						}

						for (var i = 1; i < CurveSegments; i++)
						{
							var t = (double)i / CurveSegments;
							var u = 1 - t;
							points.Add(new ShapePoint((u * u * x) + (2 * u * t * qx) + (t * t * ex), (u * u * y) + (2 * u * t * qy) + (t * t * ey)));
						}

						(x, y) = (ex, ey);
						break;
					}

				case 'A':
					{
						for (var i = 0; i < 5; i++)
						{
							reader.Number();
						}

						var ax = reader.Number() + ox;
						var ay = reader.Number() + oy;
						if (reader.Failed)
						{
							return;
						}

						(x, y) = (ax, ay);
						break;
					}

				case 'Z':
					(x, y) = (startX, startY);
					points.Add(new ShapePoint(x, y));
					continue;
				default:
					return;
			}

			points.Add(new ShapePoint(x, y));
		}

	}

	/// <summary>Whether two boxes overlap by more than <see cref="Tolerance"/>, with <paramref name="clearance"/> added around each.</summary>
	public static bool Overlap(ShapeBounds a, ShapeBounds b, double clearance = 0) =>
		a.MinX < b.MaxX + clearance - Tolerance && b.MinX < a.MaxX + clearance - Tolerance
		&& a.MinY < b.MaxY + clearance - Tolerance && b.MinY < a.MaxY + clearance - Tolerance;

	// Where the label goes: where it is when that is free, or the nearest free place by its edge, or across its edge,
	// which Across says. A place by its edge that also keeps off the labels still waiting at their own places wins.
	private static (double X, double Y, bool Across) Place(FlowchartEdgeDrawing edge, ref List<ShapePoint>? path, Label label, List<ShapeBounds> placed, ReadOnlySpan<ShapeBounds> waiting)
	{
		var (width, height, x, y) = (label.Width, label.Height, label.X, label.Y);
		if (!double.IsFinite(x) || !double.IsFinite(y) || Free(Box(x, y, width, height), placed, 0))
		{
			placed.Add(Box(x, y, width, height));
			return (x, y, false);
		}

		path ??= PathPoints(edge.PathData);
		var samples = Samples(path, x, y);
		var near = Nearest(samples, width, height, x, y, placed, waiting);
		var at = near ?? Across(samples, width, height, x, y, placed);
		placed.Add(Box(at.X, at.Y, width, height));
		return (at.X, at.Y, near is null);
	}

	private static (double X, double Y)? Nearest(List<(ShapePoint Point, double Nx, double Ny)> samples, double width, double height, double x, double y, List<ShapeBounds> placed, ReadOnlySpan<ShapeBounds> waiting)
	{
		var candidates = new List<(double Cost, int Order, double X, double Y)>();
		void Add(double cx, double cy) => candidates.Add((Math.Sqrt(((cx - x) * (cx - x)) + ((cy - y) * (cy - y))), candidates.Count, cx, cy));
		var (halfWidth, halfHeight) = ((width / 2) + Beside, (height / 2) + Beside);
		foreach (var (point, nx, ny) in samples)
		{
			// Across the path, as far as puts the box's side Beside from it.
			var reach = Math.Min(nx == 0 ? double.PositiveInfinity : width / 2 / Math.Abs(nx), ny == 0 ? double.PositiveInfinity : height / 2 / Math.Abs(ny)) + Beside;
			for (var d = 0.0; d <= reach; d += Step)
			{
				Add(point.X + (nx * d), point.Y + (ny * d));
				if (d > 0)
				{
					Add(point.X - (nx * d), point.Y - (ny * d));
				}
			}

			// Each place where a side of the box is Beside from the point.
			for (var d = -height / 2; d <= height / 2; d += Step)
			{
				Add(point.X - halfWidth, point.Y + d);
				Add(point.X + halfWidth, point.Y + d);
			}

			for (var d = -width / 2; d <= width / 2; d += Step)
			{
				Add(point.X + d, point.Y - halfHeight);
				Add(point.X + d, point.Y + halfHeight);
			}
		}

		candidates.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : a.Order.CompareTo(b.Order));
		(double X, double Y)? free = null;
		foreach (var candidate in candidates)
		{
			var box = Box(candidate.X, candidate.Y, width, height);
			if (!Free(box, placed, Gap))
			{
				continue;
			}

			free ??= (candidate.X, candidate.Y);
			if (Free(box, waiting, Gap))
			{
				return (candidate.X, candidate.Y);
			}
		}

		return free;
	}

	// Across the path at the sample nearest (x, y), one way then the other, until the box is free. Past every box it is.
	private static (double X, double Y) Across(List<(ShapePoint Point, double Nx, double Ny)> samples, double width, double height, double x, double y, List<ShapeBounds> placed)
	{
		var (nx, ny) = (0.0, -1.0);
		var nearest = double.PositiveInfinity;
		foreach (var (point, sx, sy) in samples)
		{
			var distance = ((point.X - x) * (point.X - x)) + ((point.Y - y) * (point.Y - y));
			if (distance < nearest)
			{
				(nearest, nx, ny) = (distance, sx, sy);
			}
		}

		var all = ShapeBounds.None;
		foreach (var box in placed)
		{
			all = all.Union(box);
		}

		var limit = Math.Max(all.Width, 0) + Math.Max(all.Height, 0) + width + height + Math.Abs(x - all.MinX) + Math.Abs(y - all.MinY) + Step;
		for (var d = Step; d <= limit; d += Step)
		{
			foreach (var sign in (ReadOnlySpan<double>)[1, -1])
			{
				var cx = x + (nx * d * sign);
				var cy = y + (ny * d * sign);
				if (Free(Box(cx, cy, width, height), placed, Gap))
				{
					return (cx, cy);
				}
			}
		}

		return (x, y);
	}

	// Points every Step along the path, with the unit normal of their segment. A path of no length gives (x, y).
	private static List<(ShapePoint Point, double Nx, double Ny)> Samples(List<ShapePoint> path, double x, double y)
	{
		var samples = new List<(ShapePoint, double, double)>();
		for (var i = 1; i < path.Count; i++)
		{
			var (a, b) = (path[i - 1], path[i]);
			var length = Math.Sqrt(((b.X - a.X) * (b.X - a.X)) + ((b.Y - a.Y) * (b.Y - a.Y)));
			if (!(length > 0))
			{
				continue;
			}

			var (dx, dy) = ((b.X - a.X) / length, (b.Y - a.Y) / length);
			for (var s = 0.0; s < length; s += Step)
			{
				samples.Add((new ShapePoint(a.X + (dx * s), a.Y + (dy * s)), -dy, dx));
			}

			if (i == path.Count - 1)
			{
				samples.Add((b, -dy, dx));
			}
		}

		if (samples.Count == 0)
		{
			samples.Add((new ShapePoint(x, y), 0, -1));
		}

		return samples;
	}

	// The boxes of the nodes, without a box that holds the centre of a smaller one, such as a composite block's.
	private static List<ShapeBounds> NodeBoxes(FlowchartDrawing drawing)
	{
		var boxes = new List<ShapeBounds>();
		foreach (var node in drawing.Nodes)
		{
			if (node.IsDummy)
			{
				continue;
			}

			var bounds = (node.Subgraph is { } subgraph ? subgraph.Bounds() : node.Geometry?.Bounds ?? ShapeBounds.None).Offset(new ShapePoint(node.X, node.Y));
			if (!bounds.IsEmpty)
			{
				boxes.Add(bounds);
			}
		}

		return boxes.FindAll(box => !boxes.Exists(other => other != box && Area(other) < Area(box) && Holds(box, (other.MinX + other.MaxX) / 2, (other.MinY + other.MaxY) / 2)));
	}

	private static double Area(ShapeBounds box) => box.Width * box.Height;

	private static bool Holds(ShapeBounds box, double x, double y) => x > box.MinX && x < box.MaxX && y > box.MinY && y < box.MaxY;

	private static ShapeBounds Box(double x, double y, double width, double height) => new(x - (width / 2), y - (height / 2), x + (width / 2), y + (height / 2));

	private static bool Free(ShapeBounds box, List<ShapeBounds> placed, double clearance) => Free(box, CollectionsMarshal.AsSpan(placed), clearance);

	private static bool Free(ShapeBounds box, ReadOnlySpan<ShapeBounds> placed, double clearance)
	{
		foreach (var other in placed)
		{
			if (Overlap(box, other, clearance))
			{
				return false;
			}
		}

		return true;
	}
}
