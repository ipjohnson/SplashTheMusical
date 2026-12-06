using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The use case diagram of <c>packages/mermaid/src/diagrams/usecase</c>: the detector of <c>usecaseDetector.ts</c>,
/// <c>usecase-beta</c> followed by a space or the end, the parser of <see cref="UsecaseParser"/> and the writer of
/// <see cref="UsecaseWriter"/>. <see cref="UsecaseLayoutStep"/> lays it out with the engine
/// <see cref="GraphLayoutChoice"/> picks, as flowchart does, and <see cref="FlowchartRenderer"/> draws it.
/// </summary>
public sealed class UsecaseModule : DiagramModule<UsecaseDocument, UsecaseLayout>, IDiagramStyles
{
	public override string DiagramType => "usecase";

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => UsecaseStyles.Rules(config);

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith("usecase-beta", StringComparison.Ordinal)
		&& (text.Length == "usecase-beta".Length || char.IsWhiteSpace(text["usecase-beta".Length]));

	public override UsecaseDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return UsecaseParser.Parse(source, context);
	}

	public override void Write(UsecaseDocument document, StringBuilder output) => UsecaseWriter.Write(document, output);

	/// <summary><c>usecaseRenderer.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the <c>layout</c> config.</summary>
	public override UsecaseLayout Layout(UsecaseDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return UsecaseLayoutStep.Run(document, context);
	}

	public override void Render(UsecaseDocument document, UsecaseLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		FlowchartRenderer.Render(layout.Root, layout.Title, EdgeLabelBackground.InLook(layout.Style, context), svg, context.SvgId, context.Checkpoint, new FlowchartPictures(context), context.Styles);
	}
}
