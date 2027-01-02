using SplashTheMusical.Config;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// Which subgraphs of a flowchart are drawn collapsed. The source collapses a subgraph with <c>view: collapsed</c>, as
/// mermaid.js reads it. Beyond that, which is STM's own, the config's <c>dread.collapse</c> block collapses subgraphs by
/// their depth in a diagram of more than a number of nodes, a subgraph with <c>view: expanded</c> stays open, and a
/// host's <see cref="RenderOptions.CollapsedGroups"/> replace every other choice.
/// </summary>
internal static class FlowchartCollapse
{
	private const string ViewKey = "view";

	private const string CollapsedView = "collapsed";

	private const string ExpandedView = "expanded";

	/// <summary>
	/// The ids of the subgraphs drawn collapsed, or null when only the source's <c>view: collapsed</c> decides, so a
	/// render with neither a host's groups nor the config's block makes no set.
	/// </summary>
	public static HashSet<string>? Closed(FlowchartDocument document, DreadCollapseConfig auto, IReadOnlyCollection<string>? host)
	{
		if (host is null && !auto.Set)
		{
			return null;
		}

		var closed = new HashSet<string>(StringComparer.Ordinal);
		if (host is not null)
		{
			var ids = new HashSet<string>(StringComparer.Ordinal);
			foreach (var subgraph in document.Subgraphs)
			{
				_ = ids.Add(subgraph.Id);
			}

			foreach (var id in host)
			{
				if (ids.Contains(id))
				{
					_ = closed.Add(id);
				}
			}

			return closed;
		}

		var parent = Parents(document);
		var nodes = 0;
		foreach (var node in document.Nodes)
		{
			nodes += parent.Subgraphs.Contains(node.Id) ? 0 : 1;
		}

		var applies = nodes > (auto.Over ?? 0);
		var from = Math.Max(auto.Depth ?? 1, 1);
		foreach (var subgraph in document.Subgraphs)
		{
			var view = View(subgraph);
			if (view == CollapsedView || (applies && view != ExpandedView && Depth(parent.Of, subgraph.Id) >= from))
			{
				_ = closed.Add(subgraph.Id);
			}
		}

		return closed;
	}

	/// <summary>
	/// The nodes and the subgraphs that a collapsed subgraph hides, each with the outermost subgraph that does. An edge
	/// between two of one such subgraph, or one and the subgraph, is hidden too.
	/// </summary>
	/// <param name="closed">What <see cref="Closed"/> gives.</param>
	public static Dictionary<string, string> Hidden(FlowchartDocument document, HashSet<string>? closed)
	{
		var subgraphs = new Dictionary<string, FlowchartSubgraph>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			subgraphs[subgraph.Id] = subgraph;
		}

		return Hidden(document, subgraphs, Parents(document).Of, closed);
	}

	/// <param name="subgraphs">The subgraphs by id.</param>
	/// <param name="parent">The subgraph that holds each subgraph directly, by id.</param>
	public static Dictionary<string, string> Hidden(FlowchartDocument document, Dictionary<string, FlowchartSubgraph> subgraphs, Dictionary<string, string> parent, HashSet<string>? closed)
	{
		string? Outermost(string id)
		{
			string? result = null;
			var seen = new HashSet<string>(StringComparer.Ordinal);
			for (string? current = id; current is not null && seen.Add(current); current = parent.GetValueOrDefault(current))
			{
				if (IsClosed(current, subgraphs, closed))
				{
					result = current;
				}
			}

			return result;
		}

		var hidden = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			if (Outermost(subgraph.Id) is not { } ancestor)
			{
				continue;
			}

			if (subgraph.Id != ancestor)
			{
				hidden[subgraph.Id] = ancestor;
			}

			foreach (var child in subgraph.Nodes)
			{
				if (child != ancestor)
				{
					hidden[child] = ancestor;
				}
			}
		}

		return hidden;
	}

	/// <summary>Whether the subgraph <paramref name="id"/> is drawn collapsed.</summary>
	public static bool IsClosed(string id, Dictionary<string, FlowchartSubgraph> subgraphs, HashSet<string>? closed) =>
		closed is not null ? closed.Contains(id) : subgraphs.TryGetValue(id, out var subgraph) && Collapsed(subgraph);

	/// <summary>The document's subgraphs as a host sees them, in the order of the source, each with whether a render draws it collapsed.</summary>
	public static List<DiagramGroup> Groups(FlowchartDocument document, DreadCollapseConfig auto, IReadOnlyCollection<string>? host)
	{
		var closed = Closed(document, auto, host);
		var parent = Parents(document);
		var groups = new List<DiagramGroup>(document.Subgraphs.Count);
		foreach (var subgraph in document.Subgraphs)
		{
			groups.Add(new DiagramGroup(
				subgraph.Id,
				string.IsNullOrWhiteSpace(subgraph.Title) ? subgraph.Id : subgraph.Title,
				parent.Of.TryGetValue(subgraph.Id, out var holder) ? holder : null,
				Depth(parent.Of, subgraph.Id),
				Leaves(document, parent.Subgraphs, subgraph.Id, 0),
				closed is not null ? closed.Contains(subgraph.Id) : Collapsed(subgraph)));
		}

		return groups;
	}

	/// <summary>The nodes subgraph <paramref name="id"/> holds at any depth.</summary>
	private static int Leaves(FlowchartDocument document, HashSet<string> subgraphs, string id, int depth)
	{
		var count = 0;
		foreach (var subgraph in document.Subgraphs)
		{
			if (subgraph.Id != id)
			{
				continue;
			}

			foreach (var child in subgraph.Nodes)
			{
				count += subgraphs.Contains(child) && depth < 64 ? Leaves(document, subgraphs, child, depth + 1) : subgraphs.Contains(child) ? 0 : 1;
			}
		}

		return count;
	}

	/// <summary>Whether the source collapses <paramref name="subgraph"/> with <c>view: collapsed</c>.</summary>
	public static bool Collapsed(FlowchartSubgraph subgraph) => View(subgraph) == CollapsedView;

	/// <summary>The subgraph that holds each subgraph directly, by id, and the ids of the subgraphs.</summary>
	public static (Dictionary<string, string> Of, HashSet<string> Subgraphs) Parents(FlowchartDocument document)
	{
		var subgraphs = new HashSet<string>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			_ = subgraphs.Add(subgraph.Id);
		}

		var of = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			foreach (var child in subgraph.Nodes)
			{
				if (subgraphs.Contains(child))
				{
					of[child] = subgraph.Id;
				}
			}
		}

		return (of, subgraphs);
	}

	/// <summary>The depth of subgraph <paramref name="id"/>, where a subgraph no subgraph holds is at depth 1.</summary>
	public static int Depth(Dictionary<string, string> parent, string id)
	{
		var depth = 1;
		var seen = new HashSet<string>(StringComparer.Ordinal) { id };
		var current = id;
		while (parent.TryGetValue(current, out var next) && seen.Add(next))
		{
			current = next;
			depth++;
		}

		return depth;
	}

	private static string? View(FlowchartSubgraph subgraph) =>
		subgraph.Metadata is { Kind: MermaidValueKind.Mapping } metadata && metadata.Entries.TryGetValue(ViewKey, out var view) && view.Kind == MermaidValueKind.String
			? view.String
			: null;
}
