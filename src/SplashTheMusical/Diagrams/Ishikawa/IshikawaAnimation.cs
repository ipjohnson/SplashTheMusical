using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// What an animation names on an Ishikawa diagram: the effect by its text, and each cause by its text or its path, the
/// texts of the causes above it and its own joined by <c>/</c>, such as <c>Machine/Old parts</c>. A cause's causes are
/// its branches, which <c>expand</c> reveals and a <c>focus</c> lights.
/// </summary>
internal static class IshikawaAnimation
{
	private static ScopeWords Words => new("cause", "bone", "effect or cause");

	/// <summary>
	/// Each node's id: the effect's text, and a cause's path from the effect's causes down, with <c> (2)</c> and on after
	/// an id an earlier node has.
	/// </summary>
	public static Dictionary<IshikawaNode, string> Ids(IshikawaDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		return document.Root is { } root ? Ids(root) : new Dictionary<IshikawaNode, string>(ReferenceEqualityComparer.Instance);
	}

	/// <summary><see cref="Ids(IshikawaDocument)"/> of the tree under the effect <paramref name="root"/>.</summary>
	public static Dictionary<IshikawaNode, string> Ids(IshikawaNode root)
	{
		var ids = new Dictionary<IshikawaNode, string>(ReferenceEqualityComparer.Instance);
		var taken = new HashSet<string>(StringComparer.Ordinal);
		ids[root] = Take(root.Text);
		var stack = new Stack<(IshikawaNode Node, string? Parent)>();
		for (var i = root.Children.Count - 1; i >= 0; i--)
		{
			stack.Push((root.Children[i], null));
		}

		while (stack.TryPop(out var item))
		{
			var path = item.Parent is null ? item.Node.Text : item.Parent + "/" + item.Node.Text;
			ids[item.Node] = Take(path);
			for (var i = item.Node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((item.Node.Children[i], path));
			}
		}

		return ids;

		string Take(string path)
		{
			var id = path;
			for (var n = 2; !taken.Add(id); n++)
			{
				id = $"{path} ({n})";
			}

			return id;
		}
	}

	/// <summary>The effect and then each cause depth first in source order, each a node with its causes as branches.</summary>
	public static AnimationScope Scope(IshikawaDocument document)
	{
		var ids = Ids(document);
		var elements = new List<ScopeElement>();
		var branches = new Dictionary<string, IReadOnlyList<ScopeBranch>>(StringComparer.Ordinal);
		if (document.Root is { } root)
		{
			var effect = Element(root);
			elements.Add(effect);
			Walk(effect, root.Children);
		}

		return AnimationScope.Graph("Ishikawa diagram", elements, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal), Words, branches: branches);

		ScopeElement Element(IshikawaNode node) =>
			new(new AnimationElement(ids[node], AnimationElementKind.Node), ids[node], node.Text, null, null, []);

		void Walk(ScopeElement parent, List<IshikawaNode> children)
		{
			var list = new List<ScopeBranch>();
			branches[parent.Element.Id] = list;
			foreach (var child in children)
			{
				var element = Element(child);
				elements.Add(element);
				list.Add(new ScopeBranch(null, element));
				Walk(element, child.Children);
			}
		}
	}

	/// <summary>
	/// The effect, or the cause <paramref name="from"/> names, then each of its causes with every cause below it, one
	/// position each, in source order.
	/// </summary>
	public static AnimationOrder Order(AnimationScope scope, string? from)
	{
		var start = from is not null && scope.Find(from) is { } named && named.Element.Kind == AnimationElementKind.Node ? named : FirstNode(scope);
		if (start is null)
		{
			return new AnimationOrder([], []);
		}

		var positions = new List<IReadOnlyList<ScopeElement>> { new[] { start } };
		if (scope.Branches.TryGetValue(start.Element.Id, out var causes))
		{
			foreach (var cause in causes)
			{
				var position = new List<ScopeElement> { cause.Child };
				foreach (var level in scope.Levels(cause.Child))
				{
					position.AddRange(level);
				}

				positions.Add(position);
			}
		}

		return new AnimationOrder(positions, []);
	}

	/// <summary>
	/// Where an element is drawn: the effect's head, a cause of the effect's line and label, anchored at the label's box,
	/// and a cause below it the line and text of its bone, anchored at its text.
	/// </summary>
	public static AttentionPlace? Place(IshikawaLayout layout, AnimationElement element)
	{
		if (layout.Drawing is not { } drawing)
		{
			return null;
		}

		if (layout.IdOf(drawing.Head.Node) == element.Id)
		{
			var head = Bounds(drawing.Head.Box);
			return new AttentionPlace(head, head);
		}

		foreach (var pair in drawing.Pairs)
		{
			foreach (var branch in pair.Branches)
			{
				if (layout.IdOf(branch.Node) == element.Id)
				{
					return new AttentionPlace(Bounds(branch.Extent), Bounds(branch.LabelBox));
				}

				foreach (var bone in branch.Bones)
				{
					if (layout.IdOf(bone.Node) == element.Id)
					{
						return new AttentionPlace(Bounds(bone.Extent), Bounds(bone.Label.Box));
					}
				}
			}
		}

		return null;
	}

	public static ShapeBounds Bounds(IshikawaBox box) => new(box.X, box.Y, box.Right, box.Bottom);

	private static ScopeElement? FirstNode(AnimationScope scope)
	{
		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind == AnimationElementKind.Node)
			{
				return element;
			}
		}

		return null;
	}
}
