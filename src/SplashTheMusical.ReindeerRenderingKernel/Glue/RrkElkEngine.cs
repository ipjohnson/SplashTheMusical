// SPDX-License-Identifier: EPL-2.0 OR GPL-3.0-or-later
using System.Globalization;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Layout.Layered;

/// <summary>
/// The layered engine as an <see cref="IElkLayoutEngine"/>: it reads the options mermaid.js's ELK glue sets on the
/// graph into a <see cref="LayeredInput"/>, lays it out with <see cref="LayeredEngine.Run"/>, and writes the
/// <see cref="LayeredLayout"/> back into the graph as elkjs does.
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
		var nodes = new List<ElkNode>();
		var edges = new List<ElkEdge>();
		var input = Input(graph, nodes, edges);
		LayeredLayout layout;
		try
		{
			layout = LayeredEngine.Run(input, scratch, check);
		}
		catch (LayeredException e)
		{
			throw new ElkLayoutException(e.Message, e);
		}

		Write(layout, nodes, edges);
	}

	/// <summary>
	/// The layered engine's input for the graph: the options ELK would read from the graph's option strings, in the
	/// typed form the engine takes. The children and edges keep the graph's order, which is ELK's model order.
	/// <paramref name="nodes"/> gets every node in preorder and <paramref name="edges"/> every edge in the order of the input.
	/// </summary>
	/// <exception cref="ElkLayoutException">An edge has other than one source and one target.</exception>
	internal static LayeredInput Input(ElkNode graph, List<ElkNode> nodes, List<ElkEdge> edges)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var root = Node(graph, true, LayeredDirection.Down, nodes, edges);
		var engineEdges = new LayeredEdge[edges.Count];
		for (var i = 0; i < engineEdges.Length; i++)
		{
			var edge = edges[i];
			if (edge.Sources.Count != 1 || edge.Targets.Count != 1)
			{
				throw new ElkLayoutException($"The edge '{edge.Id}' has {edge.Sources.Count} sources and {edge.Targets.Count} targets.");
			}

			var labels = edge.Labels is { } given ? new LayeredLabel[given.Count] : [];
			for (var j = 0; j < labels.Length; j++)
			{
				labels[j] = Label(edge.Labels![j]);
			}

			engineEdges[i] = new LayeredEdge(edge.Id, edge.Sources[0], edge.Targets[0], labels);
		}

		return new LayeredInput(root, engineEdges);
	}

	private static LayeredNode Node(ElkNode node, bool isRoot, LayeredDirection direction, List<ElkNode> nodes, List<ElkEdge> edges)
	{
		nodes.Add(node);
		if (node.Edges is { } held)
		{
			for (var i = 0; i < held.Count; i++)
			{
				edges.Add(held[i]);
			}
		}

		var options = node.LayoutOptions;
		var kids = node.Children;
		var kidCount = kids?.Count ?? 0;
		LayeredGraphOptions? graph = null;
		if (isRoot || kidCount > 0)
		{
			if (Option(options, "elk.direction") is { } value)
			{
				direction = Direction(value);
			}

			graph = new LayeredGraphOptions(
				direction,
				Option(options, "elk.hierarchyHandling") == "SEPARATE_CHILDREN" ? LayeredHierarchy.SeparateChildren : LayeredHierarchy.IncludeChildren,
				Number(Option(options, "spacing.baseValue")) ?? DefaultSpacingBase,
				Number(Option(options, "spacing.nodeNode")),
				Number(Option(options, "elk.spacing.edgeEdge")),
				Number(Option(options, "elk.layered.spacing.edgeNodeBetweenLayers")),
				Option(options, "elk.padding") is { } padding ? Padding(padding) : null,
				Option(options, "elk.spacing.portsSurrounding") is { } ports ? Padding(ports).Top : 0,
				Option(options, "nodeSize.minimum") is { } minimum ? Pair(minimum) : null,
				Option(options, "nodeLabels.placement") is not null && node.Labels is { Count: > 0 } labels ? (labels[0].Width ?? 0, labels[0].Height ?? 0) : null);
			if (Option(options, "elk.algorithm") == "elk.box")
			{
				graph = Box(graph, options);
			}
		}

		var children = new LayeredNode[kidCount];
		for (var i = 0; i < children.Length; i++)
		{
			children[i] = Node(kids![i], false, direction, nodes, edges);
		}

		return new LayeredNode(
			node.Id,
			node.Width ?? 0,
			node.Height ?? 0,
			children,
			graph,
			Option(options, "elk.layered.layering.layerConstraint") == "FIRST",
			Option(options, "elk.portAlignment.default") == "CENTER");
	}

	/// <summary>The options <c>elk.box</c> reads, with ELK's defaults for those the node does not set.</summary>
	private static LayeredBoxOptions Box(LayeredGraphOptions graph, IDictionary<string, string>? options) => new(
		graph,
		Number(Option(options, "elk.aspectRatio")),
		Option(options, "elk.expandNodes") == "true",
		Option(options, "elk.contentAlignment") is { } alignment ? Alignment(alignment) : LayeredContentAlignment.TopLeft);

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

	private static LayeredLabel Label(ElkLabel label)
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

		return new LayeredLabel(label.Width ?? 0, label.Height ?? 0, placement, inline, IsBlank(label.Text));
	}

	/// <summary>Whether the text is white space and not empty, as <see cref="LayeredLabel.Blank"/> says.</summary>
	private static bool IsBlank(string? text) => text is { Length: > 0 } && text.AsSpan().IsWhiteSpace();

	private static string? Option(IDictionary<string, string>? options, string key) =>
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
	private static LayeredPadding Padding(string value)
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

		return new LayeredPadding(top, left, bottom, right);
	}

	/// <summary>A value such as <c>(48.6875, 0)</c>.</summary>
	private static (double Width, double Height)? Pair(string value)
	{
		var inner = value.AsSpan().Trim().TrimStart('(').TrimEnd(')');
		var comma = inner.IndexOf(',');
		return comma >= 0 && Number(inner[..comma]) is { } width && Number(inner[(comma + 1)..]) is { } height ? (width, height) : null;
	}

	/// <summary>
	/// Writes the layout into the graph as elkjs does: every node's box relative to its parent, and every edge's container,
	/// its one section and its labels' boxes relative to the container. An edge the engine did not route has no section.
	/// </summary>
	private static void Write(LayeredLayout layout, List<ElkNode> nodes, List<ElkEdge> edges)
	{
		foreach (var node in nodes)
		{
			if (layout.Nodes.TryGetValue(node.Id, out var box))
			{
				(node.X, node.Y, node.Width, node.Height) = (box.X, box.Y, box.Width, box.Height);
			}
		}

		foreach (var edge in edges)
		{
			if (!layout.Edges.TryGetValue(edge.Id, out var route))
			{
				continue;
			}

			edge.Container = route.Container;
			var points = route.Points;
			if (points.Count == 0)
			{
				edge.Sections = null;
			}
			else
			{
				var bends = new ElkPoint[points.Count - 2];
				for (var i = 0; i < bends.Length; i++)
				{
					bends[i] = new ElkPoint(points[i + 1].X, points[i + 1].Y);
				}

				edge.Sections =
				[
					new ElkEdgeSection
					{
						Id = edge.Id + "_s0",
						StartPoint = new ElkPoint(points[0].X, points[0].Y),
						EndPoint = new ElkPoint(points[^1].X, points[^1].Y),
						BendPoints = bends,
					},
				];
			}

			if (edge.Labels is { } labels)
			{
				for (var i = 0; i < labels.Count && i < route.Labels.Count; i++)
				{
					var box = route.Labels[i];
					(labels[i].X, labels[i].Y, labels[i].Width, labels[i].Height) = (box.X, box.Y, box.Width, box.Height);
				}
			}
		}
	}
}
