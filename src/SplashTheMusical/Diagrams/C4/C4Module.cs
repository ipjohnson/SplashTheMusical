using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.C4;

/// <summary>
/// The C4 diagrams of <c>packages/mermaid/src/diagrams/c4</c>: the detector
/// <c>/^\s*C4Context|C4Container|C4Component|C4Dynamic|C4Deployment/</c> of <c>c4Detector.ts</c>, the parser of
/// <see cref="C4Parser"/>, the writer of <see cref="C4Writer"/>, the layout of <see cref="C4LayoutStep"/> and the
/// renderer of <see cref="C4Renderer"/>. It animates as a flowchart does, on the elements <see cref="C4Animation"/>
/// names, and a <c>C4Dynamic</c> diagram plays its numbered relations in order.
/// </summary>
public sealed class C4Module : DiagramModule<C4Document, C4Layout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static C4Module Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => C4Animation.Scope((C4Document)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) =>
		C4Animation.Target((C4Layout)layout, element);

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => C4Animation.Place((C4Layout)layout, element);

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => C4Strict.Strip((C4Document)document, styler);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => C4Styles.Rules(config);

	private static readonly string[] AnywhereKeywords = BuildAnywhereKeywords();

	private static string[] BuildAnywhereKeywords() => ["C4Container", "C4Component", "C4Dynamic", "C4Deployment"];

	public override string DiagramType => "c4";

	/// <summary>Only <c>C4Context</c> is anchored to the start, so the other four keywords match anywhere.</summary>
	public override bool Detect(ReadOnlySpan<char> text)
	{
		if (text.StartsWith("C4Context", StringComparison.Ordinal))
		{
			return true;
		}

		foreach (var keyword in AnywhereKeywords)
		{
			if (text.Contains(keyword, StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}

	protected override C4Document? AsDocument(MermaidDocument document) => document as C4Document;

	protected override C4Layout? AsLayout(DiagramLayout layout) => layout as C4Layout;

	public override C4Document? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return C4Parser.Parse(source, context);
	}

	public override void Write(C4Document document, StringBuilder output) => C4Writer.Write(document, output);

	/// <summary>
	/// <c>c4Renderer.ts</c>'s <c>draw</c>, whatever the <c>layout</c> config names. It refuses a relation whose end is no
	/// shape or boundary, or one that was not drawn, which <c>drawRels</c> throws on.
	/// </summary>
	public override C4Layout Layout(C4Document document, DiagramRenderContext context) => C4LayoutStep.Run(document, context);

	public override void Render(C4Document document, C4Layout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var labelBox = context.Look.OpaqueEdgeLabels ? Flowchart.EdgeLabelBackground.OpaquePaint(context.Config, null) : null;
		C4Renderer.Render(layout, svg, context.SvgId, context.Checkpoint, context.Styles, labelBox is null ? null : (labelBox, context.TextMeasurer), context.Animation, context.States, context.Messages);
	}
}
