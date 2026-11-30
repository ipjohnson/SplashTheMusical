using System.Globalization;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// What the string keys of the layered engine's input and output cost, for the proposal of
/// <c>docs/layered-layout/design.md</c>: <see cref="LayeredGraph"/>'s index from node id to node, which
/// <see cref="LayeredGraph.Build"/> fills and reads for each edge's ends, and the two dictionaries of
/// <see cref="LayeredGraph.ToLayout"/>, against arrays by node and edge number, which a caller that keeps the handles it
/// added reads as <c>FlowchartDagre</c> reads the dagre port's graph.
/// </summary>
internal static class LayeredHandles
{
	private const int Warmup = 20;

	public static int Print(TextWriter output)
	{
		output.WriteLine("| Case | Nodes | Edges | Index | Output | Arrays by handle | Saving |");
		output.WriteLine("|---|---:|---:|---:|---:|---:|---:|");
		foreach (var name in LayoutCases.Names)
		{
			var c = LayoutCases.Get(name);
			var input = c.Layered[0];
			var graph = LayeredGraph.Build(input, new DagreScratch());
			var ids = graph.Nodes.Select(n => n.Id).ToArray();
			var index = Bytes(() => Index(ids, input));
			var layout = Bytes(graph.ToLayout);
			var handles = Bytes(() => Handles(graph));
			output.WriteLine(string.Create(CultureInfo.InvariantCulture,
				$"| {name} | {c.Nodes} | {c.Edges} | {index} | {layout} | {handles} | {index + layout - handles} |"));
		}

		return 0;
	}

	/// <summary>The index <see cref="LayeredGraph.Build"/> makes without a scratch, and its lookups of the edges' ends.</summary>
	private static object Index(string[] ids, LayeredInput input)
	{
		var index = new Dictionary<string, int>(StringComparer.Ordinal);
		for (var i = 0; i < ids.Length; i++)
		{
			index.TryAdd(ids[i], i);
		}

		var sum = 0;
		foreach (var edge in input.Edges)
		{
			sum += index[edge.Source] + index[edge.Target];
		}

		return sum;
	}

	/// <summary>The output as arrays by node and edge number.</summary>
	private static object Handles(LayeredGraph graph)
	{
		var boxes = new LayeredBox[graph.Nodes.Count];
		for (var i = 0; i < boxes.Length; i++)
		{
			var node = graph.Nodes[i];
			boxes[i] = new LayeredBox(node.X, node.Y, node.Width, node.Height);
		}

		var routes = new LayeredRoute?[graph.Edges.Count];
		for (var i = 0; i < routes.Length; i++)
		{
			routes[i] = graph.Edges[i].Route;
		}

		return (boxes, routes);
	}

	/// <summary>The bytes of one call after a warmup.</summary>
	private static long Bytes(Func<object> call)
	{
		for (var i = 0; i < Warmup; i++)
		{
			GC.KeepAlive(call());
		}

		var before = GC.GetAllocatedBytesForCurrentThread();
		GC.KeepAlive(call());
		return GC.GetAllocatedBytesForCurrentThread() - before;
	}
}
