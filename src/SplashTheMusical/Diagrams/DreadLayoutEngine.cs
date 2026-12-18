using System.Globalization;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.DeathRattleDazzle;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The layout <c>dread</c>: STM's DeathRattleDazzle engine behind the seam a host's <see cref="ILayoutEngine"/> uses,
/// so the graph diagrams draw its result as they draw a host engine's. A host's engine that answers to <c>dread</c>
/// comes first, as <see cref="GraphLayoutChoice.HostEngine"/> gives it.
/// </summary>
/// <remarks>
/// <para>
/// It maps a <see cref="LayoutGraph"/> to a <see cref="DreadInput"/>, runs <see cref="DreadLayout.Run"/> and writes the
/// <see cref="DreadResult"/> back. Each node's index is its declared order, every edge has line style 0, and compaction
/// is 0. Each edge end's marker length is <see cref="LayoutEdge.SourceMarker"/> or <see cref="LayoutEdge.TargetMarker"/>,
/// so the engine keeps the edge's labels clear of the markers STM draws. A render keeps the engine's buffers in the slot <see cref="DagreScratch.Engine{T}"/> of the render's pooled
/// scratch, so the <see cref="MermaidBufferPool"/> of a <see cref="Mermaid"/> reuses them.
/// </para>
/// <para>
/// The render's token reaches the engine through a <see cref="DreadCheck"/>, so a cancelled token or a passed deadline
/// stops the layout part way. A graph over <see cref="DreadOptions.MostItems"/> gets <see cref="DreadTooLargeException"/>,
/// and the graph diagrams lay it out with dagre with the warning <see cref="TooLarge"/> gives. The engine frames every
/// group. A group it leaves unframed would get the box around its members, its padding and its title, and a frame grows
/// to hold the groups inside it.
/// </para>
/// </remarks>
internal sealed class DreadLayoutEngine : ILayoutEngine
{
	private DreadLayoutEngine()
	{
	}

	public static DreadLayoutEngine Instance { get; } = new();

	public string Name => GraphLayoutChoice.Dread;

	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default) => Layout(graph, null, cancellationToken);

	/// <summary>Lays out <paramref name="graph"/> with the engine buffers <paramref name="pool"/> keeps, or with new ones without it.</summary>
	public void Layout(LayoutGraph graph, DagreScratch? pool, CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(graph);
		cancellationToken.ThrowIfCancellationRequested();
		var buffers = pool?.Engine(static () => new DreadBuffers()) ?? new DreadBuffers();
		var input = Input(graph, out var slots);
		var check = cancellationToken.CanBeCanceled ? new DreadCheck(cancellationToken.ThrowIfCancellationRequested) : null;
		var result = DreadLayout.Run(input, buffers.Scratch, buffers.Options, check);
		cancellationToken.ThrowIfCancellationRequested();
		Write(graph, result, slots);
	}

	/// <summary>The warning of a graph the engine refused as too large, which is then laid out with dagre.</summary>
	public static MermaidDiagnostic TooLarge(DreadTooLargeException exception)
	{
		ArgumentNullException.ThrowIfNull(exception);
		var count = exception.Count.ToString(CultureInfo.InvariantCulture);
		var bound = exception.Bound.ToString(CultureInfo.InvariantCulture);
		return new MermaidDiagnostic(DiagnosticSeverity.Warning, $"The layout {GraphLayoutChoice.Dread} would make {count} {exception.What}, over its bound of {bound}, so the diagram is laid out with dagre.", 0, 0);
	}

	private static DreadInput Input(LayoutGraph graph, out int[] slots)
	{
		var outlinePoints = 0;
		foreach (var node in graph.Nodes)
		{
			outlinePoints += Outline(node)?.Count ?? 0;
		}

		var input = new DreadInput(graph.Nodes.Count, graph.Edges.Count, graph.Groups.Count, graph.SameRank.Count, outlinePoints)
		{
			Direction = (DreadDirection)graph.Direction,
			NodeGap = graph.NodeSpacing,
			RankGap = graph.RankSpacing,
		};
		var point = 0;
		for (var v = 0; v < graph.Nodes.Count; v++)
		{
			var node = graph.Nodes[v];
			input.NodeWidth[v] = node.Width;
			input.NodeHeight[v] = node.Height;
			input.NodeGroup[v] = node.Group;
			input.NodeOutline[v] = point;
			if (Outline(node) is { } outline)
			{
				foreach (var p in outline)
				{
					input.Outline[2 * point] = p.X;
					input.Outline[(2 * point) + 1] = p.Y;
					point++;
				}
			}
		}

		input.NodeOutline[graph.Nodes.Count] = point;
		var labels = 0;
		foreach (var edge in graph.Edges)
		{
			labels += edge.Labels.Count;
		}

		// The slot of each label in the order of the edges, or -1 for a label whose slot an earlier label of its edge has.
		slots = new int[labels];
		var label = 0;
		for (var e = 0; e < graph.Edges.Count; e++)
		{
			var edge = graph.Edges[e];
			input.EdgeSource[e] = edge.Source;
			input.EdgeTarget[e] = edge.Target;
			input.EdgeSourceGroup[e] = edge.Source >= 0 ? -1 : edge.SourceGroup;
			input.EdgeTargetGroup[e] = edge.Target >= 0 ? -1 : edge.TargetGroup;
			input.EdgeMinLength[e] = Math.Max(0, (int)Math.Round(edge.MinLength));
			input.EdgeInvisible[e] = edge.Invisible;
			input.EdgeSourceMarker[e] = edge.SourceMarker;
			input.EdgeTargetMarker[e] = edge.TargetMarker;
			foreach (var l in edge.Labels)
			{
				var slot = l.Placement switch
				{
					LayoutLabelPlacement.Head => DreadInput.HeadLabel,
					LayoutLabelPlacement.Tail => DreadInput.TailLabel,
					_ => DreadInput.CentreLabel,
				};
				var at = (e * DreadInput.LabelSlots) + slot;
				if (input.LabelShown[at])
				{
					slots[label++] = -1;
					continue;
				}

				input.LabelShown[at] = true;
				input.LabelWidth[at] = l.Width;
				input.LabelHeight[at] = l.Height;
				slots[label++] = slot;
			}
		}

		for (var g = 0; g < graph.Groups.Count; g++)
		{
			var group = graph.Groups[g];
			input.GroupParent[g] = group.Group;
			input.GroupPadding[g] = group.Padding;
			input.GroupTitleWidth[g] = group.LabelWidth;
			input.GroupTitleHeight[g] = group.LabelHeight;
			input.GroupDirection[g] = group.Direction is { } direction ? (int)direction : -1;
		}

		for (var p = 0; p < graph.SameRank.Count; p++)
		{
			input.SameRankFirst[p] = graph.SameRank[p].First;
			input.SameRankSecond[p] = graph.SameRank[p].Second;
		}

		return input;
	}

	private static IReadOnlyList<LayoutPoint>? Outline(LayoutNode node) => node.Outline is { Count: >= 3 } outline ? outline : null;

	private static void Write(LayoutGraph graph, DreadResult result, int[] slots)
	{
		var right = result.Width;
		var bottom = result.Height;
		for (var v = 0; v < graph.Nodes.Count; v++)
		{
			graph.Nodes[v].X = result.NodeX[v];
			graph.Nodes[v].Y = result.NodeY[v];
		}

		// A group comes after the group that holds it, so from the last group back each group's members are placed.
		for (var g = graph.Groups.Count - 1; g >= 0; g--)
		{
			var group = graph.Groups[g];
			if (result.GroupFramed[g])
			{
				group.Width = result.GroupWidth[g];
				group.Height = result.GroupHeight[g];
				group.X = result.GroupLeft[g] + (group.Width / 2);
				group.Y = result.GroupTop[g] + (group.Height / 2);
				Hold(graph, group);
			}
			else
			{
				Enclose(graph, group);
			}

			right = Math.Max(right, group.X + (group.Width / 2));
			bottom = Math.Max(bottom, group.Y + (group.Height / 2));
		}

		var label = 0;
		for (var e = 0; e < graph.Edges.Count; e++)
		{
			var edge = graph.Edges[e];
			edge.Points.Clear();
			for (var i = 0; i < result.RouteLength[e]; i++)
			{
				edge.Points.Add(new LayoutPoint(result.PointX(e, i), result.PointY(e, i)));
			}

			foreach (var l in edge.Labels)
			{
				var slot = slots[label++];
				var at = (e * DreadInput.LabelSlots) + slot;
				if (slot >= 0 && result.LabelPlaced[at])
				{
					l.X = result.LabelX[at];
					l.Y = result.LabelY[at];
				}
				else
				{
					(l.X, l.Y) = Middle(graph, edge);
				}
			}
		}

		graph.Width = right;
		graph.Height = bottom;
	}

	/// <summary>Sets an unframed group's box to the box of its members, its padding and its title above them.</summary>
	private static void Enclose(LayoutGraph graph, LayoutGroup group)
	{
		var (left, top, right, bottom) = (double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
		foreach (var v in group.Nodes)
		{
			var node = graph.Nodes[v];
			left = Math.Min(left, node.X - (node.Width / 2));
			top = Math.Min(top, node.Y - (node.Height / 2));
			right = Math.Max(right, node.X + (node.Width / 2));
			bottom = Math.Max(bottom, node.Y + (node.Height / 2));
		}

		foreach (var g in group.Groups)
		{
			var inner = graph.Groups[g];
			left = Math.Min(left, inner.X - (inner.Width / 2));
			top = Math.Min(top, inner.Y - (inner.Height / 2));
			right = Math.Max(right, inner.X + (inner.Width / 2));
			bottom = Math.Max(bottom, inner.Y + (inner.Height / 2));
		}

		if (left > right)
		{
			(group.X, group.Y, group.Width, group.Height) = (0, 0, 0, 0);
			return;
		}

		left -= group.Padding;
		right += group.Padding;
		top -= group.Padding + group.LabelHeight;
		bottom += group.Padding;
		right = Math.Max(right, left + group.LabelWidth);
		group.Width = right - left;
		group.Height = bottom - top;
		group.X = left + (group.Width / 2);
		group.Y = top + (group.Height / 2);
	}

	/// <summary>Grows a framed group's box to hold the groups inside it with its padding, as the engine frames them as part of it.</summary>
	private static void Hold(LayoutGraph graph, LayoutGroup group)
	{
		var left = group.X - (group.Width / 2);
		var top = group.Y - (group.Height / 2);
		var right = group.X + (group.Width / 2);
		var bottom = group.Y + (group.Height / 2);
		foreach (var g in group.Groups)
		{
			var inner = graph.Groups[g];
			if (inner.Width <= 0 && inner.Height <= 0)
			{
				continue;
			}

			left = Math.Min(left, inner.X - (inner.Width / 2) - group.Padding);
			top = Math.Min(top, inner.Y - (inner.Height / 2) - group.Padding - group.LabelHeight);
			right = Math.Max(right, inner.X + (inner.Width / 2) + group.Padding);
			bottom = Math.Max(bottom, inner.Y + (inner.Height / 2) + group.Padding);
		}

		group.Width = right - left;
		group.Height = bottom - top;
		group.X = left + (group.Width / 2);
		group.Y = top + (group.Height / 2);
	}

	/// <summary>The middle of an edge's route, or between its ends' centres when it has no route.</summary>
	private static (double X, double Y) Middle(LayoutGraph graph, LayoutEdge edge)
	{
		if (edge.Points.Count > 0)
		{
			var a = edge.Points[(edge.Points.Count - 1) / 2];
			var b = edge.Points[edge.Points.Count / 2];
			return ((a.X + b.X) / 2, (a.Y + b.Y) / 2);
		}

		var (sx, sy) = End(graph, edge.Source, edge.SourceGroup);
		var (tx, ty) = End(graph, edge.Target, edge.TargetGroup);
		return ((sx + tx) / 2, (sy + ty) / 2);
	}

	private static (double X, double Y) End(LayoutGraph graph, int node, int group) =>
		node >= 0 ? (graph.Nodes[node].X, graph.Nodes[node].Y) : group >= 0 ? (graph.Groups[group].X, graph.Groups[group].Y) : (0, 0);

	/// <summary>The engine's buffers and options, kept in a render's pooled <see cref="DagreScratch"/>.</summary>
	internal sealed class DreadBuffers : IEngineScratch
	{
		public DreadScratch Scratch { get; } = new();

		public DreadOptions Options { get; } = new();

		public long Size => Scratch.Size;

		public bool HoldsNoGraph => Scratch.HoldsNoGraph;

		public void Release() => Scratch.Release();
	}
}
