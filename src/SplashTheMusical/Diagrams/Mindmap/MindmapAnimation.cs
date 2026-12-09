using System.Globalization;
using SplashTheMusical.Animations;

namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// What an animation names on a mindmap: each node by its id or its label, drawn by its number in the db's order as
/// <see cref="MindmapData"/> gives it, and each edge from a parent to its child, named <c>parent -&gt; child</c>. A
/// node's children are its branches, which <c>expand</c> reveals and a <c>focus</c> lights.
/// </summary>
internal static class MindmapAnimation
{
	public static AnimationScope Scope(MindmapDocument document)
	{
		var nodes = new List<ScopeElement>();
		var edges = new List<ScopeElement>();
		var branches = new Dictionary<string, IReadOnlyList<ScopeBranch>>(StringComparer.Ordinal);
		if (document.Root is { } root)
		{
			// The db's order: depth first, each node before its children, as MindmapData.Get numbers them.
			var stack = new Stack<(MindmapNode Node, ScopeElement? Parent)>();
			stack.Push((root, null));
			while (stack.TryPop(out var item))
			{
				var (node, parent) = item;
				var id = nodes.Count.ToString(CultureInfo.InvariantCulture);
				var classes = node.Class?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? [];
				var element = new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), node.Id, node.Label, null, null, classes);
				nodes.Add(element);
				branches[id] = new List<ScopeBranch>();
				if (parent is not null)
				{
					var edge = new ScopeElement(
						new AnimationElement($"edge_{parent.Element.Id}_{id}", AnimationElementKind.Edge),
						null,
						"",
						parent.SourceId,
						node.Id,
						[]);
					edges.Add(edge);
					((List<ScopeBranch>)branches[parent.Element.Id]).Add(new ScopeBranch(edge, element));
				}

				for (var i = node.Children.Count - 1; i >= 0; i--)
				{
					stack.Push((node.Children[i], element));
				}
			}
		}

		return AnimationScope.Graph(
			"mindmap",
			[.. nodes, .. edges],
			new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal),
			new ScopeWords("node", "edge", "node or edge"),
			branches: branches);
	}
}
