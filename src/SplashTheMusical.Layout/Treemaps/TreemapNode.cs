namespace SplashTheMusical.Layout.Treemaps;

/// <summary>
/// A node of d3-hierarchy's <c>hierarchy</c>, which <see cref="Treemap"/> sums, sorts and places. A node without
/// children is a leaf, as d3 makes a node whose data has an empty children array.
/// </summary>
internal sealed class TreemapNode
{
	private List<TreemapNode>? _children;

	/// <param name="ownValue">What d3's value accessor returns for the node's data, which <see cref="Treemap.Sum"/> reads.</param>
	public TreemapNode(double ownValue) => OwnValue = ownValue;

	public double OwnValue { get; }

	/// <summary>The node's own value plus its descendants', once <see cref="Treemap.Sum"/> has run.</summary>
	public double Value { get; internal set; }

	public TreemapNode? Parent { get; private set; }

	/// <summary>The number of edges from the root.</summary>
	public int Depth { get; private set; }

	/// <summary>The children, in the order they were added until <see cref="Treemap.SortByValue"/> reorders them.</summary>
	public IReadOnlyList<TreemapNode> Children => _children is null ? [] : _children;

	public bool HasChildren => _children is { Count: > 0 };

	public double X0 { get; internal set; }

	public double Y0 { get; internal set; }

	public double X1 { get; internal set; }

	public double Y1 { get; internal set; }

	internal List<TreemapNode> ChildList => _children!;

	/// <summary>Adds a child after the others. The child and its descendants take their depths from this node.</summary>
	public void Add(TreemapNode child)
	{
		ArgumentNullException.ThrowIfNull(child);
		if (child.Parent is not null)
		{
			throw new InvalidOperationException("The node already has a parent.");
		}

		for (var ancestor = this; ancestor is not null; ancestor = ancestor.Parent)
		{
			if (ancestor == child)
			{
				throw new InvalidOperationException("A node cannot be added below itself.");
			}
		}

		child.Parent = this;
		(_children ??= []).Add(child);
		var stack = new Stack<TreemapNode>();
		stack.Push(child);
		while (stack.TryPop(out var node))
		{
			node.Depth = node.Parent!.Depth + 1;
			if (node._children is { } children)
			{
				foreach (var grandchild in children)
				{
					stack.Push(grandchild);
				}
			}
		}
	}
}
