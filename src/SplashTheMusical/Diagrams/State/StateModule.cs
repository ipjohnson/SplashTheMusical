using System.Text;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.State;

/// <summary>
/// The state diagram of <c>packages/mermaid/src/diagrams/state</c>: the detector <c>/^\s*stateDiagram/</c> of
/// <c>stateDetector-V2.ts</c>, which takes <c>stateDiagram</c> and <c>stateDiagram-v2</c>, the parser of
/// <see cref="StateParser"/> and the writer of <see cref="StateWriter"/>. <see cref="StateLayoutStep"/> lays it out with the
/// engine <see cref="GraphLayoutChoice"/> picks, as flowchart does, and <see cref="Flowchart.FlowchartRenderer"/> draws it.
/// </summary>
public sealed class StateModule : DiagramModule<StateDocument, StateLayout>, IDiagramStyles, IStrictStylingModule
{
	MermaidDocument IStrictStylingModule.Strip(MermaidDocument document, StrictStyler styler) => StateStrict.Strip((StateDocument)document, styler);

	IReadOnlyList<CssRule> IDiagramStyles.StyleRules(Config.MermaidConfig config) => StateStyles.Rules(config);

	public override string DiagramType => "stateDiagram";

	public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("stateDiagram", StringComparison.Ordinal);

	public override StateDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return StateParser.Parse(source, context);
	}

	public override void Write(StateDocument document, StringBuilder output) => StateWriter.Write(document, output);

	/// <summary>
	/// <c>stateRenderer-v3-unified.ts</c>'s <c>draw</c> with the layout <see cref="GraphLayoutChoice"/> picks for the
	/// <c>layout</c> config: composite states and concurrent regions are compound nodes.
	/// </summary>
	public override StateLayout Layout(StateDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return StateLayoutStep.Run(document, context);
	}

	public override void Render(StateDocument document, StateLayout layout, SvgWriter svg, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(context);
		Flowchart.FlowchartRenderer.Render(layout.Root, layout.Title, Flowchart.EdgeLabelBackground.InLook(layout.Style, context), svg, context.SvgId, context.Checkpoint, styles: context.Styles);
	}
}
