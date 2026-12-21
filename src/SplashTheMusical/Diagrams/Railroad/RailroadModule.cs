using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// The railroad diagram of <c>packages/mermaid/src/diagrams/railroad</c> in one notation: the detector
/// <c>/^\s*railroad-beta/i</c> of <c>railroadDetector.ts</c>, <c>/^\s*railroad-ebnf-beta/i</c> of
/// <c>ebnfDetector.ts</c>, <c>/^\s*railroad-abnf-beta/i</c> of <c>abnfDetector.ts</c> or
/// <c>/^\s*railroad-peg-beta/i</c> of <c>pegDetector.ts</c>, the parser of <see cref="RailroadParser"/> and the writer
/// of <see cref="RailroadWriter"/>, the layout of <see cref="RailroadLayoutStep"/> and the renderer of
/// <see cref="RailroadRenderer"/>, which port <c>railroadRenderer.ts</c>, and the styles of <see cref="RailroadStyles"/>.
/// </summary>
public sealed class RailroadModule : DiagramModule<RailroadDocument, RailroadLayout>
{
	/// <summary>The instances of <see cref="Mermaid.CoreModules"/>, one per notation.</summary>
	internal static RailroadModule RailroadInstance { get; } = Of("railroad");

	internal static RailroadModule EbnfInstance { get; } = Of("ebnf");

	internal static RailroadModule AbnfInstance { get; } = Of("abnf");

	internal static RailroadModule PegInstance { get; } = Of("peg");

	internal override bool Animated => true;

	internal override AnimationScope AnimationScope(MermaidDocument document) => RailroadAnimation.Scope((RailroadDocument)document);

	internal override AnimationOrder NaturalOrder(MermaidDocument document, AnimationScope scope, string? from) => RailroadAnimation.Order(scope);

	internal override string Auto(MermaidDocument document, AnimationScope scope) => "build";

	/// <remarks>The boxes and the lines take their paint from the stylesheet's rules, so none has one of its own here.</remarks>
	internal override AnimationTarget Target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) => default;

	internal override AttentionPlace? Place(DiagramLayout layout, AnimationElement element) => RailroadAnimation.Place((RailroadLayout)layout, element);

	internal override IReadOnlyList<CssRule> StyleRules(Config.MermaidConfig config) => RailroadStyles.Rules(config);

	private readonly RailroadNotation _notation;

	/// <param name="notation">The notation whose diagrams the module reads.</param>
	public RailroadModule(RailroadNotation notation = RailroadNotation.Railroad)
	{
		_ = TypeOf(notation);
		_notation = notation;
	}

	public override string DiagramType => TypeOf(_notation);

	private static RailroadModule Of(string notation) => new(notation switch
	{
		"ebnf" => RailroadNotation.Ebnf,
		"abnf" => RailroadNotation.Abnf,
		"peg" => RailroadNotation.Peg,
		_ => RailroadNotation.Railroad,
	});

	/// <summary>
	/// mermaid.js's diagram id of <paramref name="notation"/>: <c>railroad</c>, <c>railroadEbnf</c>,
	/// <c>railroadAbnf</c> or <c>railroadPeg</c>.
	/// </summary>
	public static string TypeOf(RailroadNotation notation) => notation switch
	{
		RailroadNotation.Railroad => "railroad",
		RailroadNotation.Ebnf => "railroadEbnf",
		RailroadNotation.Abnf => "railroadAbnf",
		RailroadNotation.Peg => "railroadPeg",
		_ => throw new ArgumentOutOfRangeException(nameof(notation), notation, "The notation is not one STM reads."),
	};

	public override bool Detect(ReadOnlySpan<char> text) =>
		text.TrimStart().StartsWith(RailroadLexer.Header(_notation), StringComparison.OrdinalIgnoreCase);

	protected override RailroadDocument? AsDocument(MermaidDocument document) => document as RailroadDocument;

	protected override RailroadLayout? AsLayout(DiagramLayout layout) => layout as RailroadLayout;

	public override RailroadDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return RailroadParser.Parse(source, context, _notation);
	}

	public override void Write(RailroadDocument document, StringBuilder output) => RailroadWriter.Write(document, output);

	public override RailroadLayout Layout(RailroadDocument document, DiagramRenderContext context) => RailroadLayoutStep.Run(document, context);

	public override void Render(RailroadDocument document, RailroadLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		RailroadRenderer.Render(layout, svg, context.Animation, context.States, context.Scaled);
	}
}
