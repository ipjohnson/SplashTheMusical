using System.Globalization;
using SplashTheMusical.Layout;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Diagrams.Flowchart;

internal sealed partial class FlowchartElk
{
	/// <summary>ELK's <c>spacing.nodeNode</c> default, the spacing base of a graph that sets none.</summary>
	private const double DefaultSpacingBase = 20;

	private const string SpacingBaseKey = "spacing.baseValue";

	/// <summary>The spacings besides the base that the look's spacing multiplies.</summary>
	private static readonly string[] SpacingKeys = ["spacing.nodeNode", "elk.spacing.edgeEdge", "elk.layered.spacing.edgeNodeBetweenLayers"];

	/// <summary>
	/// Lays out the graph mermaid.js gives ELK with <paramref name="engine"/>, and reads its result. An engine of this
	/// repository reuses <paramref name="scratch"/> and ticks <paramref name="check"/>. Another gets the render's token,
	/// cancelled at its deadline too.
	/// </summary>
	/// <exception cref="MermaidParseException">The engine refuses the graph.</exception>
	/// <param name="check">The render's check, which the engine ticks, as <see cref="DiagramRenderContext.LayoutCheck"/> gives it.</param>
	/// <param name="spacing">The look's <see cref="Looks.LookOptions.LayeredSpacing"/>, a factor on the graph's spacings.</param>
	public static ElkResult LayOut(IElkLayoutEngine engine, ElkGraph graph, DagreScratch? scratch, LayoutCheck? check, Checkpoint checkpoint, double spacing = 1)
	{
		ArgumentNullException.ThrowIfNull(engine);
		var elk = EngineGraph(graph, spacing);
		try
		{
			if (engine is IElkScratchLayoutEngine own)
			{
				own.Layout(elk, scratch, check);
			}
			else
			{
				CallWithDeadline(checkpoint, token => engine.Layout(elk, token));
			}
		}
		catch (ElkLayoutException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}

		return ElkResult.From(elk);
	}

	/// <summary>
	/// The graph as an <see cref="IElkLayoutEngine"/> gets it: each node by its <see cref="ElkGraph.EngineId"/>, with the
	/// options mermaid.js gives ELK, and every edge on the root. The children and edges keep the graph's order, which is
	/// ELK's model order. <paramref name="spacing"/> multiplies the spacings between nodes, layers and edges of the root
	/// and of every node with children.
	/// </summary>
	public static ElkNode EngineGraph(ElkGraph graph, double spacing = 1)
	{
		ArgumentNullException.ThrowIfNull(graph);
		var root = EngineNode(graph, graph.Root, spacing);
		var edges = new ElkEdge[graph.Edges.Count];
		for (var i = 0; i < edges.Length; i++)
		{
			var edge = graph.Edges[i];
			edges[i] = new ElkEdge
			{
				Id = edge.Id,
				Sources = [edge.Source],
				Targets = [edge.Target],
				Labels = EngineLabels(edge.Labels),
			};
		}

		root.Edges = edges;
		return root;
	}

	private static ElkNode EngineNode(ElkGraph elk, ElkGraphNode node, double spacing)
	{
		var kids = node.Children;
		var engine = new ElkNode
		{
			Id = elk.EngineId(node),
			Width = node.Width,
			Height = node.Height,
			LayoutOptions = EngineOptions(node.LayoutOptions, node.Parent is null || kids is { Count: > 0 } ? spacing : 1),
			Labels = EngineLabels(node.Labels),
		};
		if (kids is { Count: > 0 })
		{
			var children = new ElkNode[kids.Count];
			for (var i = 0; i < children.Length; i++)
			{
				children[i] = EngineNode(elk, kids[i], spacing);
			}

			engine.Children = children;
		}

		return engine;
	}

	/// <summary>
	/// The options ELK sees: those mermaid.js set to a value, and not to <c>undefined</c>. A <paramref name="spacing"/>
	/// other than 1 multiplies the spacing base, which is ELK's default when the node sets none, and the spacings of
	/// <see cref="SpacingKeys"/> that the node sets to a number.
	/// </summary>
	private static Dictionary<string, string>? EngineOptions(OrderedDictionary<string, string?>? options, double spacing)
	{
		Dictionary<string, string>? engine = null;
		if (options is not null)
		{
			foreach (var (key, value) in options)
			{
				if (value is not null)
				{
					(engine ??= new Dictionary<string, string>(options.Count, StringComparer.Ordinal))[key] = value;
				}
			}
		}

		if (spacing == 1)
		{
			return engine;
		}

		engine ??= new Dictionary<string, string>(StringComparer.Ordinal);
		engine[SpacingBaseKey] = Format((Number(engine.GetValueOrDefault(SpacingBaseKey)) ?? DefaultSpacingBase) * spacing);
		foreach (var key in SpacingKeys)
		{
			if (Number(engine.GetValueOrDefault(key)) is { } value)
			{
				engine[key] = Format(value * spacing);
			}
		}

		return engine;
	}

	private static ElkLabel[]? EngineLabels(List<ElkGraphLabel> labels)
	{
		if (labels.Count == 0)
		{
			return null;
		}

		var engine = new ElkLabel[labels.Count];
		for (var i = 0; i < engine.Length; i++)
		{
			var label = labels[i];
			Dictionary<string, string>? options = null;
			foreach (var (key, value) in label.LayoutOptions)
			{
				(options ??= new Dictionary<string, string>(label.LayoutOptions.Count, StringComparer.Ordinal))[key] = value;
			}

			engine[i] = new ElkLabel { Text = label.Text, Width = label.Width, Height = label.Height, LayoutOptions = options };
		}

		return engine;
	}

	/// <summary>The value as an option string that reads back as the same number.</summary>
	private static string Format(double value) => value.ToString("R", CultureInfo.InvariantCulture);

	private static string? Option(OrderedDictionary<string, string?>? options, string key) =>
		options is not null && options.TryGetValue(key, out var value) ? value : null;

	private static double? Number(string? value) =>
		value is not null && double.TryParse(value.AsSpan().Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
}
