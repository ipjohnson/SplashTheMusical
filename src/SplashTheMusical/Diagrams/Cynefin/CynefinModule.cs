using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// The Cynefin diagram of <c>packages/mermaid/src/diagrams/cynefin</c>: the detector <c>/^\s*cynefin-beta(?:[\s:]|$)/</c>
/// of <c>cynefinDetector.ts</c>, the parser of <see cref="CynefinParser"/> and the writer of <see cref="CynefinWriter"/>,
/// the layout of <see cref="CynefinLayoutStep"/> and the renderer of <see cref="CynefinRenderer"/>, which port
/// <c>cynefinRenderer.ts</c> and <c>cynefinBoundaries.ts</c>, and the styles of <see cref="CynefinStyles"/>.
/// </summary>
public sealed class CynefinModule : DiagramModule<CynefinDocument, CynefinLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static CynefinModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => CynefinAnimation.Scope((CynefinDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => CynefinAnimation.Order((CynefinDocument)document, scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		CynefinAnimation.Target((CynefinLayout)layout, context.Config, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => CynefinAnimation.Place((CynefinLayout)layout, element);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => CynefinStyles.Rules(config);

	public override string DiagramType => "cynefin";

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith("cynefin-beta", StringComparison.Ordinal)
		&& (text.Length == "cynefin-beta".Length || text["cynefin-beta".Length] == ':' || Parsing.PreambleParser.IsSpace(text["cynefin-beta".Length]));

	protected override CynefinDocument? AsDocument(MermaidDocument document) => document as CynefinDocument;

	protected override CynefinLayout? AsLayout(DiagramLayout layout) => layout as CynefinLayout;

	public override CynefinDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return CynefinParser.Parse(source, context);
	}

	public override void Write(CynefinDocument document, StringBuilder output) => CynefinWriter.Write(document, output);

	public override CynefinLayout Layout(CynefinDocument document, DiagramRenderContext context) => CynefinLayoutStep.Run(document, context);

	public override void Render(CynefinDocument document, CynefinLayout layout, SvgWriter svg, DiagramRenderContext context) => CynefinRenderer.Render(layout, svg, context);
}
