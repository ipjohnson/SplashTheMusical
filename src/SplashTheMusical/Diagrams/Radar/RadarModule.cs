using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// The radar chart of <c>packages/mermaid/src/diagrams/radar</c>: the detector <c>/^\s*radar-beta/</c> of
/// <c>detector.ts</c>, the parser of <see cref="RadarParser"/> and the writer of <see cref="RadarWriter"/>, the layout
/// of <see cref="RadarLayoutStep"/> and the renderer of <see cref="RadarRenderer"/>, which port <c>renderer.ts</c>,
/// and the styles of <see cref="RadarStyles"/>.
/// </summary>
public sealed class RadarModule : DiagramModule<RadarDocument, RadarLayout>, IDiagramStyles
{
	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => RadarStyles.Rules(config);

	public override string DiagramType => "radar";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("radar-beta", StringComparison.Ordinal);

	public override RadarDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return RadarParser.Parse(source, context);
	}

	public override void Write(RadarDocument document, StringBuilder output) => RadarWriter.Write(document, output);

	public override RadarLayout Layout(RadarDocument document, DiagramRenderContext context) => RadarLayoutStep.Run(document, context);

	public override void Render(RadarDocument document, RadarLayout layout, SvgWriter svg, DiagramRenderContext context) => RadarRenderer.Render(layout, svg);
}
