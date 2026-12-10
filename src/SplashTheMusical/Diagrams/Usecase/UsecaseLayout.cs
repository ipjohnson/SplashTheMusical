// Upstream: packages/mermaid/src/diagrams/usecase/usecaseRenderer.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Layered;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// A laid out use case diagram: the size of the root <c>svg</c>, its viewBox, and the drawing of the renderer the graph
/// diagrams share.
/// </summary>
public sealed class UsecaseLayout : DiagramLayout
{
	internal UsecaseLayout(
		double width,
		double? height,
		SvgViewBox viewBox,
		FlowchartDrawing root,
		FlowchartTitle? title,
		FlowchartStyle style,
		IReadOnlyList<StyleClass> classes)
		: base(width, height)
	{
		ViewBox = viewBox;
		Root = root;
		Title = title;
		Style = style;
		Classes = classes;
		ElementRules = FlowchartStyles.ElementRules(root);
	}

	internal override IReadOnlyList<StyleClass> Classes { get; }

	internal override IReadOnlyList<CssRule> ElementRules { get; }

	internal FlowchartDrawing Root { get; }

	internal FlowchartTitle? Title { get; }

	internal FlowchartStyle Style { get; }
}

/// <summary>
/// <c>usecaseRenderer.ts</c>'s <c>draw</c>: <c>getData</c> and <c>prepareUsecaseLayoutData</c>, laid out by
/// <see cref="GraphDrawing"/> with the <c>usecase</c> config's <c>nodeSpacing</c> and <c>rankSpacing</c> under dagre,
/// drawn by the renderer the graph diagrams share, then <c>insertTitle</c> with a top margin of 0 and
/// <c>setupViewPortForSVG</c> with <c>usecase.diagramPadding</c> and <c>usecase.useMaxWidth</c>. Labels are measured in
/// the fonts the <c>usecase</c> config gives actors and use cases, and edge labels in the 10px of the
/// <c>.edgeLabel</c> rule.
/// </summary>
internal static class UsecaseLayoutStep
{
	/// <summary>The detector id, which the renderer's ids and marker ids carry.</summary>
	public const string DiagramType = "usecase";

	/// <summary>The <c>font-size</c> of the <c>.edgeLabel</c> rule.</summary>
	public const double EdgeLabelFontSize = 10;

	/// <summary>The graph mermaid.js's ELK layout gives ELK for the document.</summary>
	internal static ElkGraph ElkInput(UsecaseDocument document, DiagramRenderContext context)
	{
		var (measure, db, nodes, edges) = Data(document, context);
		return new FlowchartElk(measure).Input(nodes, edges, db.Direction, context.Config);
	}

	private static (FlowchartMeasure Measure, UsecaseDb Db, List<FlowNode> Nodes, List<FlowEdge> Edges) Data(UsecaseDocument document, DiagramRenderContext context)
	{
		var config = context.Config;
		var usecase = config.Usecase;
		var measure = new FlowchartMeasure(
			config,
			context.SvgId,
			DiagramType,
			context.TextMeasurer,
			nodeLabels: (usecase.WrappingWidth, usecase.MinNodeWidth),
			checkpoint: context.Checkpoint)
		{
			EdgeLabelFontSize = EdgeLabelFontSize,
			EdgeLabelPaddingX = 2,
			HandDrawn = HandDrawn.For(config, context),
		};
		var db = UsecaseModelBuilder.Build(document) ?? throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, "The use case diagram's model is invalid.", 0, 0));
		var actorFont = Font(measure, usecase.ActorFontFamily, usecase.ActorFontSize ?? 14, usecase.ActorFontWeight);
		var usecaseFont = Font(measure, usecase.UsecaseFontFamily, usecase.UsecaseFontSize ?? 12, usecase.UsecaseFontWeight);
		var (nodes, edges) = UsecaseData.Get(db, actorFont, usecaseFont, config.Flowchart.WrappingWidth);
		return (measure, db, nodes, edges);
	}

	/// <summary>The font of a <c>var(--mermaid-usecase-*-font-family, ...)</c> rule, which the <c>usecase</c> config sets on the root.</summary>
	private static FlowchartFont Font(FlowchartMeasure measure, string? family, double size, string? weight) =>
		new(measure.Font.Measurer, string.IsNullOrWhiteSpace(family) ? measure.Font.Family : family.TrimEnd(';'), size)
		{
			Checkpoint = measure.Font.Checkpoint,
			Bold = weight is "bold" or "bolder" || (int.TryParse(weight, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var number) && number >= 600),
		};

	/// <param name="elk">The layout of the graph mermaid.js gives ELK, which takes the engine's place, or null.</param>
	public static UsecaseLayout Run(UsecaseDocument document, DiagramRenderContext context, Func<ElkGraph, LayeredLayout>? elk = null)
	{
		var config = context.Config;
		var usecase = config.Usecase;
		var flowchart = config.Flowchart;
		var (measure, db, nodes, edges) = Data(document, context);
		var painter = new FlowchartDagre(measure, DiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		var root = nodes.Count == 0
			? new FlowchartDrawing()
			: GraphDrawing.Draw(measure, painter, nodes, edges, db.Direction, usecase.NodeSpacing ?? 50, usecase.RankSpacing ?? 50, context, elk);

		var bounds = root.Bounds();
		if (bounds.IsEmpty)
		{
			bounds = new ShapeBounds(0, 0, 0, 0);
		}

		FlowchartTitle? title = null;
		if (!string.IsNullOrEmpty(document.Title))
		{
			const double y = 0;
			title = new FlowchartTitle(document.Title, bounds.MinX + (bounds.Width / 2), y, "usecaseDiagramTitleText");
			var metrics = context.TextMeasurer.Measure(document.Title, new FontSpec(measure.Font.Family, measure.Font.Size));
			bounds = bounds.Union(new ShapeBounds(title.X - (metrics.Width / 2), y - Math.Floor(metrics.Ascent + 0.5), title.X + (metrics.Width / 2), y + Math.Floor(metrics.Descent + 0.5)));
		}

		var padding = usecase.DiagramPadding ?? 20;
		var width = bounds.Width + (padding * 2);
		var height = bounds.Height + (padding * 2);
		var viewBox = new SvgViewBox(bounds.MinX - padding, bounds.MinY - padding, width, height);
		var style = new FlowchartStyle(
			DiagramType,
			measure.Look,
			Theme(config, "mainBkg"),
			Theme(config, "nodeBorder"),
			Theme(config, "usecaseBoundaryBkg") ?? Theme(config, "clusterBkg"),
			Theme(config, "usecaseBoundaryBorder") ?? Theme(config, "clusterBorder"),
			Theme(config, "lineColor"),
			Theme(config, "primaryTextColor") ?? Theme(config, "textColor"),
			measure.Font.Size)
		{
			Theme = config.Theme,
			Markers = MarkerDiagram.Usecase,
			Gradient = FlowchartStyles.LookGradient(config),
			EdgeLabelFontSize = EdgeLabelFontSize,
			EdgeLabelBackground = EdgeLabelBackground.Of(Theme(config, "edgeLabelBackground"), Theme(config, "edgeLabelBackground"), measure.EdgeHtmlLabels),
		};
		return new UsecaseLayout(
			width,
			usecase.UseMaxWidth == false ? height : null,
			viewBox,
			root,
			title,
			style,
			[]);
	}

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
		&& SvgValues.IsAllowedPaint(value.String)
			? value.String
			: null;
}
