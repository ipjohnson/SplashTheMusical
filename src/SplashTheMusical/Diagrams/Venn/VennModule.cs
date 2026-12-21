using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// The Venn diagram of <c>packages/mermaid/src/diagrams/venn</c>: the detector <c>/^\s*venn-beta/</c> of
/// <c>vennDetector.ts</c>, the parser of <see cref="VennParser"/> and the writer of <see cref="VennWriter"/>, the layout
/// of <see cref="VennLayoutStep"/> and the renderer of <see cref="VennRenderer"/>, which port <c>vennRenderer.ts</c>.
/// </summary>
public sealed class VennModule : DiagramModule<VennDocument, VennLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static VennModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => VennAnimation.Scope((VennDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => VennAnimation.Order((VennDocument)document, scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "point";

	/// <remarks>The labelled overlaps ringed and breathing, or else the biggest sets.</remarks>
	internal override PointPick? Point(MermaidDocument document, AnimationScope scope)
	{
		var labelled = new List<ScopeElement>();
		foreach (var region in scope.Regions)
		{
			if (region.Label.Length > 0)
			{
				labelled.Add(region);
			}
		}

		return PointPick.Of(labelled.Count > 0 ? labelled : scope.Biggest);
	}

	/// <remarks>A set's circle has its fill and stroke. An overlap has neither of its own.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		VennAnimation.Target((VennLayout)layout, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => VennAnimation.Place((VennLayout)layout, element);

	/// <summary>The message mermaid.js's renderer fails with on a diagram without sets.</summary>
	internal const string NoSetMessage = "Cannot read properties of undefined (reading 'set')";

	internal override IReadOnlyList<CssRule> StyleRules(MermaidConfig config) => VennStyles.Rules(config);

	public override string DiagramType => "venn";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("venn-beta", StringComparison.Ordinal);

	protected override VennDocument? AsDocument(MermaidDocument document) => document as VennDocument;

	protected override VennLayout? AsLayout(DiagramLayout layout) => layout as VennLayout;

	public override VennDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return VennParser.Parse(source, context);
	}

	public override void Write(VennDocument document, StringBuilder output) => VennWriter.Write(document, output);

	/// <summary>
	/// Fails where <c>vennRenderer.ts</c>'s <c>draw</c> fails: on a diagram without a <c>set</c> statement, whose empty
	/// data venn.js cannot lay out, and where venn.js or khroma throws.
	/// </summary>
	public override VennLayout Layout(VennDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		if (document.Subsets.Count == 0)
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, NoSetMessage, 0, 0));
		}

		return VennLayoutStep.Run(document, context);
	}

	public override void Render(VennDocument document, VennLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		VennRenderer.Render(layout, svg, context.Animation, context.States);
	}
}
