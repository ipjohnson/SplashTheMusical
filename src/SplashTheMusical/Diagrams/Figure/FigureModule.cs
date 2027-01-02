using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// The module of the diagram type <c>figure</c>, STM's own type that <c>docs/figure.md</c> designs. It parses and writes
/// a figure with a main path, with questions over their outcomes, with tracks on shared stages, with lanes on one clock or
/// with a map or with blocks inside blocks.
/// <see cref="FigureLayoutStep"/> lays it out with the frame around it, and <see cref="FigureRenderer"/> draws it, the
/// same in every look. It does not draw the strip, the panels, the counts and the callouts of lanes yet, nor the routes of
/// a map.
/// </summary>
internal sealed class FigureModule : DiagramModule<FigureDocument, FigureLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static FigureModule Instance { get; } = new();

	public override string DiagramType => FigureDocument.Type;

	public override bool Detect(ReadOnlySpan<char> text) => FigureDocument.StartsWithType(text);

	protected override FigureDocument? AsDocument(MermaidDocument document) => document as FigureDocument;

	protected override FigureLayout? AsLayout(DiagramLayout layout) => layout as FigureLayout;

	public override FigureDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return FigureReader.Read(source, context);
	}

	public override void Write(FigureDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		new FigureWriter(document, output).Write();
	}

	internal override bool DrawsFrame(DiagramRenderContext context) => true;

	/// <exception cref="DiagramNotDrawnException">The figure has a part that <see cref="FigureDocument.PartsNotDrawn"/> names.</exception>
	public override FigureLayout Layout(FigureDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		var parts = document.PartsNotDrawn();
		return parts.Count == 0
			? FigureLayoutStep.Run(document, context)
			: throw new DiagramNotDrawnException(DiagramType, $"a figure with {Listed(parts)}");
	}

	public override void Render(FigureDocument document, FigureLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		FigureRenderer.Render(layout, svg, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint);
	}

	private static string Listed(List<(string Word, int Line, int Column)> parts)
	{
		var text = new StringBuilder();
		for (var i = 0; i < parts.Count; i++)
		{
			_ = text.Append(i == 0 ? "'" : i == parts.Count - 1 ? " and '" : ", '").Append(parts[i].Word).Append('\'');
		}

		return text.ToString();
	}
}
