using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The use case diagram of <c>packages/mermaid/src/diagrams/usecase</c>: the detector of <c>usecaseDetector.ts</c>,
/// <c>usecase-beta</c> followed by a space or the end, the parser of <see cref="UsecaseParser"/> and the writer of
/// <see cref="UsecaseWriter"/>. The layout and the renderer draw nothing yet.
/// </summary>
public sealed class UsecaseModule : DiagramModule<UsecaseDocument, UsecaseLayout>
{
	public override string DiagramType => "usecase";

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith("usecase-beta", StringComparison.Ordinal)
		&& (text.Length == "usecase-beta".Length || char.IsWhiteSpace(text["usecase-beta".Length]));

	public override UsecaseDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return UsecaseParser.Parse(source, context);
	}

	public override void Write(UsecaseDocument document, StringBuilder output) => UsecaseWriter.Write(document, output);

	public override UsecaseLayout Layout(UsecaseDocument document, DiagramRenderContext context) => new();

	public override void Render(UsecaseDocument document, UsecaseLayout layout, SvgWriter svg, DiagramRenderContext context) { }
}

/// <summary>The layout of a use case diagram. It has no parts yet.</summary>
public sealed class UsecaseLayout() : DiagramLayout(0, 0);
