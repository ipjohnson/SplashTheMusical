using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Sankey;

/// <summary>
/// d3-sankey 0.12.3's <c>sankey(graph)</c>, the layout mermaid 12.3.0's sankey renderer runs. It writes each node's
/// column, box and value and each link's width and end centres. JavaScript's <c>undefined</c> is NaN here, d3-array's
/// <c>sum</c>, <c>min</c> and <c>max</c> skip it as they do, and the sorts are V8's through <see cref="JsSort"/>, so a
/// comparison against a node the layout has not placed yet orders as it does in mermaid.js.
/// </summary>
internal static class SankeyLayout
{
	public static void Run(SankeyGraph graph, SankeyOptions options, LayoutCheck? check = null)
	{
		check ??= LayoutCheck.None;
		ComputeNodeLinks(graph, check);
		ComputeNodeValues(graph, check);
		ComputeNodeDepths(graph, check);
		ComputeNodeHeights(graph, check);
		check.Now();
		ComputeNodeBreadths(graph, options, check);
		ComputeLinkBreadths(graph, check);
	}

	private static void ComputeNodeLinks(SankeyGraph graph, LayoutCheck check)
	{
		var nodes = graph.Nodes;
		for (var i = 0; i < nodes.Count; i++)
		{
			var node = nodes[i];
			node.Index = i;
			node.SourceLinks.Clear();
			node.TargetLinks.Clear();
			node.X0 = node.X1 = node.Y0 = node.Y1 = double.NaN;
		}

		var links = graph.Links;
		for (var i = 0; i < links.Count; i++)
		{
			check.Tick();
			var link = links[i];
			link.Index = i;
			link.Width = link.Y0 = link.Y1 = double.NaN;
			link.Source.SourceLinks.Add(link);
			link.Target.TargetLinks.Add(link);
		}
	}

	private static void ComputeNodeValues(SankeyGraph graph, LayoutCheck check)
	{
		foreach (var node in graph.Nodes)
		{
			check.Tick();
			node.Value = Math.Max(SumLinkValues(node.SourceLinks), SumLinkValues(node.TargetLinks));
		}
	}

	/// <summary>Sets each node's depth, the length of the longest path that reaches it, one step per pass.</summary>
	private static void ComputeNodeDepths(SankeyGraph graph, LayoutCheck check)
	{
		var n = graph.Nodes.Count;
		var marks = new int[n];
		var current = new List<SankeyNode>(graph.Nodes);
		var next = new List<SankeyNode>();
		var x = 0;
		while (current.Count > 0)
		{
			foreach (var node in current)
			{
				check.Tick();
				node.Depth = x;
				foreach (var link in node.SourceLinks)
				{
					var target = link.Target;
					if (marks[target.Index] != x + 1)
					{
						marks[target.Index] = x + 1;
						next.Add(target);
					}
				}
			}

			if (++x > n)
			{
				throw new SankeyException(SankeyException.CircularLink);
			}

			(current, next) = (next, current);
			next.Clear();
		}
	}

	/// <summary>Sets each node's height, the length of the longest path that leaves it, one step per pass.</summary>
	private static void ComputeNodeHeights(SankeyGraph graph, LayoutCheck check)
	{
		var n = graph.Nodes.Count;
		var marks = new int[n];
		var current = new List<SankeyNode>(graph.Nodes);
		var next = new List<SankeyNode>();
		var x = 0;
		while (current.Count > 0)
		{
			foreach (var node in current)
			{
				check.Tick();
				node.Height = x;
				foreach (var link in node.TargetLinks)
				{
					var source = link.Source;
					if (marks[source.Index] != x + 1)
					{
						marks[source.Index] = x + 1;
						next.Add(source);
					}
				}
			}

			if (++x > n)
			{
				throw new SankeyException(SankeyException.CircularLink);
			}

			(current, next) = (next, current);
			next.Clear();
		}
	}

	private static List<List<SankeyNode>> ComputeNodeLayers(SankeyGraph graph, SankeyOptions options)
	{
		var nodes = graph.Nodes;
		if (nodes.Count == 0)
		{
			throw new SankeyException(SankeyException.InvalidArrayLength);
		}

		var x = 0;
		foreach (var node in nodes)
		{
			x = Math.Max(x, node.Depth);
		}

		x++;
		var kx = (options.X1 - options.X0 - options.NodeWidth) / (x - 1);
		var columns = new List<List<SankeyNode>>(x);
		for (var i = 0; i < x; i++)
		{
			columns.Add([]);
		}

		foreach (var node in nodes)
		{
			var i = Math.Max(0, Math.Min(x - 1, Align(options.Align, node, x)));
			node.Layer = i;
			node.X0 = options.X0 + (i * kx);
			node.X1 = node.X0 + options.NodeWidth;
			columns[i].Add(node);
		}

		foreach (var column in columns)
		{
			if (column.Count == 0)
			{
				throw new SankeyException(SankeyException.EmptyColumn);
			}
		}

		return columns;
	}

	private static int Align(SankeyAlign align, SankeyNode node, int n) => align switch
	{
		SankeyAlign.Left => node.Depth,
		SankeyAlign.Right => n - 1 - node.Height,
		SankeyAlign.Center => node.TargetLinks.Count > 0 ? node.Depth
			: node.SourceLinks.Count > 0 ? MinTargetDepth(node) - 1
			: 0,
		_ => node.SourceLinks.Count > 0 ? node.Depth : n - 1,
	};

	private static int MinTargetDepth(SankeyNode node)
	{
		var min = int.MaxValue;
		foreach (var link in node.SourceLinks)
		{
			min = Math.Min(min, link.Target.Depth);
		}

		return min;
	}

	private static void ComputeNodeBreadths(SankeyGraph graph, SankeyOptions options, LayoutCheck check)
	{
		var columns = ComputeNodeLayers(graph, options);
		var longest = 0;
		foreach (var column in columns)
		{
			longest = Math.Max(longest, column.Count);
		}

		var py = Math.Min(options.NodePadding, (options.Y1 - options.Y0) / (longest - 1));
		InitializeNodeBreadths(columns, options, py, check);
		for (var i = 0; i < options.Iterations; ++i)
		{
			check.Now();
			var alpha = JsMath.ChromiumPow(0.99, i);
			var beta = Math.Max(1 - alpha, (i + 1) / (double)options.Iterations);
			RelaxRightToLeft(columns, options, py, alpha, beta, check);
			RelaxLeftToRight(columns, options, py, alpha, beta, check);
		}
	}

	private static void InitializeNodeBreadths(List<List<SankeyNode>> columns, SankeyOptions options, double py, LayoutCheck check)
	{
		var ky = double.NaN;
		foreach (var column in columns)
		{
			var k = (options.Y1 - options.Y0 - ((column.Count - 1) * py)) / SumNodeValues(column);
			if (!double.IsNaN(k) && (double.IsNaN(ky) || ky > k))
			{
				ky = k;
			}
		}

		foreach (var nodes in columns)
		{
			var y = options.Y0;
			foreach (var node in nodes)
			{
				check.Tick();
				node.Y0 = y;
				node.Y1 = y + (node.Value * ky);
				y = node.Y1 + py;
				foreach (var link in node.SourceLinks)
				{
					link.Width = link.Value * ky;
				}
			}

			y = (options.Y1 - y + py) / (nodes.Count + 1);
			for (var i = 0; i < nodes.Count; ++i)
			{
				var node = nodes[i];
				node.Y0 += y * (i + 1);
				node.Y1 += y * (i + 1);
			}

			ReorderLinks(nodes, check);
		}
	}

	/// <summary>Moves each node toward the links that enter it, column by column from the left.</summary>
	private static void RelaxLeftToRight(List<List<SankeyNode>> columns, SankeyOptions options, double py, double alpha, double beta, LayoutCheck check)
	{
		for (var i = 1; i < columns.Count; ++i)
		{
			var column = columns[i];
			foreach (var target in column)
			{
				var y = 0.0;
				var w = 0.0;
				foreach (var link in target.TargetLinks)
				{
					check.Tick();
					var source = link.Source;
					var v = link.Value * (target.Layer - source.Layer);
					y += TargetTop(source, target, py) * v;
					w += v;
				}

				if (!(w > 0))
				{
					continue;
				}

				var dy = ((y / w) - target.Y0) * alpha;
				target.Y0 += dy;
				target.Y1 += dy;
				ReorderNodeLinks(target, check);
			}

			JsSort.Sort(column, AscendingBreadth);
			ResolveCollisions(column, options, py, beta, check);
		}
	}

	/// <summary>Moves each node toward the links that leave it, column by column from the right.</summary>
	private static void RelaxRightToLeft(List<List<SankeyNode>> columns, SankeyOptions options, double py, double alpha, double beta, LayoutCheck check)
	{
		for (var i = columns.Count - 2; i >= 0; --i)
		{
			var column = columns[i];
			foreach (var source in column)
			{
				var y = 0.0;
				var w = 0.0;
				foreach (var link in source.SourceLinks)
				{
					check.Tick();
					var target = link.Target;
					var v = link.Value * (target.Layer - source.Layer);
					y += SourceTop(source, target, py) * v;
					w += v;
				}

				if (!(w > 0))
				{
					continue;
				}

				var dy = ((y / w) - source.Y0) * alpha;
				source.Y0 += dy;
				source.Y1 += dy;
				ReorderNodeLinks(source, check);
			}

			JsSort.Sort(column, AscendingBreadth);
			ResolveCollisions(column, options, py, beta, check);
		}
	}

	private static void ResolveCollisions(List<SankeyNode> nodes, SankeyOptions options, double py, double alpha, LayoutCheck check)
	{
		var i = nodes.Count >> 1;
		var subject = nodes[i];
		ResolveCollisionsBottomToTop(nodes, subject.Y0 - py, i - 1, py, alpha, check);
		ResolveCollisionsTopToBottom(nodes, subject.Y1 + py, i + 1, py, alpha, check);
		ResolveCollisionsBottomToTop(nodes, options.Y1, nodes.Count - 1, py, alpha, check);
		ResolveCollisionsTopToBottom(nodes, options.Y0, 0, py, alpha, check);
	}

	/// <summary>Pushes each node from <paramref name="i"/> down that overlaps the one above it.</summary>
	private static void ResolveCollisionsTopToBottom(List<SankeyNode> nodes, double y, int i, double py, double alpha, LayoutCheck check)
	{
		for (; i < nodes.Count; ++i)
		{
			check.Tick();
			var node = nodes[i];
			var dy = (y - node.Y0) * alpha;
			if (dy > 1e-6)
			{
				node.Y0 += dy;
				node.Y1 += dy;
			}

			y = node.Y1 + py;
		}
	}

	/// <summary>Pushes each node from <paramref name="i"/> up that overlaps the one below it.</summary>
	private static void ResolveCollisionsBottomToTop(List<SankeyNode> nodes, double y, int i, double py, double alpha, LayoutCheck check)
	{
		for (; i >= 0; --i)
		{
			check.Tick();
			var node = nodes[i];
			var dy = (node.Y1 - y) * alpha;
			if (dy > 1e-6)
			{
				node.Y0 -= dy;
				node.Y1 -= dy;
			}

			y = node.Y0 - py;
		}
	}

	private static void ReorderNodeLinks(SankeyNode node, LayoutCheck check)
	{
		foreach (var link in node.TargetLinks)
		{
			check.Tick();
			JsSort.Sort(link.Source.SourceLinks, AscendingTargetBreadth);
		}

		foreach (var link in node.SourceLinks)
		{
			check.Tick();
			JsSort.Sort(link.Target.TargetLinks, AscendingSourceBreadth);
		}
	}

	private static void ReorderLinks(List<SankeyNode> nodes, LayoutCheck check)
	{
		foreach (var node in nodes)
		{
			check.Tick();
			JsSort.Sort(node.SourceLinks, AscendingTargetBreadth);
			JsSort.Sort(node.TargetLinks, AscendingSourceBreadth);
		}
	}

	/// <summary>The <c>y0</c> of <paramref name="target"/> that would make the link from <paramref name="source"/> level.</summary>
	private static double TargetTop(SankeyNode source, SankeyNode target, double py)
	{
		var y = source.Y0 - ((source.SourceLinks.Count - 1) * py / 2);
		foreach (var link in source.SourceLinks)
		{
			if (link.Target == target)
			{
				break;
			}

			y += link.Width + py;
		}

		foreach (var link in target.TargetLinks)
		{
			if (link.Source == source)
			{
				break;
			}

			y -= link.Width;
		}

		return y;
	}

	/// <summary>The <c>y0</c> of <paramref name="source"/> that would make the link to <paramref name="target"/> level.</summary>
	private static double SourceTop(SankeyNode source, SankeyNode target, double py)
	{
		var y = target.Y0 - ((target.TargetLinks.Count - 1) * py / 2);
		foreach (var link in target.TargetLinks)
		{
			if (link.Source == source)
			{
				break;
			}

			y += link.Width + py;
		}

		foreach (var link in source.SourceLinks)
		{
			if (link.Target == target)
			{
				break;
			}

			y -= link.Width;
		}

		return y;
	}

	private static void ComputeLinkBreadths(SankeyGraph graph, LayoutCheck check)
	{
		foreach (var node in graph.Nodes)
		{
			var y0 = node.Y0;
			var y1 = y0;
			foreach (var link in node.SourceLinks)
			{
				check.Tick();
				link.Y0 = y0 + (link.Width / 2);
				y0 += link.Width;
			}

			foreach (var link in node.TargetLinks)
			{
				check.Tick();
				link.Y1 = y1 + (link.Width / 2);
				y1 += link.Width;
			}
		}
	}

	private static double AscendingBreadth(SankeyNode a, SankeyNode b) => a.Y0 - b.Y0;

	private static double AscendingSourceBreadth(SankeyLink a, SankeyLink b) => Or(a.Source.Y0 - b.Source.Y0, a.Index - b.Index);

	private static double AscendingTargetBreadth(SankeyLink a, SankeyLink b) => Or(a.Target.Y0 - b.Target.Y0, a.Index - b.Index);

	/// <summary>JavaScript's <c>a || b</c> on numbers: 0 and NaN are false.</summary>
	private static double Or(double a, double b) => a != 0 && !double.IsNaN(a) ? a : b;

	/// <summary>d3-array's <c>sum</c> of the links' values, which skips NaN.</summary>
	private static double SumLinkValues(List<SankeyLink> links)
	{
		var sum = 0.0;
		foreach (var link in links)
		{
			var value = link.Value;
			if (value != 0 && !double.IsNaN(value))
			{
				sum += value;
			}
		}

		return sum;
	}

	/// <summary>d3-array's <c>sum</c> of the nodes' values, which skips NaN.</summary>
	private static double SumNodeValues(List<SankeyNode> nodes)
	{
		var sum = 0.0;
		foreach (var node in nodes)
		{
			var value = node.Value;
			if (value != 0 && !double.IsNaN(value))
			{
				sum += value;
			}
		}

		return sum;
	}
}
