// Upstream: packages/mermaid/src/rendering-util/render.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Diagrams;

/// <summary>The engine a graph diagram is laid out with.</summary>
internal enum GraphLayoutEngine
{
	/// <summary>The dagre port, through <see cref="FlowchartDagre"/>.</summary>
	Dagre,

	/// <summary>The layered engine, through the ELK glue of <see cref="FlowchartElk"/>.</summary>
	Layered,

	/// <summary>A host's <see cref="ILayoutEngine"/>, through <see cref="FlowchartElk.LayOutWith"/>.</summary>
	Host,
}

/// <summary>
/// The engine for a diagram's <c>layout</c>, as <c>getRegisteredLayoutAlgorithm</c> picks a registered layout: a name
/// a host's <see cref="ILayoutEngine"/> answers to goes to that engine, <c>elk</c> and <c>elk.box</c> to the layered
/// engine when the host gave an <see cref="IElkLayoutEngine"/> and to DeathRattleDazzle when it did not, and <c>dagre</c>
/// to the dagre port. Every other name goes to the dagre port with a warning, which for a name mermaid.js
/// does not register is the warning mermaid.js logs.
/// </summary>
/// <param name="Warning">The warning the render reports, or null.</param>
/// <param name="Host">The host's engine when <paramref name="Engine"/> is <see cref="GraphLayoutEngine.Host"/>.</param>
internal readonly record struct GraphLayoutChoice(GraphLayoutEngine Engine, string? Warning, ILayoutEngine? Host = null)
{
	public const string Elk = "elk";

	public const string Dagre = "dagre";

	/// <summary>ELK's box algorithm, which the layered engine lays out with the new engine's <c>BoxLayoutProvider</c>.</summary>
	public const string ElkBox = "elk.box";

	/// <summary>The layout of STM's own engine DeathRattleDazzle, which <see cref="DreadLayoutEngine"/> runs.</summary>
	public const string Dread = "dread";

	/// <summary>The layout that runs DeathRattleDazzle on each level of the diagram's groups alone, which <see cref="DreadLevelsEngine"/> runs.</summary>
	public const string DreadLevels = "dread.levels";

	/// <summary>The layout of the engine being built on pele's pipeline, which <see cref="PeleLayoutEngine"/> runs until it takes the name <c>dread</c>.</summary>
	public const string DreadNext = "dread.next";

	/// <summary>The layout of that engine with each level's order decided on its own, which <see cref="PeleLayoutEngine.Levels"/> runs until it takes the name <c>dread.levels</c>.</summary>
	public const string DreadLevelsNext = "dread.levels.next";

	/// <summary>The layouts mermaid.js registers besides <c>dagre</c>, <c>elk</c> and <c>elk.box</c>, which STM lays out with dagre.</summary>
	private static readonly string[] OtherRegistered = BuildOtherRegistered();

	private static string[] BuildOtherRegistered() =>
		["swimlane", "cose-bilkent", "elk.stress", "elk.force", "elk.mrtree", "elk.sporeOverlap", "elk.rectpacking"];

	/// <summary>The choice for the config's <c>layout</c> among the built-in engines.</summary>
	public static GraphLayoutChoice For(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		return For(config.Layout, config.Elk);
	}

	/// <summary>
	/// The choice for <paramref name="layout"/>, which a detector such as <c>flowchart-elk</c>'s may have set over the
	/// config's, with the engines the context's <see cref="Mermaid"/> was given.
	/// </summary>
	public static GraphLayoutChoice For(string? layout, ElkConfig elk, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return HostEngine(layout, context) is { } host ? new(GraphLayoutEngine.Host, null, host) : For(layout, elk);
	}

	/// <summary>
	/// The host's engine that answers to <paramref name="layout"/>, or <see cref="DreadLayoutEngine"/> for <c>dread</c>
	/// without one and for <c>elk</c> and <c>elk.box</c> without an <see cref="IElkLayoutEngine"/>, or
	/// <see cref="DreadLevelsEngine"/> for <c>dread.levels</c> without one, or null. The graph diagrams lay out with it
	/// when there is one, before the built-in engines.
	/// </summary>
	public static ILayoutEngine? HostEngine(string? layout, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		if (layout is null)
		{
			return null;
		}

		return context.LayoutEngine(layout)
			?? (layout == DreadLevels ? DreadLevelsEngine.Instance
				: layout == DreadNext ? PeleLayoutEngine.Instance
				: layout == DreadLevelsNext ? PeleLayoutEngine.Levels
				: layout == Dread || (layout is Elk or ElkBox && context.ElkEngine is null && !context.DagreForElk) ? DreadLayoutEngine.Instance
				: null);
	}

	/// <summary>
	/// Whether <paramref name="host"/> is DeathRattleDazzle standing in for <c>elk</c>, so a graph it refuses goes to
	/// the dagre port, which refuses it with mermaid.js's message.
	/// </summary>
	public static bool IsElkFallback(string? layout, ILayoutEngine host) => host == DreadLayoutEngine.Instance && layout != Dread;

	/// <summary>The choice for <paramref name="layout"/> among the built-in engines.</summary>
	public static GraphLayoutChoice For(string? layout, ElkConfig elk)
	{
		ArgumentNullException.ThrowIfNull(elk);
		if (layout == Dagre)
		{
			return new(GraphLayoutEngine.Dagre, null);
		}

		if (layout is Elk or ElkBox)
		{
			return OutOfScope(elk) is { } value
				? new(GraphLayoutEngine.Dagre, $"STM's layered engine does not take the ELK option {value}, so the diagram is laid out with dagre.")
				: new(GraphLayoutEngine.Layered, null);
		}

		return Array.IndexOf(OtherRegistered, layout) >= 0
			? new(GraphLayoutEngine.Dagre, $"STM does not have the layout {layout}, so the diagram is laid out with dagre.")
			: new(GraphLayoutEngine.Dagre, $"Layout algorithm {layout} is not registered. Using dagre as fallback.");
	}

	/// <summary>
	/// The first <c>elk</c> config value that gives ELK an option outside the engine's scope, as
	/// <c>key=value</c>, or null. The engine takes the default preset's strategies, unmerged edges and the model order
	/// of nodes and edges. An unknown preset name is the default preset, as <c>resolveElkPreset</c> reads it.
	/// </summary>
	public static string? OutOfScope(ElkConfig elk)
	{
		ArgumentNullException.ThrowIfNull(elk);
		var preset = FlowchartElk.ResolvePreset(elk.Preset);
		var expected = FlowchartElk.DefaultPreset;
		if (preset != expected && elk.LayeringStrategy is null && elk.NodePlacementStrategy is null && elk.NodePlacementAlignment is null && elk.CycleBreakingStrategy is null)
		{
			return "preset=" + elk.Preset;
		}

		if ((elk.LayeringStrategy ?? preset.Layering) != expected.Layering)
		{
			return "layeringStrategy=" + (elk.LayeringStrategy ?? preset.Layering);
		}

		if ((elk.NodePlacementStrategy ?? preset.Placement) != expected.Placement)
		{
			return "nodePlacementStrategy=" + (elk.NodePlacementStrategy ?? preset.Placement);
		}

		if ((elk.NodePlacementStrategy ?? preset.ContainerPlacement) != expected.ContainerPlacement)
		{
			return "nodePlacementStrategy=" + (elk.NodePlacementStrategy ?? preset.ContainerPlacement);
		}

		if ((elk.NodePlacementAlignment ?? preset.Alignment) != expected.Alignment)
		{
			return "nodePlacementAlignment=" + (elk.NodePlacementAlignment ?? preset.Alignment);
		}

		if ((elk.CycleBreakingStrategy ?? preset.CycleBreaking) != expected.CycleBreaking)
		{
			return "cycleBreakingStrategy=" + (elk.CycleBreakingStrategy ?? preset.CycleBreaking);
		}

		if (elk.MergeEdges ?? false)
		{
			return "mergeEdges=true";
		}

		if (elk.ForceNodeModelOrder ?? false)
		{
			return "forceNodeModelOrder=true";
		}

		return elk.ConsiderModelOrder != "NODES_AND_EDGES" ? "considerModelOrder=" + (elk.ConsiderModelOrder ?? "undefined") : null;
	}
}
