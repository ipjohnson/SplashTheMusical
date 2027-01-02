using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The flowchart of <c>packages/mermaid/src/diagrams/flowchart</c>, under the detector id <c>flowchart-v2</c> for
/// <c>graph</c> and <c>flowchart</c>, <c>flowchart-elk</c> for <c>flowchart-elk</c>, or <c>swimlane</c> for
/// <c>swimlane-beta</c>, which <c>packages/mermaid/src/diagrams/swimlanes/swimlanesDiagram.ts</c> builds from the
/// flowchart's parser, db and renderer. The parser is <see cref="FlowchartParser"/> and the writer
/// <see cref="FlowchartWriter"/>. The layout is mermaid.js's ELK renderer, <see cref="Flowchart.FlowchartElk"/> on the
/// layered engine, its dagre renderer, <see cref="FlowchartDagre"/>, or a host's <see cref="ILayoutEngine"/>, as
/// <see cref="GraphLayoutChoice"/> picks from the <c>layout</c> config, and <see cref="FlowchartRenderer"/> draws it.
/// The <c>layout</c> <c>swimlane</c>, a swimlane diagram's default, is drawn by <see cref="Swimlane.SwimlaneDrawing"/>.
/// In a look that enhances the type, <see cref="FlowchartMatrixLayoutStep"/> and <see cref="FlowchartMatrixRenderer"/> draw a
/// flowchart with <c>%% @view matrix</c>.
/// </summary>
public sealed class FlowchartModule : DiagramModule<FlowchartDocument, FlowchartLayout>
{
	/// <summary>The instances of <see cref="Mermaid.CoreModules"/>, one per diagram type.</summary>
	internal static FlowchartModule V2Instance { get; } = new(FlowchartV2);

	internal static FlowchartModule ElkInstance { get; } = new(FlowchartElk);

	internal static FlowchartModule SwimlaneInstance { get; } = new(Swimlane);

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => FlowchartStrict.Strip((FlowchartDocument)document, styler);

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of((FlowchartDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from)
	{
		var children = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
		foreach (var subgraph in ((FlowchartDocument)document).Subgraphs)
		{
			children.TryAdd(subgraph.Id, subgraph.Nodes);
		}

		return AnimationOrder.Graph(scope, children, from);
	}

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	internal override IReadOnlyList<CssRule> StyleRules(MermaidConfig config) => FlowchartStyles.Rules(config);

	public const string FlowchartV2 = "flowchart-v2";
	public const string FlowchartElk = "flowchart-elk";
	public const string Swimlane = "swimlane";

	/// <param name="diagramType"><see cref="FlowchartV2"/>, <see cref="FlowchartElk"/> or <see cref="Swimlane"/>.</param>
	public FlowchartModule(string diagramType = FlowchartV2)
	{
		if (diagramType is not FlowchartV2 and not FlowchartElk and not Swimlane)
		{
			throw new ArgumentException($"A flowchart module's type is {FlowchartV2}, {FlowchartElk} or {Swimlane}, not '{diagramType}'.", nameof(diagramType));
		}

		DiagramType = diagramType;
	}

	public override string DiagramType { get; }

	/// <summary>
	/// mermaid.js's detectors: <c>/^\s*flowchart-elk/</c>, <c>/^\s*swimlane-beta\b/</c> for <c>swimlane</c>, and
	/// <c>/^\s*(flowchart|graph)/</c> for <c>flowchart-v2</c>.
	/// </summary>
	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith(FlowchartElk, StringComparison.Ordinal) ? DiagramType == FlowchartElk
		: IsSwimlaneKeyword(text) ? DiagramType == Swimlane
		: DiagramType == FlowchartV2 && (text.StartsWith("flowchart", StringComparison.Ordinal) || text.StartsWith("graph", StringComparison.Ordinal));

	/// <summary><c>swimlane-beta\b</c>.</summary>
	private static bool IsSwimlaneKeyword(ReadOnlySpan<char> text) =>
		text.StartsWith(FlowchartDocument.SwimlaneKeyword, StringComparison.Ordinal)
		&& (text.Length == FlowchartDocument.SwimlaneKeyword.Length || !(char.IsAsciiLetterOrDigit(text[FlowchartDocument.SwimlaneKeyword.Length]) || text[FlowchartDocument.SwimlaneKeyword.Length] == '_'));

	protected override FlowchartDocument? AsDocument(MermaidDocument document) => document as FlowchartDocument;

	protected override FlowchartLayout? AsLayout(DiagramLayout layout) => layout as FlowchartLayout;

	public override FlowchartDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return FlowchartParser.Parse(source, context);
	}

	public override void Write(FlowchartDocument document, StringBuilder output) => FlowchartWriter.Write(document, output);

	/// <summary>Whether the flowchart is drawn as a matrix, which has the frame, because its source asks for one.</summary>
	internal override bool DrawsFrame(MermaidDocument document, DiagramRenderContext context) =>
		context.Look.Enhances(DiagramType)
		&& FlowchartAnnotations.AsksForMatrix((FlowchartDocument)document) is not null;

	/// <summary>
	/// <c>flowRenderer-v3-unified.ts</c>'s <c>draw</c>: the layout data of the document, laid out with the engine
	/// <see cref="GraphLayoutChoice"/> picks for the <c>layout</c> config and drawn, then <c>insertTitle</c> and
	/// <c>setupViewPortForSVG</c>, which pads the drawing's box by <c>flowchart.diagramPadding</c> for the viewBox.
	/// <c>flowchart-elk</c>'s detector sets <c>layout</c> to <c>elk</c>. mermaid.js's <c>swimlane</c> layout throws on
	/// an edge that starts and ends on the same node or subgraph, so with that layout such a diagram is refused.
	/// </summary>
	public override FlowchartLayout Layout(FlowchartDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		if (DrawsFrame(document, context))
		{
			return LayoutAsMatrix(document, context);
		}

		var layout = DiagramType == FlowchartElk ? GraphLayoutChoice.Elk : context.Config.Layout;
		if (GraphLayoutChoice.HostEngine(layout, context) is { } host)
		{
			return LayoutWithHost(document, context, host, GraphLayoutChoice.IsElkFallback(layout, host));
		}

		if (layout == Swimlane && document.Edges.Exists(e => e.Start == e.End))
		{
			// The router skips self loops, and a later step reads their points.
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, "Cannot read properties of undefined (reading 'filter')", 0, 0));
		}

		if (layout == Swimlane)
		{
			return LayoutWithSwimlane(document, context);
		}

		var engine = GraphDrawing.Choose(layout, context);
		return engine is null ? LayoutWithDagre(document, context) : LayoutFromElk(document, context, engine);
	}

	/// <summary>The rows and columns of <c>%% @view matrix</c>, of the nodes and the edges the other layouts draw.</summary>
	private FlowchartLayout LayoutAsMatrix(FlowchartDocument document, DiagramRenderContext context)
	{
		var (measure, nodes, edges, _) = Data(document, context);
		if (GraphDrawing.HasParentCycle(nodes))
		{
			// The dagre port refuses the graph as graphlib's setParent does.
			return LayoutWithDagre(document, context);
		}

		var matrix = FlowchartMatrixLayoutStep.Run(document, nodes, edges, PartNotes(document, context), context);
		var (width, height) = (matrix.Frame.Width, matrix.Frame.Height);
		return new FlowchartLayout(
			width,
			(context.Config.Flowchart.UseMaxWidth ?? false) ? null : height,
			new SvgViewBox(0, 0, width, height),
			new FlowchartDrawing(),
			null,
			Style(DiagramType, context.Config, measure),
			[],
			[])
		{
			Matrix = matrix,
		};
	}

	/// <summary><c>draw</c> with the dagre layout.</summary>
	internal FlowchartLayout LayoutWithDagre(FlowchartDocument document, DiagramRenderContext context)
	{
		var config = context.Config;
		var flowchart = config.Flowchart;
		var (measure, nodes, edges, direction) = Data(document, context);
		var dagre = new FlowchartDagre(measure, DiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		FlowchartDrawing root;
		try
		{
			root = dagre.Render(nodes, edges, direction, Spacing(flowchart.NodeSpacing), Spacing(flowchart.RankSpacing));
		}
		catch (DagreException e)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, e.Message, 0, 0));
		}

		return Finish(document, context, measure, root, dagre.Inputs);
	}

	/// <summary>
	/// <c>draw</c> with mermaid.js's ELK layout: the graph <see cref="Flowchart.FlowchartElk.Input"/> builds is laid out by
	/// <paramref name="elk"/>, and <see cref="Flowchart.FlowchartElk.Draw"/> places and paints its result as mermaid.js's
	/// ELK renderer does. <see cref="Layout"/> gives it the context's ELK engine.
	/// </summary>
	/// <param name="elk">The layout of the graph mermaid.js gives ELK, as the output step reads it.</param>
	internal FlowchartLayout LayoutFromElk(FlowchartDocument document, DiagramRenderContext context, Func<ElkGraph, ElkResult> elk)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		ArgumentNullException.ThrowIfNull(elk);
		var config = context.Config;
		var flowchart = config.Flowchart;
		var (measure, nodes, edges, direction) = Data(document, context);
		if (GraphDrawing.HasParentCycle(nodes))
		{
			// The ELK glue climbs the parents without end. The dagre port refuses the graph as graphlib's setParent does.
			return LayoutWithDagre(document, context);
		}

		var graph = new FlowchartElk(measure).Input(nodes, edges, direction, config);
		var painter = new FlowchartDagre(measure, DiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		var root = Flowchart.FlowchartElk.Draw(graph, elk(graph), painter, config);
		return Finish(document, context, measure, root, []);
	}

	/// <summary><c>draw</c> with mermaid.js's <c>swimlane</c> layout, which <see cref="Swimlane.SwimlaneDrawing"/> lays out and paints.</summary>
	private FlowchartLayout LayoutWithSwimlane(FlowchartDocument document, DiagramRenderContext context)
	{
		var flowchart = context.Config.Flowchart;
		var (measure, nodes, edges, direction) = Data(document, context);
		if (GraphDrawing.HasParentCycle(nodes))
		{
			return LayoutWithDagre(document, context);
		}

		var painter = new FlowchartDagre(measure, DiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		var root = Diagrams.Swimlane.SwimlaneDrawing.Draw(nodes, edges, document.DroppedSubgraphMembers, direction, context.Config, measure, painter, context.Checkpoint);
		return Finish(document, context, measure, root, []);
	}

	/// <summary><c>draw</c> with a host's engine, which <see cref="Flowchart.FlowchartElk.LayOutWith"/> lays out and draws.</summary>
	private FlowchartLayout LayoutWithHost(FlowchartDocument document, DiagramRenderContext context, ILayoutEngine engine, bool elkFallback)
	{
		var flowchart = context.Config.Flowchart;
		var (measure, nodes, edges, direction) = Data(document, context);
		if (elkFallback && GraphDrawing.EdgeClimbsParentCycle(nodes, edges))
		{
			return LayoutWithDagre(document, context);
		}

		var painter = new FlowchartDagre(measure, DiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		var root = new FlowchartElk(measure).LayOutWith(engine, nodes, edges, direction, Spacing(flowchart.NodeSpacing), Spacing(flowchart.RankSpacing), painter, context);
		return Finish(document, context, measure, root, []);
	}

	/// <summary><c>insertTitle</c> and <c>setupViewPortForSVG</c> over a laid out drawing.</summary>
	private FlowchartLayout Finish(FlowchartDocument document, DiagramRenderContext context, FlowchartMeasure measure, FlowchartDrawing root, IReadOnlyList<DagreInput> dagreInputs)
	{
		var config = context.Config;
		var flowchart = config.Flowchart;
		if (context.Look.SeparateEdgeLabels)
		{
			FlowchartLabelSeparation.Apply(root, context.Checkpoint);
		}

		if (flowchart.StepNumbers ?? false)
		{
			FlowchartStepBadges.Place(root);
		}

		var bounds = root.Bounds();
		if (bounds.IsEmpty)
		{
			bounds = new ShapeBounds(0, 0, 0, 0);
		}

		FlowchartTitle? title = null;
		if (context.OwnTitle(document.Title) is { Length: > 0 } titleText)
		{
			var y = -(Truthy(flowchart.TitleTopMargin) ? flowchart.TitleTopMargin!.Value : 0);
			var x = bounds.MinX + (bounds.Width / 2);
			var metrics = context.TextMeasurer.Measure(titleText, new Text.FontSpec(measure.Font.Family, TitleFontSize));
			title = new FlowchartTitle(titleText, x, y)
			{
				Box = new ShapeBounds(x - (metrics.Width / 2), y - metrics.Ascent, x + (metrics.Width / 2), y + metrics.Descent),
			};
			bounds = bounds.Union(title.Box);
		}

		var padding = flowchart.DiagramPadding ?? 8;
		var width = bounds.Width + (padding * 2);
		var height = bounds.Height + (padding * 2);
		var viewBox = new SvgViewBox(bounds.MinX - padding, bounds.MinY - padding, width, height);
		var style = context.Styles.LayoutValue((Type: DiagramType, Config: config, Measure: measure), static s => Style(s.Type, s.Config, s.Measure), static value => value as FlowchartStyle);
		return new FlowchartLayout(
			width,
			(flowchart.UseMaxWidth ?? false) ? null : height,
			viewBox,
			root,
			title,
			style,
			dagreInputs,
			FlowchartStyles.Classes(document));
	}

	// It depends on the config alone, so the render's styles keep it.
	private static FlowchartStyle Style(string diagramType, MermaidConfig config, FlowchartMeasure measure) =>
		new(
			diagramType,
			measure.Look,
			Theme(config, "mainBkg"),
			Theme(config, "nodeBorder"),
			Theme(config, "clusterBkg"),
			Theme(config, "clusterBorder"),
			Theme(config, "lineColor"),
			Theme(config, "nodeTextColor") ?? Theme(config, "textColor"),
			measure.Font.Size)
		{
			Theme = config.Theme,

			// An HTML label's span and p have the .edgeLabel background, and an SVG label's rect the .edgeLabel rect fill.
			EdgeLabelBackground = EdgeLabelBackground.Of(Theme(config, "edgeLabelBackground"), Theme(config, "edgeLabelBackground"), measure.EdgeHtmlLabels),
			PictureLabelBackground = PictureLabelBackground.Of(Theme(config, "edgeLabelBackground")),
			Gradient = config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables["useGradient"] is { } useGradient
				&& Parsing.PreambleParser.IsTruthy(useGradient)
				? (Theme(config, "gradientStart"), Theme(config, "gradientStop"))
				: null,
		};

	public override void Render(FlowchartDocument document, FlowchartLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Matrix is { } matrix)
		{
			var players = document.Animation is { MarksStill: true } ? default : new AnimationPlayers(context.Animation, context.States, context.Messages, context.Scaled, svg.RecordsLayers);
			FlowchartMatrixRenderer.Render(matrix, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint, players);
			return;
		}

		FlowchartRenderer.Render(layout.Root, layout.Title, EdgeLabelBackground.InLook(layout.Style, context, layout.Root), svg, context.SvgId, context.Checkpoint, new FlowchartPictures(context), context.Styles, context.Animation, context.States, context.Messages);
	}

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		((FlowchartLayout)layout).Matrix is { } matrix ? FlowchartMatrixAnimation.Target(matrix, element) :
		FlowchartRenderer.TargetOf(((FlowchartLayout)layout).Root, ((FlowchartLayout)layout).Style, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) =>
		((FlowchartLayout)layout).Matrix is { } matrix ? FlowchartMatrixAnimation.Place(matrix, element) :
		FlowchartRenderer.PlaceOf(((FlowchartLayout)layout).Root, element, 0, 0);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document, DiagramRenderContext context)
	{
		var flowchart = (FlowchartDocument)document;
		return FlowchartAnnotations.AnyOfParts(flowchart) ? FlowchartNotes.Of(flowchart, FlowchartCollapse.Closed(flowchart, context.Config.Dread.Collapse, context.CollapsedGroups)) : [];
	}

	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note)
	{
		ArgumentNullException.ThrowIfNull(note);
		return FlowchartNotes.PlaceOf(((FlowchartLayout)layout).Root, note);
	}

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context)
	{
		var drawn = (FlowchartLayout)layout;
		return FlowchartMarks.Surroundings(drawn.Root, drawn.Title);
	}

	internal override IReadOnlyList<ShapeBounds> Texts(DiagramLayout layout, DiagramRenderContext context) =>
		((FlowchartLayout)layout).Matrix is { } matrix ? FlowchartMatrixAnimation.TextBoxes(matrix) : [];

	internal override ShapeBounds StatesBox(DiagramLayout layout, AnimationStates states, Func<string, double> pillWidth) =>
		((FlowchartLayout)layout).Matrix is { } matrix ? FlowchartMatrixAnimation.StatesBox(matrix, states, pillWidth) : ShapeBounds.None;

	internal override bool DrawsLinksAsCells(DiagramLayout layout) => ((FlowchartLayout)layout).Matrix is not null;

	/// <remarks>The name over a column plays what the name before the row does, and the counts fade with them. Only a matrix draws them.</remarks>
	internal override (double X, double Y)? FollowerNudge(DiagramLayout layout) => ((FlowchartLayout)layout).Matrix is null ? null : (0, 0);

	/// <remarks>A matrix draws a shared cell once for each of its edges where it plays, and the highlights of the cells.</remarks>
	internal override bool LayersDrawMore(MermaidDocument document, DiagramAnimation animation) =>
		FlowchartAnnotations.AsksForMatrix((FlowchartDocument)document) is not null;

	/// <remarks>A matrix plays the steps of mermaid.js's <c>step</c>. Its cells have no dashes to move.</remarks>
	internal override EdgeAnimations? EdgeAnimations(DiagramLayout layout) =>
		((FlowchartLayout)layout).Matrix is { } matrix ? matrix.Steps : FlowchartEdgeAnimations.Of((FlowchartLayout)layout);

	internal override bool MayAnimateEdges(MermaidDocument document) => FlowchartEdgeAnimations.MayAnimate((FlowchartDocument)document);

	/// <summary>The size of the title's text, from the <c>flowchartTitleText</c> rule of the flowchart stylesheet.</summary>
	private const double TitleFontSize = 18;

	/// <summary><c>FlowDB.setDirection</c> has made <c>TD</c> into <c>TB</c>, which dagre reads as it reads <c>TB</c>.</summary>
	/// <summary>The graph mermaid.js's ELK layout gives ELK for the document.</summary>
	internal ElkGraph ElkInput(FlowchartDocument document, DiagramRenderContext context)
	{
		var (measure, nodes, edges, direction) = Data(document, context);
		return new FlowchartElk(measure).Input(nodes, edges, direction, context.Config);
	}

	/// <summary><c>FlowDB.getData</c>'s nodes and edges, with the measure the layouts size them with.</summary>
	private (FlowchartMeasure Measure, List<FlowNode> Nodes, List<FlowEdge> Edges, string Direction) Data(FlowchartDocument document, DiagramRenderContext context)
	{
		var config = context.Config;
		var flowchart = config.Flowchart;
		var measure = new FlowchartMeasure(config, context.SvgId, DiagramType, context.TextMeasurer, document.Classes, checkpoint: context.Checkpoint)
		{
			HandDrawn = HandDrawn.For(config, context),
		};
		var closed = FlowchartCollapse.Closed(document, config.Dread.Collapse, context.CollapsedGroups);
		var (nodes, edges) = FlowchartData.Get(document, measure.Padding, flowchart.Curve, flowchart.StepDuration, flowchart.StepNumbers ?? false, closed);
		var direction = Direction(document.Direction);
		if (flowchart.InheritDir ?? false)
		{
			var directed = new List<FlowNode>(nodes.Count);
			foreach (var n in nodes)
			{
				directed.Add(n.IsGroup && n.Dir is null ? WithDir(n, direction) : n);
			}

			nodes = directed;
		}

		return (measure, nodes, edges, direction);
	}

	private static string Direction(string direction) => direction == "TD" ? "TB" : direction;

	private static double Spacing(double? value) => Truthy(value) ? value!.Value : 50;

	private static bool Truthy(double? value) => value is { } number && number != 0 && !double.IsNaN(number);

	private static FlowNode WithDir(FlowNode node, string dir) => new()
	{
		Id = node.Id,
		IsGroup = node.IsGroup,
		Label = node.Label,
		LabelType = node.LabelType,
		ParentId = node.ParentId,
		Shape = node.Shape,
		Dir = dir,
		Padding = node.Padding,
		DomId = node.DomId,
		Classes = node.Classes,
		CssStyles = node.CssStyles,
		CssCompiledStyles = node.CssCompiledStyles,
		ColorIndex = node.ColorIndex,
		IsSubgraph = node.IsSubgraph,
	};

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
		&& SvgValues.IsAllowedPaint(value.String)
			? value.String
			: null;
}
