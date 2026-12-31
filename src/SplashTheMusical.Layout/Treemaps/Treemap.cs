using InauguralSwim;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Treemaps;

/// <summary>
/// The padding d3-hierarchy's treemap gives each node with children. d3 asks its padding functions only about such
/// nodes, so constants give what mermaid's functions give.
/// </summary>
internal readonly struct TreemapPadding(double inner, double top, double right, double bottom, double left)
{
	/// <summary>The gap between siblings, <c>paddingInner</c>.</summary>
	public double Inner { get; } = inner;

	public double Top { get; } = top;

	public double Right { get; } = right;

	public double Bottom { get; } = bottom;

	public double Left { get; } = left;
}

/// <summary>
/// d3-hierarchy 3.1.3's <c>node.sum</c>, <c>node.sort</c>, <c>node.descendants</c>, <c>node.leaves</c> and
/// <c>treemap</c> with its default tiling, <c>treemapSquarify</c>, and the <c>treemapDice</c> and
/// <c>treemapSlice</c> it lays its rows out with.
/// </summary>
internal static class Treemap
{
	/// <summary>The golden ratio, the aspect ratio <c>treemapSquarify</c> aims for.</summary>
	public static readonly double Phi = (1 + Math.Sqrt(5)) / 2;

	/// <summary>
	/// <c>node.sum</c>: each node's value is its own value, or 0 when that is NaN, plus its children's values, added
	/// from the last child to the first.
	/// </summary>
	public static void Sum(TreemapNode root)
	{
		var nodes = PreOrder(root);
		for (var n = nodes.Count - 1; n >= 0; n--)
		{
			var node = nodes[n];
			var sum = double.IsNaN(node.OwnValue) ? 0 : node.OwnValue;
			var children = node.Children;
			for (var i = children.Count - 1; i >= 0; i--)
			{
				sum += children[i].Value;
			}

			node.Value = sum;
		}
	}

	/// <summary>
	/// <c>node.sort</c> with mermaid's comparator, <c>(b.value ?? 0) - (a.value ?? 0)</c>: each node's children by
	/// value, largest first, through V8's stable sort.
	/// </summary>
	public static void SortByValue(TreemapNode root)
	{
		foreach (var node in PreOrder(root))
		{
			if (node.HasChildren)
			{
				JsSort.Sort(node.ChildList, static (a, b) => b.Value - a.Value);
			}
		}
	}

	/// <summary><c>node.descendants</c>: the root, then each depth in order, children in their order.</summary>
	public static List<TreemapNode> Descendants(TreemapNode root)
	{
		var nodes = new List<TreemapNode> { root };
		for (var i = 0; i < nodes.Count; i++)
		{
			nodes.AddRange(nodes[i].Children);
		}

		return nodes;
	}

	/// <summary><c>node.leaves</c>: the nodes without children, depth first.</summary>
	public static List<TreemapNode> Leaves(TreemapNode root)
	{
		var leaves = new List<TreemapNode>();
		foreach (var node in PreOrder(root))
		{
			if (!node.HasChildren)
			{
				leaves.Add(node);
			}
		}

		return leaves;
	}

	/// <summary>
	/// <c>treemap().size([width, height])</c> with the padding, and <c>round(true)</c> when <paramref name="round"/>
	/// is set, called on a root that <see cref="Sum"/> has run on. It sets every node's rectangle.
	/// </summary>
	/// <param name="ratio">The aspect ratio of <c>treemapSquarify.ratio</c>. A ratio under 1 counts as 1.</param>
	public static void Layout(TreemapNode root, double width, double height, TreemapPadding padding, bool round, double? ratio = null)
	{
		if (root.Parent is not null)
		{
			throw new ArgumentException("The treemap lays out a root.", nameof(root));
		}

		var tileRatio = ratio is { } given ? (given > 1 ? given : 1) : Phi;
		root.X0 = 0;
		root.Y0 = 0;
		root.X1 = width;
		root.Y1 = height;
		var nodes = PreOrder(root);
		foreach (var node in nodes)
		{
			Position(node, node == root ? 0 : padding.Inner / 2, padding, tileRatio);
		}

		if (round)
		{
			foreach (var node in nodes)
			{
				node.X0 = JsMath.Round(node.X0);
				node.Y0 = JsMath.Round(node.Y0);
				node.X1 = JsMath.Round(node.X1);
				node.Y1 = JsMath.Round(node.Y1);
			}
		}
	}

	/// <summary>
	/// <c>positionNode</c>: shrinks the node by half its parent's inner padding, and tiles its children in what its own
	/// padding leaves. <paramref name="p"/> is the entry of d3's <c>paddingStack</c> for the node's depth.
	/// </summary>
	private static void Position(TreemapNode node, double p, TreemapPadding padding, double ratio)
	{
		double x0 = node.X0 + p, y0 = node.Y0 + p, x1 = node.X1 - p, y1 = node.Y1 - p;
		if (x1 < x0)
		{
			x0 = x1 = (x0 + x1) / 2;
		}

		if (y1 < y0)
		{
			y0 = y1 = (y0 + y1) / 2;
		}

		node.X0 = x0;
		node.Y0 = y0;
		node.X1 = x1;
		node.Y1 = y1;
		if (!node.HasChildren)
		{
			return;
		}

		p = padding.Inner / 2;
		x0 += padding.Left - p;
		y0 += padding.Top - p;
		x1 -= padding.Right - p;
		y1 -= padding.Bottom - p;
		if (x1 < x0)
		{
			x0 = x1 = (x0 + x1) / 2;
		}

		if (y1 < y0)
		{
			y0 = y1 = (y0 + y1) / 2;
		}

		Squarify(ratio, node, x0, y0, x1, y1);
	}

	/// <summary><c>squarifyRatio</c>: rows of children, each grown while its worst aspect ratio does not get worse.</summary>
	private static void Squarify(double ratio, TreemapNode parent, double x0, double y0, double x1, double y1)
	{
		var nodes = parent.ChildList;
		int i0 = 0, i1 = 0, n = nodes.Count;
		var value = parent.Value;
		while (i0 < n)
		{
			var dx = x1 - x0;
			var dy = y1 - y0;

			double sumValue;
			do
			{
				sumValue = nodes[i1++].Value;
			}
			while (!Truthy(sumValue) && i1 < n);

			var minValue = sumValue;
			var maxValue = sumValue;
			var alpha = Math.Max(dy / dx, dx / dy) / (value * ratio);
			var beta = sumValue * sumValue * alpha;
			var minRatio = Math.Max(maxValue / beta, beta / minValue);

			for (; i1 < n; ++i1)
			{
				var nodeValue = nodes[i1].Value;
				sumValue += nodeValue;
				if (nodeValue < minValue)
				{
					minValue = nodeValue;
				}

				if (nodeValue > maxValue)
				{
					maxValue = nodeValue;
				}

				beta = sumValue * sumValue * alpha;
				var newRatio = Math.Max(maxValue / beta, beta / minValue);
				if (newRatio > minRatio)
				{
					sumValue -= nodeValue;
					break;
				}

				minRatio = newRatio;
			}

			if (dx < dy)
			{
				var rowY1 = y1;
				if (Truthy(value))
				{
					rowY1 = y0 + dy * sumValue / value;
				}

				Dice(nodes, i0, i1, sumValue, x0, y0, x1, rowY1);
				if (Truthy(value))
				{
					y0 = rowY1;
				}
			}
			else
			{
				var rowX1 = x1;
				if (Truthy(value))
				{
					rowX1 = x0 + dx * sumValue / value;
				}

				Slice(nodes, i0, i1, sumValue, x0, y0, rowX1, y1);
				if (Truthy(value))
				{
					x0 = rowX1;
				}
			}

			value -= sumValue;
			i0 = i1;
		}
	}

	/// <summary><c>treemapDice</c> on the row <c>nodes[start..end]</c> of value <paramref name="value"/>: side by side along x.</summary>
	private static void Dice(List<TreemapNode> nodes, int start, int end, double value, double x0, double y0, double x1, double y1)
	{
		var k = Truthy(value) ? (x1 - x0) / value : value;
		for (var i = start; i < end; i++)
		{
			var node = nodes[i];
			node.Y0 = y0;
			node.Y1 = y1;
			node.X0 = x0;
			x0 += node.Value * k;
			node.X1 = x0;
		}
	}

	/// <summary><c>treemapSlice</c> on the row <c>nodes[start..end]</c> of value <paramref name="value"/>: stacked along y.</summary>
	private static void Slice(List<TreemapNode> nodes, int start, int end, double value, double x0, double y0, double x1, double y1)
	{
		var k = Truthy(value) ? (y1 - y0) / value : value;
		for (var i = start; i < end; i++)
		{
			var node = nodes[i];
			node.X0 = x0;
			node.X1 = x1;
			node.Y0 = y0;
			y0 += node.Value * k;
			node.Y1 = y0;
		}
	}

	/// <summary>JavaScript's truthiness of a number: neither zero nor NaN.</summary>
	private static bool Truthy(double value) => value != 0 && !double.IsNaN(value);

	/// <summary><c>node.eachBefore</c>'s order: a node, then each child's subtree in order.</summary>
	private static List<TreemapNode> PreOrder(TreemapNode root)
	{
		var order = new List<TreemapNode>();
		var stack = new Stack<TreemapNode>();
		stack.Push(root);
		while (stack.TryPop(out var node))
		{
			order.Add(node);
			var children = node.Children;
			for (var i = children.Count - 1; i >= 0; i--)
			{
				stack.Push(children[i]);
			}
		}

		return order;
	}
}
