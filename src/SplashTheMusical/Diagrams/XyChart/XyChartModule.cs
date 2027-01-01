using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// The XY chart of <c>packages/mermaid/src/diagrams/xychart</c>: the detector <c>/^\s*xychart(-beta)?/</c> of
/// <c>xychartDetector.ts</c>, the parser of <see cref="XyChartParser"/>, the writer of <see cref="XyChartWriter"/>, the
/// layout of <see cref="XyChartLayoutStep"/> and the renderer of <see cref="XyChartRenderer"/>. In a look that enhances
/// the type, <see cref="XyChartEnhancedLayoutStep"/> and <see cref="XyChartEnhancedRenderer"/> draw it. An XY chart has no
/// styles of its own.
/// </summary>
public sealed class XyChartModule : DiagramModule<XyChartDocument, XyChartLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static XyChartModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => XyChartAnimation.Scope((XyChartDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Entries(scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The biggest bars, ringed and breathing.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope) =>
		scope.Biggest.Count > 0 ? PointPick.Biggest : null;

	/// <remarks>A bar has its plot's colour, and a line plot its stroke.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		foreach (var shape in ((XyChartLayout)layout).Shapes)
		{
			var index = -1;
			for (var i = 0; i < shape.Owners.Count; i++)
			{
				if (shape.Owners[i] == element.Id)
				{
					index = i;
					break;
				}
			}

			if (index >= 0 && shape.Rects.Count > index)
			{
				return new(shape.Rects[index].Fill, null, null);
			}

			if (index >= 0 && shape.Paths.Count > 0)
			{
				return new(null, shape.Paths[0].Stroke, null);
			}
		}

		return default;
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => XyChartAnimation.Place((XyChartLayout)layout, element);

	internal override IReadOnlyDictionary<string, BarGeometry> Bars(DiagramLayout layout) => ((XyChartLayout)layout).Bars;

	/// <summary>What mermaid.js throws when <c>xychartRenderer.ts</c> reads the data of a chart with no plot.</summary>
	private const string NoPlotMessage = "Cannot read properties of undefined (reading 'data')";

	public override string DiagramType => "xychart";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("xychart", StringComparison.Ordinal);

	protected override XyChartDocument? AsDocument(MermaidDocument document) => document as XyChartDocument;

	protected override XyChartLayout? AsLayout(DiagramLayout layout) => layout as XyChartLayout;

	public override XyChartDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return XyChartParser.Parse(source, context);
	}

	public override void Write(XyChartDocument document, StringBuilder output) => XyChartWriter.Write(document, output);

	/// <summary>
	/// Fails where <c>xychartRenderer.ts</c>'s <c>draw</c> fails: on a chart with no plot, whose first plot's
	/// <c>data</c> it reads before it builds the chart, and on a data label whose value the first plot lacks.
	/// </summary>
	public override XyChartLayout Layout(XyChartDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		if (!document.Statements.Exists(s => s is XyChartPlot))
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, NoPlotMessage, 0, 0));
		}

		return context.Look.Enhances(DiagramType)
			? XyChartEnhancedLayoutStep.Run(document, context)
			: XyChartLayoutStep.Run(document, context.Config, context.TextMeasurer);
	}

	public override void Render(XyChartDocument document, XyChartLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Enhanced is { } enhanced)
		{
			XyChartEnhancedRenderer.Render(enhanced, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint);
			return;
		}

		XyChartRenderer.Render(layout, svg, context.Animation, context.States, context.Messages);
	}
}
