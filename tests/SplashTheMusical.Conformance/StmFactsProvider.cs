using System.Xml;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Diagrams.Block;
using SplashTheMusical.Diagrams.C4;
using SplashTheMusical.Diagrams.Class;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Icons;
using SplashTheMusical.Diagrams.Info;
using SplashTheMusical.Diagrams.Mindmap;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Diagrams.Quadrant;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Diagrams.Requirement;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Diagrams.Sequence;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Diagrams.ZenUml;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// STM through its public services, with the site config tools/oracle/facts.mjs initializes mermaid.js with. The facts
/// come from the parsed document and the boxes from its layout, in the formats of tools/oracle/README.md.
/// </summary>
public sealed partial class StmFactsProvider : IFactsProvider
{
	/// <summary>The look STM is compared with mermaid.js in, <see cref="MermaidJsLook"/>'s, whatever a host gets that names none.</summary>
	public const string OracleLook = "mermaid";

	/// <summary>
	/// The oracle's site config, with <c>handDrawn: heavy</c>, STM's own key, so a case in the <c>handDrawn</c> look is
	/// drawn as mermaid.js draws it and not in STM's light drawing, the default.
	/// </summary>
	public static readonly MermaidValue OracleSite = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["startOnLoad"] = MermaidValue.False,
		["securityLevel"] = MermaidValue.FromString("strict"),
		[HandDrawnKey] = MermaidValue.FromString(Heavy),
	});

	/// <summary>The config key of the hand-drawn detail and its value for mermaid.js's drawing.</summary>
	public const string HandDrawnKey = "handDrawn";

	/// <inheritdoc cref="HandDrawnKey"/>
	public const string Heavy = "heavy";

	/// <summary><see cref="OracleSite"/> with <c>layout: dagre</c>, as the oracle draws a case again for its dagre recording.</summary>
	public static readonly MermaidValue OracleDagreSite = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
	{
		["startOnLoad"] = MermaidValue.False,
		["securityLevel"] = MermaidValue.FromString("strict"),
		["layout"] = MermaidValue.FromString("dagre"),
		[HandDrawnKey] = MermaidValue.FromString(Heavy),
	});

	/// <summary>The oracle page's clock, which stops at 2000-01-01 in UTC.</summary>
	private static readonly RenderOptions OracleRender = new() { Now = GanttFacts.OracleDay };

	private static readonly Lazy<IReadOnlySet<string>> UndefinedSitePaths = new(() => ConfigLines.UndefinedPaths(CorpusCheck.CorpusRoot));

	private static readonly Mermaid DefaultStm = new(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, SiteConfig = OracleSite, Limits = ResourceLimits.Unlimited });

	/// <summary>The engines of the contexts made here, which lay out <c>elk</c> with the dagre port as <see cref="DefaultStm"/> does.</summary>
	private static readonly LayoutEngines DagreForElk = new([], null, dagreForElk: true);

	private readonly Mermaid _stm;
	private readonly Func<ElkGraph, ElkResult>? _elk;

	public StmFactsProvider()
		: this(DefaultStm) { }

	/// <param name="stm">An instance with <see cref="OracleSite"/> as its site config, such as one with more modules.</param>
	public StmFactsProvider(Mermaid stm)
		: this(stm, null) { }

	/// <param name="stm">An instance with <see cref="OracleSite"/> as its site config, such as one with more modules.</param>
	/// <param name="elk">
	/// The ELK result the boxes and facts of a flowchart, state, class, ER or requirement diagram are laid out from in
	/// place of the engine's, which <paramref name="stm"/>'s modules of those types also draw, or null for each
	/// module's own layout.
	/// </param>
	internal StmFactsProvider(Mermaid stm, Func<ElkGraph, ElkResult>? elk)
	{
		_stm = stm;
		_elk = elk;
	}

	public string Name => "stm";

	/// <summary>The seed of the render's <c>Math.random</c> while <see cref="Facts(string, string)"/> runs, 0 outside it.</summary>
	[ThreadStatic]
	private static uint t_mathRandomSeed;

	public CaseFacts Facts(string source) => Facts(source, null);

	/// <summary>
	/// The facts of a case drawn with <c>Math.random</c> as the oracle seeds it for the case: mulberry32 from the first
	/// four bytes, little-endian, of the SHA-256 of the case's file name without its folder and <c>.mmd</c>.
	/// </summary>
	/// <param name="name">The case's name, such as <c>flowchart/basic</c>, or null for the seed of a host's render.</param>
	public CaseFacts Facts(string source, string? name)
	{
		var previous = t_mathRandomSeed;
		t_mathRandomSeed = name is null ? 0 : OracleSeed(name);
		try
		{
			return FactsOf(source);
		}
		finally
		{
			t_mathRandomSeed = previous;
		}
	}

	/// <summary><c>seedOf</c> of tools/oracle/oracle.mjs.</summary>
	internal static uint OracleSeed(string name)
	{
		var file = name[(name.LastIndexOfAny(['/', '\\']) + 1)..];
		var hash = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(file));
		return System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(hash);
	}

	/// <summary>A context of the oracle's config, with the seed of the case's <c>Math.random</c>.</summary>
	private static DiagramRenderContext Context(MermaidConfig config) =>
		new(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited) { MathRandomSeed = t_mathRandomSeed };

	private CaseFacts FactsOf(string source)
	{
		if (!_stm.TryParse(source, out var document, out var diagnostics))
		{
			return Refused(diagnostics);
		}

		var type = document!.DiagramType;
		string svg;
		string? drawnSvg;
		try
		{
			svg = _stm.RenderSvg(document, t_mathRandomSeed == 0 ? OracleRender : OracleRender with { MathRandomSeed = t_mathRandomSeed });
			drawnSvg = svg;
		}
		catch (MermaidParseException e) when (e is not MermaidResourceLimitException)
		{
			return Refused(e.Diagnostics);
		}
		catch (DiagramNotDrawnException)
		{
			// The facts of the document still hold, and the ones read from the SVG are those of an SVG that draws nothing.
			svg = NotDrawnSvg;
			drawnSvg = null;
		}
		var preamble = PreambleConfig.Resolve(document, type);
		var facts = new List<string> { ConfigLines.Line("type", type), ConfigLines.Line("drawn", Drawn(svg) ? "yes" : "no") };
		facts.AddRange(ConfigLines.ConfigFacts(ConfigMerge.Site(OracleSite), ConfigMerge.Apply(OracleSite, preamble, type), UndefinedSitePaths.Value));
		if (document.Title is not null)
		{
			facts.Add(ConfigLines.Line("preamble-title", document.Title));
		}

		ConfigLines.Flatten(facts, "preamble-config", "", preamble);
		var config = MermaidConfig.Resolve(OracleSite, document, type);
		if (preamble is { Kind: MermaidValueKind.Mapping } && preamble.Entries.ContainsKey("themeVariables"))
		{
			ConfigLines.Flatten(facts, "theme-variable", "", config.ThemeVariables!);
		}

		var boxes = new List<string>();
		string? canvas = null;
		if (document is InfoDocument)
		{
			canvas = Info(facts, boxes, config);
		}
		else if (document is FlowchartDocument flowchart)
		{
			var context = Context(config);
			var module = new FlowchartModule(flowchart.DiagramType);
			var layout = _elk is null ? module.Layout(flowchart, context) : module.LayoutFromElk(flowchart, context, _elk);
			Flowchart(facts, flowchart, config, layout);
			FlowchartAnimationFacts.Add(facts, flowchart, layout, svg);
			canvas = FlowchartBoxes(boxes, layout);
		}
		else if (document is StateDocument state)
		{
			StateFacts.Add(facts, state, preamble, config);
			var context = Context(config);
			canvas = StateFacts.Boxes(boxes, state, StateLayoutStep.Run(state, context, _elk));
		}
		else if (document is ClassDocument classDocument)
		{
			ClassFacts.Add(facts, classDocument, config, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = ClassFacts.Boxes(boxes, classDocument, config, ClassLayoutStep.Run(classDocument, context, _elk));
		}
		else if (document is ErDocument er)
		{
			ErFacts.Add(facts, er, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = ErFacts.Boxes(boxes, er, ErLayoutStep.Run(er, context, _elk));
		}
		else if (document is RequirementDocument requirement)
		{
			RequirementFacts.Add(facts, requirement, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = RequirementFacts.Boxes(boxes, requirement, RequirementLayoutStep.Run(requirement, context, _elk));
		}
		else if (document is C4Document c4)
		{
			C4Facts.Add(facts, c4, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = C4Facts.Boxes(boxes, c4, new C4Module().Layout(c4, context), TextMeasurer.Default);
		}
		else if (document is BlockDocument block)
		{
			BlockFacts.Add(facts, block, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = BlockFacts.Boxes(boxes, block, new BlockModule().Layout(block, context));
		}
		else if (document is SequenceDocument sequence)
		{
			SequenceFacts.Add(facts, sequence, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = SequenceFacts.Boxes(boxes, new SequenceModule().Layout(sequence, context));
		}
		else if (document is ZenUmlDocument zenUml)
		{
			ZenUmlFacts.Add(facts, zenUml, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = ZenUmlFacts.Boxes(boxes, new ZenUmlModule().Layout(zenUml, context));
		}
		else if (document is PieDocument pie)
		{
			PieFacts.Add(facts, pie, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = PieFacts.Boxes(boxes, pie, new PieModule().Layout(pie, context));
		}
		else if (document is XyChartDocument xyChart)
		{
			XyChartFacts.Add(facts, xyChart, config, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = XyChartFacts.Boxes(boxes, xyChart, new XyChartModule().Layout(xyChart, context), config, TextMeasurer.Default);
		}
		else if (document is GanttDocument gantt)
		{
			GanttFacts.Add(facts, gantt, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited) { Now = GanttFacts.OracleDay };
			canvas = GanttFacts.Boxes(boxes, gantt, new GanttModule().Layout(gantt, context), TextMeasurer.Default);
		}
		else if (document is QuadrantDocument quadrant)
		{
			QuadrantFacts.Add(facts, quadrant, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = QuadrantFacts.Boxes(boxes, quadrant, new QuadrantModule().Layout(quadrant, context), config, TextMeasurer.Default);
		}
		else if (document is TreemapDocument treemap)
		{
			TreemapFacts.Add(facts, treemap, svg);

			// The treemap config is not in MermaidConfig, so the layout reads it from the styles the render resolves.
			var context = new DiagramRenderContext(_stm.ResolveStyles(treemap, OracleRender), "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
			canvas = TreemapFacts.Boxes(boxes, treemap, new TreemapModule().Layout(treemap, context));
		}
		else if (document is SankeyDocument sankey)
		{
			SankeyFacts.Add(facts, sankey, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = SankeyFacts.Boxes(boxes, new SankeyModule().Layout(sankey, context));
		}
		else if (document is MindmapDocument mindmap)
		{
			MindmapFacts.Add(facts, mindmap, svg);

			// The layout reads whether the document sets its layout from the styles the render resolves.
			var context = new DiagramRenderContext(_stm.ResolveStyles(mindmap, OracleRender), "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited, false, null, Checkpoint.Start(ResourceLimits.Unlimited, default));
			canvas = MindmapFacts.Boxes(boxes, mindmap, new MindmapModule().Layout(mindmap, context));
		}
		else if (document is PacketDocument packet)
		{
			PacketFacts.Add(facts, packet, config, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = PacketFacts.Boxes(boxes, packet, config, new PacketModule().Layout(packet, context), TextMeasurer.Default);
		}
		else if (document is ArchitectureDocument architecture)
		{
			ArchitectureFacts.Add(facts, architecture, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = ArchitectureFacts.Boxes(boxes, new ArchitectureModule().Layout(architecture, context));
		}
		else if (document is VennDocument venn)
		{
			VennFacts.Add(facts, venn, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = VennFacts.Boxes(boxes, venn, new VennModule().Layout(venn, context));
		}
		else if (document is RadarDocument radar)
		{
			RadarFacts.Add(facts, radar, svg);
			var context = new DiagramRenderContext(config, "mermaid", TextMeasurer.Default, NoIcons.Instance, DagreForElk, ResourceLimits.Unlimited);
			canvas = RadarFacts.Boxes(boxes, radar, new RadarModule().Layout(radar, context), config, TextMeasurer.Default);
		}
		else
		{
			AddedTypeFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		}

		return new CaseFacts(true, null, facts, boxes, canvas, drawnSvg, NotDrawn: drawnSvg is null);
	}

	private const string NotDrawnSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\"/>";

	// A type without a branch above adds its facts and boxes in StmFactsProvider.<Type>.cs, which implements its hook and
	// returns at once for a document of another type, so types added in parallel do not change this file.
	private void AddedTypeFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas)
	{
		AddJourneyFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddTimelineFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddKanbanFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddTreeViewFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddUsecaseFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddAgentflowFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddGitFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddIshikawaFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddRailroadFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddWardleyFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddCynefinFacts(document, preamble, config, svg, facts, boxes, ref canvas);
		AddEventModelingFacts(document, preamble, config, svg, facts, boxes, ref canvas);
	}

	partial void AddJourneyFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddTimelineFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddKanbanFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddTreeViewFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddUsecaseFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddAgentflowFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddGitFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddIshikawaFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddRailroadFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddWardleyFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddCynefinFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	partial void AddEventModelingFacts(MermaidDocument document, MermaidValue preamble, MermaidConfig config, string svg, List<string> facts, List<string> boxes, ref string? canvas);

	/// <summary>The first line of the first error, as the oracle writes mermaid.js's.</summary>
	private static CaseFacts Refused(IReadOnlyList<MermaidDiagnostic> diagnostics)
	{
		var error = diagnostics.First(d => d.Severity == DiagnosticSeverity.Error).Message;
		var lineEnd = error.IndexOf('\n', StringComparison.Ordinal);
		return CaseFacts.Refused(lineEnd < 0 ? error : error[..lineEnd]);
	}

	/// <summary>
	/// <c>extract.mjs</c>'s flowchart boxes: every node, subgraph, edge and edge label of the module's layout, in the
	/// viewBox's space, and the viewBox as the canvas. The extractor finds each edge of <c>getData</c> by its id, so the
	/// segments of a self loop that is not merged, as a swimlane's under dagre, have no box.
	/// </summary>
	private static string FlowchartBoxes(List<string> boxes, FlowchartLayout layout)
	{
		foreach (var box in layout.Boxes(selfLoopSegments: false))
		{
			boxes.Add(Box(box.Kind, box.Name, box.X, box.Y, box.Width, box.Height));
		}

		var viewBox = layout.ViewBox!.Value;
		return string.Join('\t', "canvas", Number(viewBox.X), Number(viewBox.Y), Number(viewBox.Width), Number(viewBox.Height));
	}

	/// <summary>
	/// <c>extract.mjs</c>'s flowchart extractor over <c>FlowDB.getData</c>: the subgraphs as groups, from the last to the
	/// first, then the nodes, leaving out what a collapsed subgraph hides and a node with a group's id, then the edges.
	/// A node's label is drawn as HTML unless <c>htmlLabels</c> is false, and an edge's and a subgraph's unless
	/// <c>htmlLabels</c>, or <c>flowchart.htmlLabels</c> when it is not set, is false. The text of a node's and an
	/// edge's SVG label is the layout's, which wraps it at the width it was measured at.
	/// </summary>
	private static void Flowchart(List<string> facts, FlowchartDocument document, MermaidConfig config, FlowchartLayout layout)
	{
		var htmlNodeLabels = config.HtmlLabels ?? true;
		var htmlEdgeLabels = config.HtmlLabels ?? config.Flowchart.HtmlLabels ?? true;
		var nodeLabels = new Dictionary<string, FlowchartLabelBox>(StringComparer.Ordinal);
		var edgeLabels = new Dictionary<int, FlowchartLabelBox>();
		SvgLabels(layout.Root, nodeLabels, edgeLabels);
		var lookup = new Dictionary<string, FlowchartSubgraph>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			lookup[subgraph.Id] = subgraph;
		}

		var subgraphParent = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			foreach (var child in subgraph.Nodes)
			{
				if (lookup.ContainsKey(child))
				{
					subgraphParent[child] = subgraph.Id;
				}
			}
		}

		bool IsCollapsed(string id) =>
			lookup.TryGetValue(id, out var s) && s.Metadata is { Kind: MermaidValueKind.Mapping } metadata
			&& metadata.Entries.TryGetValue("view", out var view) && view is { Kind: MermaidValueKind.String, String: "collapsed" };

		string? OutermostCollapsed(string id)
		{
			string? result = null;
			var seen = new HashSet<string>(StringComparer.Ordinal);
			for (string? current = id; current is not null && seen.Add(current); current = subgraphParent.GetValueOrDefault(current))
			{
				if (IsCollapsed(current))
				{
					result = current;
				}
			}

			return result;
		}

		var hidden = new HashSet<string>(StringComparer.Ordinal);
		var collapsedAncestor = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var subgraph in document.Subgraphs)
		{
			if (OutermostCollapsed(subgraph.Id) is not { } ancestor)
			{
				continue;
			}

			if (subgraph.Id != ancestor)
			{
				_ = hidden.Add(subgraph.Id);
				collapsedAncestor[subgraph.Id] = ancestor;
			}

			foreach (var child in subgraph.Nodes)
			{
				if (child != ancestor)
				{
					_ = hidden.Add(child);
					collapsedAncestor[child] = ancestor;
				}
			}
		}

		var parent = new Dictionary<string, string>(StringComparer.Ordinal);
		for (var i = document.Subgraphs.Count - 1; i >= 0; i--)
		{
			var subgraph = document.Subgraphs[i];
			if (hidden.Contains(subgraph.Id))
			{
				continue;
			}

			foreach (var id in subgraph.Nodes)
			{
				parent[id] = subgraph.Id;
			}
		}

		// The nodes of getData: id, whether it is a group, its label, its label type and its shape.
		var nodes = new List<(string Id, bool IsGroup, string Label, FlowchartLabelType LabelType, string Shape, FlowchartNode? Node)>();
		var nodeIds = new HashSet<string>(StringComparer.Ordinal);
		for (var i = document.Subgraphs.Count - 1; i >= 0; i--)
		{
			var subgraph = document.Subgraphs[i];
			if (!hidden.Contains(subgraph.Id))
			{
				var collapsed = IsCollapsed(subgraph.Id);
				nodes.Add((subgraph.Id, !collapsed, FlowchartLabels.SubgraphTitle(subgraph.Title), subgraph.LabelType, collapsed ? "collapsedGroup" : "rect", null));
				_ = nodeIds.Add(subgraph.Id);
			}
		}

		foreach (var node in document.Nodes)
		{
			if (hidden.Contains(node.Id) || !nodeIds.Add(node.Id))
			{
				continue;
			}

			// An icon or image node's shape is its frame.
			var shape = node.Icon is not null || node.Image is not null ? "rect" : ShortShapeName(FlowchartShapes.Drawn(node));
			nodes.Add((node.Id, false, FlowchartLabels.Sanitized(node.Label), node.LabelType, shape, node));
		}

		var members = new Dictionary<string, List<string>>(StringComparer.Ordinal);
		foreach (var node in nodes)
		{
			if (parent.TryGetValue(node.Id, out var group))
			{
				if (!members.TryGetValue(group, out var list))
				{
					members[group] = list = [];
				}

				list.Add(node.Id);
			}
		}

		var clusters = new HashSet<string>(StringComparer.Ordinal);
		ClusterIds(layout.Root, clusters);
		var icons = new List<string>();
		foreach (var node in nodes)
		{
			icons.Clear();
			if (node.IsGroup)
			{
				var list = members.TryGetValue(node.Id, out var m) ? m : [];
				list.Sort(StringComparer.Ordinal);
				// The dagre renderer draws a subgraph without members as a node, so it has no cluster label. The swimlane
				// layout draws no lane that a node listed in another lane leaves empty.
				var groupLabel = list.Count == 0 && (config.Layout == "dagre" || (config.Layout == "swimlane" && !clusters.Contains(node.Id)))
					? ""
					: FlowchartLabels.Text(node.Label, node.LabelType, htmlEdgeLabels);
				facts.Add(ConfigLines.Line("group", node.Id, groupLabel, string.Join(',', list)));
				continue;
			}

			var label = UnlabelledShapes.Contains(node.Shape) ? ""
				: !htmlNodeLabels && node.Node is { Icon: null, Image: null } && nodeLabels.TryGetValue(node.Id, out var box) ? SvgText(box)
				: FlowchartLabels.Text(node.Label, node.LabelType, htmlNodeLabels, icons);
			facts.Add(ConfigLines.Line("node", node.Id, label, node.Shape));
			if (node.Node?.Icon is { } icon)
			{
				facts.Add(ConfigLines.Line("icon", node.Id, icon));
			}

			if (node.Node?.Image is { } image)
			{
				facts.Add(ConfigLines.Line("image", node.Id, image));
			}

			foreach (var name in icons)
			{
				facts.Add(ConfigLines.Line("icon", node.Id, name));
			}
		}

		for (var index = 0; index < document.Edges.Count; index++)
		{
			var edge = document.Edges[index];
			var start = collapsedAncestor.GetValueOrDefault(edge.Start) ?? edge.Start;
			var end = collapsedAncestor.GetValueOrDefault(edge.End) ?? edge.End;
			if (start == end && (collapsedAncestor.ContainsKey(edge.Start) || collapsedAncestor.ContainsKey(edge.End)))
			{
				continue;
			}

			var (startEnd, endEnd) = edge.Type switch
			{
				_ when edge.Stroke == FlowchartStroke.Invisible => ("none", "none"),
				FlowchartEdgeType.Open => ("none", "none"),
				FlowchartEdgeType.Point => ("none", "arrow"),
				FlowchartEdgeType.Circle => ("none", "circle"),
				FlowchartEdgeType.Cross => ("none", "cross"),
				FlowchartEdgeType.DoublePoint => ("arrow", "arrow"),
				FlowchartEdgeType.DoubleCircle => ("circle", "circle"),
				FlowchartEdgeType.DoubleCross => ("cross", "cross"),
				_ => ("none", "arrow"),
			};
			var line = edge.Stroke switch
			{
				FlowchartStroke.Invisible => "invisible",
				FlowchartStroke.Thick => "thick",
				FlowchartStroke.Dotted => "dotted",
				_ => "solid",
			};
			var edgeLabel = !htmlEdgeLabels && edgeLabels.TryGetValue(index, out var edgeBox) ? SvgText(edgeBox) : FlowchartLabels.Text(FlowchartLabels.Sanitized(edge.Label), edge.LabelType, htmlEdgeLabels);
			facts.Add(ConfigLines.Line("edge", start, end, startEnd, endEnd, line, edgeLabel));
		}
	}

	/// <summary>The ids of the clusters <paramref name="drawing"/> and the subgraph drawings in it draw.</summary>
	private static void ClusterIds(FlowchartDrawing drawing, HashSet<string> ids)
	{
		foreach (var cluster in drawing.Clusters)
		{
			_ = ids.Add(cluster.Id);
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				ClusterIds(subgraph, ids);
			}
		}
	}

	/// <summary>The measured SVG labels of the drawing's nodes, by id, and of its edges, by their place in the document.</summary>
	private static void SvgLabels(FlowchartDrawing drawing, Dictionary<string, FlowchartLabelBox> nodes, Dictionary<int, FlowchartLabelBox> edges)
	{
		foreach (var edge in drawing.Edges)
		{
			if (edge.Label is { Html: false } label && (label.HasText || !edges.ContainsKey(edge.Index)))
			{
				edges[edge.Index] = label;
			}
		}

		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				SvgLabels(subgraph, nodes, edges);
			}
			else if (node.Label is { Html: false } label && !node.IsGroup && !node.IsDummy)
			{
				nodes[node.Id] = label;
			}
		}
	}

	/// <summary>The text of a measured SVG label: its lines' words, which hold their spaces, run together.</summary>
	private static string SvgText(FlowchartLabelBox box) => string.Concat(box.Lines.SelectMany(line => line.Select(run => run.Text)));

	/// <summary>The short names of the shapes whose handlers in mermaid.js's <c>shapes</c> draw no label.</summary>
	private static readonly HashSet<string> UnlabelledShapes =
		new(["anchor", "bolt", "choice", "cross-circ", "f-circ", "fork", "fr-circ", "hourglass", "sm-circ"], StringComparer.Ordinal);

	private static readonly Lazy<Dictionary<string, string>> ShortShapeNames = new(() =>
	{
		var names = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var line in File.ReadLines(Path.Combine(CorpusCheck.CorpusRoot, "shapes.txt")))
		{
			var fields = line.Split('\t');
			if (fields is ["shape", var shortName, ..])
			{
				names[shortName] = shortName;
			}
		}

		foreach (var line in File.ReadLines(Path.Combine(CorpusCheck.CorpusRoot, "shapes.txt")))
		{
			var fields = line.Split('\t');
			if (fields is ["alias" or "internal-alias", var alias, var shortName])
			{
				_ = names.TryAdd(alias, shortName);
			}
		}

		return names;
	});

	/// <summary>The documented short name of a shape, as <c>facts.mjs</c> maps it with mermaid.js's shape table.</summary>
	internal static string ShortShapeName(string shape) => ShortShapeNames.Value.GetValueOrDefault(shape) ?? shape;

	/// <summary>
	/// <c>extract.mjs</c>'s info extractor: the version as a label, and the box of the version text. The root has no
	/// viewBox and no height, so the canvas is its width and the 150 a browser gives an SVG without a height.
	/// </summary>
	private static string Info(List<string> facts, List<string> boxes, MermaidConfig config)
	{
		const double FontSize = 32;
		var version = MermaidCompatibility.MermaidJsVersion;
		facts.Add(ConfigLines.Line("label", version));
		var family = config.ThemeVariables?["fontFamily"] is { Kind: MermaidValueKind.String } font ? font.String : "sans-serif";
		var metrics = TextMeasurer.Default.Measure("v" + version, new FontSpec(family, FontSize));
		boxes.Add(Box("version", version, 100 - (metrics.Width / 2), 40 - metrics.Ascent, metrics.Width, metrics.Height));
		return "canvas\t0\t0\t400\t150";
	}

	internal static string Box(string kind, string name, double x, double y, double width, double height) =>
		string.Join('\t', "box", kind, name, Number(x), Number(y), Number(width), Number(height));

	internal static string Number(double value) => JsNumber.ToString(Math.Round(value, 3, MidpointRounding.AwayFromZero));

	/// <summary>
	/// <c>drawn</c>: whether the SVG has a shape, or a text with something other than space, outside <c>defs</c> and
	/// markers.
	/// </summary>
	private static bool Drawn(string svg)
	{
		using var reader = XmlReader.Create(new StringReader(svg), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
		var hidden = 0;
		var inText = 0;
		while (reader.Read())
		{
			switch (reader.NodeType)
			{
				case XmlNodeType.Element:
					var isEmpty = reader.IsEmptyElement;
					switch (reader.LocalName)
					{
						case "defs" or "marker" or "style" or "title" or "desc":
							hidden += isEmpty ? 0 : 1;
							break;
						case "rect" or "circle" or "ellipse" or "polygon" or "polyline" or "line" or "path" or "image" when hidden == 0:
							return true;
						case "text" when !isEmpty:
							inText++;
							break;
					}

					break;
				case XmlNodeType.EndElement:
					switch (reader.LocalName)
					{
						case "defs" or "marker" or "style" or "title" or "desc":
							hidden--;
							break;
						case "text":
							inText--;
							break;
					}

					break;
				case XmlNodeType.Text when hidden == 0 && inText > 0 && !string.IsNullOrWhiteSpace(reader.Value):
					return true;
			}
		}

		return false;
	}
}
