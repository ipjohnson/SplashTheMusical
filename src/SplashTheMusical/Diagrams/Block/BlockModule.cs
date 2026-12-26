using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Block;

/// <summary>
/// The block diagram of <c>packages/mermaid/src/diagrams/block</c>: the detector <c>/^\s*block(-beta)?/</c> of
/// <c>blockDetector.ts</c>, the parser of <see cref="BlockParser"/> and the writer of <see cref="BlockWriter"/>.
/// <see cref="BlockLayoutStep"/> places the blocks on mermaid.js's grid of columns, whatever the <c>layout</c> config
/// names, and <see cref="Flowchart.FlowchartRenderer"/> draws them with the shapes of the flowchart.
/// </summary>
public sealed class BlockModule : DiagramModule<BlockDocument, BlockLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static BlockModule Instance { get; } = new();

	internal override MermaidDocument Strip(MermaidDocument document, StrictStyler styler) => BlockStrict.Strip((BlockDocument)document, styler);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => BlockStyles.Rules(config);

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => BlockAnimation.Scope((BlockDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) =>
		AnimationOrder.Graph(scope, scope.Children, from);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	public override string DiagramType => "block";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("block", StringComparison.Ordinal);

	protected override BlockDocument? AsDocument(MermaidDocument document) => document as BlockDocument;

	protected override BlockLayout? AsLayout(DiagramLayout layout) => layout as BlockLayout;

	public override BlockDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return BlockParser.Parse(source, context);
	}

	public override void Write(BlockDocument document, StringBuilder output) => BlockWriter.Write(document, output);

	/// <summary>
	/// <c>blockRenderer.ts</c>'s <c>draw</c>. It fails where <c>layout.ts</c>'s <c>calculateBlockPosition</c> fails: on
	/// a block with children whose last <c>columns</c> statement is <c>columns 0</c>.
	/// </summary>
	public override BlockLayout Layout(BlockDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return BlockLayoutStep.Run(document, context);
	}

	public override void Render(BlockDocument document, BlockLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		Flowchart.FlowchartRenderer.RenderBlock(
			layout.Root,
			Flowchart.EdgeLabelBackground.InLook(layout.Style, context, layout.Root),
			svg,
			context.SvgId,
			context.Checkpoint,
			context.Styles,
			layout.EdgeIdPrefix,
			context.Animation,
			context.States,
			context.Messages);
	}

	/// <remarks>A block has the theme's <c>mainBkg</c> and <c>nodeBorder</c>, a composite block its cluster colours, and an edge its path.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var block = (BlockLayout)layout;
		return Flowchart.FlowchartRenderer.TargetOf(block.Root, block.Style, BlockAnimation.Drawn(block, element, asNode: false));
	}

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element)
	{
		var block = (BlockLayout)layout;
		return Flowchart.FlowchartRenderer.PlaceOf(block.Root, BlockAnimation.Drawn(block, element, asNode: true), 0, 0);
	}
}
