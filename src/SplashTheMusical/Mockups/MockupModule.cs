using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The module of the diagram type <c>mockup</c>, STM's own type that docs/mockup.md designs. <see cref="Mermaid.CoreModules"/>
/// does not list it, so only a <see cref="Mermaid"/> that is given it, as <see cref="Mockup.Default"/> is, reads the keyword.
/// </summary>
internal sealed class MockupModule : DiagramModule<MockupDocument, MockupLayout>
{
	internal static MockupModule Instance { get; } = new();

	public override string DiagramType => MockupDocument.Type;

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => MockupAnimation.Scope((MockupDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => MockupAnimation.Order(scope, from);

	/// <remarks><c>walk</c> plays a form filled in, which is not built yet, so a mockup tours its boxes.</remarks>
	internal override string Auto(MermaidDocument document, AnimationScope scope) => "tour";

	/// <remarks>A box takes its paint from its computed style, which no track changes, so none has one here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => MockupAnimation.Place((MockupLayout)layout, element);

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.StartsWith(MockupDocument.Type, StringComparison.Ordinal)
		&& (text.Length == MockupDocument.Type.Length || char.IsWhiteSpace(text[MockupDocument.Type.Length]));

	public override MockupDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return MockupParser.Parse(source, new MockupParseContext(context.BodyStart, context.Limits, context.Checkpoint, context.DiagnosticList));
	}

	public override void Write(MockupDocument document, StringBuilder output)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(output);
		MockupWriter.Write(document, output);
	}

	public override MockupLayout Layout(MockupDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return MockupLayoutStep.Run(document, RenderContext(context));
	}

	public override void Render(MockupDocument document, MockupLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		var marks = context.Animation is not null || context.States is not null || svg.RecordsLayers
			? new MockupMarks(svg, context.Animation, context.States)
			: null;
		MockupRenderer.Draw(layout, svg, RenderContext(context, sketch: true, marks));
	}

	/// <summary>
	/// The part of the core's context that the type's layout step and renderer read. The layout step reads the look's
	/// custom properties, and the renderer, with <paramref name="sketch"/>, the strokes of the <c>handDrawn</c> look.
	/// </summary>
	internal static MockupRenderContext RenderContext(DiagramRenderContext context, bool sketch = false, IMockupMarks? marks = null) =>
		new(context.Checkpoint, context.TextMeasurer, context.SvgId, context.State, context.Config.ThemeVariables)
		{
			Icons = context.Icons,
			Limits = context.Limits,
			Report = context.Report,
			LookVariables = sketch ? null : MockupLook.Variables(context),
			Sketch = sketch ? MockupSketch.For(context) : null,
			Marks = marks,
		};
}
