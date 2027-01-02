// Upstream: packages/mermaid/src/diagrams/agentflow/renderer.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Agentflow;

/// <summary>
/// A laid out agentflow diagram: the size of the root <c>svg</c>, its viewBox, and the drawing mermaid.js's common
/// layout renderer leaves.
/// </summary>
public sealed class AgentflowLayout : DiagramLayout
{
	internal AgentflowLayout(
		double width,
		double? height,
		SvgViewBox viewBox,
		FlowchartDrawing root,
		FlowchartTitle? title,
		ShapeBounds titleBox,
		FlowchartStyle style,
		IReadOnlyList<StyleClass> classes)
		: base(width, height)
	{
		ViewBox = viewBox;
		Root = root;
		Title = title;
		TitleBox = titleBox;
		Style = style;
		Classes = classes;
		ElementRules = FlowchartStyles.ElementRules(root);
	}

	internal override IReadOnlyList<StyleClass> Classes { get; }

	internal override IReadOnlyList<CssRule> ElementRules { get; }

	internal FlowchartDrawing Root { get; }

	internal FlowchartTitle? Title { get; }

	/// <summary>The box of the title's text, or <see cref="ShapeBounds.None"/> without a title.</summary>
	internal ShapeBounds TitleBox { get; }

	internal FlowchartStyle Style { get; }
}

/// <summary>
/// <c>renderer.ts</c>'s <c>draw</c>: <c>AgentFlowDB.getData</c>, laid out by <see cref="GraphDrawing"/> with the
/// <c>agentflow</c> config's <c>nodeSpacing</c> and <c>rankSpacing</c>, 50 when unset or 0, and drawn by the renderer
/// flowchart shares with the markers <c>point</c>, <c>circle</c>, <c>cross</c> and <c>hierarchy</c>, then
/// <c>insertTitle</c> with <c>agentflow.titleTopMargin</c> and <c>setupViewPortForSVG</c> with
/// <c>agentflow.diagramPadding</c> and <c>agentflow.useMaxWidth</c>.
/// </summary>
internal static class AgentflowLayoutStep
{
	/// <summary>The detector id, which the renderer's ids and marker ids carry.</summary>
	public const string DiagramType = "agentflow";

	/// <summary>The size of the title's text, from the <c>agentflowTitleText</c> rule.</summary>
	private const double TitleFontSize = 18;

	/// <summary>The graph mermaid.js's ELK layout gives ELK for the document.</summary>
	internal static ElkGraph ElkInput(AgentflowDocument document, DiagramRenderContext context)
	{
		var (measure, nodes, edges) = Data(document, context);
		return new FlowchartElk(measure).Input(nodes, edges, document.Direction, context.Config);
	}

	private static (FlowchartMeasure Measure, List<FlowNode> Nodes, List<FlowEdge> Edges) Data(AgentflowDocument document, DiagramRenderContext context)
	{
		var config = context.Config;
		var agentflow = config.Agentflow;
		var measure = new FlowchartMeasure(
			config,
			context.SvgId,
			DiagramType,
			context.TextMeasurer,
			nodeLabels: (agentflow.WrappingWidth, agentflow.MinNodeWidth),
			checkpoint: context.Checkpoint)
		{
			HandDrawn = HandDrawn.For(config, context),
		};
		var (nodes, edges) = AgentflowData.Get(document, config);
		return (measure, nodes, edges);
	}

	/// <param name="elk">The layout of the graph mermaid.js gives ELK, which takes the engine's place, or null.</param>
	public static AgentflowLayout Run(AgentflowDocument document, DiagramRenderContext context, Func<ElkGraph, ElkResult>? elk = null)
	{
		var config = context.Config;
		var agentflow = config.Agentflow;
		var flowchart = config.Flowchart;
		var (measure, nodes, edges) = Data(document, context);
		var painter = new FlowchartDagre(measure, DiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		var root = GraphDrawing.Draw(measure, painter, nodes, edges, document.Direction, Spacing(agentflow.NodeSpacing), Spacing(agentflow.RankSpacing), context, elk);

		var bounds = root.Bounds();
		if (bounds.IsEmpty)
		{
			bounds = new ShapeBounds(0, 0, 0, 0);
		}

		FlowchartTitle? title = null;
		var titleBox = ShapeBounds.None;
		if (context.OwnTitle(document.Title) is { Length: > 0 } titleText)
		{
			var y = -(agentflow.TitleTopMargin ?? 0);
			title = new FlowchartTitle(titleText, bounds.MinX + (bounds.Width / 2), y, "agentflowTitleText");
			var metrics = context.TextMeasurer.Measure(titleText, new FontSpec(measure.Font.Family, TitleFontSize));
			titleBox = new ShapeBounds(title.X - (metrics.Width / 2), y - metrics.Ascent, title.X + (metrics.Width / 2), y + metrics.Descent);
			bounds = bounds.Union(titleBox);
		}

		var padding = agentflow.DiagramPadding ?? 8;
		var width = bounds.Width + (padding * 2);
		var height = bounds.Height + (padding * 2);
		var viewBox = new SvgViewBox(bounds.MinX - padding, bounds.MinY - padding, width, height);
		var style = context.Styles.LayoutValue((Config: config, Measure: measure), static s => Style(s.Config, s.Measure), static value => value as FlowchartStyle);
		return new AgentflowLayout(
			width,
			!(agentflow.UseMaxWidth ?? true) ? height : null,
			viewBox,
			root,
			title,
			titleBox,
			style,
			AgentflowStyles.Classes(document));
	}

	/// <summary><c>conf?.nodeSpacing || 50</c>.</summary>
	private static double Spacing(double? value) => value is { } spacing && spacing != 0 && !double.IsNaN(spacing) ? spacing : 50;

	// It depends on the config alone, so the render's styles keep it.
	private static FlowchartStyle Style(MermaidConfig config, FlowchartMeasure measure) =>
		new(
			DiagramType,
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
			Markers = MarkerDiagram.Agentflow,

			// An HTML label's span and p have the .edgeLabel background, and an SVG label's rect the .edgeLabel rect fill.
			EdgeLabelBackground = EdgeLabelBackground.Of(Theme(config, "edgeLabelBackground"), Theme(config, "edgeLabelBackground"), measure.EdgeHtmlLabels),
			PictureLabelBackground = PictureLabelBackground.Of(Theme(config, "edgeLabelBackground")),
		};

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
		&& SvgValues.IsAllowedPaint(value.String)
			? value.String
			: null;
}
