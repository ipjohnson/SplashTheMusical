using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams;

/// <summary>An <see cref="IDiagramModule"/> for one document class and one layout class.</summary>
public abstract class DiagramModule<TDocument, TLayout> : DiagramModuleBase
	where TDocument : MermaidDocument
	where TLayout : DiagramLayout
{
	/// <inheritdoc cref="IDiagramModule.ParseDocument"/>
	public abstract TDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context);

	/// <inheritdoc cref="IDiagramModule.WriteDocument"/>
	public abstract void Write(TDocument document, StringBuilder output);

	/// <inheritdoc cref="IDiagramModule.LayoutDocument"/>
	public abstract TLayout Layout(TDocument document, DiagramRenderContext context);

	/// <inheritdoc cref="IDiagramModule.RenderDocument"/>
	public abstract void Render(TDocument document, TLayout layout, SvgWriter svg, DiagramRenderContext context);

	/// <summary><paramref name="document"/> as a <typeparamref name="TDocument"/>, or <c>null</c> when it is of another class.</summary>
	protected abstract TDocument? AsDocument(MermaidDocument document);

	/// <summary><paramref name="layout"/> as a <typeparamref name="TLayout"/>, or <c>null</c> when it is of another class.</summary>
	protected abstract TLayout? AsLayout(DiagramLayout layout);

	public override MermaidDocument? ParseDocument(ReadOnlySpan<char> source, DiagramParseContext context) => Parse(source, context);

	public override void WriteDocument(MermaidDocument document, StringBuilder output) => Write(Cast(document), output);

	public override DiagramLayout LayoutDocument(MermaidDocument document, DiagramRenderContext context) => Layout(Cast(document), context);

	public override void RenderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) =>
		Render(
			Cast(document),
			AsLayout(layout) ?? throw new ArgumentException($"The layout is not one the {DiagramType} module's layout step makes.", nameof(layout)),
			svg,
			context);

	private TDocument Cast(MermaidDocument document) =>
		AsDocument(document) ?? throw new ArgumentException($"A {document.DiagramType} document is not one the {DiagramType} module reads.", nameof(document));
}
