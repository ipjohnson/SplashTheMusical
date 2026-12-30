using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The port of <c>sankeyDB.ts</c>'s <c>getGraph</c>: <c>findOrCreateNode</c> sanitizes each source and target text with
/// <c>sanitizeText</c> into a node id and makes a node the first time it sees the id, so the nodes are in the order
/// their ids first appear. Each link keeps the indexes of its two nodes and its value.
/// </summary>
internal sealed class SankeyDb
{
	private SankeyDb(List<string> nodes, List<SankeyDbLink> links)
	{
		Nodes = nodes;
		Links = links;
	}

	/// <summary>The node ids.</summary>
	public IReadOnlyList<string> Nodes { get; }

	public IReadOnlyList<SankeyDbLink> Links { get; }

	public static SankeyDb From(SankeyDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var indexes = new Dictionary<string, int>(StringComparer.Ordinal);
		var nodes = new List<string>();
		var links = new List<SankeyDbLink>(document.Links.Count);
		foreach (var link in document.Links)
		{
			var source = Node(link.Source, indexes, nodes);
			var target = Node(link.Target, indexes, nodes);
			links.Add(new SankeyDbLink(source, target, link.Value));
		}

		return new SankeyDb(nodes, links);
	}

	/// <summary>
	/// Whether d3-sankey's <c>computeNodeDepths</c> throws <c>circular link</c>: it moves from each node to the targets
	/// of its links one layer at a time, and fails once it passes as many layers as there are nodes, which happens
	/// exactly when the links hold a cycle.
	/// </summary>
	public bool HasCircularLink()
	{
		var incoming = new int[Nodes.Count];
		var outgoing = new List<int>[Nodes.Count];
		foreach (var link in Links)
		{
			incoming[link.Target]++;
			(outgoing[link.Source] ??= []).Add(link.Target);
		}

		var ready = new Stack<int>();
		for (var node = 0; node < incoming.Length; node++)
		{
			if (incoming[node] == 0)
			{
				ready.Push(node);
			}
		}

		var placed = 0;
		while (ready.TryPop(out var node))
		{
			placed++;
			foreach (var target in outgoing[node] ?? [])
			{
				if (--incoming[target] == 0)
				{
					ready.Push(target);
				}
			}
		}

		return placed < Nodes.Count;
	}

	private static int Node(string text, Dictionary<string, int> indexes, List<string> nodes)
	{
		var id = FlowchartLabels.Sanitized(text);
		if (!indexes.TryGetValue(id, out var index))
		{
			index = nodes.Count;
			indexes.Add(id, index);
			nodes.Add(id);
		}

		return index;
	}
}

/// <summary>A link of <see cref="SankeyDb"/>: the indexes of its source and target nodes, and its value.</summary>
internal readonly struct SankeyDbLink(int source, int target, double value)
{
	public int Source { get; } = source;

	public int Target { get; } = target;

	public double Value { get; } = value;
}
