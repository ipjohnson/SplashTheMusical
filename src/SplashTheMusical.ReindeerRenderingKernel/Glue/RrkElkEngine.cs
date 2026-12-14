// SPDX-License-Identifier: EPL-2.0 OR GPL-3.0-or-later
using System.Globalization;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Rrk;

namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// The layered engine as an <see cref="IElkLayoutEngine"/>: it reads the options mermaid.js's ELK glue sets on the
/// graph into the engine's graph as <see cref="LayeredEngine.Run"/> reads a <see cref="LayeredInput"/>, lays it out, and
/// writes the layout back into the graph as elkjs does.
/// </summary>
public sealed class RrkElkEngine : IElkScratchLayoutEngine
{
	/// <summary>ELK's <c>spacing.nodeNode</c> default, the spacing base of a graph that sets none.</summary>
	private const double DefaultSpacingBase = 20;

	/// <summary>The engine. It holds no state, so one instance serves every caller.</summary>
	public static RrkElkEngine Instance { get; } = new();

	/// <inheritdoc/>
	public void Layout(ElkNode graph, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(graph);
		cancellationToken.ThrowIfCancellationRequested();
		Layout(graph, null, cancellationToken.CanBeCanceled ? new LayoutCheck(() => cancellationToken.ThrowIfCancellationRequested()) : null);
	}

	/// <inheritdoc cref="IElkScratchLayoutEngine.Layout"/>
	void IElkScratchLayoutEngine.Layout(ElkNode graph, DagreScratch? scratch, LayoutCheck? check) => Layout(graph, scratch, check);

	private static void Layout(ElkNode graph, DagreScratch? scratch, LayoutCheck? check)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var buffers = scratch?.Rrk;
		var rrk = buffers?.Scratch ?? new RrkScratch();
		var nodes = buffers?.ElkNodes ?? [];
		var edges = buffers?.ElkEdges ?? [];
		var ids = buffers?.EdgeIds ?? new HashSet<string>(StringComparer.Ordinal);
		try
		{
			Fill(rrk.Graph, graph, nodes, edges, buffers?.Index ?? new Dictionary<string, int>(StringComparer.Ordinal), buffers?.ElkPending ?? new());
			try
			{
				RrkLayered.LayOut(rrk, check);
			}
			catch (LayeredException e)
			{
				throw new ElkLayoutException(e.Message, e);
			}

			Write(rrk.Graph, nodes, edges, ids);
		}
		finally
		{
			nodes.Clear();
			edges.Clear();
			ids.Clear();
		}
	}

	/// <summary>
	/// Fills <paramref name="graph"/> as <see cref="RrkLayered.Fill(RrkGraph, LayeredInput, List{LayeredNode}, Dictionary{string, int}, Stack{ValueTuple{LayeredNode, int}})"/>
	/// fills it from the <see cref="LayeredInput"/> that <see cref="Input"/> reads from the ELK graph: the nodes in
	/// preorder, the root first, and then the edges every node holds, in the same preorder. <paramref name="nodes"/> gets
	/// each node at its id in the graph, and <paramref name="edges"/> each edge at its id.
	/// </summary>
	/// <exception cref="ElkLayoutException">The graph is one <see cref="RrkLayered.Run"/> refuses as a <see cref="LayeredInput"/>, or an edge has other than one source and one target.</exception>
	private static void Fill(
		RrkGraph graph,
		ElkNode root,
		List<ElkNode> nodes,
		List<ElkEdge> edges,
		Dictionary<string, int> index,
		Stack<(ElkNode Node, int Parent, LayeredDirection Direction)> pending)
	{
		graph.Reset();
		nodes.Clear();
		edges.Clear();
		index.Clear();
		pending.Clear();
		pending.Push((root, -1, LayeredDirection.Down));
		while (pending.Count > 0)
		{
			var (node, parent, direction) = pending.Pop();
			var kids = node.Children;
			var kidCount = kids?.Count ?? 0;
			var options = Read(node, parent < 0 || kidCount > 0, direction);
			var id = AddNode(graph, node, parent, options, nodes, index);
			if (node.Edges is { } held)
			{
				for (var i = 0; i < held.Count; i++)
				{
					edges.Add(held[i]);
				}
			}

			for (var i = kidCount - 1; i >= 0; i--)
			{
				pending.Push((kids![i], id, options.Direction));
			}
		}

		// Mermaid sets considerModelOrder.strategy NODES_AND_EDGES and unnecessaryBendpoints on the root alone.
		graph.SetConsiderModelOrder(0, true);
		graph.SetUnnecessaryBendpoints(0, true);

		foreach (var edge in edges)
		{
			var (source, target) = Ends(edge);
			if (!index.TryGetValue(source, out var from) || !index.TryGetValue(target, out var to))
			{
				throw new ElkLayoutException($"The edge '{edge.Id}' ends on a node the graph lacks.");
			}

			graph.AddEdge(from, to);
			if (edge.Labels is { } labels)
			{
				for (var i = 0; i < labels.Count; i++)
				{
					var (width, height, placement, inline, blank) = Label(labels[i]);
					var engine = placement switch
					{
						LabelPlacement.Head => EdgeLabelPlacement.Head,
						LabelPlacement.Tail => EdgeLabelPlacement.Tail,
						_ => EdgeLabelPlacement.Center,
					};

					// A label of no size has text only when it is blank, so ELK leaves out the others as empty.
					graph.AddEdgeLabel(width, height, engine, inline, width > 0 || height > 0 || blank);
				}
			}
		}
	}

	private static int AddNode(RrkGraph graph, ElkNode node, int parent, NodeOptions options, List<ElkNode> nodes, Dictionary<string, int> index)
	{
		if (index.TryGetValue(node.Id, out var other))
		{
			throw new ElkLayoutException(ReferenceEquals(nodes[other], node)
				? $"The node '{node.Id}' appears twice in the tree."
				: $"Two nodes have the id '{node.Id}'.");
		}

		var (width, height) = (node.Width ?? 0, node.Height ?? 0);
		if (!double.IsFinite(width) || !double.IsFinite(height) || width < 0 || height < 0)
		{
			throw new ElkLayoutException($"The node '{node.Id}' has the size {width} x {height}.");
		}

		var id = graph.AddNode(parent, width, height);
		nodes.Add(node);
		index.Add(node.Id, id);
		graph.SetFirstLayer(id, options.FirstLayer);
		graph.SetCenterPorts(id, options.CenterPorts);
		if (options.IsGraph)
		{
			graph.SetHierarchy(id, options.Hierarchy == LayeredHierarchy.SeparateChildren ? HierarchyHandling.SeparateChildren : HierarchyHandling.IncludeChildren);
			graph.SetDirection(id, options.Direction switch
			{
				LayeredDirection.Up => Rrk.Direction.Up,
				LayeredDirection.Right => Rrk.Direction.Right,
				LayeredDirection.Left => Rrk.Direction.Left,
				_ => Rrk.Direction.Down,
			});
			graph.SetSpacingBase(id, options.SpacingBase);

			// Mermaid's default preset sets nodePlacement.bk.fixedAlignment BALANCED on the root and on every container.
			graph.SetFixedAlignment(id, FixedAlignment.Balanced);
			if (options.NodeNode is { } nodeNode)
			{
				graph.SetSpacing(id, SpacingOption.NodeNode, nodeNode);
			}

			if (options.EdgeEdge is { } edgeEdge)
			{
				graph.SetSpacing(id, SpacingOption.EdgeEdge, edgeEdge);
			}

			if (options.EdgeNodeBetweenLayers is { } edgeNode)
			{
				graph.SetSpacing(id, SpacingOption.EdgeNodeBetweenLayers, edgeNode);
			}

			if (options.Padding is { } padding)
			{
				graph.SetPadding(id, padding.Top, padding.Left, padding.Bottom, padding.Right);
			}

			graph.SetPortsSurrounding(id, options.PortsSurrounding);
			if (options.MinimumSize is { } minimum)
			{
				graph.SetMinimumSize(id, minimum.Width, minimum.Height);
			}

			if (options.Header is { } header)
			{
				graph.SetNodeLabel(id, header.Width, header.Height);
			}

			if (options.IsBox)
			{
				graph.SetBox(id);
				if (options.AspectRatio is { } ratio)
				{
					graph.SetAspectRatio(id, ratio);
				}

				graph.SetExpandNodes(id, options.ExpandNodes);
				graph.SetContentAlignmentBits(id, RrkLayered.ContentAlignmentBits(options.ContentAlignment));
			}
		}

		return id;
	}

	/// <summary>
	/// The layered engine's input for the graph, read as <see cref="Fill"/> reads it: the options ELK would read from the
	/// graph's option strings, in the typed form the engine takes. The children and edges keep the graph's order, which is
	/// ELK's model order.
	/// </summary>
	/// <exception cref="ElkLayoutException">An edge has other than one source and one target.</exception>
	internal static LayeredInput Input(ElkNode graph)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var edges = new List<ElkEdge>();
		var root = InputNode(graph, true, LayeredDirection.Down, edges);
		var engineEdges = new LayeredEdge[edges.Count];
		for (var i = 0; i < engineEdges.Length; i++)
		{
			var edge = edges[i];
			var (source, target) = Ends(edge);
			var labels = edge.Labels is { } given ? new LayeredLabel[given.Count] : [];
			for (var j = 0; j < labels.Length; j++)
			{
				var (width, height, placement, inline, blank) = Label(edge.Labels![j]);
				labels[j] = new LayeredLabel(width, height, placement, inline, blank);
			}

			engineEdges[i] = new LayeredEdge(edge.Id, source, target, labels);
		}

		return new LayeredInput(root, engineEdges);
	}

	private static LayeredNode InputNode(ElkNode node, bool isRoot, LayeredDirection direction, List<ElkEdge> edges)
	{
		if (node.Edges is { } held)
		{
			edges.AddRange(held);
		}

		var kids = node.Children ?? [];
		var options = Read(node, isRoot || kids.Count > 0, direction);
		LayeredGraphOptions? graph = null;
		if (options.IsGraph)
		{
			graph = new LayeredGraphOptions(
				options.Direction,
				options.Hierarchy,
				options.SpacingBase,
				options.NodeNode,
				options.EdgeEdge,
				options.EdgeNodeBetweenLayers,
				options.Padding is { } padding ? new LayeredPadding(padding.Top, padding.Left, padding.Bottom, padding.Right) : null,
				options.PortsSurrounding,
				options.MinimumSize,
				options.Header);
			if (options.IsBox)
			{
				graph = new LayeredBoxOptions(graph, options.AspectRatio, options.ExpandNodes, options.ContentAlignment);
			}
		}

		return new LayeredNode(
			node.Id,
			node.Width ?? 0,
			node.Height ?? 0,
			[.. kids.Select(kid => InputNode(kid, false, options.Direction, edges))],
			graph,
			options.FirstLayer,
			options.CenterPorts);
	}

	/// <summary>The options of a node as the engine reads them from its option strings.</summary>
	/// <param name="IsGraph">Whether the node is the root or has children, so that the graph options are read.</param>
	/// <param name="Direction">The node's <c>elk.direction</c>, or its parent's when it sets none or is a leaf.</param>
	private readonly record struct NodeOptions(
		bool FirstLayer,
		bool CenterPorts,
		bool IsGraph,
		LayeredDirection Direction,
		LayeredHierarchy Hierarchy,
		double SpacingBase,
		double? NodeNode,
		double? EdgeEdge,
		double? EdgeNodeBetweenLayers,
		(double Top, double Left, double Bottom, double Right)? Padding,
		double PortsSurrounding,
		(double Width, double Height)? MinimumSize,
		(double Width, double Height)? Header,
		bool IsBox,
		double? AspectRatio,
		bool ExpandNodes,
		LayeredContentAlignment ContentAlignment);

	/// <param name="isGraph">Whether the node is the root or has children.</param>
	/// <param name="direction">The direction of the node's parent, or <c>DOWN</c> for the root.</param>
	private static NodeOptions Read(ElkNode node, bool isGraph, LayeredDirection direction)
	{
		var options = node.LayoutOptions;
		var firstLayer = Option(options, "elk.layered.layering.layerConstraint") == "FIRST";
		var centerPorts = Option(options, "elk.portAlignment.default") == "CENTER";
		if (!isGraph)
		{
			return new NodeOptions(firstLayer, centerPorts, false, direction, default, 0, null, null, null, null, 0, null, null, false, null, false, default);
		}

		if (Option(options, "elk.direction") is { } value)
		{
			direction = Direction(value);
		}

		var box = Option(options, "elk.algorithm") == "elk.box";
		return new NodeOptions(
			firstLayer,
			centerPorts,
			true,
			direction,
			Option(options, "elk.hierarchyHandling") == "SEPARATE_CHILDREN" ? LayeredHierarchy.SeparateChildren : LayeredHierarchy.IncludeChildren,
			Number(Option(options, "spacing.baseValue")) ?? DefaultSpacingBase,
			Number(Option(options, "spacing.nodeNode")),
			Number(Option(options, "elk.spacing.edgeEdge")),
			Number(Option(options, "elk.layered.spacing.edgeNodeBetweenLayers")),
			Option(options, "elk.padding") is { } padding ? Padding(padding) : null,
			Option(options, "elk.spacing.portsSurrounding") is { } ports ? Padding(ports).Top : 0,
			Option(options, "nodeSize.minimum") is { } minimum ? Pair(minimum) : null,
			Option(options, "nodeLabels.placement") is not null && node.Labels is { Count: > 0 } labels ? (labels[0].Width ?? 0, labels[0].Height ?? 0) : null,
			box,
			box ? Number(Option(options, "elk.aspectRatio")) : null,
			box && Option(options, "elk.expandNodes") == "true",
			box && Option(options, "elk.contentAlignment") is { } alignment ? Alignment(alignment) : LayeredContentAlignment.TopLeft);
	}

	/// <exception cref="ElkLayoutException">The edge has other than one source and one target.</exception>
	private static (string Source, string Target) Ends(ElkEdge edge) =>
		edge.Sources.Count == 1 && edge.Targets.Count == 1
			? (edge.Sources[0], edge.Targets[0])
			: throw new ElkLayoutException($"The edge '{edge.Id}' has {edge.Sources.Count} sources and {edge.Targets.Count} targets.");

	/// <summary>A value such as <c>H_CENTER V_TOP</c>: the alignments it names, among spaces, commas and brackets.</summary>
	private static LayeredContentAlignment Alignment(string value)
	{
		var alignment = LayeredContentAlignment.None;
		var rest = value.AsSpan();
		while (!rest.IsEmpty)
		{
			var end = rest.IndexOfAny(" ,[]");
			var word = end < 0 ? rest : rest[..end];
			rest = end < 0 ? [] : rest[(end + 1)..];
			alignment |= word switch
			{
				"V_TOP" => LayeredContentAlignment.VTop,
				"V_CENTER" => LayeredContentAlignment.VCenter,
				"V_BOTTOM" => LayeredContentAlignment.VBottom,
				"H_LEFT" => LayeredContentAlignment.HLeft,
				"H_CENTER" => LayeredContentAlignment.HCenter,
				"H_RIGHT" => LayeredContentAlignment.HRight,
				_ => LayeredContentAlignment.None,
			};
		}

		return alignment;
	}

	private static (double Width, double Height, LabelPlacement Placement, bool Inline, bool Blank) Label(ElkLabel label)
	{
		var placement = LabelPlacement.Center;
		var inline = false;
		if (label.LayoutOptions is { } options)
		{
			if (options.TryGetValue("edgeLabels.placement", out var value))
			{
				placement = value switch
				{
					"HEAD" => LabelPlacement.Head,
					"TAIL" => LabelPlacement.Tail,
					_ => LabelPlacement.Center,
				};
			}

			inline = options.TryGetValue("edgeLabels.inline", out var flag) && flag == "true";
		}

		return (label.Width ?? 0, label.Height ?? 0, placement, inline, IsBlank(label.Text));
	}

	/// <summary>Whether the text is white space and not empty, as <see cref="LayeredLabel.Blank"/> says.</summary>
	private static bool IsBlank(string? text) => text is { Length: > 0 } && text.AsSpan().IsWhiteSpace();

	private static string? Option(IReadOnlyDictionary<string, string>? options, string key) =>
		options is not null && options.TryGetValue(key, out var value) ? value : null;

	private static LayeredDirection Direction(string value) => value switch
	{
		"UP" => LayeredDirection.Up,
		"RIGHT" => LayeredDirection.Right,
		"LEFT" => LayeredDirection.Left,
		_ => LayeredDirection.Down,
	};

	private static double? Number(ReadOnlySpan<char> value) =>
		double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

	private static double? Number(string? value) => value is null ? null : Number(value.AsSpan());

	/// <summary>A value such as <c>[top=24,left=24,bottom=24,right=24]</c>. A side it does not name is 12.</summary>
	private static (double Top, double Left, double Bottom, double Right) Padding(string value)
	{
		var (top, left, bottom, right) = (12.0, 12.0, 12.0, 12.0);
		var rest = value.AsSpan().Trim().TrimStart('[').TrimEnd(']');
		while (!rest.IsEmpty)
		{
			var comma = rest.IndexOf(',');
			var part = comma < 0 ? rest : rest[..comma];
			rest = comma < 0 ? [] : rest[(comma + 1)..];
			var equals = part.IndexOf('=');
			if (equals < 0 || Number(part[(equals + 1)..]) is not { } number)
			{
				continue;
			}

			switch (part[..equals].Trim())
			{
				case "top": top = number; break;
				case "left": left = number; break;
				case "bottom": bottom = number; break;
				case "right": right = number; break;
			}
		}

		return (top, left, bottom, right);
	}

	/// <summary>A value such as <c>(48.6875, 0)</c>.</summary>
	private static (double Width, double Height)? Pair(string value)
	{
		var inner = value.AsSpan().Trim().TrimStart('(').TrimEnd(')');
		var comma = inner.IndexOf(',');
		return comma >= 0 && Number(inner[..comma]) is { } width && Number(inner[(comma + 1)..]) is { } height ? (width, height) : null;
	}

	/// <summary>
	/// Writes ELK's result in <paramref name="graph"/> into the ELK graph as elkjs does: every node's box relative to its
	/// parent, and every edge's container, its one section and its labels' boxes relative to the container. An edge the
	/// engine did not route has no section. <paramref name="nodes"/> are at their ids in the graph, and so are
	/// <paramref name="edges"/>.
	/// </summary>
	/// <exception cref="ElkLayoutException">Two edges have one id.</exception>
	private static void Write(RrkGraph graph, List<ElkNode> nodes, List<ElkEdge> edges, HashSet<string> ids)
	{
		for (var node = 0; node < nodes.Count; node++)
		{
			(nodes[node].X, nodes[node].Y, nodes[node].Width, nodes[node].Height) = (graph.X[node], graph.Y[node], graph.Width[node], graph.Height[node]);
		}

		for (var edge = 0; edge < edges.Count; edge++)
		{
			var elk = edges[edge];
			if (!ids.Add(elk.Id))
			{
				throw new ElkLayoutException($"Two edges have the id '{elk.Id}'.");
			}

			var container = graph.Container(edge);
			elk.Container = container < 0 ? "" : nodes[container].Id;
			var count = graph.SectionPointCount(edge);
			if (count <= 0)
			{
				elk.Sections = null;
			}
			else
			{
				var start = graph.SectionStart(edge);
				var end = start + count - 1;
				var bends = count > 2 ? new ElkPoint[count - 2] : [];
				for (var i = 0; i < bends.Length; i++)
				{
					bends[i] = new ElkPoint(graph.PointX[start + 1 + i], graph.PointY[start + 1 + i]);
				}

				elk.Sections = new[]
				{
					new ElkEdgeSection
					{
						StartPoint = new ElkPoint(graph.PointX[start], graph.PointY[start]),
						EndPoint = new ElkPoint(graph.PointX[end], graph.PointY[end]),
						BendPoints = bends,
					},
				};
			}

			if (elk.Labels is { } labels)
			{
				var first = graph.EdgeFirstLabel(edge);
				var written = Math.Min(labels.Count, graph.EdgeLabelCount(edge));
				for (var i = 0; i < written; i++)
				{
					var label = first + i;
					(labels[i].X, labels[i].Y, labels[i].Width, labels[i].Height) = (graph.LabelX[label], graph.LabelY[label], graph.LabelWidth[label], graph.LabelHeight[label]);
				}
			}
		}
	}
}
