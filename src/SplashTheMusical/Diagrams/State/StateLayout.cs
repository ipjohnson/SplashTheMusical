using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.State;

/// <summary>
/// A laid out state diagram: the size of the root <c>svg</c>, its viewBox, and the drawing mermaid.js's dagre renderer
/// leaves, in which a composite state is a compound node, or a <c>g.root</c> of its own when no transition crosses its
/// border.
/// </summary>
public sealed class StateLayout : DiagramLayout
{
	internal StateLayout(
		double width,
		double? height,
		SvgViewBox viewBox,
		FlowchartDrawing root,
		FlowchartTitle? title,
		FlowchartStyle style,
		IReadOnlyList<DagreInput> dagreInputs,
		IReadOnlyList<StyleClass> classes)
		: base(width, height)
	{
		ViewBox = viewBox;
		Root = root;
		Title = title;
		Style = style;
		DagreInputs = dagreInputs;
		Classes = classes;
		ElementRules = FlowchartStyles.ElementRules(root);
	}

	internal override IReadOnlyList<StyleClass> Classes { get; }

	internal override IReadOnlyList<CssRule> ElementRules { get; }

	internal FlowchartDrawing Root { get; }

	internal FlowchartTitle? Title { get; }

	internal FlowchartStyle Style { get; }

	/// <summary>The graph of each call to dagre's <c>layout</c>, in call order.</summary>
	internal IReadOnlyList<DagreInput> DagreInputs { get; }

	/// <summary>
	/// The box of each state, composite state, region, note group, transition and transition label in the viewBox's
	/// space, by the ids of <see cref="StateData"/>: a transition and its label by <c>start --&gt; end</c>.
	/// </summary>
	internal IReadOnlyList<FlowchartBox> Boxes() => FlowchartLayout.BoxesOf(Root);
}

/// <summary>
/// <c>stateRenderer-v3-unified.ts</c>'s <c>draw</c>: <c>StateDB.getData</c>, laid out by <see cref="GraphDrawing"/> and
/// drawn by the renderer flowchart shares, then <c>insertTitle</c> and <c>setupViewPortForSVG</c> with a padding of 8.
/// </summary>
internal static class StateLayoutStep
{
	/// <summary><c>insertTitle</c>'s size, from the <c>statediagramTitleText</c> rule.</summary>
	private const double TitleFontSize = 18;

	private const double ViewPadding = 8;

	/// <param name="elk">The layout of the graph mermaid.js gives ELK, which takes the engine's place, or null.</param>
	public static StateLayout Run(StateDocument document, DiagramRenderContext context, Func<ElkGraph, ElkResult>? elk = null)
	{
		var config = context.Config;
		var state = config.State;
		var flowchart = config.Flowchart;
		var (measure, data, nodes, edges) = Data(document, context);
		if (data.Nodes.Exists(n => n.Shape is null))
		{
			// A state first met at a note takes the note statement's type, which is undefined, as its shape, and
			// insertNode refuses it.
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, "No such shape: undefined. Please check your syntax.", 0, 0));
		}

		var dagre = new FlowchartDagre(measure, FlowchartDagre.StateDiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		var root = GraphDrawing.Draw(measure, dagre, nodes, edges, data.RootDirection, Spacing(state.NodeSpacing), Spacing(state.RankSpacing), context, elk);
		var bounds = root.Bounds();
		if (bounds.IsEmpty)
		{
			bounds = new ShapeBounds(0, 0, 0, 0);
		}

		FlowchartTitle? title = null;
		if (context.OwnTitle(document.Title) is { Length: > 0 } titleText)
		{
			var y = -(state.TitleTopMargin ?? 25);
			var x = bounds.MinX + (bounds.Width / 2);
			var metrics = context.TextMeasurer.Measure(titleText, new Text.FontSpec(measure.Font.Family, TitleFontSize));
			title = new FlowchartTitle(titleText, x, y, "statediagramTitleText")
			{
				Box = new ShapeBounds(x - (metrics.Width / 2), y - metrics.Ascent, x + (metrics.Width / 2), y + metrics.Descent),
			};
			bounds = bounds.Union(title.Box);
		}

		var width = bounds.Width + (ViewPadding * 2);
		var height = bounds.Height + (ViewPadding * 2);
		var viewBox = new SvgViewBox(bounds.MinX - ViewPadding, bounds.MinY - ViewPadding, width, height);
		var style = new FlowchartStyle(
			FlowchartDagre.StateDiagramType,
			measure.Look,
			Theme(config, "mainBkg"),
			Theme(config, "nodeBorder"),
			Theme(config, "compositeTitleBackground"),
			Theme(config, "nodeBorder"),
			Theme(config, "transitionColor") ?? Theme(config, "lineColor"),
			Theme(config, "stateLabelColor") ?? Theme(config, "textColor"),
			measure.Font.Size)
		{
			Theme = config.Theme,
			Markers = MarkerDiagram.State,
			StateCorners = StateStyles.Corners(config, measure.Look),
			Gradient = FlowchartStyles.LookGradient(config),

			// An HTML label's span and p have the .edgeLabel background, and an SVG label's rect the .edgeLabel .label rect fill.
			EdgeLabelBackground = EdgeLabelBackground.Of(
				Theme(config, "edgeLabelBackground"),
				Theme(config, "labelBackgroundColor") ?? Theme(config, "edgeLabelBackground"),
				measure.EdgeHtmlLabels),
		};
		return new StateLayout(
			width,
			!(state.UseMaxWidth ?? true) ? height : null,
			viewBox,
			root,
			title,
			style,
			dagre.Inputs,
			StateStyles.Classes(data));
	}

	/// <summary>
	/// The nodes and edges of <see cref="StateData"/> as the renderer's layout data. <c>insertNode</c> draws a state's
	/// <c>rect</c>, which has <c>rx</c> and <c>ry</c>, as <c>roundedRect</c>. A note takes <c>flowchart.padding</c>.
	/// </summary>
	/// <summary>The graph mermaid.js's ELK layout gives ELK for the document.</summary>
	internal static ElkGraph ElkInput(StateDocument document, DiagramRenderContext context)
	{
		var (measure, data, nodes, edges) = Data(document, context);
		return new FlowchartElk(measure).Input(nodes, edges, data.RootDirection, context.Config);
	}

	private static (FlowchartMeasure Measure, StateData Data, List<FlowNode> Nodes, List<FlowEdge> Edges) Data(StateDocument document, DiagramRenderContext context)
	{
		var config = context.Config;
		var state = config.State;
		var measure = new FlowchartMeasure(config, context.SvgId, FlowchartDagre.StateDiagramType, context.TextMeasurer, null, (state.WrappingWidth, state.MinNodeWidth), context.Checkpoint)
		{
			HandDrawn = HandDrawn.For(config, context),
		};
		var data = StateData.From(document, measure.Look);

		// mermaid.js parses the source twice before it draws, once for getDiagramFromText and once in render, and each
		// parse's generateId draws from Math.random.
		measure.HandDrawn?.Skip(2 * data.GeneratedIds);
		var (nodes, edges) = Get(data, config.Flowchart.Padding, config.Flowchart.Curve);
		return (measure, data, nodes, edges);
	}

	private static (List<FlowNode> Nodes, List<FlowEdge> Edges) Get(StateData data, double? flowchartPadding, string? curve)
	{
		var nodes = new List<FlowNode>(data.Nodes.Count);
		foreach (var node in data.Nodes)
		{
			nodes.Add(new FlowNode
			{
				Id = node.Id,
				IsGroup = node.IsGroup,
				Label = node.Label[0],
				Description = Description(node.Label),
				// A note's group gets no labelType and no dir. Its note's edge crosses its border, so dagre never
				// lays it out on its own.
				LabelType = node.Shape == "noteGroup" ? FlowchartLabelType.String : FlowchartLabelType.Markdown,
				ParentId = node.ParentId,
				Shape = node.Shape is null or "rect" ? "roundedRect" : node.Shape,
				Dir = node.IsGroup && node.Shape != "noteGroup" ? node.Direction ?? "TB" : null,
				Padding = node.Padding ?? flowchartPadding ?? 0,
				DomId = node.DomId,
				Classes = node.CssClasses,
				CssStyles = node.CssStyles,
				CssCompiledStyles = node.CssCompiledStyles,
				ColorIndex = node.ColorIndex,
				IsSubgraph = node.IsGroup,
			});
		}

		var edges = new List<FlowEdge>(data.Edges.Count);
		for (var i = 0; i < data.Edges.Count; i++)
		{
			var edge = data.Edges[i];
			edges.Add(new FlowEdge
			{
				Id = edge.Id,
				Index = i,
				Start = edge.Start,
				End = edge.End,
				Label = edge.Label,
				LabelType = FlowchartLabelType.Markdown,
				ArrowTypeStart = "none",
				ArrowTypeEnd = edge.ArrowTypeEnd,
				Curve = curve,
				Classes = edge.IsNoteEdge ? "transition note-edge" : "transition",
				Styles = ["fill:none"],
				Pattern = edge.IsNoteEdge ? "dashed" : null,
			});
		}

		return (nodes, edges);
	}

	private static string[] Description(IReadOnlyList<string> label)
	{
		var description = new string[Math.Max(0, label.Count - 1)];
		for (var i = 0; i < description.Length; i++)
		{
			description[i] = label[i + 1];
		}

		return description;
	}

	private static double Spacing(double? value) => value is { } number && number != 0 && !double.IsNaN(number) ? number : 50;

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
		&& SvgValues.IsAllowedPaint(value.String)
			? value.String
			: null;
}
