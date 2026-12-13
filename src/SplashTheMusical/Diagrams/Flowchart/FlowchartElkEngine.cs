using System.Globalization;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Diagrams.Flowchart;

internal sealed partial class FlowchartElk
{
	/// <summary>ELK's <c>spacing.nodeNode</c> default, the spacing base of a graph that sets none.</summary>
	private const double DefaultSpacingBase = 20;

	/// <summary>
	/// Lays out the graph mermaid.js gives ELK with the layered engine, in place of ELK.
	/// </summary>
	/// <exception cref="MermaidParseException">The engine refuses the graph.</exception>
	/// <param name="check">The render's check, which the engine ticks, as <see cref="DiagramRenderContext.LayoutCheck"/> gives it.</param>
	/// <param name="spacing">The look's <see cref="Looks.LookOptions.LayeredSpacing"/>, a factor on the graph's spacings.</param>
	public static LayeredLayout LayOut(ElkGraph graph, DagreScratch? scratch, LayoutCheck? check = null, double spacing = 1)
	{
		try
		{
			return LayeredEngine.Run(EngineInput(graph, spacing), scratch, check);
		}
		catch (LayeredException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}
	}

	/// <summary>
	/// The layered engine's input for the graph: the options ELK would read from the graph's option strings, in the
	/// typed form the engine takes. The children and edges keep the graph's order, which is ELK's model order.
	/// <paramref name="spacing"/> multiplies the spacings between nodes, layers and edges.
	/// </summary>
	public static LayeredInput EngineInput(ElkGraph graph, double spacing = 1)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var edges = new LayeredEdge[graph.Edges.Count];
		for (var i = 0; i < edges.Length; i++)
		{
			var edge = graph.Edges[i];
			var labels = new LayeredLabel[edge.Labels.Count];
			for (var j = 0; j < labels.Length; j++)
			{
				labels[j] = EngineLabel(edge.Labels[j]);
			}

			edges[i] = new LayeredEdge(edge.Id, edge.Source, edge.Target, labels);
		}

		return new LayeredInput(EngineNode(graph, graph.Root, LayeredDirection.Down, spacing), edges);
	}

	private static LayeredNode EngineNode(ElkGraph elk, ElkGraphNode node, LayeredDirection direction, double spacing)
	{
		var options = node.LayoutOptions;
		var kids = node.Children ?? [];
		LayeredGraphOptions? graph = null;
		if (node.Parent is null || kids.Count > 0)
		{
			if (Option(options, "elk.direction") is { } value)
			{
				direction = EngineDirection(value);
			}

			graph = new LayeredGraphOptions(
				direction,
				Option(options, "elk.hierarchyHandling") == "SEPARATE_CHILDREN" ? LayeredHierarchy.SeparateChildren : LayeredHierarchy.IncludeChildren,
				(Number(Option(options, "spacing.baseValue")) ?? DefaultSpacingBase) * spacing,
				Number(Option(options, "spacing.nodeNode")) * spacing,
				Number(Option(options, "elk.spacing.edgeEdge")) * spacing,
				Number(Option(options, "elk.layered.spacing.edgeNodeBetweenLayers")) * spacing,
				Option(options, "elk.padding") is { } padding ? EnginePadding(padding) : null,
				Option(options, "elk.spacing.portsSurrounding") is { } ports ? EnginePadding(ports).Top : 0,
				Option(options, "nodeSize.minimum") is { } minimum ? Pair(minimum) : null,
				Option(options, "nodeLabels.placement") is not null && node.Labels.Count > 0 ? (node.Labels[0].Width, node.Labels[0].Height) : null);
			if (Option(options, "elk.algorithm") == "elk.box")
			{
				graph = EngineBox(graph, options);
			}
		}

		var children = new LayeredNode[kids.Count];
		for (var i = 0; i < children.Length; i++)
		{
			children[i] = EngineNode(elk, kids[i], direction, spacing);
		}

		return new LayeredNode(
			elk.EngineId(node),
			node.Width ?? 0,
			node.Height ?? 0,
			children,
			graph,
			Option(options, "elk.layered.layering.layerConstraint") == "FIRST",
			Option(options, "elk.portAlignment.default") == "CENTER");
	}

	/// <summary>The options <c>elk.box</c> reads, with ELK's defaults for those the node does not set.</summary>
	private static LayeredBoxOptions EngineBox(LayeredGraphOptions graph, OrderedDictionary<string, string?>? options) => new(
		graph,
		Number(Option(options, "elk.aspectRatio")),
		Option(options, "elk.expandNodes") == "true",
		Option(options, "elk.contentAlignment") is { } alignment ? EngineAlignment(alignment) : LayeredContentAlignment.TopLeft);

	/// <summary>A value such as <c>H_CENTER V_TOP</c>: the alignments it names, among spaces, commas and brackets.</summary>
	private static LayeredContentAlignment EngineAlignment(string value)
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

	private static LayeredLabel EngineLabel(ElkGraphLabel label)
	{
		var placement = LabelPlacement.Center;
		var inline = false;
		foreach (var (key, value) in label.LayoutOptions)
		{
			if (key == "edgeLabels.placement")
			{
				placement = value switch
				{
					"HEAD" => LabelPlacement.Head,
					"TAIL" => LabelPlacement.Tail,
					_ => LabelPlacement.Center,
				};
			}
			else if (key == "edgeLabels.inline")
			{
				inline = value == "true";
			}
		}

		return new LayeredLabel(label.Width, label.Height, placement, inline, IsBlank(label.Text));
	}

	/// <summary>Whether the text is white space and not empty, as <see cref="LayeredLabel.Blank"/> says.</summary>
	internal static bool IsBlank(string text) => text.Length > 0 && text.AsSpan().IsWhiteSpace();

	private static string? Option(OrderedDictionary<string, string?>? options, string key) =>
		options is not null && options.TryGetValue(key, out var value) ? value : null;

	private static LayeredDirection EngineDirection(string value) => value switch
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
	private static LayeredPadding EnginePadding(string value)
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
}
