using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// What an animation names on a tree view: each node by its path, such as <c>src/app.ts</c>, or by its name, and the
/// db's root by <c>/</c>. A node's children are its branches, which <c>expand</c> reveals and a <c>focus</c> lights.
/// </summary>
internal static class TreeViewAnimation
{
	/// <summary>The id of the db's root, the row <c>/</c> above the document's nodes.</summary>
	public const string RootId = "/";

	/// <summary>
	/// Each node's id: its path from the top, its ancestors' names and its own joined by <c>/</c>, with <c> (2)</c> and on
	/// after a path an earlier node has.
	/// </summary>
	public static Dictionary<TreeViewNode, string> Ids(TreeViewDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var ids = new Dictionary<TreeViewNode, string>(ReferenceEqualityComparer.Instance);
		var taken = new HashSet<string>(StringComparer.Ordinal) { RootId };
		var stack = new Stack<(TreeViewNode Node, string? Parent)>();
		for (var i = document.Nodes.Count - 1; i >= 0; i--)
		{
			stack.Push((document.Nodes[i], null));
		}

		while (stack.TryPop(out var item))
		{
			var path = item.Parent is null ? item.Node.Name : item.Parent + "/" + item.Node.Name;
			var id = path;
			for (var n = 2; !taken.Add(id); n++)
			{
				id = $"{path} ({n})";
			}

			ids[item.Node] = id;
			for (var i = item.Node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((item.Node.Children[i], path));
			}
		}

		return ids;
	}

	/// <summary>The root and then the nodes in the order the rows are drawn, each a node with its children as branches.</summary>
	public static AnimationScope Scope(TreeViewDocument document)
	{
		var ids = Ids(document);
		var root = new ScopeElement(new AnimationElement(RootId, AnimationElementKind.Node), RootId, RootId, null, null, []);
		var elements = new List<ScopeElement> { root };
		var branches = new Dictionary<string, IReadOnlyList<ScopeBranch>>(StringComparer.Ordinal);
		Walk(root, document.Nodes);
		return AnimationScope.Graph(
			"tree view",
			elements,
			new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal),
			new ScopeWords("node", "line", "node"),
			branches: branches);

		void Walk(ScopeElement parent, List<TreeViewNode> children)
		{
			var list = new List<ScopeBranch>();
			branches[parent.Element.Id] = list;
			foreach (var child in children)
			{
				var id = ids[child];
				var classes = child.CssClass?.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? [];
				var element = new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), id, child.Name, null, null, classes);
				elements.Add(element);
				list.Add(new ScopeBranch(null, element));
				Walk(element, child.Children);
			}
		}
	}

	/// <summary>Where a node is drawn: its row's box.</summary>
	public static AttentionPlace? Place(TreeViewLayout layout, AnimationElement element)
	{
		foreach (var part in layout.Parts)
		{
			if (part is TreeViewRow row && row.Owner == element.Id)
			{
				var box = row.Drawn ?? row.Box;
				var bounds = new ShapeBounds(box.X, box.Y, box.X + box.Width, box.Y + box.Height);
				return new AttentionPlace(bounds, bounds);
			}
		}

		return null;
	}
}
