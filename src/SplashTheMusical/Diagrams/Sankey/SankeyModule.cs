using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>
/// The sankey diagram of <c>packages/mermaid/src/diagrams/sankey</c>: the detector <c>/^\s*sankey(-beta)?/</c> of
/// <c>sankeyDetector.ts</c>, the parser of <see cref="SankeyParser"/> and the writer of <see cref="SankeyWriter"/>.
/// The layout and the renderer draw nothing yet.
/// </summary>
public sealed class SankeyModule : DiagramModule<SankeyDocument, SankeyLayout>
{
	/// <summary>What d3-sankey throws when the links hold a cycle.</summary>
	private const string CircularLinkMessage = "circular link";

	public override string DiagramType => "sankey";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("sankey", StringComparison.Ordinal);

	public override SankeyDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return SankeyParser.Parse(source, context);
	}

	public override void Write(SankeyDocument document, StringBuilder output) => SankeyWriter.Write(document, output);

	/// <summary>Fails where <c>sankeyRenderer.ts</c>'s <c>draw</c> fails: on links that hold a cycle, which d3-sankey refuses.</summary>
	public override SankeyLayout Layout(SankeyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		if (SankeyDb.From(document).HasCircularLink())
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, CircularLinkMessage, 0, 0));
		}

		return new SankeyLayout();
	}

	public override void Render(SankeyDocument document, SankeyLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a sankey diagram. It has no parts yet.</summary>
public sealed class SankeyLayout() : DiagramLayout(0, 0);
