using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// The XY chart of <c>packages/mermaid/src/diagrams/xychart</c>: the detector <c>/^\s*xychart(-beta)?/</c> of
/// <c>xychartDetector.ts</c>, the parser of <see cref="XyChartParser"/>, the writer of <see cref="XyChartWriter"/>, the
/// layout of <see cref="XyChartLayoutStep"/> and the renderer of <see cref="XyChartRenderer"/>. An XY chart has no
/// styles of its own.
/// </summary>
public sealed class XyChartModule : DiagramModule<XyChartDocument, XyChartLayout>
{
	/// <summary>What mermaid.js throws when <c>xychartRenderer.ts</c> reads the data of a chart with no plot.</summary>
	private const string NoPlotMessage = "Cannot read properties of undefined (reading 'data')";

	public override string DiagramType => "xychart";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("xychart", StringComparison.Ordinal);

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

		return XyChartLayoutStep.Run(document, context.Config, context.TextMeasurer);
	}

	public override void Render(XyChartDocument document, XyChartLayout layout, SvgWriter svg, DiagramRenderContext context) =>
		XyChartRenderer.Render(layout, svg);
}
