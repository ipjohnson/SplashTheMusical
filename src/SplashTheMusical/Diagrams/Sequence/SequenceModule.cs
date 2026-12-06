using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// The sequence diagram of <c>packages/mermaid/src/diagrams/sequence</c>: the detector <c>/^\s*sequenceDiagram/</c> of
/// <c>sequenceDetector.ts</c>, the parser of <see cref="SequenceParser"/> and the writer of
/// <see cref="SequenceWriter"/>, the layout of <see cref="SequenceLayoutStep"/> and the renderer of
/// <see cref="SequenceRenderer"/>.
/// </summary>
public sealed class SequenceModule : DiagramModule<SequenceDocument, SequenceLayout>, IDiagramStyles, IAnimatedModule, IAnimationOrder, IAnimatedRenderer
{
	AnimationScope IAnimatedModule.AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of((SequenceDocument)document);

	AnimationOrder IAnimationOrder.NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Messages(scope);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => SequenceStyles.Rules(config);

	public override string DiagramType => "sequence";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("sequenceDiagram", StringComparison.Ordinal);

	public override SequenceDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return SequenceParser.Parse(source, context);
	}

	public override void Write(SequenceDocument document, StringBuilder output) => SequenceWriter.Write(document, output);

	public override SequenceLayout Layout(SequenceDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return SequenceLayoutStep.Run(document, context);
	}

	public override void Render(SequenceDocument document, SequenceLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		SequenceRenderer.Render(layout, svg, context.SvgId, context.Checkpoint, context.Styles, context.Animation);
	}

	/// <remarks>
	/// A participant has the theme's <c>actorBkg</c> and <c>actorBorder</c>. A message, <c>msg:n</c>, is the
	/// <c>n</c>th message the layout places, in the theme's <c>signalColor</c>, along its line or its self loop.
	/// </remarks>
	AnimationTarget IAnimatedRenderer.Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var sequence = (SequenceLayout)layout;
		if (element.Kind != AnimationElementKind.Message)
		{
			return new(sequence.ActorBackground, sequence.ActorBorder, null);
		}

		var signal = context.Config.ThemeVariables is { Kind: MermaidValueKind.Mapping } options && options["signalColor"] is { Kind: MermaidValueKind.String } color
			? color.String
			: null;
		var index = SequenceRenderer.MessageIndex(element.Id);
		if (index < 0 || index >= sequence.Messages.Count)
		{
			return new(null, signal, null);
		}

		var message = sequence.Messages[index];
		return new(null, signal, message.SelfPath ?? $"M{JsNumber.ToString(message.X1)},{JsNumber.ToString(message.LineY)}L{JsNumber.ToString(message.X2)},{JsNumber.ToString(message.LineY)}");
	}
}
