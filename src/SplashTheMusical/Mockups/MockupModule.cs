using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The module of the diagram type <c>mockup</c>, STM's own type that docs/mockup.md designs. <see cref="Mermaid.CoreModules"/>
/// does not list it, so only a <see cref="Mermaid"/> that is given it, as <see cref="Mockup.Default"/> is, reads the keyword.
/// </summary>
internal sealed class MockupModule : DiagramModule<MockupDocument, MockupLayout>
{
	internal static MockupModule Instance { get; } = new();

	public override string DiagramType => MockupDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith(MockupDocument.Type, StringComparison.Ordinal)
		&& (text.Length == MockupDocument.Type.Length || char.IsWhiteSpace(text[MockupDocument.Type.Length]));

	public override MockupDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return MockupParser.Parse(source, context);
	}

	public override void Write(MockupDocument document, StringBuilder output) =>
		throw new NotSupportedException("STM does not write a mockup as text yet.");

	public override MockupLayout Layout(MockupDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return MockupLayoutStep.Run(document, context);
	}

	public override void Render(MockupDocument document, MockupLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		MockupRenderer.Draw(layout, svg, context);
	}
}
