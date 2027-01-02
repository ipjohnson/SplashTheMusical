// Upstream: packages/mermaid/src/diagrams/er/erRenderer-unified.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Layout.Markers;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Er;

/// <summary>
/// A laid out entity relationship diagram: the size of the root <c>svg</c>, its viewBox, and the drawing mermaid.js's
/// dagre renderer leaves, in which a subgraph is a compound node, or a <c>g.root</c> of its own when no relationship
/// crosses its border.
/// </summary>
public sealed class ErLayout : DiagramLayout
{
	internal ErLayout(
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

	/// <summary>The drawing of the enhanced layout, which stands for <see cref="Root"/>, or <c>null</c> in mermaid.js's layout.</summary>
	internal ErEnhancedDrawing? Enhanced { get; init; }

	internal FlowchartStyle Style { get; }

	/// <summary>The graph of each call to dagre's <c>layout</c>, in call order.</summary>
	internal IReadOnlyList<DagreInput> DagreInputs { get; }
}

/// <summary>
/// <c>erRenderer-unified.ts</c>'s <c>draw</c>: <c>ErDB.getData</c>, laid out by <see cref="GraphDrawing"/>, with
/// <c>er.nodeSpacing</c> and <c>er.rankSpacing</c> under dagre, and drawn by the renderer flowchart shares, then <c>insertTitle</c>
/// and <c>setupViewPortForSVG</c> with a padding of 8.
/// </summary>
internal static class ErLayoutStep
{
	private const double ViewPadding = 8;

	/// <summary>The default of <c>er.nodeSpacing</c>, which mermaid.js reads under dagre alone.</summary>
	private const double DagreNodeSpacing = 140;

	/// <summary>
	/// The room between two entities side by side in STM's own layout, which is what the other graph diagrams have.
	/// With mermaid's 140 the drawings were about 1.4 times as wide as mermaid's own under ELK, which does not read it.
	/// </summary>
	private const double DreadNodeSpacing = 50;

	/// <summary>The size of the ER stylesheet's <c>.edgeLabel .label</c> rule.</summary>
	private const double EdgeLabelFontSize = 14;

	/// <param name="elk">The layout of the graph mermaid.js gives ELK, which takes the engine's place, or null.</param>
	public static ErLayout Run(ErDocument document, DiagramRenderContext context, Func<ElkGraph, ElkResult>? elk = null)
	{
		var config = context.Config;
		var flowchart = config.Flowchart;
		var (measure, db, nodes, edges) = Data(document, context);
		var dagre = new FlowchartDagre(measure, FlowchartDagre.ErDiagramType, flowchart.SubGraphTitleMargin.Top ?? 0, flowchart.SubGraphTitleMargin.Bottom ?? 0, context);
		return Finish(document, context, measure, db, dagre, nodes, edges, elk);
	}

	/// <summary>The graph mermaid.js's ELK layout gives ELK for the document.</summary>
	internal static ElkGraph ElkInput(ErDocument document, DiagramRenderContext context)
	{
		var (measure, db, nodes, edges) = Data(document, context);
		return new FlowchartElk(measure).Input(nodes, edges, db.Direction, context.Config);
	}

	private static (FlowchartMeasure Measure, ErDb Db, List<FlowNode> Nodes, List<FlowEdge> Edges) Data(ErDocument document, DiagramRenderContext context)
	{
		var config = context.Config;
		var er = config.Er;
		var measure = new FlowchartMeasure(config, context.SvgId, FlowchartDagre.ErDiagramType, context.TextMeasurer, checkpoint: context.Checkpoint)
		{
			HandDrawn = HandDrawn.For(config, context),
			ErBox = new ErBoxSettings(
				er.DiagramPadding ?? 10,
				er.EntityPadding ?? 6,
				er.MinEntityWidth ?? 0,
				Theme(config, "rowOdd"),
				Theme(config, "rowEven"),
				Theme(config, "nodeBorder"),
				!(config.HtmlLabels ?? false),
				new FontSpec((config.FontFamily ?? "Arial").TrimEnd(';'), config.FontSize ?? 12)),
			EdgeLabelFontSize = EdgeLabelFontSize,
		};
		var db = ErDb.From(document);
		var (nodes, edges) = ErData.Get(db);
		return (measure, db, nodes, edges);
	}

	private static ErLayout Finish(ErDocument document, DiagramRenderContext context, FlowchartMeasure measure, ErDb db, FlowchartDagre dagre, List<FlowNode> nodes, List<FlowEdge> edges, Func<ElkGraph, ElkResult>? elk)
	{
		var config = context.Config;
		var er = config.Er;
		var root = GraphDrawing.Draw(measure, dagre, nodes, edges, db.Direction, NodeSpacing(context, elk), Spacing(er.RankSpacing, 80), context, elk);

		var bounds = root.Bounds();
		if (bounds.IsEmpty)
		{
			bounds = new ShapeBounds(0, 0, 0, 0);
		}

		FlowchartTitle? title = null;
		if (context.OwnTitle(document.Title) is { Length: > 0 } titleText)
		{
			var y = -(er.TitleTopMargin ?? 25);
			title = new FlowchartTitle(titleText, bounds.MinX + (bounds.Width / 2), y, "erDiagramTitleText");
			var metrics = context.TextMeasurer.Measure(titleText, new Text.FontSpec(measure.Font.Family, measure.Font.Size));
			bounds = bounds.Union(new ShapeBounds(title.X - (metrics.Width / 2), y - Math.Floor(metrics.Ascent + 0.5), title.X + (metrics.Width / 2), y + Math.Floor(metrics.Descent + 0.5)));
		}

		var width = bounds.Width + (ViewPadding * 2);
		var height = bounds.Height + (ViewPadding * 2);
		var viewBox = new SvgViewBox(bounds.MinX - ViewPadding, bounds.MinY - ViewPadding, width, height);
		var style = new FlowchartStyle(
			FlowchartDagre.ErDiagramType,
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
			Markers = MarkerDiagram.Er,
			Gradient = FlowchartStyles.LookGradient(config),
			MarkerStrokeWidth = FlowchartStyles.StrokeWidth(config),

			// An HTML label's div has the .labelBkg background, and an SVG label's rect the .edgeLabel .label rect fill.
			EdgeLabelBackground = EdgeLabelBackground.Of(ErStyles.HtmlLabelBackground(config), Theme(config, ErStyles.EdgeLabelBackgroundName(config)), measure.EdgeHtmlLabels),
		};
		return new ErLayout(
			width,
			!(er.UseMaxWidth ?? true) ? height : null,
			viewBox,
			root,
			title,
			style,
			dagre.Inputs,

			// erRenderer-unified has no getClasses, so createCssStyles writes no classDef rules.
			[]);
	}

	/// <summary>
	/// <c>conf?.nodeSpacing || 140</c>, or <see cref="DreadNodeSpacing"/> in STM's own layout when neither the site nor
	/// the diagram sets <c>er.nodeSpacing</c>.
	/// </summary>
	private static double NodeSpacing(DiagramRenderContext context, Func<ElkGraph, ElkResult>? elk)
	{
		var given = Spacing(context.Config.Er.NodeSpacing, DagreNodeSpacing);
		if (given != DagreNodeSpacing || elk is not null || GraphLayoutChoice.HostEngine(context.Config.Layout, context) is not DreadLayoutEngine)
		{
			return given;
		}

		var key = context.Styles.Key;
		return Sets(key.Site.Initialized.Delta) || Sets(key.DocumentConfig) ? given : DreadNodeSpacing;
	}

	private static bool Sets(MermaidValue config) => config["er"]?["nodeSpacing"] is not null;

	/// <summary><c>conf?.nodeSpacing || 140</c> and <c>conf?.rankSpacing || 80</c>.</summary>
	private static double Spacing(double? value, double fallback) => value is { } number && number != 0 && !double.IsNaN(number) ? number : fallback;

	private static string? Theme(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
		&& variables.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
		&& SvgValues.IsAllowedPaint(value.String)
			? value.String
			: null;
}
