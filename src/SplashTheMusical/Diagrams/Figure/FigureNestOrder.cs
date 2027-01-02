using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>What the chains of a figure have in common, for the reader, the writer and the placer.</summary>
internal static class FigureChains
{
	/// <summary>Each block of the chains once, in the order of the source.</summary>
	public static List<FigureBlock> Blocks(List<FigureNest> nests)
	{
		ArgumentNullException.ThrowIfNull(nests);
		var (blocks, seen) = (new List<FigureBlock>(), new HashSet<FigureBlock>());
		Visit(nests, nested =>
		{
			if (seen.Add(nested.Block))
			{
				blocks.Add(nested.Block);
			}
		});
		return blocks;
	}

	/// <summary>The blocks that stand in more than one chain.</summary>
	public static HashSet<FigureBlock> Shared(List<FigureNest> nests)
	{
		ArgumentNullException.ThrowIfNull(nests);
		var (shared, seen) = (new HashSet<FigureBlock>(), new HashSet<FigureBlock>());
		Visit(nests, nested =>
		{
			if (!seen.Add(nested.Block))
			{
				_ = shared.Add(nested.Block);
			}
		});
		return shared;
	}

	/// <summary>The blocks that outlive a block which holds them. One that no block holds is not among them, whatever its brackets say.</summary>
	public static HashSet<FigureBlock> Outliving(List<FigureNest> nests)
	{
		ArgumentNullException.ThrowIfNull(nests);
		var outliving = new HashSet<FigureBlock>();
		Visit(nests, nested =>
		{
			foreach (var held in nested.Held)
			{
				if (held.Block.Outlives)
				{
					_ = outliving.Add(held.Block);
				}
			}
		});
		return outliving;
	}

	/// <summary>The blocks that each block sits in directly, which are two at most. A block that nothing holds is not among the keys.</summary>
	public static Dictionary<FigureBlock, List<FigureBlock>> Holders(List<FigureNest> nests)
	{
		ArgumentNullException.ThrowIfNull(nests);
		var holders = new Dictionary<FigureBlock, List<FigureBlock>>();
		Visit(nests, nested =>
		{
			foreach (var held in nested.Held)
			{
				if (!holders.TryGetValue(held.Block, out var around))
				{
					around = [];
					holders.Add(held.Block, around);
				}

				if (!around.Contains(nested.Block))
				{
					around.Add(nested.Block);
				}
			}
		});
		return holders;
	}

	/// <summary>Every block that a block sits in, at any depth and in every chain.</summary>
	/// <param name="holders">What <see cref="Holders"/> gives.</param>
	public static HashSet<FigureBlock> Around(Dictionary<FigureBlock, List<FigureBlock>> holders, FigureBlock block)
	{
		ArgumentNullException.ThrowIfNull(holders);
		var around = new HashSet<FigureBlock>();
		var open = new List<FigureBlock> { block };
		while (open.Count > 0)
		{
			var next = open[^1];
			open.RemoveAt(open.Count - 1);
			foreach (var holder in holders.GetValueOrDefault(next) ?? [])
			{
				if (around.Add(holder))
				{
					open.Add(holder);
				}
			}
		}

		return around;
	}

	private static void Visit(List<FigureNest> nests, Action<FigureNested> visit)
	{
		foreach (var nest in nests)
		{
			VisitHeld(nest.Blocks, visit);
		}
	}

	private static void VisitHeld(List<FigureNested> blocks, Action<FigureNested> visit)
	{
		foreach (var nested in blocks)
		{
			visit(nested);
			VisitHeld(nested.Held, visit);
		}
	}
}

/// <summary>
/// The order in which the shared blocks of two chains stand under one another: the first one, by the order of the first
/// chain, at which the shared blocks of each block that holds some follow each other in both chains.
/// </summary>
/// <remarks>
/// <para>
/// A tree keeps every order that is left. The children of a free node stand in any order, and those of a fixed node in
/// theirs or its reverse. The tree starts as the first chain, whose nodes are all free, and each block of the second
/// chain takes away the orders in which another block stands between two of its own.
/// </para>
/// <para>A shared block that sits in another shared one has no place in the order, because it stands inside that one.</para>
/// </remarks>
internal sealed class FigureNestOrder
{
	private readonly HashSet<FigureBlock> _shared;
	private readonly Checkpoint _checkpoint;
	private readonly Dictionary<FigureBlock, int> _places = [];
	private readonly List<FigureBlock> _blocks = [];

	// The blocks that the block of the second chain in hand holds.
	private readonly HashSet<int> _marked = [];

	private FigureNestOrder(HashSet<FigureBlock> shared, Checkpoint checkpoint)
	{
		_shared = shared;
		_checkpoint = checkpoint;
	}

	/// <summary>The order, or <c>null</c> when every one cuts a block of the chains in two.</summary>
	/// <param name="cut">The block of the second chain that no order is left for, or <c>null</c>.</param>
	/// <param name="held">The shared blocks that <paramref name="cut"/> holds.</param>
	public static List<FigureBlock>? Of(FigureNest first, FigureNest second, HashSet<FigureBlock> shared, Checkpoint checkpoint, out FigureNested? cut, out List<FigureBlock> held)
	{
		ArgumentNullException.ThrowIfNull(first);
		ArgumentNullException.ThrowIfNull(second);
		ArgumentNullException.ThrowIfNull(shared);
		var order = new FigureNestOrder(shared, checkpoint);
		var root = new Node(-1, order.NodesOf(first.Blocks));
		(cut, held) = (null, []);
		foreach (var nested in second.Blocks)
		{
			if (!order.Gather(root, nested, held, ref cut))
			{
				return null;
			}
		}

		return order.FirstOf(root).ConvertAll(place => order._blocks[place]);
	}

	/// <summary>A node for each block of the first chain that is shared or holds a shared one.</summary>
	private List<Node> NodesOf(List<FigureNested> blocks)
	{
		var nodes = new List<Node>();
		foreach (var nested in blocks)
		{
			_checkpoint.Check();
			if (_shared.Contains(nested.Block))
			{
				_places[nested.Block] = _blocks.Count;
				nodes.Add(new Node(_blocks.Count, []));
				_blocks.Add(nested.Block);
			}
			else if (NodesOf(nested.Held) is { Count: > 0 } held)
			{
				nodes.Add(Group(held));
			}
		}

		return nodes;
	}

	private static Node Group(List<Node> nodes) => nodes.Count == 1 ? nodes[0] : new Node(-1, nodes);

	/// <summary>Brings the shared blocks of a block of the second chain together, those of the blocks in it first. Adds them to <paramref name="held"/>.</summary>
	private bool Gather(Node root, FigureNested nested, List<FigureBlock> held, ref FigureNested? cut)
	{
		_checkpoint.Check();
		if (_shared.Contains(nested.Block))
		{
			held.Add(nested.Block);
			return true;
		}

		var own = new List<FigureBlock>();
		foreach (var inner in nested.Held)
		{
			if (!Gather(root, inner, own, ref cut))
			{
				held.Clear();
				held.AddRange(own);
				return false;
			}
		}

		_marked.Clear();
		foreach (var block in own)
		{
			_ = _marked.Add(_places[block]);
		}

		Mark(root);
		if (own.Count > 1 && !Gather(root, own.Count))
		{
			cut = nested;
			held.Clear();
			held.AddRange(own);
			return false;
		}

		held.AddRange(own);
		return true;
	}

	/// <summary>Counts the blocks and the marked ones under each node.</summary>
	private void Mark(Node node)
	{
		(node.Total, node.Marked) = node.Place < 0 ? (0, 0) : (1, _marked.Contains(node.Place) ? 1 : 0);
		foreach (var child in node.Children)
		{
			Mark(child);
			(node.Total, node.Marked) = (node.Total + child.Total, node.Marked + child.Marked);
		}
	}

	/// <summary>Takes away the orders in which the marked blocks do not follow each other. Gives whether one is left.</summary>
	private static bool Gather(Node node, int count)
	{
		// The lowest node that holds them all.
		for (Node? lower = node; lower is not null;)
		{
			node = lower;
			lower = null;
			foreach (var child in node.Children)
			{
				lower = child.Marked == count ? child : lower;
			}
		}

		if (node.IsFull)
		{
			return true;
		}

		return node.IsFixed ? GatherFixed(node) : GatherFree(node);
	}

	private static bool GatherFree(Node node)
	{
		var (empty, full, partial) = Parts(node);
		if (partial.Count > 2)
		{
			return false;
		}

		if (partial.Count == 0)
		{
			node.Children = [.. empty, Group(full)];
			return true;
		}

		if (Line(partial[0]) is not { } line)
		{
			return false;
		}

		if (full.Count > 0)
		{
			line.Add(Group(full));
		}

		if (partial.Count == 2)
		{
			if (Line(partial[1]) is not { } after)
			{
				return false;
			}

			after.Reverse();
			line.AddRange(after);
		}

		if (empty.Count == 0)
		{
			(node.IsFixed, node.Children) = (true, line);
		}
		else
		{
			var inOrder = new Node(-1, line) { IsFixed = true };
			node.Children = [.. empty, inOrder];
		}

		return true;
	}

	private static bool GatherFixed(Node node)
	{
		var first = node.Children.FindIndex(static child => child.Marked > 0);
		var last = node.Children.FindLastIndex(static child => child.Marked > 0);
		var children = new List<Node>();
		for (var i = 0; i < node.Children.Count; i++)
		{
			var child = node.Children[i];
			if (i < first || i > last || child.IsFull)
			{
				children.Add(child);
				continue;
			}

			if ((i > first && i < last) || Line(child) is not { } line)
			{
				return false;
			}

			if (i == last)
			{
				line.Reverse();
			}

			children.AddRange(line);
		}

		node.Children = children;
		return true;
	}

	/// <summary>The node as nodes in a row, those without a marked block first and the marked ones last, or <c>null</c> when it has no such order.</summary>
	private static List<Node>? Line(Node node)
	{
		if (node.Marked == 0 || node.IsFull)
		{
			return [node];
		}

		var line = new List<Node>();
		if (!node.IsFixed)
		{
			var (empty, full, partial) = Parts(node);
			if (partial.Count > 1)
			{
				return null;
			}

			if (empty.Count > 0)
			{
				line.Add(Group(empty));
			}

			if (partial.Count == 1)
			{
				if (Line(partial[0]) is not { } inner)
				{
					return null;
				}

				line.AddRange(inner);
			}

			if (full.Count > 0)
			{
				line.Add(Group(full));
			}

			return line;
		}

		var children = new List<Node>(node.Children);
		if (children[0].IsFull || children[^1].Marked == 0)
		{
			children.Reverse();
		}

		var hasMarked = false;
		foreach (var child in children)
		{
			if ((hasMarked && !child.IsFull) || Line(child) is not { } inner)
			{
				return null;
			}

			hasMarked |= child.Marked > 0;
			line.AddRange(inner);
		}

		return line;
	}

	private static (List<Node> Empty, List<Node> Full, List<Node> Partial) Parts(Node node)
	{
		var (empty, full, partial) = (new List<Node>(), new List<Node>(), new List<Node>());
		foreach (var child in node.Children)
		{
			(child.Marked == 0 ? empty : child.IsFull ? full : partial).Add(child);
		}

		return (empty, full, partial);
	}

	/// <summary>The first of the orders that are left.</summary>
	private List<int> FirstOf(Node node)
	{
		_checkpoint.Check();
		if (node.Place >= 0)
		{
			return [node.Place];
		}

		var parts = new List<List<int>>();
		foreach (var child in node.Children)
		{
			parts.Add(FirstOf(child));
		}

		if (!node.IsFixed)
		{
			parts.Sort(static (a, b) => a[0].CompareTo(b[0]));
		}
		else if (parts[^1][0] < parts[0][0])
		{
			parts.Reverse();
		}

		var order = new List<int>();
		foreach (var part in parts)
		{
			order.AddRange(part);
		}

		return order;
	}

	/// <summary>A shared block, or a node over the orders of its children.</summary>
	/// <param name="place">The block's place in the first chain, or -1.</param>
	private sealed class Node(int place, List<Node> children)
	{
		public int Place { get; } = place;

		public List<Node> Children { get; set; } = children;

		/// <summary>Whether its children stand in their order or its reverse, and in no other.</summary>
		public bool IsFixed { get; set; }

		public int Total { get; set; }

		public int Marked { get; set; }

		public bool IsFull => Marked == Total;
	}
}
