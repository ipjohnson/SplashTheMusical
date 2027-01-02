using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// The Ishikawa diagram of <c>packages/mermaid/src/diagrams/ishikawa</c>: the detector <c>/^\s*ishikawa(-beta)?\b/i</c>,
/// the parser of <see cref="IshikawaParser"/> and the writer of <see cref="IshikawaWriter"/>, the layout of
/// <see cref="IshikawaLayoutStep"/> and the renderer of <see cref="IshikawaRenderer"/>, which port
/// <c>ishikawaRenderer.ts</c>.
/// </summary>
public sealed class IshikawaModule : DiagramModule<IshikawaDocument, IshikawaLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static IshikawaModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => IshikawaAnimation.Scope((IshikawaDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => IshikawaAnimation.Order(scope, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	/// <remarks>The head, the lines and the labels take their paint from the stylesheet's rules, so none has one of its own here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => IshikawaAnimation.Place((IshikawaLayout)layout, element);

	internal override IReadOnlyList<PartNote> PartNotes(MermaidDocument document) => IshikawaMarks.Notes((IshikawaDocument)document);

	internal override MarkPlace? MarkPlace(DiagramLayout layout, DiagramRenderContext context, PartNote note) => IshikawaMarks.Place((IshikawaLayout)layout, note);

	internal override MarkSurroundings MarkSurroundings(DiagramLayout layout, DiagramRenderContext context) => IshikawaMarks.Surroundings((IshikawaLayout)layout);

	internal override IReadOnlyList<CssRule> StyleRules(MermaidConfig config) => IshikawaStyles.Rules(config);

	public override string DiagramType => "ishikawa";

	public override bool Detect(ReadOnlySpan<char> text) => IshikawaLexer.KeywordLength(text) > 0;

	protected override IshikawaDocument? AsDocument(MermaidDocument document) => document as IshikawaDocument;

	protected override IshikawaLayout? AsLayout(DiagramLayout layout) => layout as IshikawaLayout;

	public override IshikawaDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return IshikawaParser.Parse(source, context);
	}

	public override void Write(IshikawaDocument document, StringBuilder output) => IshikawaWriter.Write(document, output);

	public override IshikawaLayout Layout(IshikawaDocument document, DiagramRenderContext context) => IshikawaLayoutStep.Run(document, context);

	public override void Render(IshikawaDocument document, IshikawaLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		IshikawaRenderer.Render(layout, svg, context.Animation, context.States, context.Scaled);
	}
}
