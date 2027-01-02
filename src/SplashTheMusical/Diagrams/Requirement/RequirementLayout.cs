// Upstream: packages/mermaid/src/diagrams/requirement/requirementRenderer.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Requirement;

/// <summary>
/// A laid out requirement diagram: the size of the root <c>svg</c>, its viewBox, and the drawing mermaid.js's dagre
/// renderer leaves.
/// </summary>
public sealed class RequirementLayout : DiagramLayout
{
	internal RequirementLayout(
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
}

/// <summary>
/// <c>requirementRenderer.ts</c>'s <c>draw</c>: <c>RequirementDB.getData</c>, laid out by <see cref="GraphDrawing"/>,
/// with the <c>state</c> config's <c>nodeSpacing</c> and <c>rankSpacing</c>, 50 when unset, under dagre, and drawn by the renderer flowchart
/// shares, then <c>insertTitle</c> with <c>state.titleTopMargin</c> and <c>setupViewPortForSVG</c> with a padding of 8
/// and <c>state.useMaxWidth</c>. The renderer reads the <c>state</c> config, not the <c>requirement</c> one.
/// </summary>
internal static class RequirementLayoutStep
{
	/// <summary>The detector id, which the renderer's ids and marker ids carry.</summary>
	public const string DiagramType = "requirement";

	private const double ViewPadding = 8;

	/// <summary>The graph mermaid.js's ELK layout gives ELK for the document.</summary>
	internal static ElkGraph ElkInput(RequirementDocument document, DiagramRenderContext context)
	{
		var (measure, db, nodes, edges) = Data(document, context);
		return new FlowchartElk(measure).Input(nodes, edges, db.Direction, context.Config);
	}

	private static (FlowchartMeasure Measure, RequirementDb Db, List<FlowNode> Nodes, List<FlowEdge> Edges) Data(RequirementDocument document, DiagramRenderContext context)
	{
		var config = context.Config;
		var measure = new FlowchartMeasure(config, context.SvgId, DiagramType, context.TextMeasurer, checkpoint: context.Checkpoint)
		{
			HandDrawn = HandDrawn.For(config, context),
		};
		var db = RequirementDb.From(document);
		var configFont = new FontSpec((config.FontFamily ?? "Arial").TrimEnd(';'), config.FontSize ?? 12);
		var (nodes, edges) = RequirementData.Get(db, config.Flowchart.Curve, configFont);
		return (measure, db, nodes, edges);
	}

	/// <param name="elk">The layout of the graph mermaid.js gives ELK, which takes the engine's place, or null.</param>
	public static RequirementLayout Run(RequirementDocument document, DiagramRenderContext context, Func<ElkGraph, ElkResult>? elk = null)
	{
		var config = context.Config;
		var state = config.State;
		var flowchart = config.Flowchart;
		var (measure, db, nodes, edges) = Data(document, context);
		var dagre = new FlowchartDagre(measure, DiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		var root = GraphDrawing.Draw(measure, dagre, nodes, edges, db.Direction, state.NodeSpacing ?? 50, state.RankSpacing ?? 50, context, elk);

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
			var metrics = context.TextMeasurer.Measure(titleText, new FontSpec(measure.Font.Family, measure.Font.Size));
			title = new FlowchartTitle(titleText, x, y, "requirementDiagramTitleText")
			{
				Box = new ShapeBounds(x - (metrics.Width / 2), y - Math.Floor(metrics.Ascent + 0.5), x + (metrics.Width / 2), y + Math.Floor(metrics.Descent + 0.5)),
			};
			bounds = bounds.Union(title.Box);
		}

		var width = bounds.Width + (ViewPadding * 2);
		var height = bounds.Height + (ViewPadding * 2);
		var viewBox = new SvgViewBox(bounds.MinX - ViewPadding, bounds.MinY - ViewPadding, width, height);
		var style = new FlowchartStyle(
			DiagramType,
			measure.Look,
			Theme(config, "mainBkg"),
			Theme(config, "nodeBorder"),
			Theme(config, "clusterBkg") ?? Theme(config, "mainBkg"),
			Theme(config, "clusterBorder") ?? Theme(config, "nodeBorder"),
			Theme(config, "lineColor"),
			Theme(config, "nodeTextColor") ?? Theme(config, "textColor"),
			measure.Font.Size)
		{
			Theme = config.Theme,
			Markers = MarkerDiagram.Requirement,
			Gradient = FlowchartStyles.LookGradient(config),
			MarkerStrokeWidth = FlowchartStyles.StrokeWidth(config),

			// An HTML label's div has the .labelBkg background, and an SVG label's rect the .edgeLabel .label rect fill.
			EdgeLabelBackground = EdgeLabelBackground.Of(
				Theme(config, "requirementEdgeLabelBackground") ?? Theme(config, "edgeLabelBackground"),
				Theme(config, "edgeLabelBackground"),
				measure.EdgeHtmlLabels),
		};
		return new RequirementLayout(
			width,
			!(state.UseMaxWidth ?? true) ? height : null,
			viewBox,
			root,
			title,
			style,
			dagre.Inputs,

			// requirementRenderer has no getClasses, so createCssStyles writes no classDef rules.
			[]);
	}

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
		&& SvgValues.IsAllowedPaint(value.String)
			? value.String
			: null;
}
