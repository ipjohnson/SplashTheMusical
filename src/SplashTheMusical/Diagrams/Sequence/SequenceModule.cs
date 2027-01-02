using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Sequence;

/// <summary>
/// The sequence diagram of <c>packages/mermaid/src/diagrams/sequence</c>: the detector <c>/^\s*sequenceDiagram/</c> of
/// <c>sequenceDetector.ts</c>, the parser of <see cref="SequenceParser"/> and the writer of
/// <see cref="SequenceWriter"/>, the layout of <see cref="SequenceLayoutStep"/> and the renderer of
/// <see cref="SequenceRenderer"/>. In a look that enhances the type, <see cref="SequenceEnhancedLayoutStep"/> and
/// <see cref="SequenceEnhancedRenderer"/> draw it.
/// </summary>
public sealed class SequenceModule : DiagramModule<SequenceDocument, SequenceLayout>
{
	/// <summary>The instance of <see cref="Mermaid.CoreModules"/>.</summary>
	internal static SequenceModule Instance { get; } = new();

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => Animations.AnimationScope.Of((SequenceDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => AnimationOrder.Messages(scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "walk";

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => SequenceStyles.Rules(config);

	public override string DiagramType => "sequence";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("sequenceDiagram", StringComparison.Ordinal);

	protected override SequenceDocument? AsDocument(MermaidDocument document) => document as SequenceDocument;

	protected override SequenceLayout? AsLayout(DiagramLayout layout) => layout as SequenceLayout;

	public override SequenceDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return SequenceParser.Parse(source, context);
	}

	public override void Write(SequenceDocument document, StringBuilder output) => SequenceWriter.Write(document, output);

	internal override bool DrawsFrame(DiagramRenderContext context) => context.Look.Enhances(DiagramType);

	public override SequenceLayout Layout(SequenceDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return DrawsFrame(context)
			? SequenceEnhancedLayoutStep.Run(document, context)
			: SequenceLayoutStep.Run(document, context);
	}

	public override void Render(SequenceDocument document, SequenceLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(context);
		if (layout.Enhanced is { } enhanced)
		{
			SequenceEnhancedRenderer.Render(enhanced, svg, context.SvgId, Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint, new AnimationPlayers(context.Animation, context.States, context.Messages, context.Scaled, svg.RecordsLayers));
			return;
		}

		SequenceRenderer.Render(layout, svg, context.SvgId, context.Checkpoint, context.Styles, context.Animation, context.States, context.Messages);
	}

	/// <remarks>
	/// A participant has the theme's <c>actorBkg</c> and <c>actorBorder</c>, a note its <c>noteBkgColor</c> and
	/// <c>noteBorderColor</c>, and an activation its <c>activationBkgColor</c> and <c>activationBorderColor</c>. A
	/// message, <c>msg:n</c>, is the <c>n</c>th message the layout places, in the theme's <c>signalColor</c>, along its
	/// line or its self loop. The enhanced layout gives the colours and the line that it draws.
	/// </remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element)
	{
		var sequence = (SequenceLayout)layout;
		if (sequence.Enhanced is { } enhanced)
		{
			return SequenceAnimation.Target(enhanced, element);
		}

		switch (element.Kind)
		{
			case AnimationElementKind.Note:
				return new(Theme(context, "noteBkgColor"), Theme(context, "noteBorderColor"), null);
			case AnimationElementKind.Activation:
				return new(Theme(context, "activationBkgColor"), Theme(context, "activationBorderColor"), null);
			case not AnimationElementKind.Message:
				return new(sequence.ActorBackground, sequence.ActorBorder, null);
		}

		var signal = Theme(context, "signalColor");
		var index = SequenceRenderer.MessageIndex(element.Id);
		if (index < 0 || index >= sequence.Messages.Count)
		{
			return new(null, signal, null);
		}

		var message = sequence.Messages[index];
		return new(null, signal, SequenceRenderer.MessagePath(message), 1.5);
	}

	private static string? Theme(DiagramRenderContext context, string name) =>
		context.Config.ThemeVariables is { Kind: MermaidValueKind.Mapping } options && options[name] is { Kind: MermaidValueKind.String } color
			? color.String
			: null;

	/// <remarks>What the enhanced layout draws beside an element fades with it and moves nowhere. mermaid.js's layout has no followers.</remarks>
	internal override (double X, double Y)? FollowerNudge(DiagramLayout layout) => ((SequenceLayout)layout).Enhanced is null ? null : (0, 0);

	/// <remarks>
	/// A participant is its column, from its top box to its bottom box, anchored at its top box. A message is its line
	/// and its text, anchored at the middle of its line. A note and an activation are their rectangle.
	/// </remarks>
	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element)
	{
		var sequence = (SequenceLayout)layout;
		if (sequence.Enhanced is { } enhanced)
		{
			return SequenceAnimation.Place(enhanced, element);
		}

		if (element.Kind == AnimationElementKind.Note)
		{
			var note = SequenceRenderer.IndexOf(element.Id, "note:");
			return note >= 0 && note < sequence.Notes.Count ? Whole(Bounds(sequence.Notes[note].Rect)) : null;
		}

		if (element.Kind == AnimationElementKind.Activation)
		{
			var activation = SequenceRenderer.IndexOf(element.Id, "activation:");
			var started = SequenceRenderer.ByStart(sequence.Activations);
			return activation >= 0 && activation < started.Count ? Whole(Bounds(started[activation].Rect)) : null;
		}

		if (element.Kind == AnimationElementKind.Participant)
		{
			foreach (var actor in sequence.Actors)
			{
				if (actor.Name != element.Id)
				{
					continue;
				}

				var top = Bounds(actor.Top.Shape);
				var bottom = actor.Bottom is { } drawn ? Bounds(drawn.Shape) : (ShapeBounds?)null;
				var column = bottom is { } foot ? top.Union(foot) : top.Add((top.MinX + top.MaxX) / 2, actor.LifelineEndY);
				return new AttentionPlace(column, top, bottom);
			}

			return null;
		}

		var index = SequenceRenderer.MessageIndex(element.Id);
		if (index < 0 || index >= sequence.Messages.Count)
		{
			return null;
		}

		var message = sequence.Messages[index];
		var box = Bounds(message.Line);
		foreach (var line in message.Text)
		{
			box = box.Union(Bounds(line.Box));
		}

		var y = message.SelfPath is null ? message.LineY : (message.Line.Y + message.Line.Bottom) / 2;
		var x = message.SelfPath is null ? (message.X1 + message.X2) / 2 : message.Line.Right;
		return new AttentionPlace(box, new ShapeBounds(x, y, x, y));

		static ShapeBounds Bounds(SequenceRect rect) => new(rect.X, rect.Y, rect.Right, rect.Bottom);

		static AttentionPlace Whole(ShapeBounds box) => new(box, box);
	}
}
