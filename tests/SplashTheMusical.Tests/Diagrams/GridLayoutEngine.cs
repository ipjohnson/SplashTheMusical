using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// A host's engine for the tests: the nodes on a grid of <paramref name="columns"/> columns in their order, each group
/// around its members with its padding and title, each edge from its source's centre through one bend to its target's
/// centre, and its labels on the route. It keeps every graph it lays out.
/// </summary>
internal sealed class GridLayoutEngine(string name, int columns = 3) : ILayoutEngine
{
	public const double CellWidth = 240;

	public const double CellHeight = 180;

	private readonly List<LayoutGraph> _graphs = [];

	public string Name => name;

	/// <summary>Called on each graph before the engine places it, such as to cancel the render.</summary>
	public Action<LayoutGraph, CancellationToken>? Before { get; init; }

	public IReadOnlyList<LayoutGraph> Graphs
	{
		get
		{
			lock (_graphs)
			{
				return [.. _graphs];
			}
		}
	}

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		lock (_graphs)
		{
			_graphs.Add(graph);
		}

		Before?.Invoke(graph, cancellationToken);
		cancellationToken.ThrowIfCancellationRequested();
		for (var i = 0; i < graph.Nodes.Count; i++)
		{
			graph.Nodes[i].X = ((i % columns) * CellWidth) + (CellWidth / 2);
			graph.Nodes[i].Y = ((i / columns) * CellHeight) + (CellHeight / 2);
		}

		// Each group comes before the groups it holds, so the deepest are placed first from the end.
		for (var g = graph.Groups.Count - 1; g >= 0; g--)
		{
			var group = graph.Groups[g];
			var (minX, minY, maxX, maxY) = (double.MaxValue, double.MaxValue, double.MinValue, double.MinValue);
			foreach (var n in group.Nodes)
			{
				var node = graph.Nodes[n];
				(minX, minY, maxX, maxY) = (Math.Min(minX, node.X - (node.Width / 2)), Math.Min(minY, node.Y - (node.Height / 2)), Math.Max(maxX, node.X + (node.Width / 2)), Math.Max(maxY, node.Y + (node.Height / 2)));
			}

			foreach (var c in group.Groups)
			{
				var child = graph.Groups[c];
				(minX, minY, maxX, maxY) = (Math.Min(minX, child.X - (child.Width / 2)), Math.Min(minY, child.Y - (child.Height / 2)), Math.Max(maxX, child.X + (child.Width / 2)), Math.Max(maxY, child.Y + (child.Height / 2)));
			}

			if (minX > maxX)
			{
				(minX, minY, maxX, maxY) = (-200, -200, -100, -140);
			}

			minX -= group.Padding;
			maxX += group.Padding;
			minY -= group.Padding + group.LabelHeight;
			maxY += group.Padding;
			var width = Math.Max(maxX - minX, group.LabelWidth + (2 * group.Padding));
			group.X = (minX + maxX) / 2;
			group.Y = (minY + maxY) / 2;
			group.Width = width;
			group.Height = maxY - minY;
		}

		foreach (var edge in graph.Edges)
		{
			var from = Centre(graph, edge.Source, edge.SourceGroup);
			var to = Centre(graph, edge.Target, edge.TargetGroup);
			var bend = Bend(from, to);
			edge.Points.Clear();
			edge.Points.AddRange([from, bend, to]);
			foreach (var label in edge.Labels)
			{
				var at = label.Placement switch
				{
					LayoutLabelPlacement.Head => Between(bend, to),
					LayoutLabelPlacement.Tail => Between(from, bend),
					_ => bend,
				};
				label.X = at.X;
				label.Y = at.Y;
			}
		}

		graph.Width = Math.Min(columns, graph.Nodes.Count) * CellWidth;
		graph.Height = ((graph.Nodes.Count + columns - 1) / columns) * CellHeight;
	}

	/// <summary>The bend of an edge between two centres: whole numbers, so the path of a linear curve writes it as it is.</summary>
	public static LayoutPoint Bend(LayoutPoint from, LayoutPoint to) =>
		from == to
			? new LayoutPoint(Math.Round(from.X) + 70, Math.Round(from.Y) - 70)
			: new LayoutPoint(Math.Round((from.X + to.X) / 2) + 7, Math.Round((from.Y + to.Y) / 2) + 3);

	private static LayoutPoint Between(LayoutPoint a, LayoutPoint b) => new((a.X + b.X) / 2, (a.Y + b.Y) / 2);

	private static LayoutPoint Centre(LayoutGraph graph, int node, int group) =>
		node >= 0 ? new LayoutPoint(graph.Nodes[node].X, graph.Nodes[node].Y) : new LayoutPoint(graph.Groups[group].X, graph.Groups[group].Y);
}
