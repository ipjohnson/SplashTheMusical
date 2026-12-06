using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// The Ishikawa diagram of <c>packages/mermaid/src/diagrams/ishikawa</c>: the detector <c>/^\s*ishikawa(-beta)?\b/i</c>,
/// the parser of <see cref="IshikawaParser"/> and the writer of <see cref="IshikawaWriter"/>. It does not draw yet, so
/// its layout and its renderer throw <see cref="NotSupportedException"/>.
/// </summary>
public sealed class IshikawaModule : DiagramModule<IshikawaDocument, IshikawaLayout>
{
	public override string DiagramType => "ishikawa";

	public override bool Detect(ReadOnlySpan<char> text) => IshikawaLexer.KeywordLength(text) > 0;

	public override IshikawaDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return IshikawaParser.Parse(source, context);
	}

	public override void Write(IshikawaDocument document, StringBuilder output) => IshikawaWriter.Write(document, output);

	public override IshikawaLayout Layout(IshikawaDocument document, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);

	public override void Render(IshikawaDocument document, IshikawaLayout layout, SvgWriter svg, DiagramRenderContext context) => throw new DiagramNotDrawnException(DiagramType);
}

/// <summary>The layout of an Ishikawa diagram. It has no parts yet.</summary>
public sealed class IshikawaLayout() : DiagramLayout(0, 0);
