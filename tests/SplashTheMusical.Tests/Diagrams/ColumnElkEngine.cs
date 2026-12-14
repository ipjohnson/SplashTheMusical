using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// An engine of a host that stacks each node's children in a column inside it, sizes a node with children to hold them,
/// and routes each edge straight down the root.
/// </summary>
internal sealed class ColumnElkEngine : IElkLayoutEngine
{
	private const double Gap = 20;

	private int _calls;

	public int Calls => _calls;

	public void Layout(ElkNode graph, CancellationToken cancellationToken = default)
	{
		Interlocked.Increment(ref _calls);
		Place(graph);
		graph.X = 0;
		graph.Y = 0;
		foreach (var edge in graph.Edges ?? [])
		{
			edge.Container = graph.Id;
			edge.Sections = [new ElkEdgeSection { Id = edge.Id + "_s0", StartPoint = new ElkPoint(0, 0), EndPoint = new ElkPoint(0, graph.Height ?? 0) }];
		}
	}

	private static void Place(ElkNode node)
	{
		if (node.Children is not { Count: > 0 } children)
		{
			node.Width ??= 10;
			node.Height ??= 10;
			return;
		}

		var y = Gap;
		var width = 0.0;
		foreach (var child in children)
		{
			Place(child);
			child.X = Gap;
			child.Y = y;
			y += child.Height!.Value + Gap;
			width = Math.Max(width, child.Width!.Value);
		}

		node.Width = width + (2 * Gap);
		node.Height = y;
	}
}
