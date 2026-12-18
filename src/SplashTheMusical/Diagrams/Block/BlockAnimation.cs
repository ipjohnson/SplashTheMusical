using SplashTheMusical.Animations;

namespace SplashTheMusical.Diagrams.Block;

/// <summary>
/// What the animation names on a block diagram: each block <see cref="BlockLayoutStep"/> draws, by its id and its label,
/// a composite block being a group of the blocks in it, and each edge between two of them, by its ends and its label.
/// An edge's element id is the db's, such as <c>1-A-B</c>, which the drawing's edge id carries after the svg's id and a
/// <c>-</c>.
/// </summary>
internal static class BlockAnimation
{
	public static AnimationScope Scope(BlockDocument document)
	{
		var db = BlockDb.From(document);
		var elements = new List<ScopeElement>();
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		var drawn = new HashSet<string>(StringComparer.Ordinal);
		Walk(db.Blocks, null, 0);
		foreach (var edge in db.Edges)
		{
			if (edge is { Id: not null, Start: not null, End: not null } && drawn.Contains(edge.Start) && drawn.Contains(edge.End))
			{
				elements.Add(new ScopeElement(new AnimationElement(edge.Id, AnimationElementKind.Edge), null, edge.Label ?? "", edge.Start, edge.End, []));
			}
		}

		return AnimationScope.Graph("block diagram", elements, children);

		// The blocks in the order the layout draws them, each once. A block without an id is the first block of a chain
		// of three or more, which no target can name.
		void Walk(List<BlockDbBlock> blocks, List<string>? members, int depth)
		{
			foreach (var block in blocks)
			{
				if (block.Id is not { } id || block.Type == "group" || db.Block(id) is not { Type: not "space" } registered)
				{
					continue;
				}

				var composite = registered.Type == "composite";
				if (drawn.Add(id))
				{
					members?.Add(id);
					elements.Add(new ScopeElement(
						new AnimationElement(id, composite ? AnimationElementKind.Group : AnimationElementKind.Node),
						id,
						block.Label ?? "",
						null,
						null,
						block.Classes ?? []));
				}

				if (composite && block.Children is { } inside && depth < 64)
				{
					if (!children.TryGetValue(id, out var list))
					{
						children[id] = list = new List<string>();
					}

					Walk(inside, (List<string>)list, depth + 1);
				}
			}
		}
	}

	/// <summary>
	/// The element as the drawing of <paramref name="layout"/> names it: an edge by its drawing's id, and a composite
	/// block, which the drawing holds as a node, as a node when <paramref name="asNode"/> is set.
	/// </summary>
	public static AnimationElement Drawn(BlockLayout layout, AnimationElement element, bool asNode)
	{
		if (element.Kind == AnimationElementKind.Edge)
		{
			return element with { Id = layout.EdgeIdPrefix + element.Id };
		}

		if (element.Kind == AnimationElementKind.Group && asNode)
		{
			return element with { Kind = AnimationElementKind.Node };
		}

		return element;
	}
}
